namespace StoryFlowSequencer
{
	public readonly struct StoryFlowFrameSourceId(int cutsceneScopeId, int producerId, int sourceIndex) : IEquatable<StoryFlowFrameSourceId>
	{
		public readonly int cutsceneScopeId = cutsceneScopeId;

		public readonly int producerId = producerId;

		public readonly int sourceIndex = sourceIndex;

		public bool isValid
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (uint)producerId > (uint)(0);
					case 0:
						return (byte)(0) != 0;
					}
					num = ((cutsceneScopeId == 0) ? 0 : 2);
				}
			}
		}

		public bool Equals(StoryFlowFrameSourceId other)
		{
						goto __obf_state_239_default;
			__obf_state_239_3:
				if (producerId == other.producerId)
				{
					goto __obf_state_239_0;
				}
				goto IL_001e;
			__obf_state_239_0:
				return sourceIndex == other.sourceIndex;
			__obf_state_239_default:
				if (cutsceneScopeId == other.cutsceneScopeId)
				{
					goto __obf_state_239_3;
				}
				goto IL_001e;
			__obf_state_239_2:
				{
					return (byte)(0) != 0;
				}
			IL_001e:
				goto __obf_state_239_2;


		}

		public unsafe override bool Equals(object obj)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					StoryFlowFrameSourceId storyFlowFrameSourceId = (StoryFlowFrameSourceId)obj;
					return ((StoryFlowFrameSourceId*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Equals((storyFlowFrameSourceId));
				}
				default:
					num = ((obj is StoryFlowFrameSourceId) ? 1 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(cutsceneScopeId, producerId, sourceIndex);
		}

		public unsafe static bool operator ==(StoryFlowFrameSourceId left, StoryFlowFrameSourceId right)
		{
			return ((StoryFlowFrameSourceId*)((nint)(&left)))->Equals((right));
		}

		public unsafe static bool operator !=(StoryFlowFrameSourceId left, StoryFlowFrameSourceId right)
		{
			return (((StoryFlowFrameSourceId*)((nint)(&left)))->Equals((right)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
		}

		public override string ToString()
		{
			return StoryFlowSequencer.StoryFlowStringUtility.Concat((cutsceneScopeId), (string)(":"), (producerId), (string)(":"), (sourceIndex));
		}
	}
}
