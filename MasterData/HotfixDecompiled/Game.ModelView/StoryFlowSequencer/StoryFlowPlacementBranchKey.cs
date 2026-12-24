namespace StoryFlowSequencer
{
	public readonly struct StoryFlowPlacementBranchKey(int slotId, StoryFlowPlacementPreset placementPreset, int placementSourceId, int branchIndex) : IEquatable<StoryFlowPlacementBranchKey>
	{
		public readonly int slotId = slotId;

		public readonly StoryFlowPlacementPreset placementPreset = placementPreset;

		public readonly int placementSourceId = placementSourceId;

		public readonly int branchIndex = branchIndex;

		public bool isValid
		{
			get
			{
								goto __obf_state_243_default;
				__obf_state_243_3:
					if (!(UnityEngine.Object)(placementPreset) != (UnityEngine.Object)(null))
					{
						goto __obf_state_243_0;
					}
					goto IL_0048;
				__obf_state_243_default:
					if (slotId <= 0)
					{
						goto __obf_state_243_3;
					}
					goto IL_0048;
				__obf_state_243_0:
					return (uint)placementSourceId > (uint)ExprUtility.Multiply((-1691519837), (0));
				__obf_state_243_2:
					{
						return (byte)(1) != 0;
					}
				IL_0048:
					goto __obf_state_243_2;


			}
		}

		public bool Equals(StoryFlowPlacementBranchKey other)
		{
						goto __obf_state_244_default;
			__obf_state_244_3:
				return branchIndex == other.branchIndex;
			__obf_state_244_default:
				if (slotId == other.slotId)
				{
					goto __obf_state_244_4;
				}
				goto IL_0061;
			__obf_state_244_1:
				if (placementSourceId == other.placementSourceId)
				{
					goto __obf_state_244_3;
				}
				goto IL_0061;
			__obf_state_244_4:
				if ((UnityEngine.Object)(placementPreset) == (UnityEngine.Object)(other.placementPreset))
				{
					goto __obf_state_244_1;
				}
				goto IL_0061;
			__obf_state_244_0:
				{
					return (byte)(0) != 0;
				}
			IL_0061:
				goto __obf_state_244_0;


		}

		public unsafe override bool Equals(object obj)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((obj is StoryFlowPlacementBranchKey) ? 0 : 2);
					break;
				case 0:
				{
					StoryFlowPlacementBranchKey storyFlowPlacementBranchKey = (StoryFlowPlacementBranchKey)obj;
					return ((StoryFlowPlacementBranchKey*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Equals((storyFlowPlacementBranchKey));
				}
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override int GetHashCode()
		{
			int num = 0;
			int num3 = default;
			int value = default;
			int value2 = default;
			while (true)
			{
				int num2;
				int num4;
				switch (num)
				{
				case 3:
					num2 = num3;
					num4 = ((UnityEngine.Object)(placementPreset)).GetInstanceID();
					goto IL_0074;
				case 1:
					num2 = num3;
					num4 = 0;
					goto IL_0074;
				case 2:
					{
						return HashCode.Combine(value, value2, placementSourceId, branchIndex);
					}
					IL_0074:
					value2 = num4;
					value = num2;
					num = 2;
					continue;
				}
				int num5 = slotId;
				if (!(UnityEngine.Object)(placementPreset) != (UnityEngine.Object)(null))
				{
					num3 = num5;
					num = 1;
				}
				else
				{
					num3 = num5;
					num = 3;
				}
			}
		}
	}
}
