using eCommerce.Core.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.ServiceContracts
{
    
    //Contract for User services that contain use cases for the users


    
    public interface IUserServices
    {
        /// <summary>
        /// Method to handle user login use case and return an AuthenticationResponse object that conatain status of login
        /// </summary>
        /// <param name="loginRequest"></param>
        /// <returns></returns>

        Task<AuthenticationResponse?> Login(LoginRequest loginRequest);

        Task<AuthenticationResponse?> Register(RegisterRequest registerRequest);
           

    }
}
