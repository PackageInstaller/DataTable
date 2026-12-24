namespace StoryFlowSequencer
{
	public readonly struct StoryFlowHandheldDebugSnapshot
	{
		public readonly struct SlotInfo(int slotId, bool hasHandheld, string instanceKeyText, StoryFlowHandheldSourceKind sourceKind, int objectAnimationClipCount, bool hasHandOverride)
		{
			public readonly int slotId = slotId;

			public readonly bool hasHandheld = hasHandheld;

			public readonly string instanceKeyText = instanceKeyText;

			public readonly StoryFlowHandheldSourceKind sourceKind = sourceKind;

			public readonly int objectAnimationClipCount = objectAnimationClipCount;

			public readonly bool hasHandOverride = hasHandOverride;
		}

		public readonly bool hasRuntime;

		public readonly int submissionCount;

		public readonly SlotInfo[] slots;

		public StoryFlowHandheldDebugSnapshot(bool hasRuntime, int submissionCount, SlotInfo[] slots)
		{
			int num = 2;
			ref StoryFlowHandheldDebugSnapshot reference = default;
			SlotInfo[] array = default;
			while (true)
			{
				ref StoryFlowHandheldDebugSnapshot reference2;
				SlotInfo[] array2;
				switch (num)
				{
				case 1:
					reference2 = ref reference;
					array2 = Array.Empty<SlotInfo>();
					goto IL_004b;
				default:
					this.hasRuntime = hasRuntime;
					this.submissionCount = submissionCount;
					reference2 = ref this;
					array2 = slots;
					if (array2 == null)
					{
						array = array2;
						reference = ref reference2;
						num = 1;
						break;
					}
					goto IL_004b;
				case 0:
					{
						reference.slots = array;
						return;
					}
					IL_004b:
					array = array2;
					reference = ref reference2;
					num = 0;
					break;
				}
			}
		}
	}
}
