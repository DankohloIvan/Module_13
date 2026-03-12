using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_13_2
{
    public class FakeUserGenerator
    {
        private Random random = new Random();

        private string[] firstNames =
        { "John", "Michael", "David", "Chris", "Daniel" };

        private string[] lastNames =
        { "Smith", "Johnson", "Brown", "Taylor", "Anderson" };

        private string[] streets =
        { "Main St", "Oak St", "Maple Ave", "Pine Rd", "Cedar Ln" };

        public User GenerateUser()
        {
            string firstName = firstNames[random.Next(firstNames.Length)];
            string lastName = lastNames[random.Next(lastNames.Length)];

            User user = new User();

            user.FirstName = firstName;
            user.LastName = lastName;
            user.Phone = GeneratePhone();
            user.Email = $"{firstName.ToLower()}.{lastName.ToLower()}@mail.com";
            user.Address = $"{random.Next(1, 200)} {streets[random.Next(streets.Length)]}";

            return user;
        }

        private string GeneratePhone()
        {
            return $"+1-{random.Next(100, 999)}-{random.Next(100, 999)}-{random.Next(1000, 9999)}";
        }
    }
}
