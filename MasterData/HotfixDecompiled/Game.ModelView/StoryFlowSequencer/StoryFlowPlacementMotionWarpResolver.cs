namespace StoryFlowSequencer
{
	internal static class StoryFlowPlacementMotionWarpResolver
	{
		public unsafe static StoryFlowTransformState ComposeBranchFinal(StoryFlowTransformState branchAnchor, StoryFlowRootMotionDelta delta)
		{
			int num = 7;
			Quaternion quaternion3 = default;
			Quaternion rotation = default;
			Quaternion quaternion = default;
			Vector3 vector = default;
			int num5 = default;
			int num9 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num7;
				Quaternion quaternion2;
				int num4;
				int num6;
				switch (num)
				{
				case 4:
					num = ((!branchAnchor.hasPosition) ? 14 : 3);
					break;
				case 13:
				{
					Quaternion quaternion4 = (quaternion3) * (delta.deltaRotation);
					rotation = ((Quaternion*)((nint)(&quaternion4)))->normalized;
					goto IL_00a0;
				}
				default:
					num = (branchAnchor.isValid ? 15 : 11);
					break;
				case 11:
					return StoryFlowTransformState.Invalid;
				case 3:
					num7 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01ed;
				case 10:
					quaternion2 = Quaternion.identity;
					goto IL_01df;
				case 5:
					quaternion3 = quaternion;
					vector = branchAnchor.position;
					if (delta.hasPosition)
					{
						num = 1;
						break;
					}
					goto IL_01b7;
				case 6:
					rotation = quaternion3;
					if (delta.hasRotation)
					{
						num = 13;
						break;
					}
					goto IL_00a0;
				case 1:
					vector = (vector) + ((quaternion3) * (delta.deltaPosition));
					goto IL_01b7;
				case 9:
					num4 = num5;
					num6 = (delta.hasRotation ? 1 : 0);
					goto IL_0217;
				case 12:
					if (branchAnchor.hasRotation)
					{
						quaternion2 = branchAnchor.rotation;
						goto IL_01df;
					}
					num = 10;
					break;
				case 14:
					num7 = (delta.hasPosition ? 1 : 0);
					goto IL_01ed;
				case 8:
				{
					int num8 = num9;
					if (!branchAnchor.hasRotation)
					{
						num5 = num8;
						num = 9;
					}
					else
					{
						num5 = num8;
						num = 2;
					}
					break;
				}
				case 15:
					if (!delta.isValid)
					{
						return branchAnchor;
					}
					num = 12;
					break;
				case 2:
					num4 = num5;
					num6 = 1;
					goto IL_0217;
				case 0:
					{
						int hasPosition = num2;
						bool hasRotation = (byte)num3 != 0;
						return new StoryFlowTransformState((byte)hasPosition != 0, vector, hasRotation, rotation);
					}
					IL_01df:
					quaternion = quaternion2;
					num = 5;
					break;
					IL_01ed:
					num9 = num7;
					num = 8;
					break;
					IL_00a0:
					num = 4;
					break;
					IL_0217:
					num3 = num6;
					num2 = num4;
					num = 0;
					break;
					IL_01b7:
					num = 6;
					break;
				}
			}
		}

		public unsafe static StoryFlowTransformState BlendBranchFinals(IReadOnlyList<StoryFlowPlacementMotionBranch> branches)
		{
			int num;
			if (branches != null)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00d0;
			IL_00d0:
			num = 3;
			goto IL_000b;
			IL_000b:
			StoryFlowPlacementMotionBranch storyFlowPlacementMotionBranch = default;
			int num2 = default;
			StoryFlowTransformStateWeightedBlend storyFlowTransformStateWeightedBlend = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return StoryFlowTransformState.Invalid;
				case 0:
					storyFlowPlacementMotionBranch = branches[num2];
					if (storyFlowPlacementMotionBranch.isValid)
					{
						num = 5;
						continue;
					}
					goto IL_006e;
				case 2:
					num = ((num2 >= branches.Count) ? 9 : 0);
					continue;
				case 11:
					return branches[0].finalState;
				case 5:
					((StoryFlowTransformStateWeightedBlend*)((nint)(&storyFlowTransformStateWeightedBlend)))->Accumulate((storyFlowPlacementMotionBranch.finalState), (storyFlowPlacementMotionBranch.weight));
					goto IL_006e;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_008b;
				case 7:
					return StoryFlowTransformState.Invalid;
				case 6:
					storyFlowTransformStateWeightedBlend = StoryFlowTransformStateWeightedBlend.Create();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008b;
				case 9:
					num = ((!((StoryFlowTransformStateWeightedBlend*)((nint)(&storyFlowTransformStateWeightedBlend)))->hasAnyContribution) ? 7 : 4);
					continue;
				case 10:
					num = ((branches.Count != (1)) ? 6 : 11);
					continue;
				case 4:
					{
						return ((StoryFlowTransformStateWeightedBlend*)((nint)(&storyFlowTransformStateWeightedBlend)))->Resolve();
					}
					IL_006e:
					num = 8;
					continue;
					IL_008b:
					num = 2;
					continue;
				}
				if (branches.Count != 0)
				{
					num = 10;
					continue;
				}
				break;
			}
			goto IL_00d0;
		}

		public static StoryFlowPlacementMotionBranch BuildBranch(StoryFlowPlacementBranchAnchor anchor, StoryFlowRootMotionDelta delta, float weight)
		{
			StoryFlowTransformState finalState = StoryFlowPlacementMotionWarpResolver.ComposeBranchFinal((anchor.anchorState), (delta));
			return new StoryFlowPlacementMotionBranch(anchor, delta, finalState, weight);
		}
	}
}
