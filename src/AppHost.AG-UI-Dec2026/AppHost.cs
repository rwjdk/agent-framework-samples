using Aspire.Hosting.Dotnet;

IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

IResourceBuilder<DotnetProjectResource> backend = builder.AddDotnetProject("ag-ui-backend", "../AG-UI-Dec2026/AG-UI-Dec2026.csproj")
    .WithHttpEndpoint()
    .WithHttpHealthCheck("/health");

builder.AddViteApp("chat", "../AG-UI-Dec2026/Client")
    .WithEnvironment("AG_UI_BACKEND_URL", backend.GetEndpoint("http"))
    .WaitFor(backend);

builder.Build().Run();
