namespace StoryFlowSequencer
{
	public static class StoryFlowMotionWarpKeyFactory
	{
		private static int _nextTransformRunId;

		public static StoryFlowTransformRunIdentity CreateTransformRunIdentity()
		{
			return new StoryFlowTransformRunIdentity(_nextTransformRunId += 1);
		}

		public static StoryFlowPlacementBranchKey CreatePlacementBranchKey(int slotId, StoryFlowPlacementPreset placementPreset, int placementSourceId, int branchIndex)
		{
			return new StoryFlowPlacementBranchKey(slotId, placementPreset, placementSourceId, branchIndex);
		}

		public static StoryFlowTransformSourceKey CreateTransformSourceKey(StoryFlowTransformSourceCategory category, int slotId, int sourceId)
		{
			return new StoryFlowTransformSourceKey(category, slotId, sourceId);
		}
	}
}
