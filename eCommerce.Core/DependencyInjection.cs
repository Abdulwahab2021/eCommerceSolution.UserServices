using eCommerce.Core.ServiceContracts;
using eCommerce.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core
{
    public static class DependencyInjection
    {


        public static IServiceCollection AddCore(this IServiceCollection services)
        {

            services.AddSingleton<IUserServices, UserService>();

            return services;
            //Add services to the IOC container 
            //Core layer include business logic and domain entities
        }
    }
}
