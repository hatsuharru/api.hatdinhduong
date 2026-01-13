using HatDinhDuong.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HatDinhDuong.API.Controllers
{
    [Route("api/test-db")]
    [ApiController]
    public class ConnectController : ControllerBase
    {
        private readonly IConnect _connect;

        public ConnectController(IConnect connect)
        {
            _connect = connect;
        }

        [HttpGet]
        public IActionResult Test()
        {
            return Ok(_connect.Ping());
        }
    }
}
