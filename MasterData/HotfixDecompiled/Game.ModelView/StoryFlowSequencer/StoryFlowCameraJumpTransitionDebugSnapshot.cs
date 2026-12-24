namespace StoryFlowSequencer
{
	public readonly struct StoryFlowCameraJumpTransitionDebugSnapshot(bool isActive, float normalizedTime, string fromCameraName, string toCameraName, bool targetIsBlend, string targetCamAName, string targetCamBName, float targetWeightB)
	{
		public readonly bool isActive = isActive;

		public readonly float normalizedTime = Mathf.Clamp01((normalizedTime));

		public readonly string fromCameraName = fromCameraName;

		public readonly string toCameraName = toCameraName;

		public readonly bool targetIsBlend = targetIsBlend;

		public readonly string targetCamAName = targetCamAName;

		public readonly string targetCamBName = targetCamBName;

		public readonly float targetWeightB = Mathf.Clamp01((targetWeightB));
	}
}
