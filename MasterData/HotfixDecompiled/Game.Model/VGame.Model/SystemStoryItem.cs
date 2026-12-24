namespace VGame.Model
{
	public class SystemStoryItem
	{
		public int ID { get; set; }

		public int ModuleType { get; set; }

		public int StoryIdType { get; set; }

		public int LogicId { get; set; }

		public int Priority { get; set; }

		public int Status { get; set; }

		public EPlaybackTime PlaybackTime { get; set; }

		public bool Registered { get; set; }
	}
}
