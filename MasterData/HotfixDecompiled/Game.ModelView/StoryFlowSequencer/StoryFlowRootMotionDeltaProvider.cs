namespace StoryFlowSequencer
{
	public sealed class StoryFlowRootMotionDeltaProvider
	{
		private readonly StoryFlowRootMotionClipSnapshot[] _clipSnapshots;

		private readonly List<StoryFlowRootMotionTimeClipContext> _contextBuffer;

		private readonly StoryFlowTransformSourceInfo _sourceInfo;

		public int clipCount => _clipSnapshots.Length;

		public StoryFlowRootMotionDeltaProvider(StoryFlowRootMotionClipSnapshot[] clipSnapshots, StoryFlowTransformSourceInfo sourceInfo)
		{
			int num = 1;
			StoryFlowRootMotionClipSnapshot[] clipSnapshots2 = default;
			StoryFlowRootMotionDeltaProvider storyFlowRootMotionDeltaProvider = default;
			while (true)
			{
				StoryFlowRootMotionDeltaProvider storyFlowRootMotionDeltaProvider2;
				StoryFlowRootMotionClipSnapshot[] array;
				switch (num)
				{
				default:
					_contextBuffer = new List<StoryFlowRootMotionTimeClipContext>();
					base..ctor();
					storyFlowRootMotionDeltaProvider2 = this;
					array = clipSnapshots;
					if (array == null)
					{
						clipSnapshots2 = array;
						storyFlowRootMotionDeltaProvider = storyFlowRootMotionDeltaProvider2;
						num = 0;
						break;
					}
					goto IL_0062;
				case 0:
					storyFlowRootMotionDeltaProvider2 = storyFlowRootMotionDeltaProvider;
					array = new StoryFlowRootMotionClipSnapshot[ExprUtility.Multiply((-1691519837), (0))];
					goto IL_0062;
				case 2:
					{
						storyFlowRootMotionDeltaProvider._clipSnapshots = clipSnapshots2;
						_sourceInfo = new StoryFlowTransformSourceInfo(sourceInfo.category, sourceInfo.displayName, null, sourceInfo.sourceKey, sourceInfo.runIdentity);
						return;
					}
					IL_0062:
					clipSnapshots2 = array;
					storyFlowRootMotionDeltaProvider = storyFlowRootMotionDeltaProvider2;
					num = 2;
					break;
				}
			}
		}

		public ref readonly StoryFlowRootMotionClipSnapshot GetClip(int index)
		{
			return ref _clipSnapshots[index];
		}

		public unsafe bool TryResolveRootMotionDelta(float fromRootTime, float toRootTime, out StoryFlowRootMotionDelta delta)
		{
			return StoryFlowRootMotionTimeSampler.TryResolveDelta((IReadOnlyList<StoryFlowRootMotionClipSnapshot>)(_clipSnapshots), (Mathf.Max((1913848805), (fromRootTime))), (Mathf.Max((1913848805), (toRootTime))), (_sourceInfo), (List<StoryFlowRootMotionTimeClipContext>)(_contextBuffer), out delta);
		}

		public unsafe bool IsEquivalentTo(StoryFlowRootMotionDeltaProvider other)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)(1) != 0;
				case 6:
					num = ((!((StoryFlowRootMotionClipSnapshot*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _clipSnapshots[num2])))->HasSameContent(in *(StoryFlowRootMotionClipSnapshot*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref other._clipSnapshots[num2])))) ? 4 : 3);
					break;
				case 9:
					if (_clipSnapshots.Length == other._clipSnapshots.Length)
					{
						num = 8;
						break;
					}
					goto IL_0069;
				case 7:
					return (byte)(0) != 0;
				case 12:
					if (!((StoryFlowTransformRunIdentity*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _sourceInfo.runIdentity)))->Equals((other._sourceInfo.runIdentity)))
					{
						goto IL_0069;
					}
					num = 2;
					break;
				case 8:
					if (_sourceInfo.category == other._sourceInfo.category)
					{
						num = 1;
						break;
					}
					goto IL_0069;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0071;
				case 1:
					if (((StoryFlowTransformSourceKey*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _sourceInfo.sourceKey)))->Equals((other._sourceInfo.sourceKey)))
					{
						num = 12;
						break;
					}
					goto IL_0069;
				case 10:
					num = ((num2 < _clipSnapshots.Length) ? 6 : 5);
					break;
				case 2:
					num2 = 0;
					goto IL_0071;
				default:
					if (this != other)
					{
						if (other != null)
						{
							num = 9;
							break;
						}
						goto IL_0069;
					}
					num = 11;
					break;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_0069:
					num = 7;
					break;
					IL_0071:
					num = 10;
					break;
				}
			}
		}
	}
}
