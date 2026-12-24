namespace StoryFlowSequencer
{
	public readonly struct StoryFlowHandheldSubmission(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName, StoryFlowHandheldSourceKind sourceKind, IList<StoryFlowHandheldSlotState> slotStates, IList<StoryFlowAnimationClipState> objectAnimationStates, IList<StoryFlowAnimationClipState> handOverrideClipStates, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve) : IStoryFlowSubmission
	{
		public readonly StoryFlowFrameSourceId sourceId = sourceId;

		public readonly float rootTime = rootTime;

		public readonly float previousRootTime = previousRootTime;

		public readonly string displayName = displayName;

		public readonly StoryFlowHandheldSourceKind sourceKind = sourceKind;

		public readonly IList<StoryFlowHandheldSlotState> slotStates = slotStates;

		public readonly IList<StoryFlowAnimationClipState> objectAnimationStates = objectAnimationStates;

		public readonly IList<StoryFlowAnimationClipState> handOverrideClipStates = handOverrideClipStates;

		public readonly StoryFlowTransitionMode transitionMode = transitionMode;

		public readonly float transitionDuration = transitionDuration;

		public readonly AnimationCurve transitionCurve = transitionCurve;

		StoryFlowFrameSourceId IStoryFlowSubmission.SourceId => sourceId;

		float IStoryFlowSubmission.RootTime => rootTime;

		float IStoryFlowSubmission.PreviousRootTime => previousRootTime;

		int IStoryFlowSubmission.Priority => 0;

		StoryFlowTransitionMode IStoryFlowSubmission.TransitionMode => transitionMode;

		float IStoryFlowSubmission.TransitionDuration => transitionDuration;

		AnimationCurve IStoryFlowSubmission.TransitionCurve => transitionCurve;

		string IStoryFlowSubmission.DisplayName => displayName;

		public StoryFlowHandheldSubmission WithLists(IList<StoryFlowHandheldSlotState> newSlotStates, IList<StoryFlowAnimationClipState> newObjectAnimationStates, IList<StoryFlowAnimationClipState> newHandOverrideClipStates)
		{
			return new StoryFlowHandheldSubmission(sourceId, rootTime, previousRootTime, displayName, sourceKind, newSlotStates, newObjectAnimationStates, newHandOverrideClipStates, transitionMode, transitionDuration, transitionCurve);
		}
	}
}
