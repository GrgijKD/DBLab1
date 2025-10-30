using DBLab1.UnitOfWork;
using Microsoft.AspNetCore.Mvc;

namespace DBLab1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReadersController(IUnitOfWork uow) : ControllerBase
    {
        private readonly IUnitOfWork _uow = uow;

        [HttpGet("{id}/fines")]
        public async Task<IActionResult> GetTotalFines(int id)
        {
            var totalFines = await _uow.Readers.GetTotalFinesAsync(id);
            return Ok(totalFines);
        }
    }
}
