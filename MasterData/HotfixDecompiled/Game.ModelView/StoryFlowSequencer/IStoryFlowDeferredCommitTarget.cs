namespace StoryFlowSequencer
{
	public interface IStoryFlowDeferredCommitTarget
	{
		void CommitDeferredFrame(int commitVersion);
	}
}
