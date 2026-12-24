namespace StoryFlowSys
{
	[DefaultExecutionOrder(50)]
	public class StoryFlowEvaluationFlushPoint : MonoBehaviour
	{
		private void LateUpdate()
		{
			StoryFlowAnimCore.FlushPendingEvaluations();
		}
	}
}
