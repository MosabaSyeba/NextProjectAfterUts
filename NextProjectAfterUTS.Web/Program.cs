using NextProjectAfterUTS.Shared.Services;
using NextProjectAfterUTS.Web.Components;
using NextProjectAfterUTS.Web.Services;
using System;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<IFormFactor, FormFactor>();

const string BaseApiUrl = "https://localhost:7152/";

builder.Services.AddHttpClient<ITrainerService, TrainerService>(client =>
{
    client.BaseAddress = new Uri(BaseApiUrl);
});

builder.Services.AddHttpClient<ICourseService, CourseService>(client =>
{
    client.BaseAddress = new Uri(BaseApiUrl);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(NextProjectAfterUTS.Shared._Imports).Assembly);

app.Run();