using HatimOnlineAPI.Application.Repositories;
using HatimOnlineAPI.Domain.Entities;
using HatimOnlineAPI.Persistence.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HatimOnlineAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HatimController : ControllerBase
    {
        private readonly IHatimRepository _hatimRepository;
        public HatimController(IHatimRepository hatimRepository)
        {
            _hatimRepository = hatimRepository;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var a = _hatimRepository.GetAll();
            return Ok(a);
        }

        [HttpPost]
        public IActionResult Post(Hatim hatim)
        {
            var data = _hatimRepository.CreateHatimWithJuzAsync(hatim).GetAwaiter().GetResult();
            return Ok(data);
        }
    }
}
