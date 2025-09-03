using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HatimOnlineAPI.Domain.Entities
{
    public class Juz
    {
        public Guid Id { get; set; }
        public int JuzNumber { get; set; }
        public string Name { get; set; } = "";
    }
}
