using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HatimOnlineAPI.Domain.Entities
{
    public class Hatim
    {
        public Hatim()
        {
            Juzs = new HashSet<Juz>();
        }
        public Guid Id { get; set; }
        public String Title { get; set; } = "";
        public String Description { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ICollection<Juz> Juzs { get; set; }

    }
}
