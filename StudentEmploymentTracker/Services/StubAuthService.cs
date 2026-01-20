using System;
using System.Collections.Generic;
using System.Text;

namespace StudentEmploymentTracker.Services
{
    public class StubAuthService : IAuthService
    {
        private readonly Dictionary<string, (string password, string role)> _users = new()
    {
        { "admin", ("123", "admin") },
        { "specialist", ("123", "specialist") },
        { "petrov", ("123", "student") }
    };

        public bool TryLogin(string login, string password, out string role)
        {
            role = "";
            if (_users.TryGetValue(login, out var user) && user.password == password)
            {
                role = user.role;
                return true;
            }
            return false;
        }
    }
}
