using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Model
{
    public class Data
    {
    }
    [Table("Employee")]
    public class employeedata {
        [Key]
        public int EmployeeID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }
        public string Email { get; set; }




    }

    public class bindempdatasp
    {
        [Key]
        public int EmployeeID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }
        public string Email { get; set; }




    }
    public class reposeapi<T>
    {
        public bool  success { get; set; }
          public T Data { get; set; }

        public string Message { get; set; } 

    }

}
