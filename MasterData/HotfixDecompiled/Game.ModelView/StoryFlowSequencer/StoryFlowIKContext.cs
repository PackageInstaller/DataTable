namespace StoryFlowSequencer
{
	internal sealed class StoryFlowIKContext : StoryFlowDepartmentContextBase<StoryFlowIKSubmission, StoryFlowIKContext.StoredIKSubmission>
	{
		internal readonly struct StoredIKSubmission(object owner, StoryFlowIKSubmission submission, int submitOrder)
		{
			public readonly object owner = owner;

			public readonly StoryFlowIKSubmission submission = submission;

			public readonly int submitOrder = submitOrder;
		}

		private enum OwnerReleaseFadeOutState
		{
			None,
			Pending,
			Active
		}

		private readonly GameObject _actor;

		private readonly IStoryFlowIKBackend _backend;

		private readonly StoryFlowIKFrameResolver _frameResolver = new StoryFlowIKFrameResolver();

		private readonly List<StoryFlowDepartmentPendingCommit<StoryFlowIKSubmission>> _pendingCommitBuffer = new List<StoryFlowDepartmentPendingCommit<StoryFlowIKSubmission>>();

		private StoryFlowResolvedIKFrame _resolvedFrame = StoryFlowResolvedIKFrame.Empty;

		private readonly List<StoryFlowIKSubmission> _resolvedSubmissions = new List<StoryFlowIKSubmission>();

		private readonly List<StoredIKSubmission> _orderedStoredBuffer = new List<StoredIKSubmission>();

		private readonly Dictionary<string, Transform> _bonePathCache = new Dictionary<string, Transform>();

		private readonly StoryFlowIKLayerTransition _sitTransition = new StoryFlowIKLayerTransition("IK.SitHeight");

		private readonly StoryFlowIKLayerTransition _handTransition = new StoryFlowIKLayerTransition("IK.HandCorrection");

		private readonly StoryFlowIKLayerTransition _fullBodyTransition = new StoryFlowIKLayerTransition("IK.FullBody");

		private readonly StoryFlowIKAdditiveTransition _additiveTransition = new StoryFlowIKAdditiveTransition();

		private StoryFlowHandCorrectionParams _lastHandParams;

		private StoryFlowFullBodyIKParams _lastFullBodyParams;

		private StoryFlowResolvedFullBodyIK _lastFullBodyResolved;

		private bool _persistedSitUseFootPin;

		private bool _persistedSitUseFootPinWhenBodyUp;

		private OwnerReleaseFadeOutState _ownerReleaseFadeOut;

		private const float OwnerReleaseFadeOutDuration = 0.3f;

		public bool hasActiveLayerOutput
		{
			get
			{
								goto __obf_state_98_default;
				__obf_state_98_0:
					if (!_resolvedFrame.hasFullBody)
					{
						goto __obf_state_98_4;
					}
					goto IL_007b;
				__obf_state_98_4:
					return _resolvedFrame.hasAdditive;
				__obf_state_98_default:
					if (!_resolvedFrame.hasSitHeight)
					{
						goto __obf_state_98_1;
					}
					goto IL_007b;
				__obf_state_98_1:
					if (!_resolvedFrame.hasHandCorrection)
					{
						goto __obf_state_98_0;
					}
					goto IL_007b;
				__obf_state_98_2:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				IL_007b:
					goto __obf_state_98_2;


			}
		}

		public StoryFlowIKContext(GameObject actor, IStoryFlowIKBackend backend)
		{
			_actor = actor;
			_backend = backend;
		}

		public unsafe void Destroy()
		{
			IStoryFlowIKBackend backend = _backend;
			StoryFlowResolvedIKFrame storyFlowResolvedIKFrame = StoryFlowResolvedIKFrame.Empty;
			((IStoryFlowIKBackend)(backend)).ApplyAndSolve(in *(StoryFlowResolvedIKFrame*)((UIntPtr)(&storyFlowResolvedIKFrame)));
		}

		public void SubmitIK(in StoryFlowIKSubmission submission, object owner)
		{
			((StoryFlowDepartmentContextBase<StoryFlowIKSubmission, StoryFlowIKContext.StoredIKSubmission>)(this)).Submit((submission), (owner));
		}

		public unsafe void CommitPendingFrame()
		{
			int num = 3;
			int num2 = default;
			StoryFlowIKFrameResolver.LayerWinner layerWinner = default;
			StoryFlowIKFrameResolver.LayerWinner layerWinner2 = default;
			StoryFlowIKFrameResolver.LayerWinner layerWinner3 = default;
			StoryFlowIKFrameResolver.LayerWinner layerWinner4 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!((StoryFlowDepartmentContextBase<StoryFlowIKSubmission, StoryFlowIKContext.StoredIKSubmission>)(this)).CollectPendingCommits((List<StoryFlowDepartmentPendingCommit<StoryFlowIKSubmission>>)(_pendingCommitBuffer)))
					{
						return;
					}
					num = 2;
					break;
				default:
					if (_ownerReleaseFadeOut == (OwnerReleaseFadeOutState)(1))
					{
						num = 1;
						break;
					}
					goto IL_00f8;
				case 6:
					num = ((num2 >= _orderedStoredBuffer.Count) ? 0 : 5);
					break;
				case 2:
					((StoryFlowDepartmentContextBase<StoryFlowIKSubmission, StoryFlowIKContext.StoredIKSubmission>)(this)).CollectOrderedSubmissions((List<StoryFlowIKContext.StoredIKSubmission>)(_orderedStoredBuffer));
					_resolvedSubmissions.Clear();
					num2 = 0;
					goto IL_0104;
				case 5:
					_resolvedSubmissions.Add(_orderedStoredBuffer[num2].submission);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0104;
				case 1:
					((StoryFlowIKContext)(this)).SubmitOwnerReleaseFadeOut();
					goto IL_00f8;
				case 0:
					{
						((StoryFlowIKFrameResolver)(_frameResolver)).Resolve((IReadOnlyList<StoryFlowIKSubmission>)(_resolvedSubmissions), out *(StoryFlowIKFrameResolver.LayerWinner*)((UIntPtr)(&layerWinner)), out *(StoryFlowIKFrameResolver.LayerWinner*)((UIntPtr)(&layerWinner2)), out *(StoryFlowIKFrameResolver.LayerWinner*)((UIntPtr)(&layerWinner3)), out *(StoryFlowIKFrameResolver.LayerWinner*)((UIntPtr)(&layerWinner4)));
						((StoryFlowIKContext)(this)).SetupSitTransition(((layerWinner.hasWinner ? ((byte)1) : ((byte)0))) != 0, in *(StoryFlowIKSubmission*)((UIntPtr)(&layerWinner.submission)));
						((StoryFlowIKContext)(this)).SetupHandTransition(((layerWinner2.hasWinner ? ((byte)1) : ((byte)0))) != 0, in *(StoryFlowIKSubmission*)((UIntPtr)(&layerWinner2.submission)));
						((StoryFlowIKContext)(this)).SetupFullBodyTransition(((layerWinner3.hasWinner ? ((byte)1) : ((byte)0))) != 0, in *(StoryFlowIKSubmission*)((UIntPtr)(&layerWinner3.submission)));
						((StoryFlowIKContext)(this)).SetupAdditiveTransition(((layerWinner4.hasWinner ? ((byte)1) : ((byte)0))) != 0, in *(StoryFlowIKSubmission*)((UIntPtr)(&layerWinner4.submission)));
						bool hasSitHeight = StoryFlowIKContext.HasLayerOutput(((layerWinner.hasWinner ? ((byte)1) : ((byte)0))) != 0, in *(StoryFlowIKSubmission*)((UIntPtr)(&layerWinner.submission)), ((((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(_sitTransition)).isTransitioning ? ((byte)1) : ((byte)0))) != 0);
						bool hasHandCorrection = StoryFlowIKContext.HasLayerOutput(((layerWinner2.hasWinner ? ((byte)1) : ((byte)0))) != 0, in *(StoryFlowIKSubmission*)((UIntPtr)(&layerWinner2.submission)), ((((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(_handTransition)).isTransitioning ? ((byte)1) : ((byte)0))) != 0);
						bool hasFullBody = StoryFlowIKContext.HasLayerOutput(((layerWinner3.hasWinner ? ((byte)1) : ((byte)0))) != 0, in *(StoryFlowIKSubmission*)((UIntPtr)(&layerWinner3.submission)), ((((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(_fullBodyTransition)).isTransitioning ? ((byte)1) : ((byte)0))) != 0);
						bool hasAdditive = StoryFlowIKContext.HasLayerOutput(((layerWinner4.hasWinner ? ((byte)1) : ((byte)0))) != 0, in *(StoryFlowIKSubmission*)((UIntPtr)(&layerWinner4.submission)), ((((StoryFlowTransitionPipeline<StoryFlowIKAdditiveTransitionTarget>)(_additiveTransition)).isTransitioning ? ((byte)1) : ((byte)0))) != 0);
						_resolvedFrame = new StoryFlowResolvedIKFrame(hasSitHeight, ((StoryFlowIKContext)(this)).BuildSitOutputParams(), ((StoryFlowIKContext)(this)).BuildSitPinWeight(), hasHandCorrection, _lastHandParams, ((StoryFlowIKContext)(this)).BuildHandWeight(), hasFullBody, _lastFullBodyResolved, ((StoryFlowIKContext)(this)).BuildFullBodyWeight(), hasAdditive, ((StoryFlowIKAdditiveTransition)(_additiveTransition)).strength, ((StoryFlowIKAdditiveTransition)(_additiveTransition)).offsets);
						return;
					}
					IL_0104:
					num = 6;
					break;
					IL_00f8:
					num = 4;
					break;
				}
			}
		}

		public unsafe void RefreshIKFrame()
		{
						goto __obf_state_99_default;
			__obf_state_99_3:
				((StoryFlowIKContext)(this)).AdvanceLayers();
				goto IL_0064;
			__obf_state_99_4:
				if (((IStoryFlowIKBackend)(_backend)).IsReady)
				{
					goto __obf_state_99_2;
				}
				return;
			__obf_state_99_default:
				if (_backend != null)
				{
					goto __obf_state_99_4;
				}
				return;
			__obf_state_99_2:
				if (!((StoryFlowIKContext)(this)).ShouldFreezeOwnerReleaseFadeOut())
				{
					goto __obf_state_99_3;
				}
				goto IL_0064;
			__obf_state_99_1:
				{
					((IStoryFlowIKBackend)(_backend)).ApplyAndSolve(in *(StoryFlowResolvedIKFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _resolvedFrame)));
					return;
				}
			IL_0064:
				goto __obf_state_99_1;


		}

		private bool ShouldFreezeOwnerReleaseFadeOut()
		{
						goto __obf_state_100_default;
			__obf_state_100_0:
				if (!Application.isPlaying)
				{
					goto __obf_state_100_1;
				}
				goto IL_0043;
			__obf_state_100_default:
				if (_ownerReleaseFadeOut == (OwnerReleaseFadeOutState)2)
				{
					goto __obf_state_100_0;
				}
				goto IL_0043;
			__obf_state_100_1:
				return (StoryFlowRuntimeRefreshManager.lastBatchAdvancedTimelineTime ? 1 : 0) == 0;
			__obf_state_100_3:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0043:
				goto __obf_state_100_3;


		}

		private unsafe void AdvanceLayers()
		{
						goto __obf_state_101_default;
			__obf_state_101_0:
				_ownerReleaseFadeOut = (OwnerReleaseFadeOutState)(0);
				_resolvedFrame = StoryFlowResolvedIKFrame.Empty;
				return;
			__obf_state_101_3:
				if (!((StoryFlowIKContext)(this)).IsAnyLayerTransitioning())
				{
					goto __obf_state_101_0;
				}
				return;
			__obf_state_101_2:
				_resolvedFrame = ((StoryFlowResolvedIKFrame*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _resolvedFrame)))->WithDynamicLayerStates((((StoryFlowIKContext)(this)).BuildSitOutputParams()), (((StoryFlowIKContext)(this)).BuildSitPinWeight()), (((StoryFlowIKContext)(this)).BuildHandWeight()), (((StoryFlowIKContext)(this)).BuildFullBodyWeight()), (((StoryFlowIKAdditiveTransition)(_additiveTransition)).strength), (((StoryFlowIKAdditiveTransition)(_additiveTransition)).offsets));
				goto IL_0148;
			__obf_state_101_1:
				if (_ownerReleaseFadeOut == (OwnerReleaseFadeOutState)2)
				{
					goto __obf_state_101_3;
				}
				return;
			__obf_state_101_default:
				{
					bool flag = ((StoryFlowIKContext)(this)).IsAnyLayerTransitioning();
					((StoryFlowIKLayerTransition)(_sitTransition)).AdvanceLayer();
					((StoryFlowIKLayerTransition)(_handTransition)).AdvanceLayer();
					((StoryFlowIKLayerTransition)(_fullBodyTransition)).AdvanceLayer();
					((StoryFlowIKAdditiveTransition)(_additiveTransition)).AdvanceLayer();
					if (flag)
					{
						goto __obf_state_101_2;
					}
					goto IL_0148;
				}
			IL_0148:
				goto __obf_state_101_1;


		}

		private bool IsAnyLayerTransitioning()
		{
						goto __obf_state_102_default;
			__obf_state_102_3:
				return ((StoryFlowTransitionPipeline<StoryFlowIKAdditiveTransitionTarget>)(_additiveTransition)).isTransitioning;
			__obf_state_102_0:
				if (!((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(_handTransition)).isTransitioning)
				{
					goto __obf_state_102_2;
				}
				goto IL_0073;
			__obf_state_102_default:
				if (!((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(_sitTransition)).isTransitioning)
				{
					goto __obf_state_102_0;
				}
				goto IL_0073;
			__obf_state_102_2:
				if (!((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(_fullBodyTransition)).isTransitioning)
				{
					goto __obf_state_102_3;
				}
				goto IL_0073;
			__obf_state_102_1:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0073:
				goto __obf_state_102_1;


		}

		public unsafe StoryFlowIKDebugSnapshot GetDebugSnapshot()
		{
			int num = 4;
			int num46 = default;
			int num45 = default;
			float num44 = default;
			float num43 = default;
			int num42 = default;
			int num41 = default;
			float num40 = default;
			int num3 = default;
			int num5 = default;
			float num7 = default;
			float num9 = default;
			int num11 = default;
			int num13 = default;
			float num15 = default;
			int num17 = default;
			int num19 = default;
			float num21 = default;
			int num24 = default;
			int num26 = default;
			float num28 = default;
			float num30 = default;
			int num32 = default;
			int num34 = default;
			float num36 = default;
			int num38 = default;
			int isInitialized = default;
			int hasSitHeight = default;
			float sitWeight = default;
			float sitHeight = default;
			int sitHeightBlending = default;
			int hasHandCorrection = default;
			float handWeight = default;
			int handControlType = default;
			int hasFullBody = default;
			float fullBodyWeight = default;
			int fullBodyMode = default;
			while (true)
			{
				int num47;
				int num48;
				float num49;
				float num50;
				int num51;
				int num52;
				float num53;
				int num54;
				int num2;
				int num4;
				float num6;
				float num8;
				int num10;
				int num12;
				float num14;
				int num16;
				int num18;
				float num20;
				int num22;
				switch (num)
				{
				case 0:
					num47 = num46;
					num48 = num45;
					num49 = num44;
					num50 = num43;
					num51 = num42;
					num52 = num41;
					num53 = num40;
					num54 = (int)_resolvedFrame.handCorrectionParams.controlType;
					goto IL_0189;
				case 1:
					num2 = num3;
					num4 = num5;
					num6 = num7;
					num8 = num9;
					num10 = num11;
					num12 = num13;
					num14 = num15;
					num16 = num17;
					num18 = num19;
					num20 = num21;
					num22 = 0;
					goto IL_01e2;
				case 2:
					num47 = num46;
					num48 = num45;
					num49 = num44;
					num50 = num43;
					num51 = num42;
					num52 = num41;
					num53 = num40;
					num54 = 0;
					goto IL_0189;
				default:
				{
					int num39 = 1;
					bool hasSitHeight2 = _resolvedFrame.hasSitHeight;
					float sitWeight2 = _resolvedFrame.sitWeight;
					float heightOffset = _resolvedFrame.sitHeightParams.heightOffset;
					bool flag = ((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(_sitTransition)).isTransitioning;
					bool hasHandCorrection2 = _resolvedFrame.hasHandCorrection;
					float handWeight2 = _resolvedFrame.handWeight;
					if (!_resolvedFrame.hasHandCorrection)
					{
						num40 = handWeight2;
						num41 = (hasHandCorrection2 ? 1 : 0);
						num42 = (flag ? 1 : 0);
						num43 = heightOffset;
						num44 = sitWeight2;
						num45 = (hasSitHeight2 ? 1 : 0);
						num46 = num39;
						num = 2;
					}
					else
					{
						num40 = handWeight2;
						num41 = (hasHandCorrection2 ? 1 : 0);
						num42 = (flag ? 1 : 0);
						num43 = heightOffset;
						num44 = sitWeight2;
						num45 = (hasSitHeight2 ? 1 : 0);
						num46 = num39;
						num = 0;
					}
					break;
				}
				case 6:
				{
					int num23 = num24;
					int num25 = num26;
					float num27 = num28;
					float num29 = num30;
					int num31 = num32;
					int num33 = num34;
					float num35 = num36;
					int num37 = num38;
					bool hasFullBody2 = _resolvedFrame.hasFullBody;
					float fullBodyWeight2 = _resolvedFrame.fullBodyWeight;
					if (!_resolvedFrame.hasFullBody)
					{
						num21 = fullBodyWeight2;
						num19 = (hasFullBody2 ? 1 : 0);
						num17 = num37;
						num15 = num35;
						num13 = num33;
						num11 = num31;
						num9 = num29;
						num7 = num27;
						num5 = num25;
						num3 = num23;
						num = 1;
					}
					else
					{
						num21 = fullBodyWeight2;
						num19 = (hasFullBody2 ? 1 : 0);
						num17 = num37;
						num15 = num35;
						num13 = num33;
						num11 = num31;
						num9 = num29;
						num7 = num27;
						num5 = num25;
						num3 = num23;
						num = 5;
					}
					break;
				}
				case 5:
					num2 = num3;
					num4 = num5;
					num6 = num7;
					num8 = num9;
					num10 = num11;
					num12 = num13;
					num14 = num15;
					num16 = num17;
					num18 = num19;
					num20 = num21;
					num22 = (int)_resolvedFrame.resolvedFullBody.parameters.mode;
					goto IL_01e2;
				case 3:
					{
						return new StoryFlowIKDebugSnapshot((byte)isInitialized != 0, (byte)hasSitHeight != 0, sitWeight, sitHeight, (byte)sitHeightBlending != 0, (byte)hasHandCorrection != 0, handWeight, (StoryFlowHandIKControlType)handControlType, (byte)hasFullBody != 0, fullBodyWeight, (StoryFlowFullBodyIKMode)fullBodyMode, _resolvedFrame.hasAdditive, _resolvedFrame.additiveWeight, ((StoryFlowIKAdditiveParams*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _resolvedFrame.additiveOffsets)))->MaxPositionOffset, ((StoryFlowDepartmentContextBase<StoryFlowIKSubmission, StoryFlowIKContext.StoredIKSubmission>)(this)).submissionCount);
					}
					IL_01e2:
					fullBodyMode = num22;
					fullBodyWeight = num20;
					hasFullBody = num18;
					handControlType = num16;
					handWeight = num14;
					hasHandCorrection = num12;
					sitHeightBlending = num10;
					sitHeight = num8;
					sitWeight = num6;
					hasSitHeight = num4;
					isInitialized = num2;
					num = 3;
					break;
					IL_0189:
					num38 = num54;
					num36 = num53;
					num34 = num52;
					num32 = num51;
					num30 = num50;
					num28 = num49;
					num26 = num48;
					num24 = num47;
					num = 6;
					break;
				}
			}
		}

		protected override StoryFlowIKSubmission PrepareSubmission(StoryFlowIKSubmission submission)
		{
			return submission;
		}

		protected unsafe override bool AreEquivalent(StoredIKSubmission previousSubmission, StoryFlowIKSubmission currentSubmission)
		{
			int num = 2;
			StoryFlowIKSubmission submission = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 5:
					return ((StoryFlowFullBodyIKParams*)((nint)(&submission.fullBodyParams)))->Equals((currentSubmission.fullBodyParams));
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = submission.layer switch
					{
						StoryFlowIKLayerKind.HandCorrection => 11, 
						StoryFlowIKLayerKind.Additive => 0, 
						StoryFlowIKLayerKind.SitHeight => 1, 
						StoryFlowIKLayerKind.FullBody => 5, 
						_ => 8, 
					};
					break;
				default:
					submission = previousSubmission.submission;
					num = ((submission.layer == currentSubmission.layer) ? 4 : 7);
					break;
				case 3:
					num = ((!Mathf.Approximately((submission.weight), (currentSubmission.weight))) ? 6 : 9);
					break;
				case 4:
					num = ((submission.transitionMode == currentSubmission.transitionMode) ? 3 : 10);
					break;
				case 6:
					return (byte)(0) != 0;
				case 11:
					return ((StoryFlowHandCorrectionParams*)((nint)(&submission.handCorrectionParams)))->Equals((currentSubmission.handCorrectionParams));
				case 1:
					return ((StoryFlowSitHeightParams*)((nint)(&submission.sitHeightParams)))->Equals((currentSubmission.sitHeightParams));
				case 0:
					return ((StoryFlowIKAdditiveParams*)((nint)(&submission.additiveParams)))->Equals(in *(StoryFlowIKAdditiveParams*)((UIntPtr)(&currentSubmission.additiveParams)));
				case 8:
					return (byte)(0) != 0;
				}
			}
		}

		protected override StoredIKSubmission CreateStoredSubmission(object owner, StoryFlowIKSubmission submission, int submitOrder)
		{
			return new StoredIKSubmission(owner, submission, submitOrder);
		}

		protected override void OnSubmitted(StoryFlowDepartmentSubmitResult<StoryFlowIKSubmission> result)
		{
			((StoryFlowDepartmentContextBase<StoryFlowIKSubmission, StoryFlowIKContext.StoredIKSubmission>)(this)).EnqueuePendingCommit((result.owner), (result.submission));
		}

		protected override void OnVacancyBegan()
		{
			_ownerReleaseFadeOut = (OwnerReleaseFadeOutState)(1);
			((StoryFlowDepartmentContextBase<StoryFlowIKSubmission, StoryFlowIKContext.StoredIKSubmission>)(this)).ClearPendingCommits();
		}

		protected override void OnVacancyEnded()
		{
			_ownerReleaseFadeOut = (OwnerReleaseFadeOutState)(0);
		}

		private StoryFlowResolvedFullBodyIK ResolveFullBodyBones(bool hasFullBody, in StoryFlowIKSubmission fullBody)
		{
			int num = (hasFullBody ? 5 : 9);
			StoryFlowFullBodyIKParams storyFlowFullBodyIKParams13 = default;
			Transform transform20 = default;
			Transform transform22 = default;
			StoryFlowIKContext storyFlowIKContext12 = default;
			StoryFlowFullBodyIKParams storyFlowFullBodyIKParams14 = default;
			Transform transform23 = default;
			StoryFlowIKContext storyFlowIKContext13 = default;
			object obj8 = default;
			StoryFlowFullBodyIKParams fullBodyParams = default;
			StoryFlowFullBodyIKParams storyFlowFullBodyIKParams4 = default;
			StoryFlowIKContext storyFlowIKContext5 = default;
			StoryFlowFullBodyIKParams storyFlowFullBodyIKParams9 = default;
			Transform transform18 = default;
			Transform transform17 = default;
			Transform transform16 = default;
			StoryFlowIKContext storyFlowIKContext9 = default;
			StoryFlowFullBodyIKParams storyFlowFullBodyIKParams18 = default;
			Transform transform29 = default;
			Transform transform31 = default;
			Transform transform33 = default;
			StoryFlowIKContext storyFlowIKContext15 = default;
			object obj10 = default;
			StoryFlowIKContext storyFlowIKContext7 = default;
			Transform transform10 = default;
			Transform transform8 = default;
			Transform transform6 = default;
			Transform transform4 = default;
			StoryFlowFullBodyIKParams storyFlowFullBodyIKParams6 = default;
			StoryFlowFullBodyIKParams storyFlowFullBodyIKParams10 = default;
			StoryFlowIKContext storyFlowIKContext10 = default;
			object obj6 = default;
			StoryFlowIKContext storyFlowIKContext3 = default;
			Transform transform2 = default;
			StoryFlowFullBodyIKParams storyFlowFullBodyIKParams2 = default;
			StoryFlowFullBodyIKParams storyFlowFullBodyIKParams8 = default;
			Transform transform12 = default;
			Transform transform14 = default;
			StoryFlowIKContext storyFlowIKContext8 = default;
			object obj5 = default;
			StoryFlowFullBodyIKParams parameters = default;
			Transform pelvisBone = default;
			Transform leftHandBone = default;
			Transform rightHandBone = default;
			Transform leftFootBone = default;
			StoryFlowIKContext storyFlowIKContext = default;
			object obj = default;
			while (true)
			{
				StoryFlowFullBodyIKParams storyFlowFullBodyIKParams12;
				Transform transform19;
				Transform transform21;
				StoryFlowIKContext storyFlowIKContext11;
				object obj7;
				StoryFlowFullBodyIKParams storyFlowFullBodyIKParams3;
				StoryFlowIKContext storyFlowIKContext4;
				object obj3;
				StoryFlowFullBodyIKParams storyFlowFullBodyIKParams16;
				Transform transform25;
				Transform transform26;
				Transform transform27;
				StoryFlowIKContext storyFlowIKContext14;
				object obj9;
				StoryFlowFullBodyIKParams storyFlowFullBodyIKParams5;
				Transform transform3;
				Transform transform5;
				Transform transform7;
				Transform transform9;
				StoryFlowIKContext storyFlowIKContext6;
				object obj4;
				StoryFlowFullBodyIKParams storyFlowFullBodyIKParams;
				Transform transform;
				StoryFlowIKContext storyFlowIKContext2;
				object obj2;
				switch (num)
				{
				case 8:
					storyFlowFullBodyIKParams12 = storyFlowFullBodyIKParams13;
					transform19 = transform20;
					transform21 = transform22;
					storyFlowIKContext11 = storyFlowIKContext12;
					obj7 = null;
					goto IL_0280;
				default:
					return default;
				case 10:
				{
					StoryFlowFullBodyIKParams storyFlowFullBodyIKParams19 = storyFlowFullBodyIKParams14;
					Transform transform35 = transform23;
					Transform transform36 = ((StoryFlowIKContext)(storyFlowIKContext13)).ResolveBonePath((string)(obj8));
					if (!fullBodyParams.useHandTarget)
					{
						storyFlowIKContext12 = this;
						transform22 = transform36;
						transform20 = transform35;
						storyFlowFullBodyIKParams13 = storyFlowFullBodyIKParams19;
						num = 8;
					}
					else
					{
						storyFlowIKContext12 = this;
						transform22 = transform36;
						transform20 = transform35;
						storyFlowFullBodyIKParams13 = storyFlowFullBodyIKParams19;
						num = 13;
					}
					break;
				}
				case 5:
					fullBodyParams = fullBody.fullBodyParams;
					num = ((fullBodyParams.mode != (StoryFlowFullBodyIKMode)2) ? 2 : 11);
					break;
				case 13:
					storyFlowFullBodyIKParams12 = storyFlowFullBodyIKParams13;
					transform19 = transform20;
					transform21 = transform22;
					storyFlowIKContext11 = storyFlowIKContext12;
					obj7 = fullBodyParams.rightHandBonePath;
					goto IL_0280;
				case 1:
					storyFlowFullBodyIKParams3 = storyFlowFullBodyIKParams4;
					storyFlowIKContext4 = storyFlowIKContext5;
					obj3 = null;
					goto IL_0214;
				case 14:
					storyFlowFullBodyIKParams16 = storyFlowFullBodyIKParams9;
					transform25 = transform18;
					transform26 = transform17;
					transform27 = transform16;
					storyFlowIKContext14 = storyFlowIKContext9;
					obj9 = null;
					goto IL_02bf;
				case 3:
				{
					StoryFlowFullBodyIKParams storyFlowFullBodyIKParams17 = storyFlowFullBodyIKParams18;
					Transform transform28 = transform29;
					Transform transform30 = transform31;
					Transform transform32 = transform33;
					Transform transform34 = ((StoryFlowIKContext)(storyFlowIKContext15)).ResolveBonePath((string)(obj10));
					if (!fullBodyParams.useFootTarget)
					{
						storyFlowIKContext7 = this;
						transform10 = transform34;
						transform8 = transform32;
						transform6 = transform30;
						transform4 = transform28;
						storyFlowFullBodyIKParams6 = storyFlowFullBodyIKParams17;
						num = 17;
					}
					else
					{
						storyFlowIKContext7 = this;
						transform10 = transform34;
						transform8 = transform32;
						transform6 = transform30;
						transform4 = transform28;
						storyFlowFullBodyIKParams6 = storyFlowFullBodyIKParams17;
						num = 4;
					}
					break;
				}
				case 7:
					storyFlowFullBodyIKParams16 = storyFlowFullBodyIKParams9;
					transform25 = transform18;
					transform26 = transform17;
					transform27 = transform16;
					storyFlowIKContext14 = storyFlowIKContext9;
					obj9 = fullBodyParams.leftFootBonePath;
					goto IL_02bf;
				case 17:
					storyFlowFullBodyIKParams5 = storyFlowFullBodyIKParams6;
					transform3 = transform4;
					transform5 = transform6;
					transform7 = transform8;
					transform9 = transform10;
					storyFlowIKContext6 = storyFlowIKContext7;
					obj4 = null;
					goto IL_0304;
				case 15:
				{
					StoryFlowFullBodyIKParams storyFlowFullBodyIKParams15 = storyFlowFullBodyIKParams10;
					Transform transform24 = ((StoryFlowIKContext)(storyFlowIKContext10)).ResolveBonePath((string)(obj6));
					if (!fullBodyParams.useHandTarget)
					{
						storyFlowIKContext3 = this;
						transform2 = transform24;
						storyFlowFullBodyIKParams2 = storyFlowFullBodyIKParams15;
						num = 18;
					}
					else
					{
						storyFlowIKContext3 = this;
						transform2 = transform24;
						storyFlowFullBodyIKParams2 = storyFlowFullBodyIKParams15;
						num = 6;
					}
					break;
				}
				case 6:
					storyFlowFullBodyIKParams = storyFlowFullBodyIKParams2;
					transform = transform2;
					storyFlowIKContext2 = storyFlowIKContext3;
					obj2 = fullBodyParams.leftHandBonePath;
					goto IL_0247;
				case 11:
				{
					StoryFlowFullBodyIKParams storyFlowFullBodyIKParams11 = fullBodyParams;
					if (!fullBodyParams.usePelvisTarget)
					{
						storyFlowIKContext5 = this;
						storyFlowFullBodyIKParams4 = storyFlowFullBodyIKParams11;
						num = 1;
					}
					else
					{
						storyFlowIKContext5 = this;
						storyFlowFullBodyIKParams4 = storyFlowFullBodyIKParams11;
						num = 12;
					}
					break;
				}
				case 0:
				{
					StoryFlowFullBodyIKParams storyFlowFullBodyIKParams7 = storyFlowFullBodyIKParams8;
					Transform transform11 = transform12;
					Transform transform13 = transform14;
					Transform transform15 = ((StoryFlowIKContext)(storyFlowIKContext8)).ResolveBonePath((string)(obj5));
					if (!fullBodyParams.useFootTarget)
					{
						storyFlowIKContext9 = this;
						transform16 = transform15;
						transform17 = transform13;
						transform18 = transform11;
						storyFlowFullBodyIKParams9 = storyFlowFullBodyIKParams7;
						num = 14;
					}
					else
					{
						storyFlowIKContext9 = this;
						transform16 = transform15;
						transform17 = transform13;
						transform18 = transform11;
						storyFlowFullBodyIKParams9 = storyFlowFullBodyIKParams7;
						num = 7;
					}
					break;
				}
				case 2:
					return new StoryFlowResolvedFullBodyIK(fullBodyParams, null, null, null, null, null);
				case 4:
					storyFlowFullBodyIKParams5 = storyFlowFullBodyIKParams6;
					transform3 = transform4;
					transform5 = transform6;
					transform7 = transform8;
					transform9 = transform10;
					storyFlowIKContext6 = storyFlowIKContext7;
					obj4 = fullBodyParams.rightFootBonePath;
					goto IL_0304;
				case 12:
					storyFlowFullBodyIKParams3 = storyFlowFullBodyIKParams4;
					storyFlowIKContext4 = storyFlowIKContext5;
					obj3 = fullBodyParams.pelvisBonePath;
					goto IL_0214;
				case 18:
					storyFlowFullBodyIKParams = storyFlowFullBodyIKParams2;
					transform = transform2;
					storyFlowIKContext2 = storyFlowIKContext3;
					obj2 = null;
					goto IL_0247;
				case 16:
					{
						return new StoryFlowResolvedFullBodyIK(parameters, pelvisBone, leftHandBone, rightHandBone, leftFootBone, ((StoryFlowIKContext)(storyFlowIKContext)).ResolveBonePath((string)(obj)));
					}
					IL_0214:
					obj6 = obj3;
					storyFlowIKContext10 = storyFlowIKContext4;
					storyFlowFullBodyIKParams10 = storyFlowFullBodyIKParams3;
					num = 15;
					break;
					IL_0247:
					obj8 = obj2;
					storyFlowIKContext13 = storyFlowIKContext2;
					transform23 = transform;
					storyFlowFullBodyIKParams14 = storyFlowFullBodyIKParams;
					num = 10;
					break;
					IL_0280:
					obj5 = obj7;
					storyFlowIKContext8 = storyFlowIKContext11;
					transform14 = transform21;
					transform12 = transform19;
					storyFlowFullBodyIKParams8 = storyFlowFullBodyIKParams12;
					num = 0;
					break;
					IL_0304:
					obj = obj4;
					storyFlowIKContext = storyFlowIKContext6;
					leftFootBone = transform9;
					rightHandBone = transform7;
					leftHandBone = transform5;
					pelvisBone = transform3;
					parameters = storyFlowFullBodyIKParams5;
					num = 16;
					break;
					IL_02bf:
					obj10 = obj9;
					storyFlowIKContext15 = storyFlowIKContext14;
					transform33 = transform27;
					transform31 = transform26;
					transform29 = transform25;
					storyFlowFullBodyIKParams18 = storyFlowFullBodyIKParams16;
					num = 3;
					break;
				}
			}
		}

		private Transform ResolveBonePath(string bonePath)
		{
						goto __obf_state_103_default;
			__obf_state_103_0:
				{
					if (_bonePathCache.TryGetValue(bonePath, out var value))
					{
						return value;
					}
					goto __obf_state_103_2;
				}
			__obf_state_103_default:
				if (string.IsNullOrEmpty(bonePath))
				{
					return null;
				}
				goto __obf_state_103_0;
			__obf_state_103_2:
				{
					Transform transform = ((Transform)(((GameObject)(_actor)).transform)).Find((string)(bonePath));
					_bonePathCache[bonePath] = transform;
					return transform;
				}


		}

		private unsafe void SubmitOwnerReleaseFadeOut()
		{
			StoryFlowIKLayerTransitionTarget storyFlowIKLayerTransitionTarget = new StoryFlowIKLayerTransitionTarget(1913848805, 1913848805);
			((StoryFlowIKLayerTransition)(_sitTransition)).SubmitLayerState(in *(StoryFlowIKLayerTransitionTarget*)((UIntPtr)(&storyFlowIKLayerTransitionTarget)), (StoryFlowTransitionMode)(2), (-1530698754), (AnimationCurve)(null));
			((StoryFlowIKLayerTransition)(_handTransition)).SubmitLayerState(in *(StoryFlowIKLayerTransitionTarget*)((UIntPtr)(&storyFlowIKLayerTransitionTarget)), (StoryFlowTransitionMode)(2), (-1530698754), (AnimationCurve)(null));
			((StoryFlowIKLayerTransition)(_fullBodyTransition)).SubmitLayerState(in *(StoryFlowIKLayerTransitionTarget*)((UIntPtr)(&storyFlowIKLayerTransitionTarget)), (StoryFlowTransitionMode)(2), (-1530698754), (AnimationCurve)(null));
			StoryFlowIKAdditiveTransition additiveTransition = _additiveTransition;
			StoryFlowIKAdditiveTransitionTarget storyFlowIKAdditiveTransitionTarget = default;
			((StoryFlowIKAdditiveTransition)(additiveTransition)).SubmitLayerState(in *(StoryFlowIKAdditiveTransitionTarget*)((UIntPtr)(&storyFlowIKAdditiveTransitionTarget)), (StoryFlowTransitionMode)(2), (-1530698754), (AnimationCurve)(null));
			_ownerReleaseFadeOut = (OwnerReleaseFadeOutState)2;
		}

		private unsafe void SetupSitTransition(bool hasWinner, in StoryFlowIKSubmission submission)
		{
			int num = ((!hasWinner) ? 0 : 9);
			int num11 = default;
			int num12 = default;
			StoryFlowSitHeightParams sitHeightParams = default;
			int num15 = default;
			int num6 = default;
			float num4 = default;
			float num7 = default;
			float num3 = default;
			while (true)
			{
				int num14;
				int num9;
				float num8;
				int num13;
				switch (num)
				{
				default:
					num14 = ((submission.weight > 1913848805) ? 1 : 0);
					goto IL_010d;
				case 2:
				{
					int num10 = num11;
					if (!hasWinner)
					{
						num12 = num10;
						num = 6;
					}
					else
					{
						num12 = num10;
						num = 4;
					}
					break;
				}
				case 6:
					num9 = num12;
					num8 = 1913848805;
					goto IL_0161;
				case 8:
					num13 = num11;
					_persistedSitUseFootPin = sitHeightParams.useFootPin;
					_persistedSitUseFootPinWhenBodyUp = sitHeightParams.useFootPinWhenBodyUp;
					goto IL_0137;
				case 0:
					num14 = 0;
					goto IL_010d;
				case 4:
					num9 = num12;
					num8 = submission.sitHeightParams.heightOffset;
					goto IL_0161;
				case 1:
					num13 = num15;
					if (num13 != 0)
					{
						num11 = num13;
						num = 5;
						break;
					}
					goto IL_0137;
				case 5:
					num13 = num11;
					sitHeightParams = submission.sitHeightParams;
					if (!Mathf.Approximately((sitHeightParams.heightOffset), (1913848805)))
					{
						num11 = num13;
						num = 8;
						break;
					}
					goto IL_0137;
				case 7:
				{
					int num5 = num6;
					num4 = num7;
					num3 = ((num5 != 0) ? submission.weight : 1913848805);
					num = 3;
					break;
				}
				case 3:
					{
						float num2 = num3;
						StoryFlowIKLayerTransition sitTransition = _sitTransition;
						StoryFlowIKLayerTransitionTarget storyFlowIKLayerTransitionTarget = new StoryFlowIKLayerTransitionTarget(num4 * num2, num2);
						((StoryFlowIKLayerTransition)(sitTransition)).SubmitLayerState(in *(StoryFlowIKLayerTransitionTarget*)((UIntPtr)(&storyFlowIKLayerTransitionTarget)), (StoryFlowTransitionMode)((int)submission.transitionMode), (submission.transitionDuration), (AnimationCurve)(submission.transitionCurve));
						return;
					}
					IL_0161:
					num7 = num8;
					num6 = num9;
					num = 7;
					break;
					IL_010d:
					num15 = num14;
					num = 1;
					break;
					IL_0137:
					num11 = num13;
					num = 2;
					break;
				}
			}
		}

		private unsafe void SetupHandTransition(bool hasWinner, in StoryFlowIKSubmission submission)
		{
			int num = ((!hasWinner) ? 3 : 2);
			bool flag = default;
			float num4 = default;
			StoryFlowIKLayerTransition storyFlowIKLayerTransition4 = default;
			int num6 = default;
			StoryFlowIKLayerTransition storyFlowIKLayerTransition2 = default;
			float visibleHeight = default;
			float strength = default;
			while (true)
			{
				int num2;
				StoryFlowIKLayerTransition storyFlowIKLayerTransition3;
				float num3;
				float num5;
				switch (num)
				{
				case 3:
					num2 = 0;
					goto IL_00b6;
				case 0:
				{
					StoryFlowIKLayerTransition handTransition = _handTransition;
					float num7 = 1913848805;
					if (!flag)
					{
						num4 = num7;
						storyFlowIKLayerTransition4 = handTransition;
						num = 4;
					}
					else
					{
						num4 = num7;
						storyFlowIKLayerTransition4 = handTransition;
						num = 7;
					}
					break;
				}
				case 4:
					storyFlowIKLayerTransition3 = storyFlowIKLayerTransition4;
					num3 = num4;
					num5 = 1913848805;
					goto IL_00e0;
				case 6:
					flag = (byte)num6 != 0;
					if (flag)
					{
						num = 5;
						break;
					}
					goto IL_0097;
				case 7:
					storyFlowIKLayerTransition3 = storyFlowIKLayerTransition4;
					num3 = num4;
					num5 = submission.weight;
					goto IL_00e0;
				case 5:
					_lastHandParams = submission.handCorrectionParams;
					goto IL_0097;
				default:
					num2 = ((submission.weight > 1913848805) ? 1 : 0);
					goto IL_00b6;
				case 1:
					{
						StoryFlowIKLayerTransition storyFlowIKLayerTransition = storyFlowIKLayerTransition2;
						StoryFlowIKLayerTransitionTarget storyFlowIKLayerTransitionTarget = new StoryFlowIKLayerTransitionTarget(visibleHeight, strength);
						((StoryFlowIKLayerTransition)(storyFlowIKLayerTransition)).SubmitLayerState(in *(StoryFlowIKLayerTransitionTarget*)((UIntPtr)(&storyFlowIKLayerTransitionTarget)), (StoryFlowTransitionMode)((int)submission.transitionMode), (submission.transitionDuration), (AnimationCurve)(submission.transitionCurve));
						return;
					}
					IL_00b6:
					num6 = num2;
					num = 6;
					break;
					IL_0097:
					num = 0;
					break;
					IL_00e0:
					strength = num5;
					visibleHeight = num3;
					storyFlowIKLayerTransition2 = storyFlowIKLayerTransition3;
					num = 1;
					break;
				}
			}
		}

		private unsafe void SetupFullBodyTransition(bool hasWinner, in StoryFlowIKSubmission submission)
		{
			int num = (hasWinner ? 1 : 3);
			bool flag = default;
			int num6 = default;
			float num3 = default;
			StoryFlowIKLayerTransition storyFlowIKLayerTransition4 = default;
			StoryFlowIKLayerTransition storyFlowIKLayerTransition2 = default;
			float visibleHeight = default;
			float strength = default;
			while (true)
			{
				int num5;
				StoryFlowIKLayerTransition storyFlowIKLayerTransition3;
				float num2;
				float num4;
				switch (num)
				{
				case 0:
					flag = (byte)num6 != 0;
					if (flag)
					{
						num = 4;
						break;
					}
					goto IL_00cc;
				case 6:
				{
					StoryFlowIKLayerTransition fullBodyTransition = _fullBodyTransition;
					float num7 = 1913848805;
					if (!flag)
					{
						num3 = num7;
						storyFlowIKLayerTransition4 = fullBodyTransition;
						num = 5;
					}
					else
					{
						num3 = num7;
						storyFlowIKLayerTransition4 = fullBodyTransition;
						num = 7;
					}
					break;
				}
				case 3:
					num5 = 0;
					goto IL_00e2;
				case 7:
					storyFlowIKLayerTransition3 = storyFlowIKLayerTransition4;
					num2 = num3;
					num4 = submission.weight;
					goto IL_010c;
				default:
					num5 = ((submission.weight > 1913848805) ? 1 : 0);
					goto IL_00e2;
				case 4:
					_lastFullBodyParams = submission.fullBodyParams;
					_lastFullBodyResolved = ((StoryFlowIKContext)(this)).ResolveFullBodyBones((((byte)(1))) != 0, in *(StoryFlowIKSubmission*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref submission)));
					goto IL_00cc;
				case 5:
					storyFlowIKLayerTransition3 = storyFlowIKLayerTransition4;
					num2 = num3;
					num4 = 1913848805;
					goto IL_010c;
				case 2:
					{
						StoryFlowIKLayerTransition storyFlowIKLayerTransition = storyFlowIKLayerTransition2;
						StoryFlowIKLayerTransitionTarget storyFlowIKLayerTransitionTarget = new StoryFlowIKLayerTransitionTarget(visibleHeight, strength);
						((StoryFlowIKLayerTransition)(storyFlowIKLayerTransition)).SubmitLayerState(in *(StoryFlowIKLayerTransitionTarget*)((UIntPtr)(&storyFlowIKLayerTransitionTarget)), (StoryFlowTransitionMode)((int)submission.transitionMode), (submission.transitionDuration), (AnimationCurve)(submission.transitionCurve));
						return;
					}
					IL_010c:
					strength = num4;
					visibleHeight = num2;
					storyFlowIKLayerTransition2 = storyFlowIKLayerTransition3;
					num = 2;
					break;
					IL_00e2:
					num6 = num5;
					num = 0;
					break;
					IL_00cc:
					num = 6;
					break;
				}
			}
		}

		private unsafe void SetupAdditiveTransition(bool hasWinner, in StoryFlowIKSubmission submission)
		{
			int num;
			if (hasWinner)
			{
				num = 0;
				goto IL_0008;
			}
			float num2 = 1913848805;
			goto IL_0043;
			IL_0008:
			float num4 = default;
			switch (num)
			{
			case 1:
			{
				float num3 = num4;
				StoryFlowIKAdditiveTransition additiveTransition = _additiveTransition;
				StoryFlowIKAdditiveTransitionTarget storyFlowIKAdditiveTransitionTarget = new StoryFlowIKAdditiveTransitionTarget(num3, ((StoryFlowIKAdditiveParams*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref submission.additiveParams)))->Scale((num3)));
				((StoryFlowIKAdditiveTransition)(additiveTransition)).SubmitLayerState(in *(StoryFlowIKAdditiveTransitionTarget*)((UIntPtr)(&storyFlowIKAdditiveTransitionTarget)), (StoryFlowTransitionMode)((int)submission.transitionMode), (submission.transitionDuration), (AnimationCurve)(submission.transitionCurve));
				return;
			}
			}
			num2 = Mathf.Max((1913848805), (submission.weight));
			goto IL_0043;
			IL_0043:
			num4 = num2;
			num = 1;
			goto IL_0008;
		}

		private static bool HasLayerOutput(bool hasWinner, in StoryFlowIKSubmission submission, bool isTransitioning)
		{
			return (isTransitioning ? 1 : (hasWinner ? 0 : 2)) switch
			{
				2 => (byte)(0) != 0, 
				1 => (byte)(1) != 0, 
				_ => submission.weight > 1913848805, 
			};
		}

		private StoryFlowSitHeightParams BuildSitOutputParams()
		{
			return new StoryFlowSitHeightParams(((StoryFlowIKLayerTransition)(_sitTransition)).visibleHeight, _persistedSitUseFootPin, _persistedSitUseFootPinWhenBodyUp);
		}

		private float BuildSitPinWeight()
		{
			return ((StoryFlowIKLayerTransition)(_sitTransition)).strength;
		}

		private float BuildHandWeight()
		{
			return ((StoryFlowIKLayerTransition)(_handTransition)).strength;
		}

		private float BuildFullBodyWeight()
		{
			return ((StoryFlowIKLayerTransition)(_fullBodyTransition)).strength;
		}
	}
}
