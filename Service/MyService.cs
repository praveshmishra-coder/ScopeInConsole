using System;

namespace ScopedDemo.Services
{
    public class MyService : IMyService
    {
        public Guid Id { get; } = Guid.NewGuid();
    }
}
