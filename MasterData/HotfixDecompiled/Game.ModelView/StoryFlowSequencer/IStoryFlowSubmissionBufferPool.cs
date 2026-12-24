namespace StoryFlowSequencer
{
	public interface IStoryFlowSubmissionBufferPool
	{
		void ReleaseNormalizedOwner(object normalizedOwner);

		void Clear();
	}
}
