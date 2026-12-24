namespace StoryFlowSequencer
{
	internal static class StoryFlowTransformFrameAssembler
	{
		internal enum ReferenceLayer
		{
			None,
			PlacementClip,
			RootMotionStart,
			PlacementFallback
		}

		internal readonly struct ReferenceSelection(StoryFlowPlacementReferenceFrame frame, ReferenceLayer layer, bool hasRealPlacementReference, float epochRootTime)
		{
			public readonly StoryFlowPlacementReferenceFrame frame = frame;

			public readonly ReferenceLayer layer = layer;

			public readonly bool hasRealPlacementReference = hasRealPlacementReference;

			public readonly float epochRootTime = epochRootTime;
		}

		internal unsafe static ReferenceSelection SelectReference(bool hasPlacementWinner, StoryFlowPlacementContext.StoredPlacementSubmission placementWinner, StoryFlowRootMotionStartPlacement rootMotionStartPlacement, float currentEpochRootTime, bool hadRealPlacementReference, StoryFlowPlacementBranchAnchor[] anchorBuffer)
		{
			int num = 3;
			StoryFlowPlacementSubmission submission = default;
			bool flag2 = default;
			int num6 = default;
			float num2 = default;
			bool flag = default;
			int num4 = default;
			while (true)
			{
				int num3;
				int num5;
				switch (num)
				{
				case 2:
					if (anchorBuffer.Length != 0)
					{
						num = 0;
						break;
					}
					goto IL_0205;
				case 9:
					num3 = (submission.hasRealClipCoverage ? 1 : 0);
					goto IL_026c;
				case 12:
					flag2 = (byte)num6 != 0;
					num2 = currentEpochRootTime;
					if (flag2)
					{
						if (hadRealPlacementReference)
						{
							num = 5;
							break;
						}
					}
					else
					{
						num2 = -1957450635;
					}
					goto IL_0153;
				default:
					submission = placementWinner.submission;
					num = (hasPlacementWinner ? 9 : 8);
					break;
				case 10:
					return new ReferenceSelection(StoryFlowTransformFrameAssembler.FromPlacementSubmission((submission), (placementWinner.submitOrder)), (ReferenceLayer)ExprUtility.Xor((-2097817526), (-2097817525)), (byte)(1) != 0, num2);
				case 13:
					num5 = (((flag ? 1 : 0) == 0) ? 1 : 0);
					goto IL_027a;
				case 6:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_027a;
				case 7:
					flag = (byte)num4 != 0;
					num = (((StoryFlowRootMotionStartPlacement*)((nint)(&rootMotionStartPlacement)))->isValid ? 13 : 6);
					break;
				case 11:
					return new ReferenceSelection(new StoryFlowPlacementReferenceFrame(anchorBuffer, rootMotionStartPlacement.sourceId, rootMotionStartPlacement.sourceInfo, rootMotionStartPlacement.transitionMode, rootMotionStartPlacement.transitionDuration, rootMotionStartPlacement.transitionCurve, rootMotionStartPlacement.lifecyclePolicy, 0, rootMotionStartPlacement.rootTime, rootMotionStartPlacement.previousRootTime, num2), (ReferenceLayer)2, (byte)(0) != 0, num2);
				case 5:
					num2 = rootMotionStartPlacement.rootTime;
					goto IL_0153;
				case 4:
					return new ReferenceSelection(StoryFlowTransformFrameAssembler.FromPlacementSubmission((submission), (placementWinner.submitOrder)), (ReferenceLayer)3, (byte)(0) != 0, num2);
				case 8:
					num3 = 0;
					goto IL_026c;
				case 0:
					anchorBuffer[0] = rootMotionStartPlacement.anchor;
					goto IL_0205;
				case 1:
					{
						return new ReferenceSelection(default, (ReferenceLayer)ExprUtility.Multiply((-1691519837), (0)), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, num2);
					}
					IL_026c:
					num4 = num3;
					num = 7;
					break;
					IL_0205:
					num = 11;
					break;
					IL_027a:
					num6 = num5;
					num = 12;
					break;
					IL_0153:
					if (!flag)
					{
						if (flag2)
						{
							if (anchorBuffer != null)
							{
								num = 2;
								break;
							}
							goto IL_0205;
						}
						num = (hasPlacementWinner ? 4 : 1);
						break;
					}
					num = 10;
					break;
				}
			}
		}

		internal static StoryFlowPlacementReferenceFrame FromPlacementSubmission(StoryFlowPlacementSubmission submission, int submitOrder)
		{
			return new StoryFlowPlacementReferenceFrame(submission.branchAnchors, submission.sourceId, submission.sourceInfo, submission.transitionMode, submission.transitionDuration, submission.transitionCurve, submission.lifecyclePolicy, submitOrder, submission.rootTime, submission.previousRootTime, -1957450635);
		}

		internal static bool IsResolveInputComplete(bool hasMotionSubmission, bool hasPlacementSubmission, bool hasRootMotionStartPlacement, StoryFlowResolvedTransformFrame previousFrame, StoryFlowPlacementMotionWarpFrame previousWarpFrame)
		{
						goto __obf_state_121_default;
			__obf_state_121_0:
				return (byte)(0) != 0;
			__obf_state_121_5:
				return (byte)(0) != 0;
			__obf_state_121_1:
				if (previousFrame.sourceInfo.category == (StoryFlowTransformSourceCategory)3)
				{
					goto __obf_state_121_0;
				}
				goto IL_004a;
			__obf_state_121_default:
				if (previousFrame.isValid)
				{
					if (!hasMotionSubmission)
					{
						goto __obf_state_121_1;
					}
					goto IL_004a;
				}
				goto __obf_state_121_2;
			__obf_state_121_3:
				if (previousWarpFrame.isValid)
				{
					goto __obf_state_121_5;
				}
				goto IL_0057;
			__obf_state_121_2:
				return (byte)(1) != 0;
			__obf_state_121_6:
				{
					return (byte)(1) != 0;
				}
			IL_0057:
				goto __obf_state_121_6;
			IL_004a:
				if (!hasPlacementSubmission && !hasRootMotionStartPlacement)
				{
					goto __obf_state_121_3;
				}
				goto IL_0057;


		}
	}
}
