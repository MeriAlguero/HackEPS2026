using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TeachAI.Components;
using TeachAI.Components.Data.Models;
using TeachAI.Data;

namespace TeachAI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite("Data Source=looplens.db"));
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
