namespace StoryFlowSys
{
	public struct LogicAnimEvent
	{
		public readonly Action Callback;

		public readonly List<float> Times;

		public LogicAnimEvent(Action callback, List<float> times)
		{
			Callback = callback;
			Times = new List<float>(times);
			Times.Sort();
		}
	}
}
