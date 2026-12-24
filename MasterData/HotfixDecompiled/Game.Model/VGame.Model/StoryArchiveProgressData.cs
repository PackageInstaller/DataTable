namespace VGame.Model
{
	public class StoryArchiveProgressData
	{
		public int Module;

		public int Para1;

		public int Para2;

		public int CurProgress;

		public int MaxProgress;

		public Dictionary<int, int> TaskStatusMap = new Dictionary<int, int>();

		public Dictionary<int, bool> StoryStatusMap = new Dictionary<int, bool>();
	}
}
