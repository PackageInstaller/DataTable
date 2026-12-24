namespace StoryFlowSequencer
{
	internal sealed class StoryFlowAnimationContext : StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>
	{
		internal readonly struct StoredAnimationSubmission(object owner, StoryFlowAnimationSubmission submission, int submitOrder)
		{
			public readonly object owner = owner;

			public readonly StoryFlowAnimationSubmission submission = submission;

			public readonly int submitOrder = submitOrder;
		}

		private readonly IStoryFlowCharacterChannelPorts _ports;

		private readonly StoryFlowAnimationRuntime _animationRuntime = new StoryFlowAnimationRuntime();

		private readonly StoryFlowAnimationFrameResolver _frameResolver = new StoryFlowAnimationFrameResolver();

		private readonly StoryFlowAnimationGraphSettingsBuilder _graphSettingsBuilder = new StoryFlowAnimationGraphSettingsBuilder();

		private GameObject _actor;

		private static readonly object DispatchTicketConsumer = new object();

		private readonly StoryFlowCommitVersionCheckpoint _commitCheckpoint = new StoryFlowCommitVersionCheckpoint();

		private readonly StoryFlowSubmissionBufferPool<StoryFlowAnimationPlayableClipBinding> _clipBindingsPool;

		private readonly StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState> _poseStatesPool;

		private bool _hasCommittedPoseLayers;

		public bool hasGraph => ((StoryFlowAnimationRuntime)(_animationRuntime)).hasGraph;

		public IList<StoryFlowResolvedAnimationLayerFrame> resolvedFrames => ((StoryFlowAnimationFrameResolver)(_frameResolver)).resolvedFrames;

		public int resolvedLayerCount => ((StoryFlowAnimationFrameResolver)(_frameResolver)).resolvedLayerCount;

		public int graphLayerCount => ((StoryFlowAnimationRuntime)(_animationRuntime)).graphLayerCount;

		public bool hasPendingSubmissionChanges => ((StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>)(this)).HasFreshInputPending((null), (DispatchTicketConsumer));

		public bool needsRealtimeEvaluation => ((StoryFlowAnimationRuntime)(_animationRuntime)).needsRealtimeEvaluation;

		public bool hasCommittedPoseLayers => _hasCommittedPoseLayers;

		public StoryFlowAnimationContext(GameObject actor, IStoryFlowCharacterChannelPorts ports)
		{
			_actor = actor;
			_ports = ports;
			_clipBindingsPool = ((StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>)(this)).CreateBufferPool<StoryFlowAnimationPlayableClipBinding>();
			_poseStatesPool = ((StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>)(this)).CreateBufferPool<StoryFlowAnimationClipState>();
		}

		public unsafe void SubmitAnimation(StoryFlowAnimationSubmission submission, object owner)
		{
			int num = 12;
			List<StoryFlowAnimationClipState> list = default;
			object obj = default;
			List<StoryFlowAnimationPlayableClipBinding> list2 = default;
			bool flag2 = default;
			int num4 = default;
			bool flag = default;
			object obj4 = default;
			int num3 = default;
			while (true)
			{
				object obj3;
				object obj2;
				int num2;
				int num5;
				switch (num)
				{
				case 7:
					obj3 = ((StoryFlowSubmissionBufferPool<StoryFlowAnimationPlayableClipBinding>)(_clipBindingsPool)).BeginBuild((owner), (IList<StoryFlowAnimationPlayableClipBinding>)(submission.clipBindings));
					goto IL_0230;
				case 5:
					list = (List<StoryFlowAnimationClipState>)obj;
					if (((StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>)(this)).Submit((((StoryFlowAnimationSubmission*)((nint)(&submission)))->WithClipStateLists((IList<StoryFlowAnimationPlayableClipBinding>)(list2), (IList<StoryFlowAnimationClipState>)(list))), (owner)).stored)
					{
						if (list2 != null)
						{
							num = 3;
							break;
						}
						goto IL_016f;
					}
					return;
				case 0:
					flag2 = (byte)num4 != 0;
					if (owner != null && (flag || flag2))
					{
						if (flag)
						{
							num = 7;
							break;
						}
						obj3 = null;
						goto IL_0230;
					}
					num = 11;
					break;
				case 8:
					obj2 = ((StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState>)(_poseStatesPool)).BeginBuild((owner), (IList<StoryFlowAnimationClipState>)(submission.poseStates));
					goto IL_023e;
				case 4:
					((StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState>)(_poseStatesPool)).CommitStored((owner));
					return;
				case 9:
					list2 = (List<StoryFlowAnimationPlayableClipBinding>)obj4;
					if (flag2)
					{
						num = 8;
						break;
					}
					obj2 = null;
					goto IL_023e;
				case 6:
					num2 = ((submission.poseStates.Count > 0) ? 1 : 0);
					goto IL_0222;
				default:
					num = ((submission.clipBindings == null) ? 13 : 2);
					break;
				case 13:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0214;
				case 11:
					((StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>)(this)).Submit((submission), (owner));
					return;
				case 2:
					num5 = ((submission.clipBindings.Count > 0) ? 1 : 0);
					goto IL_0214;
				case 10:
					flag = (byte)num3 != 0;
					num = ((submission.poseStates == null) ? 1 : 6);
					break;
				case 1:
					num2 = 0;
					goto IL_0222;
				case 3:
					{
						((StoryFlowSubmissionBufferPool<StoryFlowAnimationPlayableClipBinding>)(_clipBindingsPool)).CommitStored((owner));
						goto IL_016f;
					}
					IL_023e:
					obj = obj2;
					num = 5;
					break;
					IL_0214:
					num3 = num5;
					num = 10;
					break;
					IL_016f:
					if (list != null)
					{
						num = 4;
						break;
					}
					return;
					IL_0230:
					obj4 = obj3;
					num = 9;
					break;
					IL_0222:
					num4 = num2;
					num = 0;
					break;
				}
			}
		}

		public Animator BindActor(GameObject actor)
		{
			_actor = actor;
			return ((StoryFlowAnimationRuntime)(_animationRuntime)).BindActor((GameObject)(actor));
		}

		public void HandleOwnerSubmissionRemoved(bool hasRemainingOwners)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((IStoryFlowChannelCommitScheduler)(_ports)).RequestCommit();
					return;
				}
				((StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>)(this)).MarkStoreChanged();
				if (hasRemainingOwners)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		internal unsafe float GetBodyFaceOverrideWeight()
		{
			int num = 0;
			StoryFlowAnimationSubmission storyFlowAnimationSubmission = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((StoryFlowAnimationContext)(this)).TryResolveLayerWinner((StoryFlowAnimationLayerType)(0), out *(StoryFlowAnimationSubmission*)((UIntPtr)(&storyFlowAnimationSubmission))))
					{
						return 1913848805;
					}
					break;
				case 1:
					return Mathf.Clamp01((((StoryFlowAnimationPlayableGraphSettings*)((nint)(&storyFlowAnimationSubmission.settings)))->GetLayerSettingsOrDefault((StoryFlowAnimationLayerType)(ExprUtility.Multiply((-1691519837), (0)))).bodyFaceOverrideWeight));
				}
				num = 1;
			}
		}

		internal unsafe bool TryGetLayerPoseStates(StoryFlowAnimationLayerType layerType, List<StoryFlowAnimationClipState> results)
		{
			int num = 6;
			IList<StoryFlowAnimationClipState> poseStates = default;
			int num2 = default;
			StoryFlowAnimationSubmission storyFlowAnimationSubmission = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					results.Add(poseStates[num2]);
					num2 += 1;
					goto IL_00d2;
				case 0:
					num2 = 0;
					goto IL_00d2;
				case 4:
					poseStates = storyFlowAnimationSubmission.poseStates;
					if (poseStates != null)
					{
						num = 0;
						break;
					}
					goto IL_00c7;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					results.Clear();
					num = (((StoryFlowAnimationContext)(this)).TryResolveLayerWinner((StoryFlowAnimationLayerType)((int)layerType), out *(StoryFlowAnimationSubmission*)((UIntPtr)(&storyFlowAnimationSubmission))) ? 4 : 5);
					break;
				case 3:
					if (num2 < poseStates.Count)
					{
						num = 1;
						break;
					}
					goto IL_00c7;
				case 2:
					{
						return (byte)(1) != 0;
					}
					IL_00c7:
					num = 2;
					break;
					IL_00d2:
					num = 3;
					break;
				}
			}
		}

		private unsafe bool TryResolveLayerWinner(StoryFlowAnimationLayerType layerType, out StoryFlowAnimationSubmission winner)
		{
			switch (0)
			{
			default:
			{
				winner = default;
				bool flag = (byte)(0) != 0;
				StoredAnimationSubmission storedAnimationSubmission = default;
				Dictionary<object, StoredAnimationSubmission>.ValueCollection.Enumerator enumerator = ((StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>)(this)).storedSubmissions.GetEnumerator();
				try
				{
					StoredAnimationSubmission current = default;
					while (true)
					{
						IL_00ae:
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0052;
								}
								num = 1;
								continue;
							case 0:
								storedAnimationSubmission = current;
								flag = (byte)(1) != 0;
								break;
							default:
								current = enumerator.Current;
								if (current.submission.layerType != layerType)
								{
									break;
								}
								if (flag)
								{
									num = 2;
									continue;
								}
								goto IL_00d2;
							case 2:
								{
									if (!StoryFlowAnimationSubmissionPriority.IsPreferred(in *(StoryFlowAnimationContext.StoredAnimationSubmission*)((UIntPtr)(&current)), in *(StoryFlowAnimationContext.StoredAnimationSubmission*)((UIntPtr)(&storedAnimationSubmission))))
									{
										break;
									}
									goto IL_00d2;
								}
								IL_00d2:
								num = 0;
								continue;
							}
							goto IL_00ae;
							continue;
							end_IL_0052:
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
				switch (flag ? 1 : 0)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					winner = storedAnimationSubmission.submission;
					return (byte)(1) != 0;
				}
			}
			}
		}

		internal void SetEyesOverride(AnimationClip clip, float frameTime, float weight)
		{
			((StoryFlowAnimationRuntime)(_animationRuntime)).SetEyesOverride((AnimationClip)(clip), (frameTime), (weight));
		}

		public bool TryPrepareCommitFrame(int commitVersion, out StoryFlowAnimationCommitFrame commitFrame)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = (((StoryFlowCommitVersionCheckpoint)(_commitCheckpoint)).TryBegin((commitVersion)) ? 4 : 3);
					break;
				case 2:
					commitFrame = new StoryFlowAnimationCommitFrame(commitVersion, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, (byte)(0) != 0, ((StoryFlowAnimationFrameResolver)(_frameResolver)).resolvedFrames);
					return (byte)(1) != 0;
				case 3:
					commitFrame = default;
					return (byte)(0) != 0;
				case 4:
					num = ((((StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>)(this)).submissionCount <= 0) ? 2 : 0);
					break;
				case 0:
				{
					bool hasNewSubmission = ((StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>)(this)).TryConsumeFreshInput((null), (DispatchTicketConsumer));
					((StoryFlowAnimationFrameResolver)(_frameResolver)).SetProceduralMouthOverrideWeight((((IStoryFlowChannelReadPorts)(_ports)).GetProceduralMouthOverrideWeight()));
					IList<StoryFlowResolvedAnimationLayerFrame> frames = ((StoryFlowAnimationFrameResolver)(_frameResolver)).Resolve((Dictionary<object, StoryFlowAnimationContext.StoredAnimationSubmission>.ValueCollection)(((StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>)(this)).storedSubmissions));
					commitFrame = new StoryFlowAnimationCommitFrame(commitVersion, (byte)(0) != 0, hasNewSubmission, frames);
					return (byte)(1) != 0;
				}
				}
			}
		}

		public void CompleteCommitFrame(StoryFlowAnimationCommitFrame commitFrame, StoryFlowMotionOutputPolicy motionOutputPolicy)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					_hasCommittedPoseLayers = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				default:
					num = ((!commitFrame.isEmpty) ? 2 : 0);
					break;
				case 2:
					_hasCommittedPoseLayers = StoryFlowAnimationContext.HasPoseLayer((IList<StoryFlowResolvedAnimationLayerFrame>)(commitFrame.frames));
					((StoryFlowAnimationContext)(this)).DispatchAnimation((IList<StoryFlowResolvedAnimationLayerFrame>)(commitFrame.frames), ((commitFrame.hasNewSubmission ? ((byte)1) : ((byte)0))) != 0, (motionOutputPolicy));
					return;
				}
			}
		}

		private unsafe static bool HasPoseLayer(IList<StoryFlowResolvedAnimationLayerFrame> frames)
		{
			int num = ((frames == null) ? 1 : 4);
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = 0;
					goto IL_002f;
				case 5:
					num = ((num2 >= frames.Count) ? 6 : 2);
					break;
				case 2:
				{
					StoryFlowResolvedAnimationLayerFrame storyFlowResolvedAnimationLayerFrame = frames[num2];
					num = ((!((StoryFlowResolvedAnimationLayerFrame*)((nint)(&storyFlowResolvedAnimationLayerFrame)))->hasPose) ? 0 : 3);
					break;
				}
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num2 += 1;
					goto IL_002f;
				case 6:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_002f:
					num = 5;
					break;
				}
			}
		}

		public void EvaluatePoseBaselineForExternalSolvers()
		{
			((StoryFlowAnimationRuntime)(_animationRuntime)).EvaluatePoseBaseline();
		}

		internal void RefreshCurrentOutput(StoryFlowRuntimeRefreshArgs args, bool requiresPoseBaseline)
		{
			((StoryFlowAnimationRuntime)(_animationRuntime)).RefreshCurrentOutput((args), ((requiresPoseBaseline ? ((byte)1) : ((byte)0))) != 0);
		}

		internal void SetAnimatorRootMotionDisabled(bool disabled)
		{
			((StoryFlowAnimationRuntime)(_animationRuntime)).SetAnimatorRootMotionDisabled(((disabled ? ((byte)1) : ((byte)0))) != 0);
		}

		public void Destroy()
		{
			((StoryFlowAnimationRuntime)(_animationRuntime)).DestroyGraph();
			((StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>)(this)).Clear();
			((StoryFlowAnimationFrameResolver)(_frameResolver)).Clear();
			((StoryFlowAnimationGraphSettingsBuilder)(_graphSettingsBuilder)).Clear();
			_hasCommittedPoseLayers = (byte)(0) != 0;
			((StoryFlowCommitVersionCheckpoint)(_commitCheckpoint)).Reset();
		}

		protected override void OnSubmitted(StoryFlowDepartmentSubmitResult<StoryFlowAnimationSubmission> result)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!result.stored)
					{
						return;
					}
					break;
				case 1:
					((IStoryFlowChannelCommitScheduler)(_ports)).RequestCommit();
					return;
				}
				num = 1;
			}
		}

		private void DispatchAnimation(IList<StoryFlowResolvedAnimationLayerFrame> frames, bool hasNewSubmission, StoryFlowMotionOutputPolicy motionOutputPolicy)
		{
			int num = 5;
			StoryFlowAnimationPlayableGraphSettings storyFlowAnimationPlayableGraphSettings = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((StoryFlowAnimationRuntime)(_animationRuntime)).BuildGraph((GameObject)(_actor), (((StoryFlowAnimationGraphSettingsBuilder)(_graphSettingsBuilder)).Build()), ((motionOutputPolicy.disableAnimatorRootMotion ? ((byte)1) : ((byte)0))) != 0))
					{
						return;
					}
					goto IL_006d;
				case 4:
					((IStoryFlowChannelCommitScheduler)(_ports)).RequestCommit();
					return;
				default:
					((StoryFlowAnimationFrameResolver)(_frameResolver)).BuildGraphSettings((IList<StoryFlowResolvedAnimationLayerFrame>)(frames), (StoryFlowAnimationGraphSettingsBuilder)(_graphSettingsBuilder));
					num = (((StoryFlowAnimationRuntime)(_animationRuntime)).hasGraph ? 1 : 0);
					break;
				case 3:
					storyFlowAnimationPlayableGraphSettings = ((StoryFlowAnimationRuntime)(_animationRuntime)).ApplyFramesAndEvaluate((IList<StoryFlowResolvedAnimationLayerFrame>)(frames), ((hasNewSubmission ? ((byte)1) : ((byte)0))) != 0, (StoryFlowAnimationGraphSettingsBuilder)(_graphSettingsBuilder));
					if (_hasCommittedPoseLayers)
					{
						num = 2;
						break;
					}
					goto IL_0113;
				case 6:
					if (((StoryFlowAnimationRuntime)(_animationRuntime)).needsRealtimeEvaluation)
					{
						num = 4;
						break;
					}
					return;
				case 1:
					((StoryFlowAnimationRuntime)(_animationRuntime)).SetAnimatorRootMotionDisabled(((motionOutputPolicy.disableAnimatorRootMotion ? ((byte)1) : ((byte)0))) != 0);
					goto IL_006d;
				case 2:
					{
						((StoryFlowAnimationRuntime)(_animationRuntime)).RememberPoseBaseline((storyFlowAnimationPlayableGraphSettings));
						goto IL_0113;
					}
					IL_006d:
					num = 3;
					break;
					IL_0113:
					num = 6;
					break;
				}
			}
		}

		public StoryFlowRuntimeSubmissionDebugSnapshot[] CreateSubmissionDebugSnapshots()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>)(this)).submissionCount <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return StoryFlowRuntimeSubmissionDebugSnapshot.EmptyArray;
					}
					break;
				case 0:
				{
					List<StoryFlowRuntimeSubmissionDebugSnapshot> list = new List<StoryFlowRuntimeSubmissionDebugSnapshot>(((StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>)(this)).submissionCount);
					Dictionary<object, StoredAnimationSubmission>.Enumerator enumerator = ((StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>)(this)).storedSubmissionPairs.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00d6:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_007e;
								}
								KeyValuePair<object, StoredAnimationSubmission> current = enumerator.Current;
								StoredAnimationSubmission value = current.Value;
								list.Add(StoryFlowRuntimeSubmissionDebugSnapshot.Create((string)(StoryFlowRuntimeOwnerDebugSnapshot.GetOwnerName((current.Key))), (value), ((((StoryFlowAnimationFrameResolver)(_frameResolver)).IsResolvedWinner((value)) ? ((byte)1) : ((byte)0))) != 0));
								goto IL_00d6;
								continue;
								end_IL_007e:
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
						_ => list.ToArray(), 
					};
				}
				}
				num = 0;
			}
		}

		public StoryFlowRuntimeResolvedLayerDebugSnapshot[] CreateResolvedLayerDebugSnapshots()
		{
			return ((StoryFlowAnimationFrameResolver)(_frameResolver)).CreateResolvedLayerDebugSnapshots();
		}

		public void GetDebugLayerSnapshots(List<StoryFlowAnimationGraphLayerDebugSnapshot> results)
		{
			((StoryFlowAnimationRuntime)(_animationRuntime)).GetDebugLayerSnapshots((List<StoryFlowAnimationGraphLayerDebugSnapshot>)(results));
		}

		public void GetDebugLayerTransitionEntries(List<StoryFlowAnimationLayerTransitionDebugEntry> results)
		{
			((StoryFlowAnimationRuntime)(_animationRuntime)).GetDebugLayerTransitionEntries((List<StoryFlowAnimationLayerTransitionDebugEntry>)(results));
		}

		protected override StoryFlowAnimationSubmission PrepareSubmission(StoryFlowAnimationSubmission submission)
		{
						goto __obf_state_67_default;
			__obf_state_67_default:
				if (StoryFlowAnimationContext.IsListSafe<StoryFlowAnimationPlayableClipBinding>((IList<StoryFlowAnimationPlayableClipBinding>)(submission.clipBindings), (StoryFlowSubmissionBufferPool<StoryFlowAnimationPlayableClipBinding>)(_clipBindingsPool)))
				{
					goto __obf_state_67_1;
				}
				goto IL_003c;
			__obf_state_67_1:
				if (StoryFlowAnimationContext.IsListSafe<StoryFlowAnimationClipState>((IList<StoryFlowAnimationClipState>)(submission.poseStates), (StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState>)(_poseStatesPool)))
				{
					return submission;
				}
				goto IL_003c;
			__obf_state_67_2:
				{
					return StoryFlowAnimationContext.CloneSubmission((submission));
				}
			IL_003c:
				goto __obf_state_67_2;


		}

		private static bool IsListSafe<TState>(IList<TState> list, StoryFlowSubmissionBufferPool<TState> pool)
		{
			if (list != null && list.Count != 0)
			{
				return pool.Owns(list);
			}
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		protected override bool AreEquivalent(StoredAnimationSubmission previousSubmission, StoryFlowAnimationSubmission currentSubmission)
		{
			return StoryFlowAnimationContext.AreSubmissionsEquivalent((previousSubmission.submission), (currentSubmission));
		}

		protected override StoredAnimationSubmission CreateStoredSubmission(object owner, StoryFlowAnimationSubmission submission, int submitOrder)
		{
			return new StoredAnimationSubmission(owner, submission, submitOrder);
		}

		private static StoryFlowAnimationSubmission CloneSubmission(StoryFlowAnimationSubmission submission)
		{
			return new StoryFlowAnimationSubmission(submission.trackId, submission.sourceId, submission.stateKind, submission.layerType, submission.layerPriority, submission.rootTime, submission.previousRootTime, StoryFlowAnimationStateUtility.CopyList((IList<StoryFlowAnimationPlayableClipBinding>)(submission.clipBindings)), StoryFlowAnimationStateUtility.CopyList((IList<StoryFlowAnimationClipState>)(submission.poseStates)), submission.settings, submission.disableAnimatorRootMotion, submission.interactiveLayerMuteActive, submission.transitionDuration, submission.transitionCurve, submission.transitionMode);
		}

		private unsafe static bool AreSubmissionsEquivalent(StoryFlowAnimationSubmission left, StoryFlowAnimationSubmission right)
		{
						goto __obf_state_68_default;
			__obf_state_68_8:
				if (StoryFlowAnimationStateUtility.AreClipBindingsEquivalent((IList<StoryFlowAnimationPlayableClipBinding>)(left.clipBindings), (IList<StoryFlowAnimationPlayableClipBinding>)(right.clipBindings)))
				{
					goto __obf_state_68_2;
				}
				goto IL_0200;
			__obf_state_68_0:
				if (Mathf.Approximately((left.rootTime), (right.rootTime)))
				{
					goto IL_0197;
				}
				goto IL_0200;
			__obf_state_68_12:
				if (left.disableAnimatorRootMotion == right.disableAnimatorRootMotion)
				{
					goto __obf_state_68_4;
				}
				goto IL_0200;
			__obf_state_68_default:
				if (((StoryFlowFrameSourceId*)((nint)(&left.sourceId)))->Equals((right.sourceId)))
				{
					goto __obf_state_68_9;
				}
				goto IL_0200;
			__obf_state_68_9:
				if (left.stateKind == right.stateKind)
				{
					goto __obf_state_68_14;
				}
				goto IL_0200;
			__obf_state_68_3:
				if (StoryFlowAnimationContext.AreSettingsEquivalent((left.settings), (right.settings)))
				{
					goto __obf_state_68_8;
				}
				goto IL_0200;
			__obf_state_68_2:
				return StoryFlowAnimationStateUtility.AreStatesEquivalent((IList<StoryFlowAnimationClipState>)(left.poseStates), (IList<StoryFlowAnimationClipState>)(right.poseStates), (((byte)(1))) != 0);
			__obf_state_68_1:
				if (!StoryFlowAnimationSampleTimeResolver.HasRealtimeSampling((IList<StoryFlowAnimationClipState>)(left.poseStates)))
				{
					goto __obf_state_68_0;
				}
				goto IL_0197;
			__obf_state_68_13:
				if (left.layerPriority == right.layerPriority)
				{
					goto __obf_state_68_1;
				}
				goto IL_0200;
			__obf_state_68_7:
				if (left.transitionCurve == right.transitionCurve)
				{
					goto __obf_state_68_5;
				}
				goto IL_0200;
			__obf_state_68_5:
				if (left.transitionMode == right.transitionMode)
				{
					goto __obf_state_68_3;
				}
				goto IL_0200;
			__obf_state_68_4:
				if (left.interactiveLayerMuteActive == right.interactiveLayerMuteActive)
				{
					goto __obf_state_68_10;
				}
				goto IL_0200;
			__obf_state_68_10:
				if (Mathf.Approximately((left.transitionDuration), (right.transitionDuration)))
				{
					goto __obf_state_68_7;
				}
				goto IL_0200;
			__obf_state_68_14:
				if (left.layerType == right.layerType)
				{
					goto __obf_state_68_13;
				}
				goto IL_0200;
			__obf_state_68_6:
				{
					return (byte)(0) != 0;
				}
			IL_0197:
				goto __obf_state_68_12;
			IL_0200:
				goto __obf_state_68_6;


		}

		private static bool AreSettingsEquivalent(StoryFlowAnimationPlayableGraphSettings left, StoryFlowAnimationPlayableGraphSettings right)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return StoryFlowAnimationContext.AreLayerSettingsCollectionsEquivalent((left), (right));
				case 0:
					return (byte)(0) != 0;
				}
				num = ((!StoryFlowAnimationContext.AreGlobalSettingsEquivalent((left.globalSettings), (right.globalSettings))) ? 0 : 2);
			}
		}

		private unsafe static bool AreLayerSettingsCollectionsEquivalent(StoryFlowAnimationPlayableGraphSettings left, StoryFlowAnimationPlayableGraphSettings right)
		{
			int num = 1;
			StoryFlowAnimationLayerSettings current = default;
			StoryFlowAnimationLayerSettings storyFlowAnimationLayerSettings = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((StoryFlowAnimationPlayableGraphSettings*)((nint)(&left)))->layerSettingsCount == ((StoryFlowAnimationPlayableGraphSettings*)((nint)(&right)))->layerSettingsCount) ? 0 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
				{
					Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings>.ValueCollection.Enumerator enumerator = ((StoryFlowAnimationPlayableGraphSettings*)((nint)(&left)))->GetConfiguredLayerSettings().GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ac:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									goto IL_009c;
								case 3:
									return (byte)(0) != 0;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0083;
								default:
									current = enumerator.Current;
									if (((StoryFlowAnimationPlayableGraphSettings*)((nint)(&right)))->TryGetLayerSettings((StoryFlowAnimationLayerType)((int)current.layerType), out *(StoryFlowAnimationLayerSettings*)((UIntPtr)(&storyFlowAnimationLayerSettings))))
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_0105;
								IL_009c:
								if (StoryFlowAnimationContext.AreLayerSettingsEquivalent((current), (storyFlowAnimationLayerSettings)))
								{
									goto IL_00ac;
								}
								goto IL_0105;
								IL_0105:
								num = 3;
								continue;
								end_IL_0083:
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
						_ => (byte)(1) != 0, 
					};
				}
				}
			}
		}

		private static bool AreGlobalSettingsEquivalent(StoryFlowAnimationGraphGlobalSettings left, StoryFlowAnimationGraphGlobalSettings right)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return left.requiresRealtimeSampling == right.requiresRealtimeSampling;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((left.keepAnimatorController == right.keepAnimatorController) ? 1 : 0);
			}
		}

		private static bool AreLayerSettingsEquivalent(StoryFlowAnimationLayerSettings left, StoryFlowAnimationLayerSettings right)
		{
						goto __obf_state_69_default;
			__obf_state_69_9:
				if ((UnityEngine.Object)(left.faceBlendShapeMaskProfile) == (UnityEngine.Object)(right.faceBlendShapeMaskProfile))
				{
					goto __obf_state_69_7;
				}
				goto IL_0041;
			__obf_state_69_4:
				if (left.applyFootIK == right.applyFootIK)
				{
					goto __obf_state_69_3;
				}
				goto IL_0041;
			__obf_state_69_6:
				if ((UnityEngine.Object)(left.mask) == (UnityEngine.Object)(right.mask))
				{
					goto __obf_state_69_8;
				}
				goto IL_0041;
			__obf_state_69_7:
				return Mathf.Approximately((left.bodyFaceOverrideWeight), (right.bodyFaceOverrideWeight));
			__obf_state_69_5:
				if (left.priority == right.priority)
				{
					goto __obf_state_69_1;
				}
				goto IL_0041;
			__obf_state_69_3:
				if (left.normalizeOverlappedClipWeights == right.normalizeOverlappedClipWeights)
				{
					goto __obf_state_69_9;
				}
				goto IL_0041;
			__obf_state_69_1:
				if (Mathf.Approximately((left.weight), (right.weight)))
				{
					goto __obf_state_69_6;
				}
				goto IL_0041;
			__obf_state_69_default:
				if (left.layerType == right.layerType)
				{
					goto __obf_state_69_5;
				}
				goto IL_0041;
			__obf_state_69_8:
				if (left.blendMode == right.blendMode)
				{
					goto __obf_state_69_4;
				}
				goto IL_0041;
			__obf_state_69_2:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0041:
				goto __obf_state_69_2;


		}
	}
}
