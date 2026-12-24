namespace StoryFlowSequencer
{
	public readonly struct StoryFlowPlacementSubmission : IStoryFlowSubmission
	{
		public readonly StoryFlowFrameSourceId sourceId;

		public readonly float rootTime;

		public readonly float previousRootTime;

		public readonly StoryFlowTransitionMode transitionMode;

		public readonly StoryFlowPlacementBranchAnchor[] branchAnchors;

		public readonly StoryFlowTransformLifecyclePolicy lifecyclePolicy;

		public readonly StoryFlowTransformSourceInfo sourceInfo;

		public readonly float transitionDuration;

		public readonly AnimationCurve transitionCurve;

		public readonly bool hasRealClipCoverage;

		public bool isValid
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (nuint)branchAnchors.LongLength > (nuint)(0);
					case 1:
						return (byte)(0) != 0;
					}
					num = ((branchAnchors == null) ? 1 : 0);
				}
			}
		}

		StoryFlowFrameSourceId IStoryFlowSubmission.SourceId => sourceId;

		float IStoryFlowSubmission.RootTime => rootTime;

		float IStoryFlowSubmission.PreviousRootTime => previousRootTime;

		int IStoryFlowSubmission.Priority => 0;

		StoryFlowTransitionMode IStoryFlowSubmission.TransitionMode => transitionMode;

		float IStoryFlowSubmission.TransitionDuration => transitionDuration;

		AnimationCurve IStoryFlowSubmission.TransitionCurve => transitionCurve;

		string IStoryFlowSubmission.DisplayName => sourceInfo.displayName;

		public StoryFlowPlacementSubmission(float rootTime, float previousRootTime, StoryFlowPlacementBranchAnchor[] branchAnchors, StoryFlowTransformLifecyclePolicy lifecyclePolicy, StoryFlowTransformSourceInfo sourceInfo)
			: this(default, rootTime, previousRootTime, (StoryFlowTransitionMode)(0), branchAnchors, lifecyclePolicy, sourceInfo, 1913848805, null, (byte)(1) != 0)
		{
		}

		public StoryFlowPlacementSubmission(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, StoryFlowTransitionMode transitionMode, StoryFlowPlacementBranchAnchor[] branchAnchors, StoryFlowTransformLifecyclePolicy lifecyclePolicy, StoryFlowTransformSourceInfo sourceInfo, float transitionDuration, AnimationCurve transitionCurve, bool hasRealClipCoverage = true)
		{
			this.sourceId = sourceId;
			this.rootTime = rootTime;
			this.previousRootTime = previousRootTime;
			this.transitionMode = transitionMode;
			this.branchAnchors = branchAnchors;
			this.lifecyclePolicy = lifecyclePolicy;
			this.sourceInfo = sourceInfo;
			this.transitionDuration = transitionDuration;
			this.transitionCurve = transitionCurve;
			this.hasRealClipCoverage = hasRealClipCoverage;
		}
	}
}
