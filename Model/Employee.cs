namespace TestforMemory.Model
{
   
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public DateTime JoiningDate { get; set; }
        public int? UserId { get; set; }  // NEW
    }
}
