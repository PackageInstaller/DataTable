namespace StoryFlowSequencer
{
	public readonly struct StoryFlowCameraSubmissionDebugSnapshot(StoryFlowFrameSourceId sourceId, string displayName, float rootTime, float previousRootTime, int clipStateCount, StoryFlowTransitionMode transitionMode)
	{
		public readonly bool hasRecord = (byte)(1) != 0;

		public readonly StoryFlowFrameSourceId sourceId = sourceId;

		public readonly string displayName = displayName;

		public readonly float rootTime = rootTime;

		public readonly float previousRootTime = previousRootTime;

		public readonly int clipStateCount = clipStateCount;

		public readonly StoryFlowTransitionMode transitionMode = transitionMode;
	}
}
