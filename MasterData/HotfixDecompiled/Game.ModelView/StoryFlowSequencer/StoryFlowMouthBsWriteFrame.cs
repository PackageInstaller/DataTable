namespace StoryFlowSequencer
{
	public struct StoryFlowMouthBsWriteFrame
	{
		public IReadOnlyList<StoryFlowMouthBsWeightInput> vowelWeights;

		public StoryFlowMouthBsWeightInput closeWeight;

		public float speakingVolume;

		public bool hasMouthContent;
	}
}
