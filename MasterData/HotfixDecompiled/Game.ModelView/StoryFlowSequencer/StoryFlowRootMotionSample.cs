namespace StoryFlowSequencer
{
	public readonly struct StoryFlowRootMotionSample(float sampleTime, bool hasPosition, Vector3 deltaPosition, bool hasRotation, Quaternion deltaRotation)
	{
		public readonly float sampleTime = sampleTime;

		public readonly bool hasPosition = hasPosition;

		public readonly Vector3 deltaPosition = deltaPosition;

		public readonly bool hasRotation = hasRotation;

		public readonly Quaternion deltaRotation = deltaRotation;
	}
}
