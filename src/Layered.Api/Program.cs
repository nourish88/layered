
try
{
    var builder = RegisterJugaServices(args, "BaseConnectionString");
    builder.Services.AddInMemoryCache(builder.Configuration);
    var app = builder.Build();
    UseJugaMiddlewares(app, builder);

   await app.RunAsync().ConfigureAwait(false);
}
catch (Exception ex)
{
    Log.Fatal(ex, "Unhandled exception");
}
finally
{
    Log.Information("Shut down complete");
  await  Log.CloseAndFlushAsync();
}

void UseJugaMiddlewares(WebApplication webApplication, WebApplicationBuilder webApplicationBuilder)
{
    var provider = webApplication.Services.GetRequiredService<IApiVersionDescriptionProvider>();
    var apiOptions = new ApiOptions
        { HubList = new List<Type>(), ApiName = webApplicationBuilder.Configuration["Juga:OpenApi:Name"] };
    webApplication.UseJugaApi(webApplication.Environment, webApplicationBuilder.Configuration, provider, apiOptions);
}

WebApplicationBuilder RegisterJugaServices(string[] strings, string connectionStringSection)
{
    var loggingOptions = new LoggingOptions();

    var builder1 = WebApplication.CreateBuilder(strings);
    builder1.Configuration.Bind(LoggingOptions.OptionsSection, loggingOptions);

    SerilogProgramRunnerExtensions.RunHost(builder1);
    var projectName = GetProjectName();

    var assemblies = GetAssemblies(projectName);

    builder1.Services.AddJugaApi<BaseDbContext>(builder1.Configuration, builder1.Environment,
        new ApiOptions
            { RegistrationAssemblies = assemblies, AuditLogStoreType = AuditLogStoreType.SqlServer }
        , dbcontextOptions => dbcontextOptions.UseSqlServer(builder1.Configuration.GetConnectionString(connectionStringSection), b => b.MigrationsAssembly($"{projectName}.Infrastructure")));

    builder1.Services.AddOptions();

    return builder1;

    static string GetProjectName()
    {
        return Assembly.GetEntryAssembly()?.GetName().Name?.Split(".")[0] ?? "";
    }

    static IList<Assembly> GetAssemblies(string projectName)
    {
        return Directory.EnumerateFiles(AppDomain.CurrentDomain.BaseDirectory, "*.dll", SearchOption.TopDirectoryOnly)
            .Where(filePath => Path.GetFileName(filePath).StartsWith(projectName))
            .Select(Assembly.LoadFrom).ToList();
    }
}