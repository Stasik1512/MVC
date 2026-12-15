namespace ContosoUniversity.Models
{
	public class Student
	{
		public int ID { get; set; }
		public string LastName { get; set; }
		public string FirstName { get; set; }
		public DateTime EnrollmentDate { get; set; } // дата поступления

		//Navigation properties 
		public ICollection<Enrollment> Enrollments { get; set; }

	}
}
