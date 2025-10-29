using AutoMapper;
using backend.Cores.Dtos.Candidate;
using backend.Cores.Dtos.Company;
using backend.Cores.Dtos.Job;
using backend.Cores.Entity;

namespace backend.Cores.AutoMapperConfig
{
    public class AutoMapperConfigProfile : Profile
    {
        public AutoMapperConfigProfile()
        {
            //Company
            CreateMap<CompanyCreateDto, Company>();
            CreateMap<Company, CompanyGetDto>();

            //Jobs
            CreateMap<JobCreateDto, Job>();
            CreateMap<Job, JobGetDto>()
                .ForMember(src=> src.CompanyName , opt => opt.MapFrom(src=>src.Company.Name)); 

            //Candidate
            CreateMap<CandidateCreateDto,Candidate>();
            CreateMap<Candidate,CandidateGetDto>()
                .ForMember(src=>src.JobTitle , opt=>opt.MapFrom(src=>src.Job.Title));
        }
    }
}
