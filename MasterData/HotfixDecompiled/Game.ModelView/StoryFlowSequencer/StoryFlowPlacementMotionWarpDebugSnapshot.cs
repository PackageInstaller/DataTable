namespace StoryFlowSequencer
{
	public readonly struct StoryFlowPlacementMotionWarpDebugSnapshot
	{
		public static readonly StoryFlowPlacementMotionWarpBranchDebugSnapshot[] EmptyBranches = new StoryFlowPlacementMotionWarpBranchDebugSnapshot[0];

		public readonly bool hasFrame;

		public readonly int placementSubmissionCount;

		public readonly int placementAnchorCount;

		public readonly int slotId;

		public readonly float rootTime;

		public readonly float previousRootTime;

		public readonly bool hasFinalState;

		public readonly Vector3 finalPosition;

		public readonly Quaternion finalRotation;

		public readonly StoryFlowPlacementMotionWarpBranchDebugSnapshot[] branches;

		public StoryFlowPlacementMotionWarpDebugSnapshot(bool hasFrame, int placementSubmissionCount, int placementAnchorCount, int slotId, float rootTime, float previousRootTime, bool hasFinalState, Vector3 finalPosition, Quaternion finalRotation, StoryFlowPlacementMotionWarpBranchDebugSnapshot[] branches)
		{
			int num = 2;
			StoryFlowPlacementMotionWarpBranchDebugSnapshot[] array = default;
			ref StoryFlowPlacementMotionWarpDebugSnapshot reference = default;
			while (true)
			{
				ref StoryFlowPlacementMotionWarpDebugSnapshot reference2;
				StoryFlowPlacementMotionWarpBranchDebugSnapshot[] array2;
				switch (num)
				{
				default:
					this.hasFrame = hasFrame;
					this.placementSubmissionCount = placementSubmissionCount;
					this.placementAnchorCount = placementAnchorCount;
					this.slotId = slotId;
					this.rootTime = rootTime;
					this.previousRootTime = previousRootTime;
					this.hasFinalState = hasFinalState;
					this.finalPosition = finalPosition;
					this.finalRotation = finalRotation;
					reference2 = ref this;
					array2 = branches;
					if (array2 == null)
					{
						array = array2;
						reference = ref reference2;
						num = 0;
						break;
					}
					goto IL_0083;
				case 0:
					reference2 = ref reference;
					array2 = EmptyBranches;
					goto IL_0083;
				case 1:
					{
						reference.branches = array;
						return;
					}
					IL_0083:
					array = array2;
					reference = ref reference2;
					num = 1;
					break;
				}
			}
		}
	}
}
