namespace StoryFlowSequencer
{
	public readonly struct StoryFlowMotionSubmission : IStoryFlowSubmission
	{
		public readonly int characterId;

		public readonly StoryFlowFrameSourceId sourceId;

		public readonly float rootTime;

		public readonly float previousRootTime;

		public readonly StoryFlowTransitionMode transitionMode;

		public readonly StoryFlowTransformState targetState;

		public readonly StoryFlowTransformState originState;

		public readonly StoryFlowRootMotionDeltaProvider rootMotionDeltaProvider;

		public readonly StoryFlowTransformLifecyclePolicy lifecyclePolicy;

		public readonly StoryFlowTransformSourceInfo sourceInfo;

		public readonly float transitionDuration;

		public readonly AnimationCurve transitionCurve;

		StoryFlowFrameSourceId IStoryFlowSubmission.SourceId => sourceId;

		float IStoryFlowSubmission.RootTime => rootTime;

		float IStoryFlowSubmission.PreviousRootTime => previousRootTime;

		int IStoryFlowSubmission.Priority => ExprUtility.Multiply((-1691519837), (0));

		StoryFlowTransitionMode IStoryFlowSubmission.TransitionMode => transitionMode;

		float IStoryFlowSubmission.TransitionDuration => transitionDuration;

		AnimationCurve IStoryFlowSubmission.TransitionCurve => transitionCurve;

		string IStoryFlowSubmission.DisplayName => sourceInfo.displayName;

		public StoryFlowMotionSubmission(int characterId, float rootTime, float previousRootTime, StoryFlowTransformState targetState, StoryFlowTransformLifecyclePolicy lifecyclePolicy, StoryFlowTransformSourceInfo sourceInfo)
			: this(characterId, default, rootTime, previousRootTime, (StoryFlowTransitionMode)(0), targetState, StoryFlowTransformState.Invalid, null, lifecyclePolicy, sourceInfo)
		{
		}

		public StoryFlowMotionSubmission(int characterId, float rootTime, float previousRootTime, StoryFlowTransformState targetState, StoryFlowTransformState originState, StoryFlowTransformLifecyclePolicy lifecyclePolicy, StoryFlowTransformSourceInfo sourceInfo)
			: this(characterId, default, rootTime, previousRootTime, (StoryFlowTransitionMode)(0), targetState, originState, null, lifecyclePolicy, sourceInfo)
		{
		}

		public StoryFlowMotionSubmission(int characterId, float rootTime, float previousRootTime, StoryFlowTransformState targetState, StoryFlowTransformState originState, StoryFlowRootMotionDeltaProvider rootMotionDeltaProvider, StoryFlowTransformLifecyclePolicy lifecyclePolicy, StoryFlowTransformSourceInfo sourceInfo)
			: this(characterId, default, rootTime, previousRootTime, (StoryFlowTransitionMode)ExprUtility.Multiply((-1691519837), (0)), targetState, originState, rootMotionDeltaProvider, lifecyclePolicy, sourceInfo)
		{
		}

		public StoryFlowMotionSubmission(int characterId, StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, StoryFlowTransitionMode transitionMode, StoryFlowTransformState targetState, StoryFlowTransformState originState, StoryFlowRootMotionDeltaProvider rootMotionDeltaProvider, StoryFlowTransformLifecyclePolicy lifecyclePolicy, StoryFlowTransformSourceInfo sourceInfo)
			: this(characterId, sourceId, rootTime, previousRootTime, transitionMode, targetState, originState, rootMotionDeltaProvider, lifecyclePolicy, sourceInfo, 1913848805, null)
		{
		}

		public StoryFlowMotionSubmission(int characterId, StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, StoryFlowTransitionMode transitionMode, StoryFlowTransformState targetState, StoryFlowTransformState originState, StoryFlowRootMotionDeltaProvider rootMotionDeltaProvider, StoryFlowTransformLifecyclePolicy lifecyclePolicy, StoryFlowTransformSourceInfo sourceInfo, float transitionDuration, AnimationCurve transitionCurve)
		{
			this.characterId = characterId;
			this.sourceId = sourceId;
			this.rootTime = rootTime;
			this.previousRootTime = previousRootTime;
			this.transitionMode = transitionMode;
			this.targetState = targetState;
			this.originState = originState;
			this.rootMotionDeltaProvider = rootMotionDeltaProvider;
			this.lifecyclePolicy = lifecyclePolicy;
			this.sourceInfo = sourceInfo;
			this.transitionDuration = transitionDuration;
			this.transitionCurve = transitionCurve;
		}
	}
}
