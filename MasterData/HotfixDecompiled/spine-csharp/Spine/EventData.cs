namespace Spine
{
	public class EventData
	{
		internal string name;

		internal readonly Event setupPose;

		public Event SetupPose => setupPose;

		public string Name => name;

		public string AudioPath { get; set; }

		public EventData(string name)
		{
			setupPose = new Event(-1f, this);
			this.name = name;
		}

		public override string ToString()
		{
			return Name;
		}
	}
}
