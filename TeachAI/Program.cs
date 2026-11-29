using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TeachAI.Components;
using TeachAI.Components.Data.Models;
using TeachAI.Data;
using System.Net.Http.Headers;
using System.Text.Json;
using TeachAI.Services;

namespace TeachAI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite("Data Source=looplens.db"));
            builder.Services.AddHttpClient();
            builder.Services.AddScoped<ChatService>();
            builder.Services.AddScoped<IPasswordHasher<Teacher>, PasswordHasher<Teacher>>();
            builder.Services.AddScoped<IPasswordHasher<Student>, PasswordHasher<Student>>();

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
            {
                options.LoginPath = "/teacher";
                options.AccessDeniedPath = "/teacher";
                options.Cookie.Name = "TechAI.Auth";
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.SlidingExpiration = true;
            });

            builder.Services.AddAuthorization();
            builder.Services.AddCascadingAuthenticationState();
            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            var app = builder.Build();
            app.MapPost("/auth/login", async (
            HttpContext context,
            ApplicationDbContext db,
            IPasswordHasher<Teacher> passwordHasher) =>
            {
                var form = await context.Request.ReadFormAsync();

                var email = form["email"].ToString().Trim().ToLowerInvariant();
                var password = form["password"].ToString();

                var teacher = await db.Teachers
                    .FirstOrDefaultAsync(t => t.Email == email);

                if (teacher == null)
                {
                    return Results.Redirect("/teacher?error=invalid");
                }

                var result = passwordHasher.VerifyHashedPassword(
                    teacher,
                    teacher.PasswordHash,
                    password);

                if (result == PasswordVerificationResult.Failed)
                {
                    return Results.Redirect("/teacher?error=invalid");
                }

                var claims = new List<System.Security.Claims.Claim>
                {
                    new(System.Security.Claims.ClaimTypes.NameIdentifier, teacher.Id.ToString()),
                    new(System.Security.Claims.ClaimTypes.Name, teacher.FullName),
                    new(System.Security.Claims.ClaimTypes.Email, teacher.Email),
                    new(System.Security.Claims.ClaimTypes.Role, "Teacher")
                };

                var identity = new System.Security.Claims.ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);

                var principal = new System.Security.Claims.ClaimsPrincipal(identity);

                await context.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal);

                return Results.Redirect("/teacher-dashboard");
            });

            app.MapPost("/auth/student-login", async (
                HttpContext context,
                ApplicationDbContext db,
                IPasswordHasher<Student> passwordHasher) =>
            {
                var form = await context.Request.ReadFormAsync();

                var email = form["email"].ToString().Trim().ToLowerInvariant();
                var password = form["password"].ToString();

                var student = await db.Students
                    .FirstOrDefaultAsync(s => s.Email == email);

                if (student == null || !student.IsActive)
                {
                    return Results.Redirect("/student?error=invalid");
                }

                var result = passwordHasher.VerifyHashedPassword(
                    student,
                    student.PasswordHash,
                    password);

                if (result == PasswordVerificationResult.Failed)
                {
                    return Results.Redirect("/student?error=invalid");
                }

                var claims = new List<System.Security.Claims.Claim>
    {
        new(
            System.Security.Claims.ClaimTypes.NameIdentifier,
            student.Id.ToString()),

        new(
            System.Security.Claims.ClaimTypes.Name,
            $"{student.FirstName} {student.LastName}"),

        new(
            System.Security.Claims.ClaimTypes.Email,
            student.Email),

        new(
            System.Security.Claims.ClaimTypes.Role,
            "Student")
    };

                var identity = new System.Security.Claims.ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);

                var principal = new System.Security.Claims.ClaimsPrincipal(identity);

                await context.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal);

                return Results.Redirect("/student-dashboard");
            });

            // TECHAI CHATBOT
            app.MapPost("/api/chat", async (
                HttpContext context,
                ApplicationDbContext db,
                IHttpClientFactory httpClientFactory) =>
            {
                var studentIdValue = context.User.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                if (!int.TryParse(studentIdValue, out int studentId))
                {
                    return Results.Unauthorized();
                }

                var body = await context.Request.ReadFromJsonAsync<JsonElement>();

                var message = body.TryGetProperty("message", out var messageElement)
                    ? messageElement.GetString()?.Trim()
                    : null;

                if (string.IsNullOrWhiteSpace(message))
                {
                    return Results.BadRequest(new { error = "Please enter a message." });
                }

                if (message.Length > 2000)
                {
                    return Results.BadRequest(new { error = "Message is too long." });
                }

                var apiKey = builder.Configuration["OpenAI:ApiKey"];

                if (string.IsNullOrWhiteSpace(apiKey))
                {
                    return Results.Problem("OpenAI API key is not configured.");
                }

                // Get the student's recent conversation
                var history = await db.ChatMessages
                    .Where(m => m.StudentId == studentId)
                    .OrderByDescending(m => m.CreatedAt)
                    .Take(10)
                    .ToListAsync();

                history.Reverse();

                var input = new List<object>
    {
        new
        {
            role = "system",
            content = "You are TechAI, a friendly programming tutor for beginner students. Help students understand Python through explanations, questions and hints. Do not simply give away answers immediately. Encourage them to reason step by step. Use clear, simple language."
        }
    };

                foreach (var oldMessage in history)
                {
                    input.Add(new
                    {
                        role = oldMessage.IsFromStudent ? "user" : "assistant",
                        content = oldMessage.Message
                    });
                }

                // Save the student's question
                db.ChatMessages.Add(new ChatMessage
                {
                    StudentId = studentId,
                    Message = message,
                    IsFromStudent = true,
                    CreatedAt = DateTime.UtcNow
                });

                await db.SaveChangesAsync();

                input.Add(new
                {
                    role = "user",
                    content = message
                });

                try
                {
                    var client = httpClientFactory.CreateClient();

                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", apiKey);

                    var response = await client.PostAsJsonAsync(
                        "https://api.openai.com/v1/responses",
                        new
                        {
                            model = "gpt-4.1-mini",
                            input = input
                        });

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorDetails = await response.Content.ReadAsStringAsync();

                        return Results.Problem(
                            "OpenAI request failed: " + errorDetails,
                            statusCode: 502);
                    }

                    using var document = JsonDocument.Parse(
                        await response.Content.ReadAsStringAsync());

                    string answer = "";

                    foreach (var output in document.RootElement
                                 .GetProperty("output").EnumerateArray())
                    {
                        if (!output.TryGetProperty("content", out var content))
                            continue;

                        foreach (var item in content.EnumerateArray())
                        {
                            if (item.TryGetProperty("type", out var type) &&
                                type.GetString() == "output_text")
                            {
                                answer += item.GetProperty("text").GetString();
                            }
                        }
                    }

                    if (string.IsNullOrWhiteSpace(answer))
                    {
                        answer = "Sorry, I couldn't generate an answer. Please try again.";
                    }

                    // Save TechAI's answer
                    db.ChatMessages.Add(new ChatMessage
                    {
                        StudentId = studentId,
                        Message = answer,
                        IsFromStudent = false,
                        CreatedAt = DateTime.UtcNow
                    });

                    await db.SaveChangesAsync();

                    return Results.Ok(new { answer });
                }
                catch (Exception)
                {
                    return Results.Problem(
                        "Could not connect to the AI tutor. Please try again.",
                        statusCode: 500);
                }
            })
            .RequireAuthorization(policy => policy.RequireRole("Student"));

            //Log out

            app.MapPost("/auth/logout", async (HttpContext context) =>
            {
                await context.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme);

                return Results.Redirect("/accessControl");
            });


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
