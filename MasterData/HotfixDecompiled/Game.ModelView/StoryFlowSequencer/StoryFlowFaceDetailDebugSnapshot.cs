namespace StoryFlowSequencer
{
	public readonly struct StoryFlowFaceDetailDebugSnapshot(bool isInitialized, bool hasExpressionConfig, int currentFaceDetailId, string currentAssetKey, float currentWeight, string characterAssetName, int submissionCount)
	{
		public readonly bool isInitialized = isInitialized;

		public readonly bool hasExpressionConfig = hasExpressionConfig;

		public readonly int currentFaceDetailId = currentFaceDetailId;

		public readonly string currentAssetKey = currentAssetKey;

		public readonly float currentWeight = currentWeight;

		public readonly string characterAssetName = characterAssetName;

		public readonly int submissionCount = submissionCount;
	}
}
