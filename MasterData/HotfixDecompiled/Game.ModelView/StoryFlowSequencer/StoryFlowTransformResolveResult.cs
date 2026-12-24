namespace StoryFlowSequencer
{
	internal readonly struct StoryFlowTransformResolveResult(StoryFlowResolvedTransformFrame frame, StoryFlowPlacementMotionWarpFrame warpFrame)
	{
		public readonly bool isValid = frame.isValid;

		public readonly StoryFlowResolvedTransformFrame frame = frame;

		public readonly StoryFlowPlacementMotionWarpFrame warpFrame = warpFrame;

		public static StoryFlowTransformResolveResult Invalid => default;
	}
}
