using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace ContosoUniversity.Models
{
	public class Student
	{
		public int ID { get; set; }
		[Required]
		[Display(Name = "Фамилия")]
		[StringLength(50)]
		[RegularExpression(@"^[A-ZА-Я]+[a-zа-я]*$")]
		public string LastName { get; set; }
		[Required]
		[Display(Name = "Имя")]
		[StringLength(50)]
		[RegularExpression(@"^[A-ZА-Я]+[a-zа-я]*$")]
		public string FirstName { get; set; }
		[Required]
		[Display(Name = "Дата поступления")]
		[DataType(DataType.Date)]
		[DisplayFormat(DataFormatString ="{0:yyyy.MM.dd}", ApplyFormatInEditMode=true)]
		public DateTime EnrollmentDate { get; set; } // дата поступления

		//Navigation properties 
		public ICollection<Enrollment> Enrollments { get; set; }

		//Calculated properties
		[DisplayName("Студент")]
		public string FullName
		{
			get => $"{LastName} {FirstName}";
		}

	}
}
