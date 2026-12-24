namespace StoryFlowSequencer
{
	internal readonly struct StoryFlowIKAdditiveTransitionTarget(float strength, in StoryFlowIKAdditiveParams offsets)
	{
		public readonly float strength = strength;

		public readonly StoryFlowIKAdditiveParams offsets = offsets;
	}
}
