namespace StoryFlowSys
{
	[Serializable]
	[ExecuteAlways]
	public class BodyAnimEventItem
	{
		public BodyAnimEventType eventType;

		public List<float> triggerTimes = new List<float>();
	}
}
