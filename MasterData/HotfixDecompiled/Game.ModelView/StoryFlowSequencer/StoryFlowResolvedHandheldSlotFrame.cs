namespace StoryFlowSequencer
{
	public readonly struct StoryFlowResolvedHandheldSlotFrame(int slotId, StoryFlowHandheldSlotState slotState, IList<StoryFlowAnimationClipState> objectAnimationStates, IList<StoryFlowAnimationClipState> handOverrideClipStates, StoryFlowFrameSourceId sourceId, StoryFlowHandheldSourceKind sourceKind, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve)
	{
		public readonly int slotId = slotId;

		public readonly StoryFlowHandheldSlotState slotState = slotState;

		public readonly IList<StoryFlowAnimationClipState> objectAnimationStates = objectAnimationStates;

		public readonly IList<StoryFlowAnimationClipState> handOverrideClipStates = handOverrideClipStates;

		public readonly StoryFlowFrameSourceId sourceId = sourceId;

		public readonly StoryFlowHandheldSourceKind sourceKind = sourceKind;

		public readonly StoryFlowTransitionMode transitionMode = transitionMode;

		public readonly float transitionDuration = transitionDuration;

		public readonly AnimationCurve transitionCurve = transitionCurve;
	}
}
