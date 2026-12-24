namespace StoryFlowSequencer
{
	internal static class StoryFlowRootMotionBoundaryPolicy
	{
		public unsafe static bool TryResolveTarget(IReadOnlyList<StoryFlowRootMotionClip> orderedClips, float rootTime, Func<StoryFlowRootMotionClip, StoryFlowRootMotionRuntimeState> runtimeStateResolver, out StoryFlowRootMotionBoundaryResult result)
		{
			int num = 8;
			StoryFlowTransformState storyFlowTransformState = default;
			StoryFlowRootMotionRuntimeState storyFlowRootMotionRuntimeState = default;
			StoryFlowRootMotionSample storyFlowRootMotionSample = default;
			StoryFlowRootMotionClip storyFlowRootMotionClip = default;
			StoryFlowRootMotionSample storyFlowRootMotionSample2 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					storyFlowTransformState = ((StoryFlowRootMotionRuntimeState)(storyFlowRootMotionRuntimeState)).ResolveSample((storyFlowRootMotionSample));
					((StoryFlowRootMotionRuntimeState)(storyFlowRootMotionRuntimeState)).CommitSample((storyFlowRootMotionSample), (storyFlowTransformState));
					num = (storyFlowTransformState.isValid ? 4 : 2);
					break;
				case 10:
					storyFlowRootMotionRuntimeState = runtimeStateResolver(storyFlowRootMotionClip);
					num = ((storyFlowRootMotionRuntimeState != null) ? 12 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					result = default;
					if (orderedClips != null)
					{
						num = 5;
						break;
					}
					goto IL_01d0;
				case 12:
					if (!((StoryFlowRootMotionRuntimeState)(storyFlowRootMotionRuntimeState)).hasAnchorSample)
					{
						num = 13;
						break;
					}
					goto IL_0124;
				case 2:
					return (byte)(0) != 0;
				case 6:
					((StoryFlowRootMotionRuntimeState)(storyFlowRootMotionRuntimeState)).SetAnchorSample((storyFlowRootMotionSample2));
					goto IL_0124;
				case 14:
					return (byte)(0) != 0;
				case 9:
					num = ((!StoryFlowRootMotionBoundaryPolicy.TrySelectBoundaryClip((IReadOnlyList<StoryFlowRootMotionClip>)(orderedClips), (rootTime), out *(StoryFlowRootMotionClip*)((UIntPtr)(&storyFlowRootMotionClip)), out *(float*)((UIntPtr)(&num2)))) ? 0 : 7);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					if (((StoryFlowRootMotionClip)(storyFlowRootMotionClip)).TrySampleRootMotionAnchor(out *(StoryFlowRootMotionSample*)((UIntPtr)(&storyFlowRootMotionSample2))))
					{
						num = 6;
						break;
					}
					goto IL_0124;
				case 7:
					num = ((!((StoryFlowRootMotionClip)(storyFlowRootMotionClip)).TrySampleRootMotion((num2), out *(StoryFlowRootMotionSample*)((UIntPtr)(&storyFlowRootMotionSample)))) ? 14 : 10);
					break;
				case 1:
					return (byte)(0) != 0;
				case 5:
					if (orderedClips.Count <= ExprUtility.Multiply((-1691519837), (0)) || runtimeStateResolver == null)
					{
						goto IL_01d0;
					}
					num = 9;
					break;
				case 4:
					{
						result = new StoryFlowRootMotionBoundaryResult(storyFlowRootMotionClip, num2, storyFlowRootMotionSample, storyFlowTransformState);
						return (byte)(1) != 0;
					}
					IL_0124:
					num = 11;
					break;
					IL_01d0:
					num = 3;
					break;
				}
			}
		}

		private static bool TrySelectBoundaryClip(IReadOnlyList<StoryFlowRootMotionClip> orderedClips, float rootTime, out StoryFlowRootMotionClip boundaryClip, out float boundaryLocalTime)
		{
			int num = 5;
			int num2 = default;
			StoryFlowRootMotionClip storyFlowRootMotionClip = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 >= 0) ? 2 : 1);
					break;
				case 0:
					num2 = orderedClips.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b0;
				case 7:
					boundaryClip = orderedClips[0];
					boundaryLocalTime = 1913848805;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 10:
					num = ((rootTime < ((Slate.ActionClip)(orderedClips[ExprUtility.Multiply((-1691519837), (0))])).startTime) ? 7 : 0);
					break;
				default:
					boundaryClip = null;
					boundaryLocalTime = 1913848805;
					if (orderedClips != null)
					{
						num = 4;
						break;
					}
					goto IL_0050;
				case 6:
					num2 -= 1;
					goto IL_00b0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					boundaryClip = storyFlowRootMotionClip;
					boundaryLocalTime = ((Slate.ActionClip)(storyFlowRootMotionClip)).length;
					return (byte)(1) != 0;
				case 2:
					storyFlowRootMotionClip = orderedClips[num2];
					num = ((rootTime >= ((Slate.ActionClip)(storyFlowRootMotionClip)).endTime) ? 9 : 6);
					break;
				case 4:
					if (orderedClips.Count > 0)
					{
						num = 10;
						break;
					}
					goto IL_0050;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_00b0:
					num = 3;
					break;
					IL_0050:
					num = 8;
					break;
				}
			}
		}
	}
}
