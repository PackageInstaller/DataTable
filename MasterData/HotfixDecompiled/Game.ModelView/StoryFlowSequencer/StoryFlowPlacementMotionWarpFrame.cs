namespace StoryFlowSequencer
{
	public readonly struct StoryFlowPlacementMotionWarpFrame(int slotId, float rootTime, float previousRootTime, StoryFlowPlacementMotionBranch[] branches, StoryFlowTransformState finalState)
	{
		public readonly bool isValid = finalState.isValid;

		public readonly int slotId = slotId;

		public readonly float rootTime = rootTime;

		public readonly float previousRootTime = previousRootTime;

		public readonly StoryFlowPlacementMotionBranch[] branches = branches;

		public readonly StoryFlowTransformState finalState = finalState;
	}
}
