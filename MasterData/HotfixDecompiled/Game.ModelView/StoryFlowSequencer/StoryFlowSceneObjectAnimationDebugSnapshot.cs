namespace StoryFlowSequencer
{
	public readonly struct StoryFlowSceneObjectAnimationDebugSnapshot(bool isChannelInitialized, bool hasGraph, string targetName, bool hasAnimator, int submissionCount, string[] ownerNames, int sessionOwnerCount, bool isTransitioning, int transitionDepth, int activeClipCount, StoryFlowTransitionPipelineDebugSnapshot route)
	{
		public readonly bool isChannelInitialized = isChannelInitialized;

		public readonly bool hasGraph = hasGraph;

		public readonly string targetName = targetName;

		public readonly bool hasAnimator = hasAnimator;

		public readonly int submissionCount = submissionCount;

		public readonly string[] ownerNames = ownerNames;

		public readonly int sessionOwnerCount = sessionOwnerCount;

		public readonly bool isTransitioning = isTransitioning;

		public readonly int transitionDepth = transitionDepth;

		public readonly int activeClipCount = activeClipCount;

		public readonly StoryFlowTransitionPipelineDebugSnapshot route = route;
	}
}
