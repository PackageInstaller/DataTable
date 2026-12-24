namespace StoryFlowSequencer
{
	internal readonly struct StoryFlowPlacementReferenceFrame(StoryFlowPlacementBranchAnchor[] anchors, StoryFlowFrameSourceId sourceId, StoryFlowTransformSourceInfo sourceInfo, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve, StoryFlowTransformLifecyclePolicy lifecyclePolicy, int submitOrder, float rootTime, float previousRootTime, float branchStartOverride)
	{
		public readonly StoryFlowPlacementBranchAnchor[] anchors = anchors;

		public readonly StoryFlowFrameSourceId sourceId = sourceId;

		public readonly StoryFlowTransformSourceInfo sourceInfo = sourceInfo;

		public readonly StoryFlowTransitionMode transitionMode = transitionMode;

		public readonly float transitionDuration = transitionDuration;

		public readonly AnimationCurve transitionCurve = transitionCurve;

		public readonly StoryFlowTransformLifecyclePolicy lifecyclePolicy = lifecyclePolicy;

		public readonly int submitOrder = submitOrder;

		public readonly float rootTime = rootTime;

		public readonly float previousRootTime = previousRootTime;

		public readonly float branchStartOverride = branchStartOverride;

		public bool isValid
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (nuint)anchors.LongLength > (nuint)(0);
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((anchors == null) ? 0 : 2);
				}
			}
		}
	}
}
