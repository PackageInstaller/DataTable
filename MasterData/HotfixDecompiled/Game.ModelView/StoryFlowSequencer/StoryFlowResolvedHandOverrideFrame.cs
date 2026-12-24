namespace StoryFlowSequencer
{
	public readonly struct StoryFlowResolvedHandOverrideFrame(StoryFlowHandOverrideHandFrame rightHand, StoryFlowHandOverrideHandFrame leftHand)
	{
		public readonly StoryFlowHandOverrideHandFrame rightHand = rightHand;

		public readonly StoryFlowHandOverrideHandFrame leftHand = leftHand;
	}
}
