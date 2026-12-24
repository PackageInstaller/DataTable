namespace VGame.ModelView
{
	public sealed class StageAudioActionView
	{
		public string Type;

		public string EventName;

		public string StateGroup;

		public string StateName;

		public bool StopOnLeave;

		public bool IsState => string.Equals(Type, "State", (StringComparison)5);
	}
}
