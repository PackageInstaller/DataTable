namespace StoryFlowSys
{
	[ExecuteAlways]
	public class LogicAnimGraphMoveEvents
	{
		public event Action<float> onMove;

		public void Move(float deltaTime)
		{
			onMove?.Invoke(deltaTime);
		}
	}
}
