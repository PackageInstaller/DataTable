namespace StoryFlowSequencer
{
	public readonly struct StoryFlowCameraResolvedFrameDebugSnapshot(bool isValid, bool isBlend, string singleCameraName, string cameraAName, string cameraBName, float weightB)
	{
		public readonly bool isValid = isValid;

		public readonly bool isBlend = isBlend;

		public readonly string singleCameraName = singleCameraName;

		public readonly string cameraAName = cameraAName;

		public readonly string cameraBName = cameraBName;

		public readonly float weightB = weightB;
	}
}
