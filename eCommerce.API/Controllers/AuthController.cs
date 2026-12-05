using eCommerce.Core.DTO;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Http;

using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserServices _userServices;

        public AuthController(IUserServices userServices)
        {
            _userServices = userServices;
        }

        /// <summary>
        /// endpoint to handle user registration
        /// </summary>
        /// <param name="registerRequest"></param>
        /// <returns></returns>
        [HttpPost("Register")]  //post/api/auth/register
        public async Task<IActionResult> Registration(RegisterRequest registerRequest)
        {

            if (registerRequest == null) {
            return BadRequest("Invalid registration request.");
            }

         AuthenticationResponse? authenticationResponse = await _userServices.Register(registerRequest);

            if(authenticationResponse == null || authenticationResponse.Success==false)
            {
                return BadRequest(authenticationResponse);
            }
           return Ok(authenticationResponse);


            /// <summary>
            /// call the userservices to handle the registration
            /// </summary>
            /// <param name="registerRequest"></param>
            /// <returns></returns>  
            /// 


        }
        [HttpPost("Login")]  //post/api/auth/register
        public async Task<IActionResult> Login(LoginRequest loginRequest) 
        {

            if (loginRequest == null) {

                return BadRequest("Ivalid Login Request");
               
            }

           AuthenticationResponse? authenticationResponse= await _userServices.Login(loginRequest);
            if(authenticationResponse == null || authenticationResponse.Success==false)
            {
                return Unauthorized(authenticationResponse);
            }

            return Ok(authenticationResponse);

        }
    }
}
