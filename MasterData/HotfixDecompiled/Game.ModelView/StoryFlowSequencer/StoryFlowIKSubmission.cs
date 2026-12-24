namespace StoryFlowSequencer
{
	public readonly struct StoryFlowIKSubmission : IStoryFlowSubmission, IStoryFlowClipIdentified
	{
		public readonly StoryFlowFrameSourceId sourceId;

		public readonly float rootTime;

		public readonly float previousRootTime;

		public readonly string displayName;

		public readonly StoryFlowClipIdentity clipKey;

		public readonly StoryFlowIKLayerKind layer;

		public readonly float weight;

		public readonly StoryFlowTransitionMode transitionMode;

		public readonly float transitionDuration;

		public readonly AnimationCurve transitionCurve;

		public readonly StoryFlowSitHeightParams sitHeightParams;

		public readonly StoryFlowHandCorrectionParams handCorrectionParams;

		public readonly StoryFlowFullBodyIKParams fullBodyParams;

		public readonly StoryFlowIKAdditiveParams additiveParams;

		StoryFlowFrameSourceId IStoryFlowSubmission.SourceId => sourceId;

		float IStoryFlowSubmission.RootTime => rootTime;

		float IStoryFlowSubmission.PreviousRootTime => previousRootTime;

		int IStoryFlowSubmission.Priority => 0;

		StoryFlowTransitionMode IStoryFlowSubmission.TransitionMode => transitionMode;

		float IStoryFlowSubmission.TransitionDuration => transitionDuration;

		AnimationCurve IStoryFlowSubmission.TransitionCurve => transitionCurve;

		string IStoryFlowSubmission.DisplayName => displayName;

		StoryFlowClipIdentity IStoryFlowClipIdentified.clipIdentity => clipKey;

		private StoryFlowIKSubmission(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName, StoryFlowClipIdentity clipKey, StoryFlowIKLayerKind layer, float weight, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve, StoryFlowSitHeightParams sitHeightParams, StoryFlowHandCorrectionParams handCorrectionParams, StoryFlowFullBodyIKParams fullBodyParams, StoryFlowIKAdditiveParams additiveParams)
		{
			this.additiveParams = additiveParams;
			this.sourceId = sourceId;
			this.rootTime = rootTime;
			this.previousRootTime = previousRootTime;
			this.displayName = displayName;
			this.clipKey = clipKey;
			this.layer = layer;
			this.weight = weight;
			this.transitionMode = transitionMode;
			this.transitionDuration = transitionDuration;
			this.transitionCurve = transitionCurve;
			this.sitHeightParams = sitHeightParams;
			this.handCorrectionParams = handCorrectionParams;
			this.fullBodyParams = fullBodyParams;
		}

		public static StoryFlowIKSubmission CreateSitHeight(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName, StoryFlowClipIdentity clipKey, float weight, in StoryFlowSitHeightParams sitHeightParams, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve)
		{
			return new StoryFlowIKSubmission(sourceId, rootTime, previousRootTime, displayName, clipKey, (StoryFlowIKLayerKind)(0), weight, transitionMode, transitionDuration, transitionCurve, sitHeightParams, default, default, default);
		}

		public static StoryFlowIKSubmission CreateHandCorrection(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName, StoryFlowClipIdentity clipKey, float weight, in StoryFlowHandCorrectionParams handCorrectionParams, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve)
		{
			return new StoryFlowIKSubmission(sourceId, rootTime, previousRootTime, displayName, clipKey, (StoryFlowIKLayerKind)ExprUtility.Xor((-2097817526), (-2097817525)), weight, transitionMode, transitionDuration, transitionCurve, default, handCorrectionParams, default, default);
		}

		public static StoryFlowIKSubmission CreateFullBody(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName, StoryFlowClipIdentity clipKey, float weight, in StoryFlowFullBodyIKParams fullBodyParams, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve)
		{
			return new StoryFlowIKSubmission(sourceId, rootTime, previousRootTime, displayName, clipKey, (StoryFlowIKLayerKind)2, weight, transitionMode, transitionDuration, transitionCurve, default, default, fullBodyParams, default);
		}

		public static StoryFlowIKSubmission CreateAdditive(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName, StoryFlowClipIdentity clipKey, float weight, in StoryFlowIKAdditiveParams additiveParams, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve)
		{
			return new StoryFlowIKSubmission(sourceId, rootTime, previousRootTime, displayName, clipKey, (StoryFlowIKLayerKind)3, weight, transitionMode, transitionDuration, transitionCurve, default, default, default, additiveParams);
		}
	}
}
