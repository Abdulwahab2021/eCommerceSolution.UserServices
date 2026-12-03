using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.ServiceContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.Services
{
    public class UserService : IUserServices
    {

        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;

        }
        public async Task<AuthenticationResponse?> Login(LoginRequest loginRequest)
        {
         ApplicationUser? user= await _userRepository.GetUserByEmailAndPassword(loginRequest.Email, loginRequest.Password);
            if (user==null)
            {
                return null;
            }
            return new AuthenticationResponse
            (
                user.UserID.ToString(),
                user.Email,
               user.PersonName,
             user.Gender,
           "dummy-token",
                Success: true
            );

        }

        public async Task<AuthenticationResponse?> Register(RegisterRequest registerRequest)
        {

            //Create a new ApplicationUser object from RegisterRequest
            ApplicationUser user = new ApplicationUser()
            {
                PersonName = registerRequest.PersonName,
                Email = registerRequest.Email,
                Password = registerRequest.Password,
                Gender = registerRequest.Gender.ToString()
            };

            ApplicationUser? registereduser =await _userRepository.AddUser(user);

            if (registereduser == null)
            {
                return null;
            }

            return new AuthenticationResponse
            (
                registereduser.UserID.ToString(),
                registereduser.Email,
                registereduser.PersonName,
                registereduser.Gender,
                "dummy-token",
                Success: true
            );
        }
    }
}
