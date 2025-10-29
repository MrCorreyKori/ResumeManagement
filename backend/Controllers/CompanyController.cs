using AutoMapper;
using backend.Cores.Context;
using backend.Cores.Dtos.Company;
using backend.Cores.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private  ApplicationDbContext _dbContext;
        private IMapper _mapper;
        public CompanyController(ApplicationDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> CreateCompany([FromBody] CompanyCreateDto dto)
        {
            var newCompany = _mapper.Map<Company>(dto);
            await _dbContext.Companies.AddAsync(newCompany);
            await _dbContext.SaveChangesAsync();
            return Ok("Company Created Successfully");
        }

        [HttpGet]
        [Route("Get")]
        public async Task<ActionResult<IEnumerable<CompanyGetDto>>> GetCompanies()
        {
            var companies = await _dbContext.Companies.ToListAsync();
            var companiestToDto = _mapper.Map<IEnumerable<CompanyGetDto>>(companies);
            return Ok(companiestToDto);
        }

    }
}
