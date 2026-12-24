namespace StoryFlowSequencer
{
	public readonly struct StoryFlowPlacementMotionBranch
	{
		public readonly bool isValid;

		public readonly StoryFlowPlacementBranchAnchor placementAnchor;

		public readonly StoryFlowRootMotionDelta rootMotionDelta;

		public readonly StoryFlowTransformState finalState;

		public readonly float weight;

		public StoryFlowPlacementMotionBranch(StoryFlowPlacementBranchAnchor placementAnchor, StoryFlowRootMotionDelta rootMotionDelta, StoryFlowTransformState finalState, float weight)
		{
			int num = 3;
			ref StoryFlowPlacementMotionBranch reference3 = default;
			ref StoryFlowPlacementMotionBranch reference = default;
			int num2 = default;
			while (true)
			{
				ref StoryFlowPlacementMotionBranch reference2;
				int num3;
				switch (num)
				{
				case 0:
					reference2 = ref reference3;
					num3 = 0;
					goto IL_007a;
				case 1:
					reference2 = ref reference3;
					num3 = ((weight > 1913848805) ? 1 : 0);
					goto IL_007a;
				case 2:
					{
						reference.isValid = (byte)num2 != 0;
						return;
					}
					IL_007a:
					num2 = num3;
					reference = ref reference2;
					num = 2;
					continue;
				}
				this.placementAnchor = placementAnchor;
				this.rootMotionDelta = rootMotionDelta;
				this.finalState = finalState;
				this.weight = weight;
				if (finalState.isValid)
				{
					reference3 = ref this;
					num = 1;
				}
				else
				{
					reference3 = ref this;
					num = 0;
				}
			}
		}
	}
}
