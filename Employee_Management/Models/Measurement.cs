namespace Employee_Management.Models
{
    public class Measurement
    {
        public int Id { get; set; }
        public decimal Value {  get; set; }
        public int MachineId { get; set; }
        public Machine Machine { get; set; }
    }
}
