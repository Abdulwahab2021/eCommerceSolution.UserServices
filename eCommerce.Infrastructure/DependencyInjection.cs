using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Infrastructure
{
    public static class DependencyInjection
    {


        //extension method to add infrastructure services to the dependenc injection container
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {

            services.AddSingleton<IUserRepository, UserRepository>();
            return services;
            //Add services to the IOC container 
            //Infrastructure services often  includes data acess or caching and low level components
            
        }

    }
}
