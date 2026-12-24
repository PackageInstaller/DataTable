namespace StoryFlowSequencer
{
	public interface IStoryFlowPerformanceRuntime
	{
		void BeginPerformanceSession(object sessionOwner, bool resetState = false);

		void EndPerformanceSession(object sessionOwner, bool clearState = false);

		void ClearPerformanceState();
	}
}
