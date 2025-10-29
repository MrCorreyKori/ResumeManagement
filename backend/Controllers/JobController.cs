using AutoMapper;
using backend.Cores.Context;
using backend.Cores.Dtos.Company;
using backend.Cores.Dtos.Job;
using backend.Cores.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobController : ControllerBase
    {
        private ApplicationDbContext _dbContext;
        private IMapper _mapper;
        public JobController(ApplicationDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        //Create
        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> CreateJob([FromBody] JobCreateDto dto)
        {
            var newJob = _mapper.Map<Job>(dto);
            await _dbContext.Jobs.AddAsync(newJob);
            await _dbContext.SaveChangesAsync();

            return Ok("New Job Created Successfully");
        }

        [HttpGet]
        [Route("Get")]
        public async Task<ActionResult<IEnumerable<JobGetDto>>> GetJob()
        {
            var jobs = await _dbContext.Jobs.Include(jobs=>jobs.Company).ToListAsync();
            var toGetDtoJobs = _mapper.Map<IEnumerable<JobGetDto>>(jobs);
            return Ok(toGetDtoJobs);
        }

    }
}
