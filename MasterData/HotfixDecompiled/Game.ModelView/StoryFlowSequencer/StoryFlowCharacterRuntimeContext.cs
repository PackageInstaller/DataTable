namespace StoryFlowSequencer
{
	public sealed class StoryFlowCharacterRuntimeContext : IStoryFlowDeferredCommitTarget, IStoryFlowCharacterChannelPorts, IStoryFlowActorScope, IStoryFlowChannelReadPorts, IStoryFlowChannelWritePorts, IStoryFlowChannelCommitScheduler
	{
		private readonly struct CommitEntry(IStoryFlowDepartmentOwnerScope department, StoryFlowCharacterCommitStage stage, Action commitFrame, Action onOwnerSubmissionRemoved, bool requestsRecommitOnRelease)
		{
			public readonly IStoryFlowDepartmentOwnerScope department = department;

			public readonly StoryFlowCharacterCommitStage stage = stage;

			public readonly Action commitFrame = commitFrame;

			public readonly Action onOwnerSubmissionRemoved = onOwnerSubmissionRemoved;

			public readonly bool requestsRecommitOnRelease = requestsRecommitOnRelease;
		}

		private readonly StoryFlowTransformContext _transformContext;

		private readonly StoryFlowAnimationContext _animationContext;

		private readonly HashSet<object> _owners = new HashSet<object>();

		private readonly List<IStoryFlowDepartmentOwnerScope> _departments = new List<IStoryFlowDepartmentOwnerScope>();

		public readonly GameObject actor;

		private readonly List<CommitEntry> _commitEntries = new List<CommitEntry>();

		private int _currentCommitVersion;

		private StoryFlowFaceDetailContext _faceDetailContext;

		private IStoryFlowFaceDetailBackend _faceDetailBackend;

		private bool _hasLoggedFaceDetailInitFailure;

		private StoryFlowHandheldContext _handheldContext;

		private StoryFlowHandOverrideContext _handOverrideContext;

		private StoryFlowIKContext _ikContext;

		private StoryFlowLookAtContext _lookAtContext;

		private StoryFlowFImpossibleLookAtBackend _lookAtBackend;

		private StoryFlowLookAtSetting _selfOwnedLookAtSetting;

		private StoryFlowProceduralEyesContext _proceduralEyesContext;

		private StoryFlowProceduralMouthContext _proceduralMouthContext;

		GameObject IStoryFlowActorScope.actor => actor;

		public bool hasAnimationGraph => ((StoryFlowAnimationContext)(_animationContext)).hasGraph;

		public int ownerCount => ((HashSet<object>)(_owners)).Count;

		public int totalStaleOwnerTicketCount
		{
			get
			{
				int num = 1;
				int num3 = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (num3 < _departments.Count)
						{
							num = 2;
							continue;
						}
						return num2;
					default:
						num2 = 0;
						num3 = 0;
						break;
					case 2:
						num2 = ExprUtility.Add((num2), (((IStoryFlowDepartmentOwnerScope)(_departments[num3])).staleOwnerTicketCount));
						num3 = ExprUtility.Add((num3), (1));
						break;
					}
					num = 0;
				}
			}
		}

		public int submissionCount => ((StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>)(_animationContext)).submissionCount;

		public int motionSubmissionCount => ((StoryFlowDepartmentContextBase<StoryFlowMotionSubmission, StoryFlowTransformContext.StoredMotionSubmission>)(_transformContext)).submissionCount;

		public int resolvedLayerCount => ((StoryFlowAnimationContext)(_animationContext)).resolvedLayerCount;

		public int graphLayerCount => ((StoryFlowAnimationContext)(_animationContext)).graphLayerCount;

		public bool hasPendingSubmissionChanges => ((StoryFlowAnimationContext)(_animationContext)).hasPendingSubmissionChanges;

		public bool needsRealtimeEvaluation => ((StoryFlowAnimationContext)(_animationContext)).needsRealtimeEvaluation;

		private bool needsIKAnimationBaseline
		{
			get
			{
								goto __obf_state_62_default;
				__obf_state_62_2:
					if (((StoryFlowIKContext)(_ikContext)).hasActiveLayerOutput)
					{
						goto __obf_state_62_0;
					}
					goto IL_0072;
				__obf_state_62_0:
					return (((StoryFlowAnimationContext)(_animationContext)).hasCommittedPoseLayers ? 1 : 0) == 0;
				__obf_state_62_default:
					if (_ikContext != null)
					{
						goto __obf_state_62_2;
					}
					goto IL_0072;
				__obf_state_62_3:
					{
						return (byte)(0) != 0;
					}
				IL_0072:
					goto __obf_state_62_3;


			}
		}

		public bool hasFaceDetail => _faceDetailContext != null;

		public bool hasIK => _ikContext != null;

		public bool hasLookAt => _lookAtContext != null;

		internal StoryFlowProceduralEyesContext proceduralEyesContext => _proceduralEyesContext;

		internal StoryFlowProceduralMouthContext proceduralMouthContext => _proceduralMouthContext;

		void IStoryFlowDeferredCommitTarget.CommitDeferredFrame(int commitVersion)
		{
			((StoryFlowCharacterRuntimeContext)(this)).CommitFrame((commitVersion));
		}

		float IStoryFlowChannelReadPorts.GetBodyFaceOverrideWeight()
		{
			return ((StoryFlowCharacterRuntimeContext)(this)).GetBodyFaceOverrideWeight();
		}

		bool IStoryFlowChannelReadPorts.TryGetLayerPoseStates(StoryFlowAnimationLayerType layerType, List<StoryFlowAnimationClipState> results)
		{
			return ((StoryFlowCharacterRuntimeContext)(this)).TryGetLayerPoseStates((StoryFlowAnimationLayerType)((int)layerType), (List<StoryFlowAnimationClipState>)(results));
		}

		unsafe bool IStoryFlowChannelReadPorts.TryGetLookAtActiveTarget(out Transform target)
		{
			return ((StoryFlowCharacterRuntimeContext)(this)).TryGetLookAtActiveTarget(out target);
		}

		float IStoryFlowChannelReadPorts.GetProceduralMouthOverrideWeight()
		{
			return ((StoryFlowCharacterRuntimeContext)(this)).GetProceduralMouthOverrideWeight();
		}

		void IStoryFlowChannelWritePorts.SubmitAnimation(StoryFlowAnimationSubmission submission, object owner)
		{
			((StoryFlowCharacterRuntimeContext)(this)).SubmitAnimation((submission), (owner));
		}

		void IStoryFlowChannelWritePorts.ReleaseAnimationOwner(object owner)
		{
			((StoryFlowCharacterRuntimeContext)(this)).ReleaseAnimationOwner((owner));
		}

		void IStoryFlowChannelWritePorts.SetHandheldDerivedOverride(StoryFlowHandOverrideSubmission? derivedRight, StoryFlowHandOverrideSubmission? derivedLeft)
		{
			((StoryFlowCharacterRuntimeContext)(this)).SetHandheldDerivedOverride((derivedRight), (derivedLeft));
		}

		void IStoryFlowChannelWritePorts.SetEyesOverrideOutput(AnimationClip clip, float frameTime, float weight)
		{
			((StoryFlowCharacterRuntimeContext)(this)).SetEyesOverrideOutput((AnimationClip)(clip), (frameTime), (weight));
		}

		private void CompleteDelayedDepartmentInit<TContext>(TContext context, StoryFlowCharacterCommitStage stage, Action commitFrame, StoryFlowRuntimeRefreshLayer layer, Action refreshFrame) where TContext : class, IStoryFlowDepartmentOwnerScope
		{
			((StoryFlowCharacterRuntimeContext)(this)).RegisterDepartment((IStoryFlowDepartmentOwnerScope)(context), (StoryFlowCharacterCommitStage)((int)stage), (Action)(commitFrame), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (Action)(null));
			((StoryFlowChannelFrameDriver)(StoryFlowChannelFrameDriver.GetOrAdd((GameObject)(actor), (StoryFlowRuntimeRefreshLayer)((int)layer)))).BindFrameCommit((typeof(TContext)), (Action)(refreshFrame));
		}

		private void RegisterDepartment(IStoryFlowDepartmentOwnerScope department, StoryFlowCharacterCommitStage stage, Action commitFrame, bool recommitOnRelease, Action onOwnerSubmissionRemoved = null)
		{
			_departments.Add(department);
			((StoryFlowCharacterRuntimeContext)(this)).InsertCommitEntry((new CommitEntry(department, stage, commitFrame, onOwnerSubmissionRemoved, recommitOnRelease)));
		}

		private void UnregisterDepartment(IStoryFlowDepartmentOwnerScope department)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_002a;
				case 2:
					_commitEntries.RemoveAt(num2);
					break;
				default:
					_departments.Remove(department);
					num2 = ExprUtility.Subtract((_commitEntries.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_002a;
				case 3:
					if (num2 < 0)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					{
						if (_commitEntries[num2].department == department)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_002a:
					num = 3;
					continue;
				}
				num = 4;
			}
		}

		private void InsertCommitEntry(CommitEntry entry)
		{
			int num = 3;
			int index = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					index = _commitEntries.Count;
					num2 = 0;
					goto IL_006c;
				case 2:
					if (num2 >= _commitEntries.Count)
					{
						goto IL_00b3;
					}
					num = 0;
					break;
				case 5:
					index = num2;
					goto IL_00b3;
				case 0:
					num = ((_commitEntries[num2].stage > entry.stage) ? 5 : 4);
					break;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006c;
				case 1:
					{
						_commitEntries.Insert(index, entry);
						return;
					}
					IL_006c:
					num = 2;
					break;
					IL_00b3:
					num = 1;
					break;
				}
			}
		}

		public StoryFlowCharacterRuntimeContext(GameObject actor)
		{
			this.actor = actor;
			_transformContext = new StoryFlowTransformContext(this);
			((StoryFlowTransformContext)(_transformContext)).BindActor((GameObject)(actor));
			_animationContext = new StoryFlowAnimationContext(actor, this);
			_handheldContext = new StoryFlowHandheldContext(this);
			_handOverrideContext = new StoryFlowHandOverrideContext(this);
			_proceduralEyesContext = new StoryFlowProceduralEyesContext(this);
			_proceduralMouthContext = new StoryFlowProceduralMouthContext(this);
			((StoryFlowCharacterRuntimeContext)(this)).RegisterDepartment((IStoryFlowDepartmentOwnerScope)(_animationContext), (StoryFlowCharacterCommitStage)(400), (Action)(new Action(CommitAnimationFrame)), (((byte)(0))) != 0, (Action)(new Action(HandleAnimationOwnerSubmissionRemoved)));
			((StoryFlowCharacterRuntimeContext)(this)).RegisterDepartment((IStoryFlowDepartmentOwnerScope)(_transformContext), (StoryFlowCharacterCommitStage)(500), (Action)(new Action(CommitTransformFrame)), (((byte)(0))) != 0, (Action)(new Action(HandleTransformOwnerSubmissionRemoved)));
			((StoryFlowCharacterRuntimeContext)(this)).RegisterDepartment((IStoryFlowDepartmentOwnerScope)(_handheldContext), (StoryFlowCharacterCommitStage)(ExprUtility.Multiply((-1691519837), (0))), (Action)(new Action(CommitHandheldFrame)), (((byte)(0))) != 0, (Action)(new Action(HandleHandheldOwnerSubmissionRemoved)));
			((StoryFlowCharacterRuntimeContext)(this)).RegisterDepartment((IStoryFlowDepartmentOwnerScope)(_handOverrideContext), (StoryFlowCharacterCommitStage)(100), (Action)(new Action(CommitHandOverrideFrame)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (Action)(null));
			((StoryFlowCharacterRuntimeContext)(this)).RegisterDepartment((IStoryFlowDepartmentOwnerScope)(_proceduralEyesContext), (StoryFlowCharacterCommitStage)(200), (Action)(new Action(CommitProceduralEyesFrame)), (((byte)(1))) != 0, (Action)(null));
			((StoryFlowCharacterRuntimeContext)(this)).RegisterDepartment((IStoryFlowDepartmentOwnerScope)(_proceduralMouthContext), (StoryFlowCharacterCommitStage)(300), (Action)(new Action(CommitProceduralMouthFrame)), (((byte)(1))) != 0, (Action)(null));
		}

		public Animator BindActor(GameObject targetActor = null)
		{
			int num = 0;
			GameObject gameObject2 = default;
			while (true)
			{
				GameObject gameObject3;
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(targetActor) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					gameObject3 = targetActor;
					goto IL_0045;
				case 1:
					gameObject3 = actor;
					goto IL_0045;
				case 2:
					{
						GameObject gameObject = gameObject2;
						((StoryFlowTransformContext)(_transformContext)).BindActor((GameObject)(gameObject));
						return ((StoryFlowAnimationContext)(_animationContext)).BindActor((GameObject)(gameObject));
					}
					IL_0045:
					gameObject2 = gameObject3;
					num = 2;
					break;
				}
			}
		}

		public void RegisterOwner(object owner)
		{
			if (owner != null)
			{
				switch (0)
				{
				}
				((HashSet<object>)(_owners)).Add((owner));
			}
		}

		public bool UnregisterOwner(object owner)
		{
			int num = 7;
			CommitEntry commitEntry = default;
			int num2 = default;
			bool flag = default;
			Action action = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					commitEntry = _commitEntries[num2];
					if (((IStoryFlowDepartmentOwnerScope)(commitEntry.department)).ReleaseOwner((owner)))
					{
						num = 1;
						break;
					}
					goto case 8;
				case 4:
					StoryFlowCharacterRuntimeDispatcher.RequestCommit((StoryFlowCharacterRuntimeContext)(this));
					goto IL_011c;
				case 2:
					if (num2 >= _commitEntries.Count)
					{
						goto IL_010c;
					}
					num = 5;
					break;
				case 1:
				{
					flag |= commitEntry.requestsRecommitOnRelease;
					Action onOwnerSubmissionRemoved = commitEntry.onOwnerSubmissionRemoved;
					if (onOwnerSubmissionRemoved == null)
					{
						action = onOwnerSubmissionRemoved;
						num = 8;
					}
					else
					{
						action = onOwnerSubmissionRemoved;
						num = 6;
					}
					break;
				}
				case 8:
					num = 0;
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0039;
				case 3:
					((HashSet<object>)(_owners)).Remove((owner));
					num2 = 0;
					goto IL_0039;
				default:
					flag = (byte)(0) != 0;
					if (owner != null)
					{
						num = 3;
						break;
					}
					goto IL_010c;
				case 6:
					action();
					goto case 8;
				case 9:
					{
						return ((HashSet<object>)(_owners)).Count == 0;
					}
					IL_0039:
					num = 2;
					break;
					IL_011c:
					num = 9;
					break;
					IL_010c:
					if (flag)
					{
						num = 4;
						break;
					}
					goto IL_011c;
				}
			}
		}

		private void HandleAnimationOwnerSubmissionRemoved()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((StoryFlowAnimationContext)(_animationContext)).HandleOwnerSubmissionRemoved((((((HashSet<object>)(_owners)).Count > ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					if (((StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>)(_animationContext)).submissionCount <= 0)
					{
						break;
					}
					return;
				case 0:
					((StoryFlowCharacterRuntimeContext)(this)).RefreshMotionOutputPolicy();
					return;
				}
				num = 0;
			}
		}

		private void HandleTransformOwnerSubmissionRemoved()
		{
			((StoryFlowCharacterRuntimeContext)(this)).RefreshMotionOutputPolicy();
			((StoryFlowTransformContext)(_transformContext)).ResolveAndApplyFrameAfterRemoval();
		}

		private void HandleHandheldOwnerSubmissionRemoved()
		{
			((StoryFlowHandheldContext)(_handheldContext)).HandleOwnerSubmissionRemoved();
			StoryFlowCharacterRuntimeDispatcher.RequestCommit((StoryFlowCharacterRuntimeContext)(this));
		}

		public void SubmitAnimation(StoryFlowAnimationSubmission submission, object owner)
		{
			((StoryFlowAnimationContext)(_animationContext)).SubmitAnimation((submission), (owner));
		}

		public void SubmitMotion(StoryFlowMotionSubmission submission, object owner)
		{
			((StoryFlowTransformContext)(_transformContext)).SubmitMotionTracked((submission), (owner));
			((StoryFlowCharacterRuntimeContext)(this)).RequestCommit();
		}

		public void SubmitPlacement(StoryFlowPlacementSubmission submission, object owner)
		{
			((StoryFlowTransformContext)(_transformContext)).SubmitPlacement((submission), (owner));
		}

		public void SubmitRootMotionStartPlacement(StoryFlowRootMotionStartPlacement claim, object owner)
		{
			((StoryFlowTransformContext)(_transformContext)).SubmitRootMotionStartPlacement((claim), (owner));
		}

		public void ClearRootMotionStartPlacement(object owner)
		{
			((StoryFlowTransformContext)(_transformContext)).ClearRootMotionStartPlacement((owner));
		}

		internal void ReapplyTransformOutput()
		{
			((StoryFlowTransformContext)(_transformContext)).ReapplyOutput();
		}

		internal void CommitFrame(int commitVersion)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					_currentCommitVersion = commitVersion;
					num2 = 0;
					break;
				case 1:
					_commitEntries[num2].commitFrame();
					num2 += 1;
					break;
				case 0:
					if (num2 < _commitEntries.Count)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 0;
			}
		}

		public void RequestCommit()
		{
			StoryFlowCharacterRuntimeDispatcher.RequestCommit((StoryFlowCharacterRuntimeContext)(this));
		}

		internal void RefreshAnimationOutput(StoryFlowRuntimeRefreshArgs args)
		{
			((StoryFlowAnimationContext)(_animationContext)).RefreshCurrentOutput((args), ((((StoryFlowCharacterRuntimeContext)(this)).needsIKAnimationBaseline ? ((byte)1) : ((byte)0))) != 0);
		}

		internal void RefreshMotionOutputPolicy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((StoryFlowCharacterRuntimeContext)(this)).hasAnimationGraph)
					{
						return;
					}
					break;
				case 1:
					((StoryFlowCharacterRuntimeContext)(this)).ApplyMotionOutputPolicy((((StoryFlowCharacterRuntimeContext)(this)).ResolveMotionOutputPolicy((IList<StoryFlowResolvedAnimationLayerFrame>)(((StoryFlowAnimationContext)(_animationContext)).resolvedFrames))));
					return;
				}
				num = 1;
			}
		}

		private unsafe void CommitAnimationFrame()
		{
			StoryFlowAnimationCommitFrame storyFlowAnimationCommitFrame = default;
						goto __obf_state_63_default;
			__obf_state_63_0:
				((StoryFlowAnimationContext)(_animationContext)).EvaluatePoseBaselineForExternalSolvers();
				return;
			__obf_state_63_2:
				((StoryFlowCharacterRuntimeContext)(this)).CompleteAnimationCommit((storyFlowAnimationCommitFrame));
				if (((StoryFlowCharacterRuntimeContext)(this)).needsIKAnimationBaseline)
				{
					goto __obf_state_63_3;
				}
				return;
			__obf_state_63_3:
				if (((StoryFlowCharacterRuntimeContext)(this)).hasAnimationGraph)
				{
					goto __obf_state_63_0;
				}
				return;
			__obf_state_63_default:
				if (((StoryFlowAnimationContext)(_animationContext)).TryPrepareCommitFrame((_currentCommitVersion), out *(StoryFlowAnimationCommitFrame*)((UIntPtr)(&storyFlowAnimationCommitFrame))))
				{
					goto __obf_state_63_2;
				}
				return;


		}

		private void CommitTransformFrame()
		{
			((StoryFlowTransformContext)(_transformContext)).CommitFrame((_currentCommitVersion));
			((StoryFlowCharacterRuntimeContext)(this)).RefreshMotionOutputPolicy();
		}

		private void CompleteAnimationCommit(StoryFlowAnimationCommitFrame commitFrame)
		{
			StoryFlowMotionOutputPolicy storyFlowMotionOutputPolicy = ((StoryFlowCharacterRuntimeContext)(this)).ResolveMotionOutputPolicy((IList<StoryFlowResolvedAnimationLayerFrame>)(commitFrame.frames));
			((StoryFlowCharacterRuntimeContext)(this)).ApplyMotionOutputPolicy((storyFlowMotionOutputPolicy));
			((StoryFlowAnimationContext)(_animationContext)).CompleteCommitFrame((commitFrame), (storyFlowMotionOutputPolicy));
		}

		private StoryFlowMotionOutputPolicy ResolveMotionOutputPolicy(IList<StoryFlowResolvedAnimationLayerFrame> animationFrames)
		{
			return StoryFlowMotionOutputPolicy.Resolve((IList<StoryFlowResolvedAnimationLayerFrame>)(animationFrames), ((((StoryFlowTransformContext)(_transformContext)).hasStoryFlowSpatialOutput ? ((byte)1) : ((byte)0))) != 0);
		}

		private void ApplyMotionOutputPolicy(StoryFlowMotionOutputPolicy policy)
		{
			((StoryFlowAnimationContext)(_animationContext)).SetAnimatorRootMotionDisabled(((policy.disableAnimatorRootMotion ? ((byte)1) : ((byte)0))) != 0);
			((StoryFlowTransformContext)(_transformContext)).SetAnimatorRootMotionAllowed(((policy.allowAnimatorRootMotionDelta ? ((byte)1) : ((byte)0))) != 0);
		}

		public void Destroy()
		{
			StoryFlowCharacterRuntimeDispatcher.CancelCommit((StoryFlowCharacterRuntimeContext)(this));
			((StoryFlowAnimationContext)(_animationContext)).Destroy();
			((StoryFlowDepartmentContextBase<StoryFlowMotionSubmission, StoryFlowTransformContext.StoredMotionSubmission>)(_transformContext)).Clear();
			((StoryFlowCharacterRuntimeContext)(this)).DestroyHandheld();
			((StoryFlowCharacterRuntimeContext)(this)).DestroyHandOverride();
			((StoryFlowCharacterRuntimeContext)(this)).DestroyProceduralEyes();
			((StoryFlowCharacterRuntimeContext)(this)).DestroyProceduralMouth();
			((StoryFlowCharacterRuntimeContext)(this)).DestroyLookAt();
			((StoryFlowCharacterRuntimeContext)(this)).DestroyFaceDetail();
			((StoryFlowCharacterRuntimeContext)(this)).DestroyIK();
			((HashSet<object>)(_owners)).Clear();
		}

		internal StoryFlowTransformRuntimeDebugSnapshot GetTransformDebugSnapshot()
		{
			return ((StoryFlowTransformContext)(_transformContext)).GetDebugSnapshot();
		}

		internal StoryFlowPlacementMotionWarpDebugSnapshot GetPlacementMotionWarpDebugSnapshot()
		{
			return ((StoryFlowTransformContext)(_transformContext)).GetPlacementMotionWarpDebugSnapshot();
		}

		internal unsafe bool TryGetCurrentTransformState(out StoryFlowTransformState state)
		{
			return ((StoryFlowTransformContext)(_transformContext)).TryGetCurrentState(out state);
		}

		internal unsafe bool TryGetTransformContinuationState(out StoryFlowTransformContinuationState continuationState)
		{
			return ((StoryFlowTransformContext)(_transformContext)).TryGetContinuationState(out continuationState);
		}

		internal unsafe StoryFlowRuntimeOwnerDebugSnapshot[] CreateOwnerDebugSnapshots()
		{
			int num = 0;
			int num4 = default;
			object obj = default;
			int num5 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((HashSet<object>)(_owners)).Count <= 0)
					{
						return StoryFlowRuntimeOwnerDebugSnapshot.EmptyArray;
					}
					break;
				case 1:
				{
					StoryFlowRuntimeOwnerDebugSnapshot[] array = new StoryFlowRuntimeOwnerDebugSnapshot[((HashSet<object>)(_owners)).Count];
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					HashSet<object>.Enumerator enumerator = _owners.GetEnumerator();
					try
					{
						while (true)
						{
							num = 6;
							while (true)
							{
								int num3;
								switch (num)
								{
								case 6:
									if (((HashSet<object>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 3;
										continue;
									}
									return array;
								case 2:
									goto end_IL_0092;
								case 9:
									num = ((num4 < _departments.Count) ? 0 : 2);
									continue;
								case 0:
									if (((IStoryFlowDepartmentOwnerScope)(_departments[num4])).HasSubmissionForOwner((obj)))
									{
										num = 8;
										continue;
									}
									goto IL_00c6;
								case 8:
									num5 += 1;
									goto IL_00c6;
								case 7:
									num3 = 0;
									break;
								case 4:
									num5 = num6;
									num4 = 0;
									goto IL_020e;
								default:
									obj = ((HashSet<object>.Enumerator*)((nint)(&enumerator)))->Current;
									num = ((!((StoryFlowTransformContext)(_transformContext)).HasPlacementForOwner((obj))) ? 7 : 5);
									continue;
								case 1:
									num4 += 1;
									goto IL_020e;
								case 5:
									{
										num3 = 1;
										break;
									}
									IL_00c6:
									num = 1;
									continue;
									IL_020e:
									num = 9;
									continue;
								}
								num6 = num3;
								num = 4;
								continue;
								end_IL_0092:
								break;
							}
							int num7 = num2;
							num2 = num7 + (1);
							array[num7] = new StoryFlowRuntimeOwnerDebugSnapshot(StoryFlowRuntimeOwnerDebugSnapshot.GetOwnerName((obj)), StoryFlowRuntimeOwnerDebugSnapshot.GetOwnerTypeName((obj)), obj as UnityEngine.Object, num5);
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
				num = 1;
			}
		}

		internal StoryFlowRuntimeSubmissionDebugSnapshot[] CreateSubmissionDebugSnapshots()
		{
			return ((StoryFlowAnimationContext)(_animationContext)).CreateSubmissionDebugSnapshots();
		}

		internal StoryFlowRuntimeResolvedLayerDebugSnapshot[] CreateResolvedLayerDebugSnapshots()
		{
			return ((StoryFlowAnimationContext)(_animationContext)).CreateResolvedLayerDebugSnapshots();
		}

		internal void GetDebugLayerSnapshots(List<StoryFlowAnimationGraphLayerDebugSnapshot> results)
		{
			((StoryFlowAnimationContext)(_animationContext)).GetDebugLayerSnapshots((List<StoryFlowAnimationGraphLayerDebugSnapshot>)(results));
		}

		internal void GetDebugLayerTransitionEntries(List<StoryFlowAnimationLayerTransitionDebugEntry> results)
		{
			((StoryFlowAnimationContext)(_animationContext)).GetDebugLayerTransitionEntries((List<StoryFlowAnimationLayerTransitionDebugEntry>)(results));
		}

		public void InitFaceDetail(Animator animator)
		{
			int num = 9;
			IStoryFlowFaceDetailBackend storyFlowFaceDetailBackend = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					_hasLoggedFaceDetailInitFailure = (byte)(1) != 0;
					StoryFlowSequencerDebug.LogWarning((string)("[FaceDetail] 初始化失败：actor 缺少 Animator，提交将被丢弃。"), (UnityEngine.Object)(actor));
					return;
				case 4:
					storyFlowFaceDetailBackend = StoryFlowFaceDetailBackendProvider.CreateBackend((GameObject)(actor));
					num = ((storyFlowFaceDetailBackend != null) ? 7 : 0);
					break;
				case 2:
					num = ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null) ? 10 : 4);
					break;
				case 8:
					_hasLoggedFaceDetailInitFailure = (byte)(1) != 0;
					StoryFlowSequencerDebug.LogWarning((string)("[FaceDetail] 初始化失败：后端工厂未注册（Bootstrap 的 RegisterBackendDelegates 未执行），提交将被丢弃。"), (UnityEngine.Object)(actor));
					return;
				case 3:
					_hasLoggedFaceDetailInitFailure = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					StoryFlowSequencerDebug.LogWarning((string)("[FaceDetail] 初始化失败：角色未装配面部表现组件或其配置资源（见 Backend 日志），提交将被丢弃。"), (UnityEngine.Object)(actor));
					return;
				case 10:
					if (!_hasLoggedFaceDetailInitFailure)
					{
						num = 6;
						break;
					}
					return;
				default:
					if (_faceDetailContext != null)
					{
						return;
					}
					num = 2;
					break;
				case 5:
					if (_hasLoggedFaceDetailInitFailure)
					{
						return;
					}
					num = 3;
					break;
				case 0:
					if (!_hasLoggedFaceDetailInitFailure)
					{
						num = 8;
						break;
					}
					return;
				case 7:
					num = ((!((IStoryFlowFaceDetailBackend)(storyFlowFaceDetailBackend)).InitBackend((Animator)(animator))) ? 5 : 1);
					break;
				case 1:
					_faceDetailBackend = storyFlowFaceDetailBackend;
					_faceDetailContext = new StoryFlowFaceDetailContext(_faceDetailBackend);
					((StoryFlowCharacterRuntimeContext)(this)).CompleteDelayedDepartmentInit<StoryFlowFaceDetailContext>((StoryFlowFaceDetailContext)(_faceDetailContext), (StoryFlowCharacterCommitStage)(700), (Action)(new Action(CommitFaceDetailFrame)), (StoryFlowRuntimeRefreshLayer)(200), (Action)(new Action(RefreshFaceDetailFrameAndDriveBackend)));
					return;
				}
			}
		}

		public unsafe void SubmitFaceDetail(StoryFlowFaceDetailSubmission submission, object owner)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_faceDetailContext == null)
					{
						return;
					}
					break;
				case 0:
					((StoryFlowFaceDetailContext)(_faceDetailContext)).SubmitFaceDetail(in *(StoryFlowFaceDetailSubmission*)((UIntPtr)(&submission)), (owner));
					StoryFlowCharacterRuntimeDispatcher.RequestCommit((StoryFlowCharacterRuntimeContext)(this));
					return;
				}
				num = 0;
			}
		}

		private void CommitFaceDetailFrame()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((StoryFlowFaceDetailContext)(_faceDetailContext)).CommitPendingFrame();
					return;
				}
				if (_faceDetailContext != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		internal void RefreshFaceDetailFrame()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_faceDetailContext != null)
					{
						break;
					}
					return;
				case 1:
					((StoryFlowFaceDetailContext)(_faceDetailContext)).RefreshFaceDetailFrame();
					return;
				}
				num = 1;
			}
		}

		private void RefreshFaceDetailFrameAndDriveBackend()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((IStoryFlowFaceDetailBackend)(_faceDetailBackend)).ExecuteManualUpdate();
					return;
				case 1:
					if (((IStoryFlowFaceDetailBackend)(_faceDetailBackend)).isInitialized)
					{
						num = 2;
						continue;
					}
					return;
				}
				((StoryFlowCharacterRuntimeContext)(this)).RefreshFaceDetailFrame();
				if (_faceDetailBackend != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		internal StoryFlowFaceDetailDebugSnapshot GetFaceDetailDebugSnapshot()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return default;
				case 2:
					return ((StoryFlowFaceDetailContext)(_faceDetailContext)).GetDebugSnapshot();
				}
				num = ((_faceDetailContext != null) ? 2 : 0);
			}
		}

		private void DestroyFaceDetail()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_faceDetailBackend != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((IStoryFlowFaceDetailBackend)(_faceDetailBackend)).DestroyBackend();
					_faceDetailBackend = null;
					return;
				case 0:
					((StoryFlowCharacterRuntimeContext)(this)).UnregisterDepartment((IStoryFlowDepartmentOwnerScope)(_faceDetailContext));
					StoryFlowChannelFrameDriver.UnbindFrameCommit((GameObject)(actor), (StoryFlowRuntimeRefreshLayer)(200), (typeof(StoryFlowFaceDetailContext)));
					((StoryFlowFaceDetailContext)(_faceDetailContext)).Destroy();
					_faceDetailContext = null;
					break;
				default:
					if (_faceDetailContext != null)
					{
						num = 0;
						continue;
					}
					break;
				}
				num = 3;
			}
		}

		public void SubmitHandheld(StoryFlowHandheldSubmission submission, object owner)
		{
			((StoryFlowHandheldContext)(_handheldContext)).SubmitHandheld((submission), (owner));
		}

		private void CommitHandheldFrame()
		{
			((StoryFlowHandheldContext)(_handheldContext)).CommitPendingFrame((_currentCommitVersion));
		}

		internal void SetHandheldDerivedOverride(StoryFlowHandOverrideSubmission? derivedRight, StoryFlowHandOverrideSubmission? derivedLeft)
		{
			((StoryFlowHandOverrideContext)(_handOverrideContext)).SetDerivedOverride((derivedRight), (derivedLeft));
		}

		private void DestroyHandheld()
		{
			int num = 1;
			StoryFlowHandheldContext storyFlowHandheldContext = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((StoryFlowHandheldContext)(storyFlowHandheldContext)).Destroy();
					goto case 0;
				case 0:
					num = 2;
					continue;
				case 2:
					_handheldContext = null;
					return;
				}
				StoryFlowHandheldContext handheldContext = _handheldContext;
				if (handheldContext == null)
				{
					storyFlowHandheldContext = handheldContext;
					num = 0;
				}
				else
				{
					storyFlowHandheldContext = handheldContext;
					num = 3;
				}
			}
		}

		internal StoryFlowHandheldDebugSnapshot GetHandheldDebugSnapshot()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return default;
				case 2:
					return ((StoryFlowHandheldContext)(_handheldContext)).GetDebugSnapshot();
				}
				num = ((_handheldContext != null) ? 2 : 0);
			}
		}

		public void SubmitHandOverride(StoryFlowHandOverrideSubmission submission, object owner)
		{
			((StoryFlowHandOverrideContext)(_handOverrideContext)).SubmitHandOverride((submission), (owner));
			StoryFlowCharacterRuntimeDispatcher.RequestCommit((StoryFlowCharacterRuntimeContext)(this));
		}

		internal void CommitHandOverrideFrame()
		{
			((StoryFlowHandOverrideContext)(_handOverrideContext)).CommitPendingFrame();
		}

		internal void ReleaseAnimationOwner(object owner)
		{
			((StoryFlowDepartmentContextBase<StoryFlowAnimationSubmission, StoryFlowAnimationContext.StoredAnimationSubmission>)(_animationContext)).ReleaseOwner((owner));
		}

		private void DestroyHandOverride()
		{
			int num = 0;
			StoryFlowHandOverrideContext storyFlowHandOverrideContext = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((StoryFlowHandOverrideContext)(storyFlowHandOverrideContext)).Destroy();
					goto case 2;
				case 2:
					num = 3;
					continue;
				case 3:
					_handOverrideContext = null;
					return;
				}
				StoryFlowHandOverrideContext handOverrideContext = _handOverrideContext;
				if (handOverrideContext == null)
				{
					storyFlowHandOverrideContext = handOverrideContext;
					num = 2;
				}
				else
				{
					storyFlowHandOverrideContext = handOverrideContext;
					num = 1;
				}
			}
		}

		internal StoryFlowHandOverrideDebugSnapshot GetHandOverrideDebugSnapshot()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return default;
				case 0:
					return ((StoryFlowHandOverrideContext)(_handOverrideContext)).GetDebugSnapshot();
				}
				num = ((_handOverrideContext == null) ? 2 : 0);
			}
		}

		public void InitIK()
		{
			IStoryFlowIKBackend storyFlowIKBackend = default;
						goto __obf_state_64_default;
			__obf_state_64_2:
				storyFlowIKBackend = StoryFlowIKBackendProvider.CreateBackend((GameObject)(actor));
				if (storyFlowIKBackend == null)
				{
					return;
				}
				goto __obf_state_64_0;
			__obf_state_64_default:
				if (_ikContext == null)
				{
					goto __obf_state_64_2;
				}
				return;
			__obf_state_64_0:
				_ikContext = new StoryFlowIKContext(actor, storyFlowIKBackend);
				((StoryFlowCharacterRuntimeContext)(this)).CompleteDelayedDepartmentInit<StoryFlowIKContext>((StoryFlowIKContext)(_ikContext), (StoryFlowCharacterCommitStage)(800), (Action)(new Action(CommitIKFrame)), (StoryFlowRuntimeRefreshLayer)(200), (Action)(new Action(RefreshIKFrame)));
				return;


		}

		public unsafe void SubmitIK(StoryFlowIKSubmission submission, object owner)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_ikContext == null)
					{
						return;
					}
					break;
				case 1:
					((StoryFlowIKContext)(_ikContext)).SubmitIK(in *(StoryFlowIKSubmission*)((UIntPtr)(&submission)), (owner));
					StoryFlowCharacterRuntimeDispatcher.RequestCommit((StoryFlowCharacterRuntimeContext)(this));
					return;
				}
				num = 1;
			}
		}

		private void CommitIKFrame()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((StoryFlowIKContext)(_ikContext)).CommitPendingFrame();
					return;
				}
				if (_ikContext != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		internal void RefreshIKFrame()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_ikContext == null)
					{
						return;
					}
					break;
				case 1:
					((StoryFlowIKContext)(_ikContext)).RefreshIKFrame();
					return;
				}
				num = 1;
			}
		}

		internal StoryFlowIKDebugSnapshot GetIKDebugSnapshot()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return new StoryFlowIKDebugSnapshot((byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (byte)(0) != 0, 1913848805, 1913848805, (byte)(0) != 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 1913848805, (StoryFlowHandIKControlType)(0), (byte)(0) != 0, 1913848805, (StoryFlowFullBodyIKMode)(0), (byte)(0) != 0, 1913848805, 1913848805, ExprUtility.Multiply((-1691519837), (0)));
				case 2:
					return ((StoryFlowIKContext)(_ikContext)).GetDebugSnapshot();
				}
				num = ((_ikContext == null) ? 0 : 2);
			}
		}

		private void DestroyIK()
		{
						goto __obf_state_65_default;
			__obf_state_65_1:
				((StoryFlowCharacterRuntimeContext)(this)).UnregisterDepartment((IStoryFlowDepartmentOwnerScope)(_ikContext));
				StoryFlowChannelFrameDriver.UnbindFrameCommit((GameObject)(actor), (StoryFlowRuntimeRefreshLayer)(ExprUtility.Multiply((-1222258517), (-646131112))), (typeof(StoryFlowIKContext)));
				((StoryFlowIKContext)(_ikContext)).Destroy();
				_ikContext = null;
				return;
			__obf_state_65_default:
				if (_ikContext != null)
				{
					goto __obf_state_65_1;
				}
				return;


		}

		public void InitLookAt(StoryFlowLookAtSetting setting, Animator animator)
		{
			int num = 1;
			StoryFlowFImpossibleLookAtBackend storyFlowFImpossibleLookAtBackend = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(setting) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0033;
				case 0:
					setting = ((StoryFlowCharacterRuntimeContext)(this)).CreateSelfOwnedLookAtSetting();
					goto IL_0033;
				case 4:
					if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 6:
					((StoryFlowFImpossibleLookAtBackend)(storyFlowFImpossibleLookAtBackend)).DestroyBackend();
					((StoryFlowCharacterRuntimeContext)(this)).DiscardSelfOwnedLookAtSetting();
					return;
				default:
					if (_lookAtContext != null)
					{
						return;
					}
					num = 4;
					break;
				case 5:
					storyFlowFImpossibleLookAtBackend = new StoryFlowFImpossibleLookAtBackend(actor);
					num = (((StoryFlowFImpossibleLookAtBackend)(storyFlowFImpossibleLookAtBackend)).InitBackend((StoryFlowLookAtSetting)(setting), (Animator)(animator)) ? 3 : 6);
					break;
				case 3:
					{
						_lookAtBackend = storyFlowFImpossibleLookAtBackend;
						_lookAtContext = new StoryFlowLookAtContext(actor, _lookAtBackend);
						((StoryFlowCharacterRuntimeContext)(this)).CompleteDelayedDepartmentInit<StoryFlowLookAtContext>((StoryFlowLookAtContext)(_lookAtContext), (StoryFlowCharacterCommitStage)(600), (Action)(new Action(CommitLookAtFrame)), (StoryFlowRuntimeRefreshLayer)(100), (Action)(new Action(RefreshLookAtFrameAndDriveBackend)));
						return;
					}
					IL_0033:
					num = 5;
					break;
				}
			}
		}

		private StoryFlowLookAtSetting CreateSelfOwnedLookAtSetting()
		{
			_selfOwnedLookAtSetting = ScriptableObject.CreateInstance<StoryFlowLookAtSetting>();
			return _selfOwnedLookAtSetting;
		}

		private void DiscardSelfOwnedLookAtSetting()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(_selfOwnedLookAtSetting));
					_selfOwnedLookAtSetting = null;
					return;
				}
				if ((UnityEngine.Object)(_selfOwnedLookAtSetting) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public unsafe void SubmitLookAt(StoryFlowLookAtSubmission submission, object owner)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_lookAtContext == null)
					{
						return;
					}
					break;
				case 1:
					((StoryFlowLookAtContext)(_lookAtContext)).SubmitLookAt(in *(StoryFlowLookAtSubmission*)((UIntPtr)(&submission)), (owner));
					StoryFlowCharacterRuntimeDispatcher.RequestCommit((StoryFlowCharacterRuntimeContext)(this));
					return;
				}
				num = 1;
			}
		}

		private void CommitLookAtFrame()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_lookAtContext != null)
					{
						break;
					}
					return;
				case 1:
					((StoryFlowLookAtContext)(_lookAtContext)).CommitPendingFrame();
					return;
				}
				num = 1;
			}
		}

		internal void RefreshLookAtFrame()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((StoryFlowLookAtContext)(_lookAtContext)).RefreshLookAtFrame();
					return;
				}
				if (_lookAtContext != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void RefreshLookAtFrameAndDriveBackend()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((StoryFlowFImpossibleLookAtBackend)(_lookAtBackend)).ExecuteManualUpdate();
					return;
				case 1:
					if (((StoryFlowFImpossibleLookAtBackend)(_lookAtBackend)).isInitialized)
					{
						num = 2;
						continue;
					}
					return;
				}
				((StoryFlowCharacterRuntimeContext)(this)).RefreshLookAtFrame();
				if (_lookAtBackend != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		internal StoryFlowLookAtDebugSnapshot GetLookAtDebugSnapshot()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return default;
				case 2:
					return ((StoryFlowLookAtContext)(_lookAtContext)).GetDebugSnapshot();
				}
				num = ((_lookAtContext == null) ? 0 : 2);
			}
		}

		private void DestroyLookAt()
		{
						goto __obf_state_66_default;
			__obf_state_66_default:
				if (_lookAtContext != null)
				{
					goto __obf_state_66_1;
				}
				goto IL_0037;
			__obf_state_66_4:
				((StoryFlowFImpossibleLookAtBackend)(_lookAtBackend)).DestroyBackend();
				_lookAtBackend = null;
				goto IL_002f;
			__obf_state_66_1:
				((StoryFlowCharacterRuntimeContext)(this)).UnregisterDepartment((IStoryFlowDepartmentOwnerScope)(_lookAtContext));
				StoryFlowChannelFrameDriver.UnbindFrameCommit((GameObject)(actor), (StoryFlowRuntimeRefreshLayer)(100), (typeof(StoryFlowLookAtContext)));
				((StoryFlowLookAtContext)(_lookAtContext)).Destroy();
				_lookAtContext = null;
				goto IL_0037;
			__obf_state_66_3:
				if (_lookAtBackend != null)
				{
					goto __obf_state_66_4;
				}
				goto IL_002f;
			__obf_state_66_2:
				{
					((StoryFlowCharacterRuntimeContext)(this)).DiscardSelfOwnedLookAtSetting();
					return;
				}
			IL_0037:
				goto __obf_state_66_3;
			IL_002f:
				goto __obf_state_66_2;


		}

		public void SubmitBlink(StoryFlowBlinkSubmission submission, object owner)
		{
			((StoryFlowProceduralEyesContext)(_proceduralEyesContext)).SubmitBlink((submission), (owner));
			StoryFlowCharacterRuntimeDispatcher.RequestCommit((StoryFlowCharacterRuntimeContext)(this));
		}

		public void SubmitClose(StoryFlowCloseSubmission submission, object owner)
		{
			((StoryFlowProceduralEyesContext)(_proceduralEyesContext)).SubmitClose((submission), (owner));
			StoryFlowCharacterRuntimeDispatcher.RequestCommit((StoryFlowCharacterRuntimeContext)(this));
		}

		public void SubmitProceduralBlink(StoryFlowProceduralBlinkSubmission submission, object owner)
		{
			((StoryFlowProceduralEyesContext)(_proceduralEyesContext)).SubmitProceduralBlink((submission), (owner));
			StoryFlowCharacterRuntimeDispatcher.RequestCommit((StoryFlowCharacterRuntimeContext)(this));
		}

		internal void CommitProceduralEyesFrame()
		{
			((StoryFlowProceduralEyesContext)(_proceduralEyesContext)).CommitPendingFrame();
		}

		private void DestroyProceduralEyes()
		{
			int num = 2;
			StoryFlowProceduralEyesContext storyFlowProceduralEyesContext = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((StoryFlowProceduralEyesContext)(storyFlowProceduralEyesContext)).Destroy();
					goto case 1;
				case 1:
					num = 3;
					continue;
				case 3:
					_proceduralEyesContext = null;
					return;
				}
				StoryFlowProceduralEyesContext storyFlowProceduralEyesContext2 = _proceduralEyesContext;
				if (storyFlowProceduralEyesContext2 == null)
				{
					storyFlowProceduralEyesContext = storyFlowProceduralEyesContext2;
					num = 1;
				}
				else
				{
					storyFlowProceduralEyesContext = storyFlowProceduralEyesContext2;
					num = 0;
				}
			}
		}

		internal void SetEyesOverrideOutput(AnimationClip clip, float frameTime, float weight)
		{
			((StoryFlowAnimationContext)(_animationContext)).SetEyesOverride((AnimationClip)(clip), (frameTime), (weight));
		}

		internal float GetBodyFaceOverrideWeight()
		{
			return ((StoryFlowAnimationContext)(_animationContext)).GetBodyFaceOverrideWeight();
		}

		internal bool TryGetLayerPoseStates(StoryFlowAnimationLayerType layerType, List<StoryFlowAnimationClipState> results)
		{
			return ((StoryFlowAnimationContext)(_animationContext)).TryGetLayerPoseStates((StoryFlowAnimationLayerType)((int)layerType), (List<StoryFlowAnimationClipState>)(results));
		}

		internal unsafe bool TryGetLookAtActiveTarget(out Transform target)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_lookAtContext == null) ? 1 : 2);
					break;
				case 1:
					target = null;
					return (byte)(0) != 0;
				case 2:
					return ((StoryFlowLookAtContext)(_lookAtContext)).TryGetActiveTarget(out target);
				}
			}
		}

		public void SubmitProceduralMouth(StoryFlowProceduralMouthSubmission submission, object owner)
		{
			((StoryFlowProceduralMouthContext)(_proceduralMouthContext)).SubmitMouth((submission), (owner));
			StoryFlowCharacterRuntimeDispatcher.RequestCommit((StoryFlowCharacterRuntimeContext)(this));
		}

		internal void CommitProceduralMouthFrame()
		{
			((StoryFlowProceduralMouthContext)(_proceduralMouthContext)).CommitPendingFrame();
		}

		internal float GetProceduralMouthOverrideWeight()
		{
			return ((StoryFlowProceduralMouthContext)(_proceduralMouthContext)).GetEffectiveOverrideWeight();
		}

		private void DestroyProceduralMouth()
		{
			int num = 1;
			StoryFlowProceduralMouthContext storyFlowProceduralMouthContext = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((StoryFlowProceduralMouthContext)(storyFlowProceduralMouthContext)).Destroy();
					goto case 2;
				case 2:
					num = 0;
					continue;
				case 0:
					_proceduralMouthContext = null;
					return;
				}
				StoryFlowProceduralMouthContext storyFlowProceduralMouthContext2 = _proceduralMouthContext;
				if (storyFlowProceduralMouthContext2 == null)
				{
					storyFlowProceduralMouthContext = storyFlowProceduralMouthContext2;
					num = 2;
				}
				else
				{
					storyFlowProceduralMouthContext = storyFlowProceduralMouthContext2;
					num = 3;
				}
			}
		}
	}
}
