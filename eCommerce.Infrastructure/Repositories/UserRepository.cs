using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Infrastructure.Repositories
{
    internal class UserRepository : IUserRepository
    {
        public async Task<ApplicationUser> AddUser(ApplicationUser user)
        {
            user.UserID = Guid.NewGuid();
            return user;
        }

        public async Task<ApplicationUser?> GetUserByEmailAndPassword(string? Email, string? Password)
        {
            return new ApplicationUser
            {

                UserID = Guid.NewGuid(),
                Email = Email,
                Password= Password,
                PersonName = "John Doe",
                Gender=GenderOptions.Male.ToString()

            };
        }
    }
}
