namespace StoryFlowSequencer
{
	public readonly struct StoryFlowRealtimeLoopContinuityKey(StoryFlowAnimationLayerType layerType, AnimationClip clip, float loopStartTime, float loopDuration, float sourceLength) : IEquatable<StoryFlowRealtimeLoopContinuityKey>
	{
		private readonly StoryFlowAnimationLayerType _layerType = layerType;

		private readonly AnimationClip _clip = clip;

		private readonly int _quantizedLoopStartTime = StoryFlowQuantizeUtility.ToThousandths((loopStartTime));

		private readonly int _quantizedLoopDuration = StoryFlowQuantizeUtility.ToThousandths((loopDuration));

		private readonly int _quantizedSourceLength = StoryFlowQuantizeUtility.ToThousandths((sourceLength));

		public bool Equals(StoryFlowRealtimeLoopContinuityKey other)
		{
						goto __obf_state_206_default;
			__obf_state_206_default:
				if (_layerType == other._layerType)
				{
					goto __obf_state_206_0;
				}
				goto IL_00a7;
			__obf_state_206_1:
				if (_quantizedLoopStartTime == other._quantizedLoopStartTime)
				{
					goto __obf_state_206_2;
				}
				goto IL_00a7;
			__obf_state_206_0:
				if ((UnityEngine.Object)(_clip) == (UnityEngine.Object)(other._clip))
				{
					goto __obf_state_206_1;
				}
				goto IL_00a7;
			__obf_state_206_2:
				if (_quantizedLoopDuration == other._quantizedLoopDuration)
				{
					goto __obf_state_206_5;
				}
				goto IL_00a7;
			__obf_state_206_5:
				return _quantizedSourceLength == other._quantizedSourceLength;
			__obf_state_206_3:
				{
					return (byte)(0) != 0;
				}
			IL_00a7:
				goto __obf_state_206_3;


		}

		public unsafe override bool Equals(object obj)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					StoryFlowRealtimeLoopContinuityKey storyFlowRealtimeLoopContinuityKey = (StoryFlowRealtimeLoopContinuityKey)obj;
					return ((StoryFlowRealtimeLoopContinuityKey*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Equals((storyFlowRealtimeLoopContinuityKey));
				}
				default:
					num = ((obj is StoryFlowRealtimeLoopContinuityKey) ? 0 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override int GetHashCode()
		{
			int num = 3;
			int num3 = default;
			int value = default;
			int value2 = default;
			while (true)
			{
				int num2;
				int num4;
				switch (num)
				{
				case 1:
					num2 = num3;
					num4 = ((UnityEngine.Object)(_clip)).GetInstanceID();
					goto IL_0074;
				case 2:
					num2 = num3;
					num4 = 0;
					goto IL_0074;
				case 0:
					{
						return HashCode.Combine((StoryFlowAnimationLayerType)value, value2, _quantizedLoopStartTime, _quantizedLoopDuration, _quantizedSourceLength);
					}
					IL_0074:
					value2 = num4;
					value = num2;
					num = 0;
					continue;
				}
				StoryFlowAnimationLayerType layerType = _layerType;
				if (!(UnityEngine.Object)(_clip) != (UnityEngine.Object)(null))
				{
					num3 = (int)layerType;
					num = 2;
				}
				else
				{
					num3 = (int)layerType;
					num = 1;
				}
			}
		}

		public unsafe static bool operator ==(StoryFlowRealtimeLoopContinuityKey left, StoryFlowRealtimeLoopContinuityKey right)
		{
			return ((StoryFlowRealtimeLoopContinuityKey*)((nint)(&left)))->Equals((right));
		}

		public unsafe static bool operator !=(StoryFlowRealtimeLoopContinuityKey left, StoryFlowRealtimeLoopContinuityKey right)
		{
			return (((StoryFlowRealtimeLoopContinuityKey*)((nint)(&left)))->Equals((right)) ? 1 : 0) == 0;
		}

		public override string ToString()
		{
			int num = 3;
			object obj5 = default;
			object obj7 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			while (true)
			{
				object obj4;
				object obj6;
				string text;
				switch (num)
				{
				case 1:
					obj4 = obj5;
					obj6 = obj7;
					text = ((UnityEngine.Object)(_clip)).name;
					goto IL_0082;
				case 2:
					obj4 = obj5;
					obj6 = obj7;
					text = "<无资源>";
					goto IL_0082;
				case 0:
					{
						return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(obj), (string)(obj2), (string)(obj3), (string)("["), (_quantizedLoopStartTime), (string)("+"), (_quantizedLoopDuration), (string)("/"), (_quantizedSourceLength), (string)("ms]"));
					}
					IL_0082:
					obj3 = text;
					obj2 = obj6;
					obj = obj4;
					num = 0;
					continue;
				}
				string text2 = _layerType.ToString();
				if (!(UnityEngine.Object)(_clip) != (UnityEngine.Object)(null))
				{
					obj7 = "@";
					obj5 = text2;
					num = 2;
				}
				else
				{
					obj7 = "@";
					obj5 = text2;
					num = 1;
				}
			}
		}
	}
}
