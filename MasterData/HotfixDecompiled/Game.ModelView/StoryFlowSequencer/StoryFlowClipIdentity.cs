namespace StoryFlowSequencer
{
	public readonly struct StoryFlowClipIdentity : IEquatable<StoryFlowClipIdentity>, IStoryFlowClipIdentified
	{
		public readonly int cutsceneScopeId;

		public readonly int producerId;

		public readonly int clipId;

		public StoryFlowClipIdentity clipIdentity => this;

		public bool isValid
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (uint)producerId > (uint)(0);
					case 2:
						return (byte)(0) != 0;
					}
					num = ((cutsceneScopeId != 0) ? 1 : 2);
				}
			}
		}

		public StoryFlowClipIdentity(int cutsceneScopeId, int producerId, int clipId)
		{
			this.cutsceneScopeId = cutsceneScopeId;
			this.producerId = producerId;
			this.clipId = clipId;
		}

		public static StoryFlowClipIdentity CreateRuntimeSentinel(int sentinelId)
		{
			return new StoryFlowClipIdentity(1, sentinelId, 0);
		}

		public bool Equals(StoryFlowClipIdentity other)
		{
						goto __obf_state_238_default;
			__obf_state_238_default:
				if (cutsceneScopeId == other.cutsceneScopeId)
				{
					goto __obf_state_238_1;
				}
				goto IL_0026;
			__obf_state_238_1:
				if (producerId == other.producerId)
				{
					goto __obf_state_238_3;
				}
				goto IL_0026;
			__obf_state_238_3:
				return clipId == other.clipId;
			__obf_state_238_2:
				{
					return (byte)(0) != 0;
				}
			IL_0026:
				goto __obf_state_238_2;


		}

		public unsafe override bool Equals(object obj)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					StoryFlowClipIdentity storyFlowClipIdentity = (StoryFlowClipIdentity)obj;
					return ((StoryFlowClipIdentity*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Equals((storyFlowClipIdentity));
				}
				default:
					num = ((!(obj is StoryFlowClipIdentity)) ? 0 : 2);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(cutsceneScopeId, producerId, clipId);
		}

		public unsafe static bool operator ==(StoryFlowClipIdentity left, StoryFlowClipIdentity right)
		{
			return ((StoryFlowClipIdentity*)((nint)(&left)))->Equals((right));
		}

		public unsafe static bool operator !=(StoryFlowClipIdentity left, StoryFlowClipIdentity right)
		{
			return (((StoryFlowClipIdentity*)((nint)(&left)))->Equals((right)) ? 1 : 0) == 0;
		}
	}
}
