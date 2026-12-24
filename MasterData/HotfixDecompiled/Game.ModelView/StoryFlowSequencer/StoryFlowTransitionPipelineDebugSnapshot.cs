namespace StoryFlowSequencer
{
	public readonly struct StoryFlowTransitionPipelineDebugSnapshot(StoryFlowTransitionMode submittedMode, float submittedDuration, bool ignored, bool hasTransitionOrigin, bool wasTransitioning, StoryFlowTransitionRoute resolvedRoute, StoryFlowTransitionRoute executedRoute, int transitionStartCount, int frameCount)
	{
		public readonly bool hasRecord = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public readonly StoryFlowTransitionMode submittedMode = submittedMode;

		public readonly float submittedDuration = submittedDuration;

		public readonly bool ignored = ignored;

		public readonly bool hasTransitionOrigin = hasTransitionOrigin;

		public readonly bool wasTransitioning = wasTransitioning;

		public readonly StoryFlowTransitionRoute resolvedRoute = resolvedRoute;

		public readonly StoryFlowTransitionRoute executedRoute = executedRoute;

		public readonly int transitionStartCount = transitionStartCount;

		public readonly int frameCount = frameCount;
	}
}
