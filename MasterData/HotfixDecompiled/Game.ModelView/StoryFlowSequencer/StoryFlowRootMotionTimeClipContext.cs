namespace StoryFlowSequencer
{
	internal readonly struct StoryFlowRootMotionTimeClipContext(StoryFlowRootMotionClipSnapshot clipSnapshot, Vector3 originPosition, Quaternion originRotation, StoryFlowRootMotionSample anchorSample, bool isSampleable)
	{
		public readonly StoryFlowRootMotionClipSnapshot clipSnapshot = clipSnapshot;

		public readonly Vector3 originPosition = originPosition;

		public readonly Quaternion originRotation = originRotation;

		public readonly StoryFlowRootMotionSample anchorSample = anchorSample;

		public readonly bool isSampleable = isSampleable;
	}
}
