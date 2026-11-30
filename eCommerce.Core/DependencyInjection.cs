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
            return services;
            //Add services to the IOC container 
            //Core layer include business logic and domain entities
        }
    }
}
