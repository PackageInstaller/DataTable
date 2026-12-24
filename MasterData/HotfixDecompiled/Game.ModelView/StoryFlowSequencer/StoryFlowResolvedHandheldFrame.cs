namespace StoryFlowSequencer
{
	public readonly struct StoryFlowResolvedHandheldFrame(IList<StoryFlowResolvedHandheldSlotFrame> slots, StoryFlowHandOverrideSubmission? derivedRight, StoryFlowHandOverrideSubmission? derivedLeft)
	{
		public readonly IList<StoryFlowResolvedHandheldSlotFrame> slots = slots;

		public readonly StoryFlowHandOverrideSubmission? derivedRight = derivedRight;

		public readonly StoryFlowHandOverrideSubmission? derivedLeft = derivedLeft;
	}
}
