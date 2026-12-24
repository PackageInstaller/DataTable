namespace StoryFlowSequencer
{
	internal readonly struct StoryFlowRootMotionBoundaryResult(StoryFlowRootMotionClip clip, float localTime, StoryFlowRootMotionSample sample, StoryFlowTransformState sampledState)
	{
		public readonly StoryFlowRootMotionClip clip = clip;

		public readonly float localTime = localTime;

		public readonly StoryFlowRootMotionSample sample = sample;

		public readonly StoryFlowTransformState sampledState = sampledState;
	}
}
