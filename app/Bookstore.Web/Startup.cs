using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using Owin;
using System;
using NLog;
using Microsoft.Extensions.Configuration;
using System.IO;
using Autofac;
using Autofac.Integration.Owin;

[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public static class ConfigurationSetup
    {
        public static IConfiguration Configuration { get; private set; }

        public static void ConfigureConfiguration()
        {
            try
            {
                var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

                Configuration = builder.Build();

                Console.WriteLine("Configuration initialized");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring application settings: {ex.Message}");
            }
        }
    }

    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            try
            {
                // Basic NLog configuration
                var config = new NLog.Config.LoggingConfiguration();

                // Create console target as a simple default
                var consoleTarget = new NLog.Targets.ConsoleTarget("console");
                config.AddRule(LogLevel.Info, LogLevel.Fatal, consoleTarget);

                // Apply configuration
                LogManager.Configuration = config;

                LogManager.GetCurrentClassLogger().Info("Logging initialized");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring logging: {ex.Message}");
            }
        }
    }

    public static class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IAppBuilder app)
        {
            try
            {
                // Create and configure a container builder
                var builder = new ContainerBuilder();

                // Register your dependencies here
                // Example: builder.RegisterType<YourService>().As<IYourService>();

                // Build the container
                var container = builder.Build();

                // Set the dependency resolver for the OWIN pipeline
                app.UseAutofacMiddleware(container);

                LogManager.GetCurrentClassLogger().Info("Dependency injection configured");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring dependency injection: {ex.Message}");
            }
        }
    }

    public static class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IAppBuilder app)
        {
            try
            {
                // Configure authentication here
                // Example: app.UseOpenIdConnectAuthentication(...);

                LogManager.GetCurrentClassLogger().Info("Authentication configured");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring authentication: {ex.Message}");
            }
        }
    }

    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            LoggingSetup.ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }
    }
}