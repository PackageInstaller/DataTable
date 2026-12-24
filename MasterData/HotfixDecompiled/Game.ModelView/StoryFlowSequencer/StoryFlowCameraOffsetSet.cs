namespace StoryFlowSequencer
{
	[Serializable]
	public struct StoryFlowCameraOffsetSet
	{
		public float fovOffset;

		public float dutchOffset;

		public float screenXOffset;

		public float screenYOffset;

		public float circleAngleOffset;

		public float pitchOffset;

		public float distanceOffset;

		public Vector3 cameraPositionOffset;

		public StoryFlowCameraBlendHint blendHint;
	}
}
