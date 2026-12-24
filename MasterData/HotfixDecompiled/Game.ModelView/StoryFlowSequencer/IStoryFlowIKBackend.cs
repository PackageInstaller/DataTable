namespace StoryFlowSequencer
{
	public interface IStoryFlowIKBackend
	{
		bool IsReady { get; }

		void ApplyAndSolve(in StoryFlowResolvedIKFrame frame);
	}
}
