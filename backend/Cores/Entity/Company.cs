using backend.Cores.Enums;

namespace backend.Cores.Entity
{
    public class Company : BaseEntity
    {
         public string Name { get; set; }
        public CompanySize Size { get; set; }
        
        //Relations
        public ICollection<Job> Jobs { get; set; } //The Jobs table will have a CompanyId as a foreign key.
    }
}
