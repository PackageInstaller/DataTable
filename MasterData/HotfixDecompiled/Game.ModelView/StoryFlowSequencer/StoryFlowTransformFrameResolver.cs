namespace StoryFlowSequencer
{
	internal sealed class StoryFlowTransformFrameResolver
	{
		private readonly struct TransitionIntent(StoryFlowFrameSourceId sourceId, StoryFlowTransitionMode mode, float duration, AnimationCurve curve)
		{
			public readonly StoryFlowFrameSourceId sourceId = sourceId;

			public readonly StoryFlowTransitionMode mode = mode;

			public readonly float duration = duration;

			public readonly AnimationCurve curve = curve;
		}

		private readonly List<StoryFlowPlacementMotionBranch> _branchBuffer = new List<StoryFlowPlacementMotionBranch>();

		private StoryFlowPlacementMotionBranch[] _branchSnapshotBuffer;

		public unsafe StoryFlowTransformResolveResult Resolve(StoryFlowTransformResolveRequest request)
		{
			int num = 9;
			int num21 = default;
			int num20 = default;
			float num7 = default;
			float num38 = default;
			StoryFlowTransformState storyFlowTransformState = default;
			bool flag = default;
			StoryFlowTransformState storyFlowTransformState12 = default;
			StoryFlowTransformState storyFlowTransformState13 = default;
			float num39 = default;
			float num40 = default;
			int num41 = default;
			int num42 = default;
			int num4 = default;
			StoryFlowResolvedTransformFrame storyFlowResolvedTransformFrame3 = default;
			int num33 = default;
			int num23 = default;
			int num25 = default;
			float num27 = default;
			float num29 = default;
			StoryFlowTransformState storyFlowTransformState7 = default;
			StoryFlowTransformState storyFlowTransformState9 = default;
			int num31 = default;
			int num18 = default;
			StoryFlowTransformState storyFlowTransformState5 = default;
			StoryFlowTransformState storyFlowTransformState3 = default;
			float num16 = default;
			float num14 = default;
			int num12 = default;
			int num10 = default;
			int characterId = default;
			int submitOrder = default;
			float rootTime = default;
			float previousRootTime2 = default;
			StoryFlowTransformState targetState = default;
			StoryFlowTransformState sourceOriginState = default;
			int lifecyclePolicy = default;
			StoryFlowTransformSourceInfo sourceInfo = default;
			TransitionIntent transitionIntent = default;
			float num32 = default;
			int num19 = default;
			float num8 = default;
			StoryFlowResolvedTransformFrame storyFlowResolvedTransformFrame = default;
			StoryFlowPlacementMotionWarpFrame storyFlowPlacementMotionWarpFrame = default;
			while (true)
			{
				int num6;
				int num2;
				int num3;
				int num5;
				StoryFlowResolvedTransformFrame storyFlowResolvedTransformFrame4;
				StoryFlowPlacementMotionWarpFrame storyFlowPlacementMotionWarpFrame2;
				float rootTime2;
				int num43;
				int num44;
				float num45;
				float num46;
				StoryFlowTransformState storyFlowTransformState14;
				StoryFlowTransformState storyFlowTransformState15;
				StoryFlowTransformLifecyclePolicy lifecyclePolicy2;
				float previousRootTime;
				int num9;
				int num11;
				float num13;
				float num15;
				StoryFlowTransformState storyFlowTransformState2;
				StoryFlowTransformState storyFlowTransformState4;
				int num17;
				StoryFlowTransformSourceInfo sourceInfo2;
				switch (num)
				{
				case 21:
					num6 = 0;
					goto IL_04ba;
				case 33:
				{
					int num34 = num21;
					int num35 = num20;
					float num36 = num7;
					float num37 = num38;
					StoryFlowTransformState storyFlowTransformState10 = storyFlowTransformState;
					StoryFlowTransformState storyFlowTransformState11 = StoryFlowTransformFrameResolver.ResolveSourceOriginState((request), ((flag ? ((byte)1) : ((byte)0))) != 0);
					if (!request.hasMotionSubmission)
					{
						storyFlowTransformState12 = storyFlowTransformState11;
						storyFlowTransformState13 = storyFlowTransformState10;
						num39 = num37;
						num40 = num36;
						num41 = num35;
						num42 = num34;
						num = 4;
					}
					else
					{
						storyFlowTransformState12 = storyFlowTransformState11;
						storyFlowTransformState13 = storyFlowTransformState10;
						num39 = num37;
						num40 = num36;
						num41 = num35;
						num42 = num34;
						num = 20;
					}
					break;
				}
				case 24:
					num2 = 0;
					goto IL_04e4;
				case 3:
					num3 = num4;
					num5 = request.motionSubmitOrder;
					goto IL_050e;
				case 15:
					storyFlowResolvedTransformFrame4 = storyFlowResolvedTransformFrame3;
					storyFlowPlacementMotionWarpFrame2 = ((StoryFlowTransformFrameResolver)(this)).CreateWarpFrame((num7), (num38), (storyFlowTransformState));
					goto IL_05d4;
				case 13:
				{
					int num47 = num33;
					if (!request.hasMotionSubmission)
					{
						num4 = num47;
						num = 11;
					}
					else
					{
						num4 = num47;
						num = 3;
					}
					break;
				}
				case 6:
					num6 = 1;
					goto IL_04ba;
				case 1:
				{
					int num22 = num23;
					int num24 = num25;
					float num26 = num27;
					float num28 = num29;
					StoryFlowTransformState storyFlowTransformState6 = storyFlowTransformState7;
					StoryFlowTransformState storyFlowTransformState8 = storyFlowTransformState9;
					int num30 = num31;
					if (!request.hasMotionSubmission)
					{
						num18 = num30;
						storyFlowTransformState5 = storyFlowTransformState8;
						storyFlowTransformState3 = storyFlowTransformState6;
						num16 = num28;
						num14 = num26;
						num12 = num24;
						num10 = num22;
						num = 7;
					}
					else
					{
						num18 = num30;
						storyFlowTransformState5 = storyFlowTransformState8;
						storyFlowTransformState3 = storyFlowTransformState6;
						num16 = num28;
						num14 = num26;
						num12 = num24;
						num10 = num22;
						num = 25;
					}
					break;
				}
				case 31:
					num = (request.hasMotionSubmission ? 32 : 6);
					break;
				case 34:
					storyFlowResolvedTransformFrame4 = storyFlowResolvedTransformFrame3;
					storyFlowPlacementMotionWarpFrame2 = default;
					goto IL_05d4;
				case 35:
				{
					StoryFlowResolvedTransformFrame storyFlowResolvedTransformFrame2 = new StoryFlowResolvedTransformFrame(characterId, submitOrder, rootTime, previousRootTime2, targetState, sourceOriginState, (StoryFlowTransformLifecyclePolicy)lifecyclePolicy, sourceInfo, transitionIntent.sourceId, transitionIntent.mode, transitionIntent.duration, transitionIntent.curve);
					if (_branchBuffer.Count <= 0)
					{
						storyFlowResolvedTransformFrame3 = storyFlowResolvedTransformFrame2;
						num = 34;
					}
					else
					{
						storyFlowResolvedTransformFrame3 = storyFlowResolvedTransformFrame2;
						num = 15;
					}
					break;
				}
				case 10:
					num = ((!request.hasReference) ? 21 : 31);
					break;
				case 30:
					return StoryFlowTransformResolveResult.Invalid;
				case 17:
					num38 = num32;
					transitionIntent = StoryFlowTransformFrameResolver.ResolveTransitionIntent((request), ((flag ? ((byte)1) : ((byte)0))) != 0);
					num = ((!request.hasMotionSubmission) ? 24 : 16);
					break;
				case 8:
					rootTime2 = request.reference.rootTime;
					goto IL_04c8;
				case 11:
					num3 = num4;
					num5 = request.reference.submitOrder;
					goto IL_050e;
				case 20:
					num43 = num42;
					num44 = num41;
					num45 = num40;
					num46 = num39;
					storyFlowTransformState14 = storyFlowTransformState13;
					storyFlowTransformState15 = storyFlowTransformState12;
					lifecyclePolicy2 = request.motionSubmission.lifecyclePolicy;
					goto IL_054e;
				case 4:
					num43 = num42;
					num44 = num41;
					num45 = num40;
					num46 = num39;
					storyFlowTransformState14 = storyFlowTransformState13;
					storyFlowTransformState15 = storyFlowTransformState12;
					lifecyclePolicy2 = request.reference.lifecyclePolicy;
					goto IL_054e;
				case 29:
					num = (request.hasMotionSubmission ? 27 : 14);
					break;
				case 26:
					if (!storyFlowTransformState.isValid)
					{
						num = 29;
						break;
					}
					goto IL_024b;
				case 5:
					previousRootTime = request.motionSubmission.previousRootTime;
					goto IL_04d6;
				default:
					num = ((!((StoryFlowTransformResolveRequest*)((nint)(&request)))->hasAnyInput) ? 30 : 10);
					break;
				case 12:
					flag = (byte)num19 != 0;
					_branchBuffer.Clear();
					storyFlowTransformState = StoryFlowTransformState.Invalid;
					if (flag)
					{
						num = 22;
						break;
					}
					goto IL_02dc;
				case 0:
					storyFlowTransformState = StoryFlowPlacementMotionWarpResolver.BlendBranchFinals((IReadOnlyList<StoryFlowPlacementMotionBranch>)(_branchBuffer));
					goto IL_02dc;
				case 25:
					num9 = num10;
					num11 = num12;
					num13 = num14;
					num15 = num16;
					storyFlowTransformState2 = storyFlowTransformState3;
					storyFlowTransformState4 = storyFlowTransformState5;
					num17 = num18;
					sourceInfo2 = request.motionSubmission.sourceInfo;
					goto IL_059c;
				case 18:
					rootTime2 = request.motionSubmission.rootTime;
					goto IL_04c8;
				case 7:
					num9 = num10;
					num11 = num12;
					num13 = num14;
					num15 = num16;
					storyFlowTransformState2 = storyFlowTransformState3;
					storyFlowTransformState4 = storyFlowTransformState5;
					num17 = num18;
					sourceInfo2 = request.reference.sourceInfo;
					goto IL_059c;
				case 19:
					num7 = num8;
					num = ((!request.hasMotionSubmission) ? 28 : 5);
					break;
				case 32:
					num6 = ((request.motionSubmission.sourceInfo.category == (StoryFlowTransformSourceCategory)3) ? 1 : 0);
					goto IL_04ba;
				case 27:
					_branchBuffer.Clear();
					flag = (byte)(0) != 0;
					storyFlowTransformState = request.motionSubmission.targetState;
					goto IL_024b;
				case 2:
					num = (request.hasMotionSubmission ? 18 : 8);
					break;
				case 22:
					((StoryFlowTransformFrameResolver)(this)).BuildReferenceBranches((request));
					if (_branchBuffer.Count > 0)
					{
						num = 0;
						break;
					}
					goto IL_02dc;
				case 14:
					_branchBuffer.Clear();
					return StoryFlowTransformResolveResult.Invalid;
				case 28:
					previousRootTime = request.reference.previousRootTime;
					goto IL_04d6;
				case 16:
					num2 = request.motionSubmission.characterId;
					goto IL_04e4;
				case 23:
					{
						StoryFlowResolvedTransformFrame frame = storyFlowResolvedTransformFrame;
						StoryFlowPlacementMotionWarpFrame warpFrame = storyFlowPlacementMotionWarpFrame;
						return new StoryFlowTransformResolveResult(frame, warpFrame);
					}
					IL_05d4:
					storyFlowPlacementMotionWarpFrame = storyFlowPlacementMotionWarpFrame2;
					storyFlowResolvedTransformFrame = storyFlowResolvedTransformFrame4;
					num = 23;
					break;
					IL_059c:
					sourceInfo = sourceInfo2;
					lifecyclePolicy = num17;
					sourceOriginState = storyFlowTransformState4;
					targetState = storyFlowTransformState2;
					previousRootTime2 = num15;
					rootTime = num13;
					submitOrder = num11;
					characterId = num9;
					num = 35;
					break;
					IL_050e:
					num20 = num5;
					num21 = num3;
					num = 33;
					break;
					IL_02dc:
					num = 26;
					break;
					IL_04d6:
					num32 = previousRootTime;
					num = 17;
					break;
					IL_04e4:
					num33 = num2;
					num = 13;
					break;
					IL_024b:
					num = 2;
					break;
					IL_054e:
					num31 = (int)lifecyclePolicy2;
					storyFlowTransformState9 = storyFlowTransformState15;
					storyFlowTransformState7 = storyFlowTransformState14;
					num29 = num46;
					num27 = num45;
					num25 = num44;
					num23 = num43;
					num = 1;
					break;
					IL_04c8:
					num8 = rootTime2;
					num = 19;
					break;
					IL_04ba:
					num19 = num6;
					num = 12;
					break;
				}
			}
		}

		public static StoryFlowTransformState BlendPlacementAnchors(StoryFlowPlacementSubmission submission)
		{
			return StoryFlowTransformFrameResolver.BlendAnchors((submission.branchAnchors));
		}

		private unsafe static StoryFlowTransformState BlendAnchors(StoryFlowPlacementBranchAnchor[] anchors)
		{
			int num = 1;
			StoryFlowTransformStateWeightedBlend storyFlowTransformStateWeightedBlend = default;
			StoryFlowPlacementBranchAnchor storyFlowPlacementBranchAnchor = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return StoryFlowTransformState.Invalid;
				case 5:
					((StoryFlowTransformStateWeightedBlend*)((nint)(&storyFlowTransformStateWeightedBlend)))->Accumulate((storyFlowPlacementBranchAnchor.anchorState), (storyFlowPlacementBranchAnchor.weight));
					goto IL_006a;
				case 4:
					num = ((!((StoryFlowTransformStateWeightedBlend*)((nint)(&storyFlowTransformStateWeightedBlend)))->hasAnyContribution) ? 0 : 7);
					break;
				case 3:
					if (num2 < anchors.Length)
					{
						num = 6;
						break;
					}
					goto IL_00b7;
				case 8:
					num2 += 1;
					goto IL_00ac;
				case 6:
					storyFlowPlacementBranchAnchor = anchors[num2];
					if (storyFlowPlacementBranchAnchor.isValid)
					{
						num = 5;
						break;
					}
					goto IL_006a;
				case 2:
					num2 = 0;
					goto IL_00ac;
				default:
					storyFlowTransformStateWeightedBlend = StoryFlowTransformStateWeightedBlend.Create();
					if (anchors != null)
					{
						num = 2;
						break;
					}
					goto IL_00b7;
				case 7:
					{
						return ((StoryFlowTransformStateWeightedBlend*)((nint)(&storyFlowTransformStateWeightedBlend)))->Resolve();
					}
					IL_006a:
					num = 8;
					break;
					IL_00ac:
					num = 3;
					break;
					IL_00b7:
					num = 4;
					break;
				}
			}
		}

		private void BuildReferenceBranches(StoryFlowTransformResolveRequest request)
		{
			int num = 0;
			StoryFlowPlacementReferenceFrame reference = default;
			StoryFlowRootMotionDelta storyFlowRootMotionDelta2 = default;
			int num2 = default;
			StoryFlowRootMotionDelta storyFlowRootMotionDelta4 = default;
			StoryFlowPlacementBranchAnchor storyFlowPlacementBranchAnchor = default;
			while (true)
			{
				StoryFlowRootMotionDelta storyFlowRootMotionDelta;
				switch (num)
				{
				default:
					reference = request.reference;
					if (reference.anchors == null)
					{
						return;
					}
					num = 5;
					continue;
				case 5:
					storyFlowRootMotionDelta2 = StoryFlowRootMotionDelta.Identity((default));
					num2 = 0;
					goto IL_00c6;
				case 1:
				{
					StoryFlowRootMotionDelta storyFlowRootMotionDelta3 = storyFlowRootMotionDelta4;
					_branchBuffer.Add(StoryFlowPlacementMotionWarpResolver.BuildBranch((storyFlowPlacementBranchAnchor), (storyFlowRootMotionDelta3), (storyFlowPlacementBranchAnchor.weight)));
					goto IL_0072;
				}
				case 6:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00c6;
				case 3:
					storyFlowPlacementBranchAnchor = reference.anchors[num2];
					if (storyFlowPlacementBranchAnchor.isValid)
					{
						num = 4;
						continue;
					}
					goto IL_0072;
				case 4:
					if (!request.hasMotionSubmission)
					{
						storyFlowRootMotionDelta = storyFlowRootMotionDelta2;
						break;
					}
					num = 7;
					continue;
				case 7:
					storyFlowRootMotionDelta = StoryFlowTransformFrameResolver.ResolveBranchDelta((request.motionSubmission), (StoryFlowRootMotionDeltaProvider)(request.motionSubmission.rootMotionDeltaProvider), (storyFlowPlacementBranchAnchor), (reference.branchStartOverride));
					break;
				case 2:
					{
						if (num2 < reference.anchors.Length)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_0072:
					num = 6;
					continue;
					IL_00c6:
					num = 2;
					continue;
				}
				storyFlowRootMotionDelta4 = storyFlowRootMotionDelta;
				num = 1;
			}
		}

		private unsafe static StoryFlowRootMotionDelta ResolveBranchDelta(StoryFlowMotionSubmission submission, StoryFlowRootMotionDeltaProvider deltaProvider, StoryFlowPlacementBranchAnchor anchor, float branchStartOverride)
		{
			int num = 4;
			float num3 = default;
			float num4 = default;
			StoryFlowRootMotionDelta result = default;
			while (true)
			{
				float num2;
				switch (num)
				{
				default:
					num = (float.IsNaN(branchStartOverride) ? 0 : 5);
					break;
				case 5:
					num2 = Mathf.Max((1913848805), (branchStartOverride));
					goto IL_00ac;
				case 1:
					num3 = num4;
					if (deltaProvider != null)
					{
						num = 3;
						break;
					}
					goto IL_0083;
				case 3:
					if (((StoryFlowRootMotionDeltaProvider)(deltaProvider)).TryResolveRootMotionDelta((num3), (submission.rootTime), out *(StoryFlowRootMotionDelta*)((UIntPtr)(&result))))
					{
						return result;
					}
					goto IL_0083;
				case 0:
					num2 = Mathf.Max((1913848805), (anchor.rootTime - anchor.localTime));
					goto IL_00ac;
				case 2:
					{
						return StoryFlowRootMotionDeltaUtility.ComputeBranchLocalDelta((submission.originState), (submission.targetState), (submission.sourceInfo));
					}
					IL_00ac:
					num4 = num2;
					num = 1;
					break;
					IL_0083:
					num = 2;
					break;
				}
			}
		}

		private static StoryFlowTransformState ResolveSourceOriginState(StoryFlowTransformResolveRequest request, bool useReferenceFrame)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					return request.motionSubmission.originState;
				case 1:
					return StoryFlowTransformState.Invalid;
				case 2:
					return StoryFlowTransformFrameResolver.BlendAnchors((request.reference.anchors));
				}
				if (request.hasMotionSubmission)
				{
					num = 0;
				}
				else
				{
					num = (useReferenceFrame ? 2 : 1);
				}
			}
		}

		private static TransitionIntent ResolveTransitionIntent(StoryFlowTransformResolveRequest request, bool useReferenceFrame)
		{
			int num = 4;
			StoryFlowMotionSubmission motionSubmission = default;
			StoryFlowPlacementReferenceFrame reference = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId6 = default;
			int num12 = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId2 = default;
			int num4 = default;
			float num6 = default;
			bool flag = default;
			int num13 = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId4 = default;
			int num8 = default;
			float num10 = default;
			StoryFlowFrameSourceId sourceId = default;
			int mode = default;
			float duration = default;
			AnimationCurve curve = default;
			while (true)
			{
				StoryFlowFrameSourceId storyFlowFrameSourceId5;
				int num11;
				float transitionDuration;
				StoryFlowFrameSourceId storyFlowFrameSourceId;
				int num3;
				float num5;
				AnimationCurve transitionCurve;
				int num2;
				switch (num)
				{
				case 8:
					return new TransitionIntent(motionSubmission.sourceId, motionSubmission.transitionMode, motionSubmission.transitionDuration, motionSubmission.transitionCurve);
				case 2:
					reference = request.reference;
					num = ((!request.hasMotionSubmission) ? 10 : 5);
					break;
				case 10:
					return new TransitionIntent(reference.sourceId, reference.transitionMode, reference.transitionDuration, reference.transitionCurve);
				case 5:
					num = (((StoryFlowTransitionMode)((int)motionSubmission.transitionMode)).StartsNewTransition() ? 7 : 13);
					break;
				case 11:
					storyFlowFrameSourceId5 = storyFlowFrameSourceId6;
					num11 = num12;
					transitionDuration = reference.transitionDuration;
					goto IL_01cc;
				case 6:
					storyFlowFrameSourceId = storyFlowFrameSourceId2;
					num3 = num4;
					num5 = num6;
					transitionCurve = motionSubmission.transitionCurve;
					goto IL_01ff;
				case 0:
					storyFlowFrameSourceId5 = storyFlowFrameSourceId6;
					num11 = num12;
					transitionDuration = motionSubmission.transitionDuration;
					goto IL_01cc;
				default:
					motionSubmission = request.motionSubmission;
					num = (useReferenceFrame ? 2 : 8);
					break;
				case 3:
				{
					flag = (byte)num13 != 0;
					StoryFlowFrameSourceId sourceId2 = reference.sourceId;
					StoryFlowTransitionMode storyFlowTransitionMode = StoryFlowTransitionDecisionPolicy.SelectStrongerClaim((StoryFlowTransitionMode)((int)reference.transitionMode), (StoryFlowTransitionMode)((int)motionSubmission.transitionMode));
					if (!flag)
					{
						num12 = (int)storyFlowTransitionMode;
						storyFlowFrameSourceId6 = sourceId2;
						num = 11;
					}
					else
					{
						num12 = (int)storyFlowTransitionMode;
						storyFlowFrameSourceId6 = sourceId2;
						num = 0;
					}
					break;
				}
				case 13:
					num2 = 0;
					goto IL_01a1;
				case 9:
				{
					StoryFlowFrameSourceId storyFlowFrameSourceId3 = storyFlowFrameSourceId4;
					int num7 = num8;
					float num9 = num10;
					if (!flag)
					{
						num6 = num9;
						num4 = num7;
						storyFlowFrameSourceId2 = storyFlowFrameSourceId3;
						num = 12;
					}
					else
					{
						num6 = num9;
						num4 = num7;
						storyFlowFrameSourceId2 = storyFlowFrameSourceId3;
						num = 6;
					}
					break;
				}
				case 12:
					storyFlowFrameSourceId = storyFlowFrameSourceId2;
					num3 = num4;
					num5 = num6;
					transitionCurve = reference.transitionCurve;
					goto IL_01ff;
				case 7:
					num2 = (((((StoryFlowTransitionMode)((int)reference.transitionMode)).StartsNewTransition() ? 1 : 0) == 0) ? 1 : 0);
					goto IL_01a1;
				case 1:
					{
						return new TransitionIntent(sourceId, (StoryFlowTransitionMode)mode, duration, curve);
					}
					IL_01cc:
					num10 = transitionDuration;
					num8 = num11;
					storyFlowFrameSourceId4 = storyFlowFrameSourceId5;
					num = 9;
					break;
					IL_01a1:
					num13 = num2;
					num = 3;
					break;
					IL_01ff:
					curve = transitionCurve;
					duration = num5;
					mode = num3;
					sourceId = storyFlowFrameSourceId;
					num = 1;
					break;
				}
			}
		}

		private unsafe StoryFlowPlacementMotionWarpFrame CreateWarpFrame(float rootTime, float previousRootTime, StoryFlowTransformState finalState)
		{
			int num = 5;
			int slotId = default;
			StoryFlowPlacementMotionBranch[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					slotId = ((StoryFlowPlacementBranchAnchor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array[num2].placementAnchor)))->slotId;
					goto IL_0070;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0058;
				case 4:
					if (num2 >= array.Length)
					{
						goto IL_0070;
					}
					num = 2;
					break;
				default:
					slotId = ExprUtility.Multiply((-1691519837), (0));
					array = ((StoryFlowTransformFrameResolver)(this)).GetOrUpdateBranchSnapshotBuffer();
					num2 = 0;
					goto IL_0058;
				case 2:
					num = (array[num2].placementAnchor.isValid ? 0 : 1);
					break;
				case 3:
					{
						return new StoryFlowPlacementMotionWarpFrame(slotId, rootTime, previousRootTime, array, finalState);
					}
					IL_0058:
					num = 4;
					break;
					IL_0070:
					num = 3;
					break;
				}
			}
		}

		private StoryFlowPlacementMotionBranch[] GetOrUpdateBranchSnapshotBuffer()
		{
			int num = 1;
			int num2 = default;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					_branchSnapshotBuffer[num2] = _branchBuffer[num2];
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00ab;
				case 4:
					num = ((num2 >= count) ? 6 : 3);
					break;
				case 0:
					if (_branchSnapshotBuffer.Length != count)
					{
						goto IL_00da;
					}
					goto IL_00e5;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ab;
				default:
					count = _branchBuffer.Count;
					if (_branchSnapshotBuffer != null)
					{
						num = 0;
						break;
					}
					goto IL_00da;
				case 2:
					_branchSnapshotBuffer = new StoryFlowPlacementMotionBranch[count];
					goto IL_00e5;
				case 6:
					{
						return _branchSnapshotBuffer;
					}
					IL_00ab:
					num = 4;
					break;
					IL_00da:
					num = 2;
					break;
					IL_00e5:
					num = 5;
					break;
				}
			}
		}

		public void Clear()
		{
			_branchBuffer.Clear();
			_branchSnapshotBuffer = null;
		}
	}
}
