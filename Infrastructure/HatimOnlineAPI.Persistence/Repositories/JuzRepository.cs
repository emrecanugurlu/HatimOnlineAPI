using HatimOnlineAPI.Domain.Entities;
using HatimOnlineAPI.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HatimOnlineAPI.Persistence.Repositories
{
    internal class JuzRepository : Repository<Juz>
    {
        public JuzRepository(HatimOnlineDbContext context) : base(context)
        {
        }
    }
}
