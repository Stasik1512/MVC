namespace ContosoUnivercity.Models
{
	public enum Grade { A, B, C, D, F }
	public class Enrollment
	{
		public int EnrollmentID {  get; set; }

		public int CoursID { get; set; }

		public int StudentID { get; set; }

		public Grade? Grade { get; set; }

		//Navigation propeties
		public Course Course { get; set; }

		public Student Student { get; set; }

	}
}
