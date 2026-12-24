namespace StoryFlowSequencer
{
	public readonly struct StoryFlowHandheldSlotState(int slotId, StoryFlowHandheldInstanceKey instanceKey, StoryFlowHandheldAttachment attachment, int objectStateStart, int objectStateCount, StoryFlowHandheldHandOverrideConfig handOverride, bool isEmpty)
	{
		public readonly int slotId = slotId;

		public readonly StoryFlowHandheldInstanceKey instanceKey = instanceKey;

		public readonly StoryFlowHandheldAttachment attachment = attachment;

		public readonly int objectStateStart = objectStateStart;

		public readonly int objectStateCount = objectStateCount;

		public readonly StoryFlowHandheldHandOverrideConfig handOverride = handOverride;

		public readonly bool isEmpty = isEmpty;

		public unsafe bool hasHandheld
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 2:
						num = (((StoryFlowHandheldInstanceKey*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref instanceKey)))->isValid ? 1 : 3);
						break;
					default:
						num = ((!isEmpty) ? 2 : 4);
						break;
					case 3:
						return ((StoryFlowHandheldHandOverrideConfig*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref handOverride)))->hasOverride;
					case 4:
						return (byte)(0) != 0;
					}
				}
			}
		}

		public static StoryFlowHandheldSlotState CreateEmpty(int slotId)
		{
			return new StoryFlowHandheldSlotState(slotId, default, default, 0, 0, default, (byte)(1) != 0);
		}
	}
}
