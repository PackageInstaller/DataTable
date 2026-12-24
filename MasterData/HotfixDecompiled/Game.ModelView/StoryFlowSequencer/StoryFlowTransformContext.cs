namespace StoryFlowSequencer
{
	internal sealed class StoryFlowTransformContext : StoryFlowDepartmentContextBase<StoryFlowMotionSubmission, StoryFlowTransformContext.StoredMotionSubmission>
	{
		internal readonly struct StoredMotionSubmission(object owner, StoryFlowMotionSubmission submission, int submitOrder)
		{
			public readonly object owner = owner;

			public readonly StoryFlowMotionSubmission submission = submission;

			public readonly int submitOrder = submitOrder;
		}

		private readonly IStoryFlowCharacterChannelPorts _ports;

		private readonly StoryFlowTransformRuntime _transformRuntime = new StoryFlowTransformRuntime();

		private GameObject _actor;

		private StoryFlowResolvedTransformFrame _resolvedTransformFrame;

		private readonly StoryFlowCommitVersionCheckpoint _commitCheckpoint = new StoryFlowCommitVersionCheckpoint();

		private readonly StoryFlowPlacementContext _placementContext = new StoryFlowPlacementContext();

		private StoryFlowRootMotionStartPlacement _rootMotionStartPlacement;

		private object _rootMotionStartOwner;

		private float _rootMotionStartEpochRootTime = -1957450635;

		private bool _hadRealPlacementReference;

		private readonly StoryFlowPlacementBranchAnchor[] _referenceAnchorBuffer = new StoryFlowPlacementBranchAnchor[ExprUtility.Xor((-2097817526), (-2097817525))];

		private readonly List<object> _rewoundOwnerBuffer = new List<object>();

		private readonly StoryFlowTransformFrameResolver _frameResolver = new StoryFlowTransformFrameResolver();

		private StoryFlowPlacementMotionWarpFrame _lastPlacementMotionWarpFrame;

		private readonly StoryFlowStaticHangingsChannel _staticHangings = new StoryFlowStaticHangingsChannel();

		public unsafe bool hasStoryFlowSpatialOutput
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (((StoryFlowDepartmentContextBase<StoryFlowPlacementSubmission, StoryFlowPlacementContext.StoredPlacementSubmission>)(_placementContext)).submissionCount <= 0)
						{
							num = 1;
							break;
						}
						goto IL_001e;
					case 3:
						return (byte)(1) != 0;
					case 1:
						if (!((StoryFlowRootMotionStartPlacement*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _rootMotionStartPlacement)))->isValid)
						{
							num = 2;
							break;
						}
						goto IL_001e;
					case 2:
						{
							Dictionary<object, StoredMotionSubmission>.ValueCollection.Enumerator enumerator = ((StoryFlowDepartmentContextBase<StoryFlowMotionSubmission, StoryFlowTransformContext.StoredMotionSubmission>)(this)).storedSubmissions.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00eb:
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 0:
											return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										case 2:
											if (enumerator.MoveNext())
											{
												num = 1;
												continue;
											}
											goto end_IL_0096;
										}
										if (enumerator.Current.submission.sourceInfo.category == (StoryFlowTransformSourceCategory)3)
										{
											num = 0;
											continue;
										}
										goto IL_00eb;
										continue;
										end_IL_0096:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							return 0 switch
							{
								_ => (byte)(0) != 0, 
							};
						}
						IL_001e:
						num = 3;
						break;
					}
				}
			}
		}

		public StoryFlowTransformContext(IStoryFlowCharacterChannelPorts ports)
		{
			_ports = ports;
		}

		public void BindActor(GameObject actor)
		{
			_actor = actor;
			((StoryFlowTransformRuntime)(_transformRuntime)).BindActor((GameObject)(actor));
			((StoryFlowStaticHangingsChannel)(_staticHangings)).BindActor((GameObject)(actor));
		}

		public void SetAnimatorRootMotionAllowed(bool allowed)
		{
			((StoryFlowTransformRuntime)(_transformRuntime)).SetAnimatorRootMotionAllowed(((allowed ? ((byte)1) : ((byte)0))) != 0);
		}

		public void ReapplyOutput()
		{
			((StoryFlowTransformRuntime)(_transformRuntime)).ReapplyCurrentOutput();
			((StoryFlowStaticHangingsChannel)(_staticHangings)).AdvanceIfTransitioning();
		}

		public StoryFlowTransformRuntimeDebugSnapshot GetDebugSnapshot()
		{
			return ((StoryFlowTransformRuntime)(_transformRuntime)).GetDebugSnapshot();
		}

		public StoryFlowPlacementMotionWarpDebugSnapshot GetPlacementMotionWarpDebugSnapshot()
		{
			int num = 13;
			int num36 = default;
			int num38 = default;
			int num40 = default;
			int num42 = default;
			float num44 = default;
			float num46 = default;
			int num48 = default;
			StoryFlowPlacementMotionBranch[] branches = default;
			StoryFlowTransformState finalState = default;
			int num6 = default;
			int num8 = default;
			int num10 = default;
			int num12 = default;
			float num14 = default;
			float num16 = default;
			int num18 = default;
			Vector3 vector2 = default;
			int num19 = default;
			int num20 = default;
			StoryFlowPlacementMotionWarpBranchDebugSnapshot[] array = default;
			int num3 = default;
			int num2 = default;
			int num22 = default;
			int num24 = default;
			int num26 = default;
			int num28 = default;
			float num30 = default;
			float num32 = default;
			int num34 = default;
			Vector3 vector4 = default;
			int hasFrame = default;
			int placementSubmissionCount = default;
			int placementAnchorCount = default;
			int slotId = default;
			float rootTime = default;
			float previousRootTime = default;
			int hasFinalState = default;
			Vector3 finalPosition = default;
			Quaternion finalRotation = default;
			while (true)
			{
				int num35;
				int num37;
				int num39;
				int num41;
				float num43;
				float num45;
				int num47;
				Vector3 vector5;
				int num5;
				int num7;
				int num9;
				int num11;
				float num13;
				float num15;
				int num17;
				Vector3 vector;
				Quaternion quaternion;
				int num4;
				switch (num)
				{
				case 0:
					num35 = num36;
					num37 = num38;
					num39 = num40;
					num41 = num42;
					num43 = num44;
					num45 = num46;
					num47 = num48;
					vector5 = default;
					goto IL_02dc;
				case 12:
					branches = _lastPlacementMotionWarpFrame.branches;
					num = ((branches != null) ? 8 : 5);
					break;
				case 7:
					num35 = num36;
					num37 = num38;
					num39 = num40;
					num41 = num42;
					num43 = num44;
					num45 = num46;
					num47 = num48;
					vector5 = finalState.position;
					goto IL_02dc;
				case 2:
					num5 = num6;
					num7 = num8;
					num9 = num10;
					num11 = num12;
					num13 = num14;
					num15 = num16;
					num17 = num18;
					vector = vector2;
					quaternion = finalState.rotation;
					goto IL_0330;
				case 11:
					num5 = num6;
					num7 = num8;
					num9 = num10;
					num11 = num12;
					num13 = num14;
					num15 = num16;
					num17 = num18;
					vector = vector2;
					quaternion = Quaternion.identity;
					goto IL_0330;
				case 5:
					num4 = 0;
					goto IL_029a;
				case 14:
					return new StoryFlowPlacementMotionWarpDebugSnapshot((byte)(0) != 0, num19, num20, 0, 1913848805, 1913848805, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, default, Quaternion.identity, StoryFlowPlacementMotionWarpDebugSnapshot.EmptyBranches);
				case 9:
				{
					finalState = _lastPlacementMotionWarpFrame.finalState;
					int num49 = 1;
					int num50 = num19;
					int num51 = num20;
					int slotId2 = _lastPlacementMotionWarpFrame.slotId;
					float rootTime2 = _lastPlacementMotionWarpFrame.rootTime;
					float previousRootTime2 = _lastPlacementMotionWarpFrame.previousRootTime;
					bool isValid = finalState.isValid;
					if (!finalState.hasPosition)
					{
						num48 = (isValid ? 1 : 0);
						num46 = previousRootTime2;
						num44 = rootTime2;
						num42 = slotId2;
						num40 = num51;
						num38 = num50;
						num36 = num49;
						num = 0;
					}
					else
					{
						num48 = (isValid ? 1 : 0);
						num46 = previousRootTime2;
						num44 = rootTime2;
						num42 = slotId2;
						num40 = num51;
						num38 = num50;
						num36 = num49;
						num = 7;
					}
					break;
				}
				case 10:
					array = new StoryFlowPlacementMotionWarpBranchDebugSnapshot[num3];
					num2 = 0;
					goto IL_023b;
				case 6:
				{
					int num21 = num22;
					int num23 = num24;
					int num25 = num26;
					int num27 = num28;
					float num29 = num30;
					float num31 = num32;
					int num33 = num34;
					Vector3 vector3 = vector4;
					if (!finalState.hasRotation)
					{
						vector2 = vector3;
						num18 = num33;
						num16 = num31;
						num14 = num29;
						num12 = num27;
						num10 = num25;
						num8 = num23;
						num6 = num21;
						num = 11;
					}
					else
					{
						vector2 = vector3;
						num18 = num33;
						num16 = num31;
						num14 = num29;
						num12 = num27;
						num10 = num25;
						num8 = num23;
						num6 = num21;
						num = 2;
					}
					break;
				}
				case 8:
					num4 = branches.Length;
					goto IL_029a;
				default:
					num19 = ((StoryFlowDepartmentContextBase<StoryFlowPlacementSubmission, StoryFlowPlacementContext.StoredPlacementSubmission>)(_placementContext)).submissionCount;
					num20 = ((StoryFlowTransformContext)(this)).CountPlacementAnchors();
					num = ((!_lastPlacementMotionWarpFrame.isValid) ? 14 : 12);
					break;
				case 1:
					num = ((num2 >= array.Length) ? 9 : 3);
					break;
				case 3:
					array[num2] = StoryFlowPlacementMotionWarpBranchDebugSnapshot.FromBranch((branches[num2]));
					num2 += 1;
					goto IL_023b;
				case 4:
					{
						return new StoryFlowPlacementMotionWarpDebugSnapshot((byte)hasFrame != 0, placementSubmissionCount, placementAnchorCount, slotId, rootTime, previousRootTime, (byte)hasFinalState != 0, finalPosition, finalRotation, array);
					}
					IL_029a:
					num3 = num4;
					num = 10;
					break;
					IL_0330:
					finalRotation = quaternion;
					finalPosition = vector;
					hasFinalState = num17;
					previousRootTime = num15;
					rootTime = num13;
					slotId = num11;
					placementAnchorCount = num9;
					placementSubmissionCount = num7;
					hasFrame = num5;
					num = 4;
					break;
					IL_023b:
					num = 1;
					break;
					IL_02dc:
					vector4 = vector5;
					num34 = num47;
					num32 = num45;
					num30 = num43;
					num28 = num41;
					num26 = num39;
					num24 = num37;
					num22 = num35;
					num = 6;
					break;
				}
			}
		}

		public unsafe bool TryGetCurrentState(out StoryFlowTransformState state)
		{
			return ((StoryFlowTransformRuntime)(_transformRuntime)).TryGetCurrentState(out state);
		}

		public unsafe bool TryGetContinuationState(out StoryFlowTransformContinuationState continuationState)
		{
			return ((StoryFlowTransformRuntime)(_transformRuntime)).TryGetContinuationState(out continuationState);
		}

		private void RequestCommit()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_ports != null)
					{
						break;
					}
					return;
				case 0:
					((IStoryFlowChannelCommitScheduler)(_ports)).RequestCommit();
					return;
				}
				num = 0;
			}
		}

		internal void CommitFrame(int commitVersion)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((StoryFlowCommitVersionCheckpoint)(_commitCheckpoint)).TryBegin((commitVersion)))
					{
						return;
					}
					break;
				case 1:
					((StoryFlowTransformContext)(this)).CommitFrameInternal();
					return;
				}
				num = 1;
			}
		}

		private void CommitFrameInternal()
		{
			((StoryFlowStaticHangingsChannel)(_staticHangings)).ApplyPlacementOnlyState((StoryFlowPlacementContext)(_placementContext));
			((StoryFlowTransformContext)(this)).ResolveAndApplyFrame();
		}

		private void ResolveAndApplyFrame()
		{
			int num = 2;
			StoryFlowTransformResolveResult storyFlowTransformResolveResult = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowTransformResolveResult = ((StoryFlowTransformFrameResolver)(_frameResolver)).Resolve((((StoryFlowTransformContext)(this)).BuildResolveRequest()));
					num = ((!storyFlowTransformResolveResult.isValid) ? 1 : 0);
					break;
				case 1:
					_resolvedTransformFrame = StoryFlowResolvedTransformFrame.Invalid;
					_lastPlacementMotionWarpFrame = default;
					return;
				case 0:
					_lastPlacementMotionWarpFrame = storyFlowTransformResolveResult.warpFrame;
					_resolvedTransformFrame = storyFlowTransformResolveResult.frame;
					((StoryFlowTransformRuntime)(_transformRuntime)).ApplyFrame((_resolvedTransformFrame));
					return;
				}
			}
		}

		private unsafe StoryFlowTransformResolveRequest BuildResolveRequest()
		{
			int num = 2;
			bool flag = default;
			StoredMotionSubmission storedMotionSubmission = default;
			StoryFlowPlacementContext.StoredPlacementSubmission storedPlacementSubmission = default;
			StoryFlowPlacementReferenceFrame reference = default;
			int num7 = default;
			int num3 = default;
			StoryFlowMotionSubmission storyFlowMotionSubmission2 = default;
			int num6 = default;
			StoryFlowMotionSubmission storyFlowMotionSubmission4 = default;
			int hasMotionSubmission = default;
			StoryFlowMotionSubmission motionSubmission = default;
			int motionSubmitOrder = default;
			while (true)
			{
				int num2;
				StoryFlowMotionSubmission storyFlowMotionSubmission;
				int num4;
				int num8;
				StoryFlowMotionSubmission storyFlowMotionSubmission5;
				switch (num)
				{
				default:
				{
					flag = ((StoryFlowTransformContext)(this)).TrySelectMotionWinner(out *(StoryFlowTransformContext.StoredMotionSubmission*)((UIntPtr)(&storedMotionSubmission)));
					bool flag2 = ((StoryFlowPlacementContext)(_placementContext)).TrySelectWinner(out *(StoryFlowPlacementContext.StoredPlacementSubmission*)((UIntPtr)(&storedPlacementSubmission)));
					reference = ((StoryFlowTransformContext)(this)).SelectReferenceFrameAndTrackEpoch(((flag2 ? ((byte)1) : ((byte)0))) != 0, (storedPlacementSubmission));
					bool flag3 = flag;
					if (!flag)
					{
						num7 = (flag3 ? 1 : 0);
						num = 5;
					}
					else
					{
						num7 = (flag3 ? 1 : 0);
						num = 1;
					}
					break;
				}
				case 3:
					num2 = num3;
					storyFlowMotionSubmission = storyFlowMotionSubmission2;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00fe;
				case 5:
					num8 = num7;
					storyFlowMotionSubmission5 = default;
					goto IL_00ce;
				case 1:
					num8 = num7;
					storyFlowMotionSubmission5 = storedMotionSubmission.submission;
					goto IL_00ce;
				case 6:
				{
					int num5 = num6;
					StoryFlowMotionSubmission storyFlowMotionSubmission3 = storyFlowMotionSubmission4;
					if (!flag)
					{
						storyFlowMotionSubmission2 = storyFlowMotionSubmission3;
						num3 = num5;
						num = 3;
					}
					else
					{
						storyFlowMotionSubmission2 = storyFlowMotionSubmission3;
						num3 = num5;
						num = 0;
					}
					break;
				}
				case 0:
					num2 = num3;
					storyFlowMotionSubmission = storyFlowMotionSubmission2;
					num4 = storedMotionSubmission.submitOrder;
					goto IL_00fe;
				case 4:
					{
						return new StoryFlowTransformResolveRequest((byte)hasMotionSubmission != 0, motionSubmission, motionSubmitOrder, ((StoryFlowPlacementReferenceFrame*)((nint)(&reference)))->isValid, reference);
					}
					IL_00fe:
					motionSubmitOrder = num4;
					motionSubmission = storyFlowMotionSubmission;
					hasMotionSubmission = num2;
					num = 4;
					break;
					IL_00ce:
					storyFlowMotionSubmission4 = storyFlowMotionSubmission5;
					num6 = num8;
					num = 6;
					break;
				}
			}
		}

		private StoryFlowPlacementReferenceFrame SelectReferenceFrameAndTrackEpoch(bool hasPlacementWinner, StoryFlowPlacementContext.StoredPlacementSubmission placementWinner)
		{
			StoryFlowTransformFrameAssembler.ReferenceSelection referenceSelection = StoryFlowTransformFrameAssembler.SelectReference(((hasPlacementWinner ? ((byte)1) : ((byte)0))) != 0, (placementWinner), (_rootMotionStartPlacement), (_rootMotionStartEpochRootTime), ((_hadRealPlacementReference ? ((byte)1) : ((byte)0))) != 0, (_referenceAnchorBuffer));
			_rootMotionStartEpochRootTime = referenceSelection.epochRootTime;
			_hadRealPlacementReference = referenceSelection.hasRealPlacementReference;
			return referenceSelection.frame;
		}

		private bool TrySelectMotionWinner(out StoredMotionSubmission winner)
		{
			switch (0)
			{
			default:
			{
				winner = default;
				bool flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				Dictionary<object, StoredMotionSubmission>.ValueCollection.Enumerator enumerator = ((StoryFlowDepartmentContextBase<StoryFlowMotionSubmission, StoryFlowTransformContext.StoredMotionSubmission>)(this)).storedSubmissions.GetEnumerator();
				try
				{
					StoredMotionSubmission current = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!StoryFlowTransformContext.IsMotionSubmissionPreferred((current), (winner)))
								{
									break;
								}
								goto IL_00b4;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return flag;
							default:
								current = enumerator.Current;
								if (flag)
								{
									num = 0;
									continue;
								}
								goto IL_00b4;
							case 1:
								{
									winner = current;
									flag = (byte)(1) != 0;
									break;
								}
								IL_00b4:
								num = 1;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public unsafe void ResolveAndApplyFrameAfterRemoval()
		{
			bool flag = default;
			bool flag2 = default;
						goto __obf_state_118_default;
			__obf_state_118_0:
				if (!((StoryFlowTransformContext)(this)).IsResolveInputComplete(((flag ? ((byte)1) : ((byte)0))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0))
				{
					return;
				}
				goto __obf_state_118_4;
			__obf_state_118_4:
				((StoryFlowTransformContext)(this)).ResolveAndApplyFrame();
				return;
			__obf_state_118_2:
				if (_resolvedTransformFrame.isValid)
				{
					goto __obf_state_118_6;
				}
				return;
			__obf_state_118_6:
				{
					bool flag3 = _resolvedTransformFrame.lifecyclePolicy == (StoryFlowTransformLifecyclePolicy)ExprUtility.Xor((-2097817526), (-2097817525));
					((StoryFlowTransformRuntime)(_transformRuntime)).ReleaseOutputControl(((flag3 ? ((byte)1) : ((byte)0))) != 0);
					if (flag3)
					{
						goto __obf_state_118_1;
					}
					return;
				}
			__obf_state_118_default:
				flag = ((StoryFlowDepartmentContextBase<StoryFlowMotionSubmission, StoryFlowTransformContext.StoredMotionSubmission>)(this)).submissionCount > 0;
				flag2 = ((StoryFlowDepartmentContextBase<StoryFlowPlacementSubmission, StoryFlowPlacementContext.StoredPlacementSubmission>)(_placementContext)).submissionCount > 0;
				if (!(flag | flag2))
				{
					goto __obf_state_118_5;
				}
				goto IL_007a;
			__obf_state_118_5:
				if (!((StoryFlowRootMotionStartPlacement*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _rootMotionStartPlacement)))->isValid)
				{
					goto __obf_state_118_2;
				}
				goto IL_007a;
			__obf_state_118_1:
				{
					_resolvedTransformFrame = StoryFlowResolvedTransformFrame.Invalid;
					return;
				}
			IL_007a:
				goto __obf_state_118_0;


		}

		private unsafe bool IsResolveInputComplete(bool hasMotionSubmission, bool hasPlacementSubmission)
		{
			return StoryFlowTransformFrameAssembler.IsResolveInputComplete(((hasMotionSubmission ? ((byte)1) : ((byte)0))) != 0, ((hasPlacementSubmission ? ((byte)1) : ((byte)0))) != 0, ((((StoryFlowRootMotionStartPlacement*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _rootMotionStartPlacement)))->isValid ? ((byte)1) : ((byte)0))) != 0, (_resolvedTransformFrame), (_lastPlacementMotionWarpFrame));
		}

		internal void SubmitMotionTracked(StoryFlowMotionSubmission submission, object owner)
		{
			((StoryFlowTransformContext)(this)).PruneRewoundSubmissions((submission.sourceId), (submission.rootTime));
			((StoryFlowDepartmentContextBase<StoryFlowMotionSubmission, StoryFlowTransformContext.StoredMotionSubmission>)(this)).Submit((submission), (owner));
		}

		public unsafe void SubmitPlacement(StoryFlowPlacementSubmission submission, object owner)
		{
			if (owner == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((StoryFlowDepartmentContextBase<StoryFlowPlacementSubmission, StoryFlowPlacementContext.StoredPlacementSubmission>)(_placementContext)).Submit((submission), (owner));
					goto IL_0026;
				default:
					((StoryFlowTransformContext)(this)).PruneRewoundSubmissions((submission.sourceId), (submission.rootTime));
					num = ((!((StoryFlowPlacementSubmission*)((nint)(&submission)))->isValid) ? 0 : 2);
					break;
				case 0:
					((StoryFlowDepartmentContextBase<StoryFlowPlacementSubmission, StoryFlowPlacementContext.StoredPlacementSubmission>)(_placementContext)).RemoveSubmissionsForOwner((owner));
					goto IL_0026;
				case 3:
					{
						((StoryFlowTransformContext)(this)).RequestCommit();
						return;
					}
					IL_0026:
					num = 3;
					break;
				}
			}
		}

		public unsafe void SubmitRootMotionStartPlacement(StoryFlowRootMotionStartPlacement claim, object owner)
		{
			if (owner == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((StoryFlowRootMotionStartPlacement*)((nint)(&claim)))->isValid)
					{
						return;
					}
					break;
				case 0:
					((StoryFlowTransformContext)(this)).PruneRewoundSubmissions((claim.sourceId), (claim.rootTime));
					_rootMotionStartPlacement = claim;
					_rootMotionStartOwner = owner;
					((StoryFlowTransformContext)(this)).RequestCommit();
					return;
				}
				num = 0;
			}
		}

		public void ClearRootMotionStartPlacement(object owner)
		{
			if (owner == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_rootMotionStartOwner != owner)
					{
						return;
					}
					break;
				case 0:
					_rootMotionStartPlacement = default;
					_rootMotionStartOwner = null;
					((StoryFlowTransformContext)(this)).RequestCommit();
					return;
				}
				num = 0;
			}
		}

		private unsafe void PruneRewoundSubmissions(StoryFlowFrameSourceId incomingSourceId, float incomingRootTime)
		{
			bool flag = default;
						goto __obf_state_119_default;
			__obf_state_119_0:
				if (_rootMotionStartPlacement.rootTime > incomingRootTime + 240918158)
				{
					goto __obf_state_119_3;
				}
				goto IL_0122;
			__obf_state_119_5:
				if (_rootMotionStartPlacement.sourceId.cutsceneScopeId == incomingSourceId.cutsceneScopeId)
				{
					goto __obf_state_119_0;
				}
				goto IL_0122;
			__obf_state_119_2:
				((StoryFlowTransformContext)(this)).RequestCommit();
				return;
			__obf_state_119_3:
				_rootMotionStartPlacement = default;
				_rootMotionStartOwner = null;
				flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				goto IL_0122;
			__obf_state_119_1:
				flag = ((StoryFlowTransformContext)(this)).PruneMotionStoreRewound((incomingSourceId.cutsceneScopeId), (incomingRootTime));
				flag |= ((StoryFlowPlacementContext)(_placementContext)).PrunePlacementRewound((incomingSourceId.cutsceneScopeId), (incomingRootTime));
				if (((StoryFlowRootMotionStartPlacement*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _rootMotionStartPlacement)))->isValid)
				{
					goto __obf_state_119_5;
				}
				goto IL_0122;
			__obf_state_119_default:
				{
					if (!((StoryFlowFrameSourceId*)((nint)(&incomingSourceId)))->isValid)
					{
						return;
					}
					goto __obf_state_119_1;
				}
			IL_0122:
				if (flag)
				{
					goto __obf_state_119_2;
				}
				return;


		}

		private bool PruneMotionStoreRewound(int incomingScopeId, float incomingRootTime)
		{
			switch (0)
			{
			default:
			{
				_rewoundOwnerBuffer.Clear();
				Dictionary<object, StoredMotionSubmission>.ValueCollection.Enumerator enumerator = ((StoryFlowDepartmentContextBase<StoryFlowMotionSubmission, StoryFlowTransformContext.StoredMotionSubmission>)(this)).storedSubmissions.GetEnumerator();
				int num;
				try
				{
					StoredMotionSubmission current = default;
					while (true)
					{
						IL_0059:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (current.submission.rootTime > incomingRootTime + 240918158)
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_0041;
							case 2:
								_rewoundOwnerBuffer.Add(current.owner);
								break;
							default:
								current = enumerator.Current;
								if (current.submission.sourceId.cutsceneScopeId == incomingScopeId)
								{
									num = 1;
									continue;
								}
								break;
							}
							goto IL_0059;
							continue;
							end_IL_0041:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				num = 3;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((num2 < _rewoundOwnerBuffer.Count) ? 1 : 0);
						break;
					default:
						num2 = 0;
						goto IL_017b;
					case 1:
						((StoryFlowDepartmentContextBase<StoryFlowMotionSubmission, StoryFlowTransformContext.StoredMotionSubmission>)(this)).RemoveSubmissionsForOwner((_rewoundOwnerBuffer[num2]));
						num2 = ExprUtility.Add((num2), (1));
						goto IL_017b;
					case 0:
						{
							return _rewoundOwnerBuffer.Count > 0;
						}
						IL_017b:
						num = 2;
						break;
					}
				}
			}
			}
		}

		protected override bool OnOwnerReleased(object owner, bool removed)
		{
			bool flag2 = default;
			bool flag = default;
						goto __obf_state_120_default;
			__obf_state_120_3:
				_rootMotionStartPlacement = default;
				_rootMotionStartOwner = null;
				flag2 = (byte)(1) != 0;
				goto IL_0067;
			__obf_state_120_2:
				((StoryFlowStaticHangingsChannel)(_staticHangings)).ApplyPlacementOnlyState((StoryFlowPlacementContext)(_placementContext));
				goto IL_006c;
			__obf_state_120_default:
				flag = ((StoryFlowDepartmentContextBase<StoryFlowPlacementSubmission, StoryFlowPlacementContext.StoredPlacementSubmission>)(_placementContext)).RemoveSubmissionsForOwner((owner));
				flag2 = (byte)(0) != 0;
				if (_rootMotionStartOwner == owner)
				{
					goto __obf_state_120_3;
				}
				goto IL_0067;
			__obf_state_120_1:
				{
					return removed | flag | flag2;
				}
			IL_006c:
				goto __obf_state_120_1;
			IL_0067:
				if (flag)
				{
					goto __obf_state_120_2;
				}
				goto IL_006c;


		}

		public bool HasPlacementForOwner(object owner)
		{
			return ((StoryFlowDepartmentContextBase<StoryFlowPlacementSubmission, StoryFlowPlacementContext.StoredPlacementSubmission>)(_placementContext)).HasSubmissionForOwner((owner));
		}

		private unsafe int CountPlacementAnchors()
		{
			int num = 1;
			StoryFlowPlacementBranchAnchor[] branchAnchors = default;
			StoryFlowPlacementContext.StoredPlacementSubmission storedPlacementSubmission = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					branchAnchors = storedPlacementSubmission.submission.branchAnchors;
					num = ((branchAnchors == null) ? 2 : 0);
					break;
				case 2:
					return 0;
				default:
					num = ((!((StoryFlowPlacementContext)(_placementContext)).TrySelectWinner(out *(StoryFlowPlacementContext.StoredPlacementSubmission*)((UIntPtr)(&storedPlacementSubmission)))) ? 3 : 4);
					break;
				case 3:
					return 0;
				case 0:
					return branchAnchors.Length;
				}
			}
		}

		public override void Clear()
		{
			((StoryFlowDepartmentContextBase<StoryFlowMotionSubmission, StoryFlowTransformContext.StoredMotionSubmission>)(this)).Clear();
			((StoryFlowTransformRuntime)(_transformRuntime)).Clear();
			_resolvedTransformFrame = StoryFlowResolvedTransformFrame.Invalid;
			_actor = null;
			_lastPlacementMotionWarpFrame = default;
			((StoryFlowDepartmentContextBase<StoryFlowPlacementSubmission, StoryFlowPlacementContext.StoredPlacementSubmission>)(_placementContext)).Clear();
			((StoryFlowTransformFrameResolver)(_frameResolver)).Clear();
			((StoryFlowCommitVersionCheckpoint)(_commitCheckpoint)).Reset();
			_rootMotionStartPlacement = default;
			_rootMotionStartOwner = null;
			_rootMotionStartEpochRootTime = -1957450635;
			_hadRealPlacementReference = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((StoryFlowStaticHangingsChannel)(_staticHangings)).Clear();
		}

		protected override StoryFlowMotionSubmission PrepareSubmission(StoryFlowMotionSubmission submission)
		{
			return submission;
		}

		protected override bool AreEquivalent(StoredMotionSubmission previousSubmission, StoryFlowMotionSubmission currentSubmission)
		{
			return StoryFlowTransformSubmissionEquivalence.AreEquivalent((previousSubmission.submission), (currentSubmission));
		}

		protected override StoredMotionSubmission CreateStoredSubmission(object owner, StoryFlowMotionSubmission submission, int submitOrder)
		{
			return new StoredMotionSubmission(owner, submission, submitOrder);
		}

		private static bool IsMotionSubmissionPreferred(StoredMotionSubmission candidate, StoredMotionSubmission current)
		{
			return ((candidate.submitOrder < current.submitOrder) ? 1 : 0) == 0;
		}
	}
}
