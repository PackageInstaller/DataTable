namespace StoryFlowSequencer
{
	public interface IStoryFlowProceduralMouthBsWriter
	{
		void ApplyFrame(in StoryFlowMouthBsWriteFrame frame);

		void ReleaseWeights();
	}
}
