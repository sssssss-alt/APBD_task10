using APBD_task11.APBD_Task10.Blazor.Services;
using APBD_task11.APBD_Task10.Blazor.State;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient<StudentsApiClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5100");
});

builder.Services.AddScoped<StateContainer>();

var app = builder.Build();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<APBD_task11.APBD_Task10.Blazor.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();
