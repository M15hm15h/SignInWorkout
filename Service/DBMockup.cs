using SignInWorkout.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignInWorkout.Service
{
    public class DBMockup
    {
        private List<User> _users = new List<User>();
        public List<User> Users { get { return _users; } }
        public DBMockup()
        {
            _users = new List<User>();
            _users.Add(new User { FirstName="Michael", LastName="Marg", UserEmail = "Michael", UserPassword = "a", IsAdmin=true });
            _users.Add(new User { FirstName = "Micha", LastName = "Margi", UserEmail = "a", UserPassword = "a" });
            _users.Add(new User { FirstName = "Mich", LastName = "Margu", UserEmail = "user2@gmail.com", UserPassword = "pass2" });

        }
        public bool IsExist(string uEmail, string uPass)
        {
            return _users.Any(u => u.UserEmail == uEmail && u.UserPassword == uPass);
        }
        public User GetUserByEmail(string uEmail)
        {
            return _users.FirstOrDefault(u => u.UserEmail == uEmail)!;
        }
        public void AddUser(User user)
        {
            if (user != null)
            {
                _users.Add(user);
            }
        }
        public void RemoveUser(User user)
        {
            if (user != null && _users.Contains(user))
            {
                _users.Remove(user);
            }
        }
        public void UpdateUser(User user)
        {
            if (user != null && _users.Contains(user))
            {
                var index = _users.IndexOf(user);
                if (index >= 0)
                {
                    _users[index] = user;
                }
            }
        }
    }
    
}
