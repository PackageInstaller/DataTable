namespace StoryFlowSequencer
{
	public readonly struct StoryFlowRootMotionStartPlacement
	{
		public readonly StoryFlowPlacementBranchAnchor anchor;

		public readonly StoryFlowFrameSourceId sourceId;

		public readonly StoryFlowTransformSourceInfo sourceInfo;

		public readonly StoryFlowTransitionMode transitionMode;

		public readonly float transitionDuration;

		public readonly AnimationCurve transitionCurve;

		public readonly StoryFlowTransformLifecyclePolicy lifecyclePolicy;

		public readonly float rootTime;

		public readonly float previousRootTime;

		public bool isValid => anchor.isValid;

		public StoryFlowRootMotionStartPlacement(StoryFlowPlacementBranchAnchor anchor, StoryFlowFrameSourceId sourceId, StoryFlowTransformSourceInfo sourceInfo, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve, StoryFlowTransformLifecyclePolicy lifecyclePolicy, float rootTime, float previousRootTime)
		{
			this.anchor = anchor;
			this.sourceId = sourceId;
			this.sourceInfo = sourceInfo;
			this.transitionMode = transitionMode;
			this.transitionDuration = transitionDuration;
			this.transitionCurve = transitionCurve;
			this.lifecyclePolicy = lifecyclePolicy;
			this.rootTime = rootTime;
			this.previousRootTime = previousRootTime;
		}
	}
}
