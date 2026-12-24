namespace StoryFlowSequencer
{
	public readonly struct StoryFlowIKDebugSnapshot(bool isInitialized, bool hasSitHeight, float sitWeight, float sitHeight, bool sitHeightBlending, bool hasHandCorrection, float handWeight, StoryFlowHandIKControlType handControlType, bool hasFullBody, float fullBodyWeight, StoryFlowFullBodyIKMode fullBodyMode, bool hasAdditive, float additiveWeight, float additiveMaxOffset, int submissionCount)
	{
		public readonly bool isInitialized = isInitialized;

		public readonly bool hasSitHeight = hasSitHeight;

		public readonly float sitWeight = sitWeight;

		public readonly float sitHeight = sitHeight;

		public readonly bool sitHeightBlending = sitHeightBlending;

		public readonly bool hasHandCorrection = hasHandCorrection;

		public readonly float handWeight = handWeight;

		public readonly StoryFlowHandIKControlType handControlType = handControlType;

		public readonly bool hasFullBody = hasFullBody;

		public readonly float fullBodyWeight = fullBodyWeight;

		public readonly StoryFlowFullBodyIKMode fullBodyMode = fullBodyMode;

		public readonly bool hasAdditive = hasAdditive;

		public readonly float additiveWeight = additiveWeight;

		public readonly float additiveMaxOffset = additiveMaxOffset;

		public readonly int submissionCount = submissionCount;
	}
}
