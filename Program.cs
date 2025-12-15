using System;
using Microsoft.Extensions.DependencyInjection;
using ScopedDemo.Services;

namespace ScopedDemo
{
    class Program
    {
        static void Main()
        {
          
            var services = new ServiceCollection();

            services.AddScoped<IMyService, MyService>();

            var serviceProvider = services.BuildServiceProvider();

            Console.WriteLine("---- SAME SCOPE ----");

            using (var scope = serviceProvider.CreateScope())
            {
                var s1 = scope.ServiceProvider.GetRequiredService<IMyService>();
                var s2 = scope.ServiceProvider.GetRequiredService<IMyService>();

                Console.WriteLine(s1.Id);
                Console.WriteLine(s2.Id);
            }

            Console.WriteLine("\n---- DIFFERENT SCOPE ----");

            using (var scope = serviceProvider.CreateScope())
            {
                var s = scope.ServiceProvider.GetRequiredService<IMyService>();
                Console.WriteLine(s.Id);
            }

            Console.ReadKey();
        }
    }
}
