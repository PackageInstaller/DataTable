namespace StoryFlowSequencer
{
	public readonly struct StoryFlowPlacementBranchAnchor
	{
		public readonly bool isValid;

		public readonly StoryFlowPlacementBranchKey branchKey;

		public readonly StoryFlowTransformState anchorState;

		public readonly float rootTime;

		public readonly float localTime;

		public readonly float weight;

		public readonly float blendDuration;

		public readonly StoryFlowTransformSourceInfo sourceInfo;

		public int slotId => branchKey.slotId;

		public static StoryFlowPlacementBranchAnchor Invalid => default;

		public unsafe StoryFlowPlacementBranchAnchor(StoryFlowPlacementBranchKey branchKey, StoryFlowTransformState anchorState, float rootTime, float localTime, float weight, float blendDuration, StoryFlowTransformSourceInfo sourceInfo)
		{
			int num = 1;
			ref StoryFlowPlacementBranchAnchor reference3 = default;
			ref StoryFlowPlacementBranchAnchor reference = default;
			int num2 = default;
			while (true)
			{
				ref StoryFlowPlacementBranchAnchor reference4;
				ref StoryFlowPlacementBranchAnchor reference2;
				int num3;
				switch (num)
				{
				default:
					this.branchKey = branchKey;
					this.anchorState = anchorState;
					this.rootTime = rootTime;
					this.localTime = localTime;
					this.weight = weight;
					this.blendDuration = blendDuration;
					this.sourceInfo = sourceInfo;
					reference4 = ref this;
					if (((StoryFlowPlacementBranchKey*)((nint)(&branchKey)))->isValid)
					{
						reference3 = ref reference4;
						num = 4;
						break;
					}
					goto IL_00b6;
				case 4:
					reference4 = ref reference3;
					if (anchorState.isValid)
					{
						reference3 = ref reference4;
						num = 3;
						break;
					}
					goto IL_00b6;
				case 3:
					reference2 = ref reference3;
					num3 = ((weight > 1913848805) ? 1 : 0);
					goto IL_00c2;
				case 2:
					reference2 = ref reference3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c2;
				case 0:
					{
						reference.isValid = (byte)num2 != 0;
						return;
					}
					IL_00c2:
					num2 = num3;
					reference = ref reference2;
					num = 0;
					break;
					IL_00b6:
					reference3 = ref reference4;
					num = 2;
					break;
				}
			}
		}
	}
}
