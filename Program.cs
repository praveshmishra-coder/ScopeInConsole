using System;
using Microsoft.Extensions.DependencyInjection;
using ScopedDemo.Services;

namespace ScopedDemo
{
    class Program
    {
        static void Main()
        {
            // 1️⃣ Create DI container
            var services = new ServiceCollection();

            // 2️⃣ Register SCOPED service
            services.AddScoped<IMyService, MyService>();

            // 3️⃣ Build provider
            var serviceProvider = services.BuildServiceProvider();

            Console.WriteLine("---- SAME SCOPE ----");

            // 4️⃣ Create scope manually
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
