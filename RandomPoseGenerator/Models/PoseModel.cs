namespace RandomPoseGenerator.Models
{
	public class PoseModel
	{
		public int Id {  get; set; }
		public string Title { get; set; } = string.Empty;
		public string ImageUrl { get; set; } = string.Empty;
		public string Difficulty { get; set; } = "Easy";
		public string Category { get; set; } = "General";
	}
}
