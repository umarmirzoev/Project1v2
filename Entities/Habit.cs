using Domain.Enums;

namespace Project1.Entities
{
    public class Habit
    {   
        public int Id {get;set;}
        public string Name {get;set;} =null!;
        public Frequency frequency {get;set;}
        public DateTime Created_at {get;set;}
        public Boolean Is_Active {get;set;}
    
    }
}