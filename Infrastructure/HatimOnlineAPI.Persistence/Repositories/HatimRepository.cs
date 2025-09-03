using HatimOnlineAPI.Application.Repositories;
using HatimOnlineAPI.Domain.Entities;
using HatimOnlineAPI.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HatimOnlineAPI.Persistence.Repositories
{
    public class HatimRepository : Repository<Hatim>, IHatimRepository
    {
        private readonly HatimOnlineDbContext _context;
        public HatimRepository(HatimOnlineDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Hatim> CreateHatimWithJuzAsync(Hatim hatim)
        {
            for (int i = 0; i < 30; i++)
            {
                hatim.Juzs.Add(new Juz
                {
                    JuzNumber = i + 1,
                    Name = $"{i + 1}. Cüz"
                });
            }

            await _context.Hatims.AddAsync(hatim);
            await _context.SaveChangesAsync();

            return hatim;
        }
    }
}
