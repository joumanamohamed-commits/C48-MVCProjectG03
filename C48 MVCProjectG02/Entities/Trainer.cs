using C48_MVCProjectG02.Entities.Enums;
namespace C48_MVCProjectG02.Entities
{
    public class Trainer:GymUser
    {
        public DateTime HireDate { get; set; }
        public  Specialties Specialties { get; set; }
        public ICollection<Session> Sessions { get; set; } = null!;
    }
}
