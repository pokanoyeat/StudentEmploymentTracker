using System;
using System.Collections.Generic;
using System.Text;

namespace StudentEmploymentTracker.Services
{
    public interface IAuthService
    {
        bool TryLogin(string login, string password, out string role);
    }
}
