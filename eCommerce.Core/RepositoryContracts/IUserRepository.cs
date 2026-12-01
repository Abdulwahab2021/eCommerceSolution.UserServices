using eCommerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.RepositoryContracts
{

    //Contract to be  implemented by the UserRepository  that contain data access logic for the User data store
    public interface IUserRepository
    {

        //Method to add user to the database and return the added user
        Task<ApplicationUser> AddUser(ApplicationUser applicationUser);

        //Method to get user by email and password from the database and return the user
        Task<ApplicationUser?> GetUserByEmailAndPassword(string? Email, string? Password);
    }
}
