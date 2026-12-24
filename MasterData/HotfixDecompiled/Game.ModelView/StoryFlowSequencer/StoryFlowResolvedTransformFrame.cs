namespace StoryFlowSequencer
{
	public readonly struct StoryFlowResolvedTransformFrame
	{
		public readonly bool isValid;

		public readonly int characterId;

		public readonly int submitOrder;

		public readonly float rootTime;

		public readonly float previousRootTime;

		public readonly StoryFlowTransformState targetState;

		public readonly StoryFlowTransformState sourceOriginState;

		public readonly StoryFlowTransformLifecyclePolicy lifecyclePolicy;

		public readonly StoryFlowTransformSourceInfo sourceInfo;

		public readonly StoryFlowFrameSourceId sourceId;

		public readonly StoryFlowTransitionMode transitionMode;

		public readonly float transitionDuration;

		public readonly AnimationCurve transitionCurve;

		public static StoryFlowResolvedTransformFrame Invalid => default;

		public StoryFlowResolvedTransformFrame(int characterId, int submitOrder, float rootTime, float previousRootTime, StoryFlowTransformState targetState, StoryFlowTransformLifecyclePolicy lifecyclePolicy, StoryFlowTransformSourceInfo sourceInfo)
			: this(characterId, submitOrder, rootTime, previousRootTime, targetState, StoryFlowTransformState.Invalid, lifecyclePolicy, sourceInfo)
		{
		}

		public StoryFlowResolvedTransformFrame(int characterId, int submitOrder, float rootTime, float previousRootTime, StoryFlowTransformState targetState, StoryFlowTransformState sourceOriginState, StoryFlowTransformLifecyclePolicy lifecyclePolicy, StoryFlowTransformSourceInfo sourceInfo)
			: this(characterId, submitOrder, rootTime, previousRootTime, targetState, sourceOriginState, lifecyclePolicy, sourceInfo, default, (StoryFlowTransitionMode)(0), 1913848805, null)
		{
		}

		public StoryFlowResolvedTransformFrame(int characterId, int submitOrder, float rootTime, float previousRootTime, StoryFlowTransformState targetState, StoryFlowTransformState sourceOriginState, StoryFlowTransformLifecyclePolicy lifecyclePolicy, StoryFlowTransformSourceInfo sourceInfo, StoryFlowFrameSourceId sourceId, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve)
		{
			isValid = targetState.isValid;
			this.characterId = characterId;
			this.submitOrder = submitOrder;
			this.rootTime = rootTime;
			this.previousRootTime = previousRootTime;
			this.targetState = targetState;
			this.sourceOriginState = sourceOriginState;
			this.lifecyclePolicy = lifecyclePolicy;
			this.sourceInfo = sourceInfo;
			this.sourceId = sourceId;
			this.transitionMode = transitionMode;
			this.transitionDuration = transitionDuration;
			this.transitionCurve = transitionCurve;
		}
	}
}
