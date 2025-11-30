using System.ComponentModel.DataAnnotations;

namespace BeFitBlazor.Data
{
	public class ExerciseType
	{
		public int Id { get; set; }

		[Required, StringLength(50)]
		public string Name { get; set; } = string.Empty;
	}
}