namespace StoryFlowSequencer
{
	public readonly struct StoryFlowLookAtDebugSnapshot(bool isInitialized, bool hasLookAnimator, bool hasEyeAnimator, string currentTargetName, float bodyLookAtStrength, float eyesLookAtStrength, int submissionCount)
	{
		public readonly bool isInitialized = isInitialized;

		public readonly bool hasLookAnimator = hasLookAnimator;

		public readonly bool hasEyeAnimator = hasEyeAnimator;

		public readonly string currentTargetName = currentTargetName;

		public readonly float bodyLookAtStrength = bodyLookAtStrength;

		public readonly float eyesLookAtStrength = eyesLookAtStrength;

		public readonly int submissionCount = submissionCount;
	}
}
