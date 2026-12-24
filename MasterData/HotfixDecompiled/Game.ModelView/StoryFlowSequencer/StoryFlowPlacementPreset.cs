namespace StoryFlowSequencer
{
	[CreateAssetMenu(menuName = "StoryFlowSequencer/Placement预设", fileName = "StoryFlowPlacementPreset")]
	public sealed class StoryFlowPlacementPreset : ScriptableObject
	{
		[UnityEngine.Header("站位列表")]
		[InspectorName("Slot站位")]
		public List<StoryFlowPlacementPresetSlot> slots = new List<StoryFlowPlacementPresetSlot>();

		public bool TryGetSlotAnchorState(int slotId, out StoryFlowTransformState anchorState)
		{
			int num = 4;
			int num2 = default;
			StoryFlowPlacementPresetSlot storyFlowPlacementPresetSlot = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((num2 < slots.Count) ? 3 : 5);
					break;
				case 7:
					num2 += 1;
					goto IL_0121;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num2 = 0;
					goto IL_0121;
				case 3:
					storyFlowPlacementPresetSlot = slots[num2];
					if (storyFlowPlacementPresetSlot != null)
					{
						num = 1;
						break;
					}
					goto IL_0095;
				case 0:
					if (slots != null)
					{
						num = 2;
						break;
					}
					goto IL_00ab;
				case 1:
					if (storyFlowPlacementPresetSlot.slotId == slotId)
					{
						num = 9;
						break;
					}
					goto IL_0095;
				case 9:
					anchorState = ((StoryFlowPlacementPresetSlot)(storyFlowPlacementPresetSlot)).ToAnchorState();
					return anchorState.isValid;
				default:
					anchorState = StoryFlowTransformState.Invalid;
					if (slotId > 0)
					{
						num = 0;
						break;
					}
					goto IL_00ab;
				case 5:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00ab:
					num = 6;
					break;
					IL_0121:
					num = 8;
					break;
					IL_0095:
					num = 7;
					break;
				}
			}
		}
	}
}
