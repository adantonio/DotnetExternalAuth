using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.WebUtilities;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

// Configure authentication with Google and cookie authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = "Google";
}).AddCookie().AddGoogle("Google", options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"]!;
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]!;
    options.Events.OnRedirectToAuthorizationEndpoint = context =>
      {
          var redirectUri = context.RedirectUri;
          redirectUri = QueryHelpers.AddQueryString(redirectUri, "prompt", "select_account");
          context.Response.Redirect(redirectUri);
          return Task.CompletedTask;
      };
});
// Add authorization services
builder.Services.AddAuthorization();

var app = builder.Build();

// Enable authentication and authorization middleware
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();

// Map endpoints
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/login", async context =>
{
    await context.ChallengeAsync("Google", new AuthenticationProperties
    {
        RedirectUri = "/"
    });
});

app.MapGet("/", (HttpContext context) =>
{
    return Results.Ok(new
    {
        Message = "Hello World!",
        User = context.User.Identity?.IsAuthenticated == true ? context.User.Identity.Name : "Anonymous"
    });
});

app.MapGet("/logout", async (HttpContext context) =>
{
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Ok(new { Message = "Logged out" });
});

app.Run();