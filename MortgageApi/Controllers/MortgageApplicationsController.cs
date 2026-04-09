using Microsoft.AspNetCore.Mvc;
using MortgageApi.Dtos;
using MortgageApi.Mappings;
using MortgageApi.Services;

namespace MortgageApi.Controllers
{
    [ApiController]
    [Route("applications")]
    public class MortgageApplicationsController : ControllerBase
    {
        private readonly MortgageApplicationService _service;

        public MortgageApplicationsController(MortgageApplicationService service)
        {
            _service = service;
        }

        // GET /applications?minLoanAmount=&maxLoanAmount=
        [HttpGet]
        public async Task<ActionResult<List<MortgageApplicationResponse>>> GetMortgageApplications(
            [FromQuery] decimal? minLoanAmount,
            [FromQuery] decimal? maxLoanAmount)
        {
            try
            {
                var applications = await _service.GetAllMortgageApplicationsAsync(minLoanAmount, maxLoanAmount);

                var response = applications
                    .Select(MortgageApplicationMapper.ToResponse)
                    .ToList();

                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // GET /applications/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<MortgageApplicationResponse>> GetMortgageApplicationById(Guid id)
        {
            var application = await _service.GetMortgageApplicationByIdAsync(id);

            if (application == null)
                return NotFound();

            return Ok(MortgageApplicationMapper.ToResponse(application));
        }

        // POST /applications
        [HttpPost]
        public async Task<ActionResult<MortgageApplicationResponse>> CreateMortgageApplication(
            [FromBody] CreateMortgageApplicationRequest request)
        {
            try
            {
                var created = await _service.CreateMortgageApplicationAsync(request);

                return Created($"/applications/{created.Id}", MortgageApplicationMapper.ToResponse(created));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
