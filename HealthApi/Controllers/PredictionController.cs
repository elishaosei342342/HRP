using HealthApi.Models;
using HealthApi.Services;
// using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthApi.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PredictionController : ControllerBase
    {
        private readonly IPredictionService _svc;

        public PredictionController(IPredictionService svc) => _svc = svc;

        // POST /api/v1/prediction/diabetes
        [HttpPost("diabetes")]
       // [Authorize] // require JWT token
        public async Task<IActionResult> Diabetes([FromBody] DiabetesDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var clientId = User?.Identity?.Name;
            var res = await _svc.PredictDiabetesAsync(dto, clientId);
            return Ok(res);
        }

        // POST /api/v1/prediction/stroke
        [HttpPost("stroke")]
        //[Authorize]
        public async Task<IActionResult> Stroke([FromBody] StrokeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var clientId = User?.Identity?.Name;
            var res = await _svc.PredictStrokeAsync(dto, clientId);
            return Ok(res);
        }

        // GET /api/v1/prediction/history
        [HttpGet("history")]
        //[Authorize]
        public async Task<IActionResult> History()
        {
            // In production, add paging/filtering and restrict to authorized users/roles.
            // For demo, we'll return all.
            var repo = HttpContext.RequestServices.GetRequiredService<HealthApi.Data.IJsonRepository>();
            var all = await repo.QueryAllAsync();
            return Ok(all);
        }
    }
}
