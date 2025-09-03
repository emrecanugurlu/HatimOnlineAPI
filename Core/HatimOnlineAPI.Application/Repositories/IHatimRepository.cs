using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HatimOnlineAPI.Domain.Entities;

namespace HatimOnlineAPI.Application.Repositories
{
    public interface IHatimRepository : IRepository<Hatim>
    {

        Task<Hatim> CreateHatimWithJuzAsync(Hatim hatim);
    }


}
