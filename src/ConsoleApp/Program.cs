using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Domain;
using Infrastructure.Firestore;
using Infrastructure.Gemini;
using Application.Events;

namespace ConsoleApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddScoped<IEventRepository, FirestoreEventRepository>();
            services.AddScoped<IGeminiApiService, GeminiApiService>();
            services.AddScoped<IEventService, CompleteEmptyFieldsHandler>();

            var serviceProvider = services.BuildServiceProvider();

            var eventService = serviceProvider.GetRequiredService<IEventService>();
            await eventService.CompleteEmptyFieldsAsync();

            Console.WriteLine("Completamento automatico eventi terminato.");
        }
    }
}
