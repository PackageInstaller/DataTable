namespace StoryFlowSequencer
{
	public readonly struct StoryFlowTransformSourceKey(StoryFlowTransformSourceCategory category, int slotId, int sourceId) : IEquatable<StoryFlowTransformSourceKey>
	{
		public readonly StoryFlowTransformSourceCategory category = category;

		public readonly int slotId = slotId;

		public readonly int sourceId = sourceId;

		public bool isValid
		{
			get
			{
								goto __obf_state_245_default;
				__obf_state_245_2:
					return (uint)sourceId > (uint)ExprUtility.Multiply((-1691519837), (0));
				__obf_state_245_default:
					if (category == StoryFlowTransformSourceCategory.Unknown)
					{
						goto __obf_state_245_3;
					}
					goto IL_004d;
				__obf_state_245_3:
					if (slotId <= 0)
					{
						goto __obf_state_245_2;
					}
					goto IL_004d;
				__obf_state_245_0:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				IL_004d:
					goto __obf_state_245_0;


			}
		}

		public bool Equals(StoryFlowTransformSourceKey other)
		{
						goto __obf_state_246_default;
			__obf_state_246_default:
				if (category == other.category)
				{
					goto __obf_state_246_2;
				}
				goto IL_0065;
			__obf_state_246_2:
				if (slotId == other.slotId)
				{
					goto __obf_state_246_3;
				}
				goto IL_0065;
			__obf_state_246_3:
				return sourceId == other.sourceId;
			__obf_state_246_1:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0065:
				goto __obf_state_246_1;


		}

		public unsafe override bool Equals(object obj)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!(obj is StoryFlowTransformSourceKey)) ? 1 : 0);
					break;
				case 0:
				{
					StoryFlowTransformSourceKey storyFlowTransformSourceKey = (StoryFlowTransformSourceKey)obj;
					return ((StoryFlowTransformSourceKey*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Equals((storyFlowTransformSourceKey));
				}
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(category, slotId, sourceId);
		}
	}
}
