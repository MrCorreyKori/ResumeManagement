using AutoMapper;
using backend.Cores.Context;
using backend.Cores.Dtos.Candidate;
using backend.Cores.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidateController : ControllerBase
    {
        private ApplicationDbContext _dbContext;
        private IMapper _mapper;
        public CandidateController(ApplicationDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> CreateCandidate([FromForm] CandidateCreateDto dto, IFormFile pdfFile)
        {
            //First => Save File to server
            //Second => Save Url in Database
            var fiveMegaByte = 5 * 1024 * 1024;
            var pdfMimeType = "application/pdf";

            if(pdfFile.Length > fiveMegaByte || pdfFile.ContentType != pdfMimeType)
            {
                return BadRequest("File Not Valid");
            }
            var resumeUrl = dto.FirstName+ dto.LastName +Guid.NewGuid().ToString()+ ".pdf";
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Document", "pdfs", resumeUrl);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await pdfFile.CopyToAsync(stream);
            }

            var newCandidate = _mapper.Map<Candidate>(dto);
            newCandidate.ResumeUrl = resumeUrl;
            await _dbContext.Candidates.AddAsync(newCandidate);
            await _dbContext.SaveChangesAsync();

            return Ok("New Candidate Added Successfully");
        }

        [HttpGet]
        [Route("Get")]
        public async Task<ActionResult<IEnumerable<CandidateGetDto>>> GetCandidate()
        {
            var allCandidate = await _dbContext.Candidates.Include(candidate => candidate.Job).ToListAsync();
            var candidate = _mapper.Map<IEnumerable<CandidateGetDto>>(allCandidate);
            return Ok(candidate);
        }


        //Download Pdf
        [HttpGet]
        [Route("download/{url}")]
        public IActionResult DownloadPdfFile(string url)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(),"Document","pdfs",url);
            if (!System.IO.File.Exists(filePath))
            {
                return BadRequest("File Not Found");
            }
            var pdfBytes = System.IO.File.ReadAllBytes (filePath);
            var file = File(pdfBytes, "application/pdf",url);
            return file;
        }
    }
}
