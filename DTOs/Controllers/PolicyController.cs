
using DotNetApp.Models;
using DotNetApp.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace DotNetApp.Controllers
{
    [ApiController]
    [Route("api/policies")]
    public class PolicyController : ControllerBase
    {
        private readonly PolicyService _policyService;
        public PolicyController(PolicyService service) { _policyService = service; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _policyService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var policy = await _policyService.GetByIdAsync(id);
            if (policy == null) return NotFound();
            return Ok(policy);
        }

        [HttpPost]
        public async Task<IActionResult> Create(PolicyDto dto)
        {
            var policy = new Policy
            {
                PolicyCode = dto.PolicyCode,
                PolicyName = dto.PolicyName,
                Description = dto.Description,
                PremiumAmount = dto.PremiumAmount,
                IsActive = true
            };
            var created = await _policyService.CreateAsync(policy);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PolicyDto dto)
        {
            var policy = await _policyService.GetByIdAsync(id);
            if (policy == null) return NotFound();
            policy.PolicyCode = dto.PolicyCode;
            policy.PolicyName = dto.PolicyName;
            policy.Description = dto.Description;
            policy.PremiumAmount = dto.PremiumAmount;
            await _policyService.UpdateAsync(policy);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _policyService.DeleteAsync(id);
            return NoContent();
        }
    }
}