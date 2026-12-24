namespace StoryFlowSequencer
{
	internal sealed class StoryFlowCameraContext : StoryFlowDepartmentContextBase<StoryFlowCameraSubmission, StoryFlowCameraContext.StoredCameraSubmission>
	{
		internal readonly struct StoredCameraSubmission(object owner, StoryFlowCameraSubmission submission, int submitOrder)
		{
			public readonly object owner = owner;

			public readonly StoryFlowCameraSubmission submission = submission;

			public readonly int submitOrder = submitOrder;
		}

		private readonly StoryFlowCameraManager _manager;

		private readonly IStoryFlowCameraBackend _backend;

		private readonly StoryFlowCameraFrameResolver _frameResolver;

		private readonly StoryFlowCameraTransition _cameraTransition;

		private readonly List<StoryFlowDepartmentPendingCommit<StoryFlowCameraSubmission>> _pendingCommitBuffer = new List<StoryFlowDepartmentPendingCommit<StoryFlowCameraSubmission>>();

		private readonly HashSet<object> _pendingReleaseOwners = new HashSet<object>();

		private StoryFlowCameraSubmissionDebugSnapshot _lastSubmissionDebug;

		private StoryFlowResolvedCameraFrame _lastResolvedFrame;

		private readonly List<StoryFlowManagedCameraDebugSnapshot> _debugCameraSnapshots = new List<StoryFlowManagedCameraDebugSnapshot>();

		private readonly StoryFlowSubmissionBufferPool<StoryFlowCameraClipState> _statesPool;

		public StoryFlowCameraContext(StoryFlowCameraManager manager, IStoryFlowCameraBackend backend)
		{
			_manager = manager;
			_backend = backend;
			_frameResolver = new StoryFlowCameraFrameResolver(_backend);
			_cameraTransition = new StoryFlowCameraTransition(_backend, _frameResolver);
			_statesPool = ((StoryFlowDepartmentContextBase<StoryFlowCameraSubmission, StoryFlowCameraContext.StoredCameraSubmission>)(this)).CreateBufferPool<StoryFlowCameraClipState>();
		}

		public void HandleSingletonActivated()
		{
			((IStoryFlowCameraBackend)(_backend)).SetRoot((Transform)(((UnityEngine.Component)(_manager)).transform));
			StoryFlowCharacterAnchorCameraRuntime.PurgeAllCameraPositionOffsetTargetsInScene();
			((IStoryFlowCameraBackend)(_backend)).PurgeUntrackedCameras();
			((IStoryFlowCameraBackend)(_backend)).ResolveBrain((((byte)(0))) != 0);
		}

		public void HandleSingletonDestroyed()
		{
			((HashSet<object>)(_pendingReleaseOwners)).Clear();
			((StoryFlowSubmissionBufferPool<StoryFlowCameraClipState>)(_statesPool)).Clear();
			((StoryFlowCameraTransition)(_cameraTransition)).Clear();
			((StoryFlowCameraTransition)(_cameraTransition)).ResetProducedOutput();
			((IStoryFlowCameraBackend)(_backend)).ReleaseAllOverride();
			((IStoryFlowCameraBackend)(_backend)).DestroyAllCameras();
			_lastResolvedFrame = default;
			((StoryFlowDepartmentContextBase<StoryFlowCameraSubmission, StoryFlowCameraContext.StoredCameraSubmission>)(this)).ClearPendingCommits();
		}

		public void HandleEditorValidate()
		{
			((IStoryFlowCameraBackend)(_backend)).SetRoot((Transform)(((UnityEngine.Component)(_manager)).transform));
			((IStoryFlowCameraBackend)(_backend)).ResolveBrain((((byte)(0))) != 0);
		}

		public unsafe void SubmitCameraStates(object owner, in StoryFlowCameraSubmission submission)
		{
			int num;
			if (owner != null)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00f3;
			IL_00f3:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				default:
					if (submission.states != null)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
				{
					List<StoryFlowCameraClipState> list = ((StoryFlowSubmissionBufferPool<StoryFlowCameraClipState>)(_statesPool)).BeginBuild((owner), (IList<StoryFlowCameraClipState>)(submission.states));
					if (((StoryFlowDepartmentContextBase<StoryFlowCameraSubmission, StoryFlowCameraContext.StoredCameraSubmission>)(this)).Submit((((StoryFlowCameraSubmission*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref submission)))->WithStates((IList<StoryFlowCameraClipState>)(list))), (owner)).stored)
					{
						num = 0;
						continue;
					}
					goto IL_0081;
				}
				case 1:
					((StoryFlowDepartmentContextBase<StoryFlowCameraSubmission, StoryFlowCameraContext.StoredCameraSubmission>)(this)).Submit((submission), (owner));
					((StoryFlowCameraManager)(_manager)).EnsureTransitionRuntime();
					return;
				case 4:
					if (submission.states.Count != 0)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					((StoryFlowSubmissionBufferPool<StoryFlowCameraClipState>)(_statesPool)).CommitStored((owner));
					goto IL_0081;
				case 5:
					{
						((StoryFlowCameraManager)(_manager)).EnsureTransitionRuntime();
						return;
					}
					IL_0081:
					num = 5;
					continue;
				}
				break;
			}
			goto IL_00f3;
		}

		public unsafe void CommitPendingFrame()
		{
			object owner = default;
			int num2 = default;
			IList<StoryFlowCameraClipState> states = default;
			StoryFlowCameraSubmission submission = default;
			StoryFlowDepartmentPendingCommit<StoryFlowCameraSubmission> storyFlowDepartmentPendingCommit = default;
			IStoryFlowCameraBrain storyFlowCameraBrain = default;
						goto __obf_state_130_default;
			__obf_state_130_5:
				((StoryFlowCameraContext)(this)).ReleaseTimelineCameraOverrideIfOwned((owner));
				goto IL_013e;
			__obf_state_130_2:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_00df;
			__obf_state_130_1:
				if (states.Count <= 0)
				{
					goto IL_0037;
				}
				goto __obf_state_130_6;
			__obf_state_130_7:
				submission = storyFlowDepartmentPendingCommit.submission;
				states = submission.states;
				storyFlowCameraBrain = ((IStoryFlowCameraBackend)(_backend)).EnsureBrain((IList<StoryFlowCameraClipState>)(states));
				((IStoryFlowCameraBackend)(_backend)).DisableOwnerEntries((owner));
				if (states != null)
				{
					goto __obf_state_130_1;
				}
				goto IL_0037;
			__obf_state_130_4:
				if (num2 >= _pendingCommitBuffer.Count)
				{
					return;
				}
				goto __obf_state_130_3;
			__obf_state_130_6:
				((IStoryFlowCameraBackend)(_backend)).ApplyStates((owner), (IList<StoryFlowCameraClipState>)(states));
				((StoryFlowCameraContext)(this)).ApplyTimelineCameraOverride((IStoryFlowCameraBrain)(storyFlowCameraBrain), (owner), in *(StoryFlowCameraSubmission*)((UIntPtr)(&submission)));
				goto IL_013e;
			__obf_state_130_default:
				if (!((StoryFlowDepartmentContextBase<StoryFlowCameraSubmission, StoryFlowCameraContext.StoredCameraSubmission>)(this)).CollectPendingCommits((List<StoryFlowDepartmentPendingCommit<StoryFlowCameraSubmission>>)(_pendingCommitBuffer)))
				{
					return;
				}
				goto __obf_state_130_0;
			__obf_state_130_3:
				storyFlowDepartmentPendingCommit = _pendingCommitBuffer[num2];
				owner = storyFlowDepartmentPendingCommit.owner;
				if (((StoryFlowDepartmentContextBase<StoryFlowCameraSubmission, StoryFlowCameraContext.StoredCameraSubmission>)(this)).HasSubmissionForOwner((owner)))
				{
					goto __obf_state_130_7;
				}
				goto IL_013e;
			__obf_state_130_0:
				{
					((IStoryFlowCameraBackend)(_backend)).SetRoot((Transform)(((UnityEngine.Component)(_manager)).transform));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00df;
				}
			IL_013e:
				goto __obf_state_130_2;
			IL_00df:
				goto __obf_state_130_4;
			IL_0037:
				goto __obf_state_130_5;


		}

		public void EnqueueOwnerRelease(object owner)
		{
			if (owner != null)
			{
				switch (0)
				{
				}
				owner = StoryFlowSubmissionOwner.Normalize((owner));
				((StoryFlowDepartmentContextBase<StoryFlowCameraSubmission, StoryFlowCameraContext.StoredCameraSubmission>)(this)).ReleaseOwner((owner));
				((HashSet<object>)(_pendingReleaseOwners)).Add((owner));
			}
		}

		private unsafe void FlushPendingOwnerReleases()
		{
			int num = 0;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((HashSet<object>)(_pendingReleaseOwners)).Count == 0)
					{
						return;
					}
					break;
				case 1:
				{
					HashSet<object>.Enumerator enumerator = _pendingReleaseOwners.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00c1:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (((HashSet<object>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_004f;
								case 2:
									((StoryFlowCameraContext)(this)).ReleaseTimelineCameraOverrideIfOwned((obj));
									((IStoryFlowCameraBackend)(_backend)).ReleaseOwnerCameras((obj));
									break;
								default:
									obj = ((HashSet<object>.Enumerator*)((nint)(&enumerator)))->Current;
									if (!((StoryFlowDepartmentContextBase<StoryFlowCameraSubmission, StoryFlowCameraContext.StoredCameraSubmission>)(this)).HasSubmissionForOwner((obj)))
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_00c1;
								continue;
								end_IL_004f:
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
					num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							((HashSet<object>)(_pendingReleaseOwners)).Clear();
							if (!((IStoryFlowCameraBackend)(_backend)).HasActiveCameras())
							{
								break;
							}
							return;
						case 0:
							((IStoryFlowCameraBackend)(_backend)).ResetBrainBlendSettings();
							return;
						}
						num = 0;
					}
				}
				}
				num = 1;
			}
		}

		public void RefreshCameraTransitions()
		{
			((StoryFlowCameraContext)(this)).CommitPendingFrame();
			((StoryFlowCameraTransition)(_cameraTransition)).Refresh();
			((StoryFlowCameraContext)(this)).FlushPendingOwnerReleases();
		}

		public StoryFlowCameraDebugSnapshot GetDebugSnapshot()
		{
			int num = 4;
			object obj5 = default;
			object obj2 = default;
			object brainName = default;
			object mainCameraName = default;
			while (true)
			{
				object obj4;
				object obj;
				object obj3;
				switch (num)
				{
				case 2:
					obj4 = ((UnityEngine.Object)(_manager.cinemachineBrain)).name;
					goto IL_00c8;
				case 0:
				{
					object obj6 = obj5;
					if (!(UnityEngine.Object)(_manager.mainCamera) != (UnityEngine.Object)(null))
					{
						obj2 = obj6;
						num = 5;
					}
					else
					{
						obj2 = obj6;
						num = 1;
					}
					break;
				}
				default:
					_debugCameraSnapshots.Clear();
					((IStoryFlowCameraBackend)(_backend)).GetManagedCameraDebugSnapshots((List<StoryFlowManagedCameraDebugSnapshot>)(_debugCameraSnapshots));
					if ((UnityEngine.Object)(_manager.cinemachineBrain) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					obj4 = null;
					goto IL_00c8;
				case 5:
					obj = obj2;
					obj3 = null;
					goto IL_00ec;
				case 1:
					obj = obj2;
					obj3 = ((UnityEngine.Object)(_manager.mainCamera)).name;
					goto IL_00ec;
				case 3:
					{
						return new StoryFlowCameraDebugSnapshot((string)brainName, (string)mainCameraName, ((IStoryFlowCameraBackend)(_backend)).lastResolvedBrainSource, ((IStoryFlowCameraBackend)(_backend)).managedCameraCount, ((IStoryFlowCameraBackend)(_backend)).activeCameraCount, ((IStoryFlowCameraBackend)(_backend)).hasActiveOverride, ((StoryFlowTransitionPipeline<StoryFlowCameraJumpTarget>)(_cameraTransition)).isTransitioning, ((StoryFlowCameraTransition)(_cameraTransition)).normalizedTime, _lastSubmissionDebug, ((StoryFlowTransitionPipeline<StoryFlowCameraJumpTarget>)(_cameraTransition)).debugSnapshot, ((StoryFlowCameraContext)(this)).CreateResolvedFrameDebugSnapshot(), ((StoryFlowCameraTransition)(_cameraTransition)).CreateJumpTransitionDebugSnapshot((Func<IStoryFlowCameraHandle, string>)(new Func<IStoryFlowCameraHandle, string>(_backend.GetHandleDisplayName))), _debugCameraSnapshots.ToArray(), ((StoryFlowCameraContext)(this)).GetDebugOwnerNames());
					}
					IL_00ec:
					mainCameraName = obj3;
					brainName = obj;
					num = 3;
					break;
					IL_00c8:
					obj5 = obj4;
					num = 0;
					break;
				}
			}
		}

		private StoryFlowCameraResolvedFrameDebugSnapshot CreateResolvedFrameDebugSnapshot()
		{
			int num = 1;
			int num7 = default;
			int num6 = default;
			object obj3 = default;
			int num11 = default;
			int num13 = default;
			int num19 = default;
			int num18 = default;
			object obj13 = default;
			object obj12 = default;
			int num15 = default;
			int num17 = default;
			object obj9 = default;
			object obj11 = default;
			int num3 = default;
			int num5 = default;
			object obj2 = default;
			int isValid = default;
			int isBlend = default;
			object singleCameraName = default;
			object cameraAName = default;
			object cameraBName = default;
			while (true)
			{
				int num20;
				int num21;
				object obj14;
				object obj15;
				int num10;
				int num12;
				object obj7;
				int num9;
				int num8;
				object obj6;
				object obj5;
				object obj4;
				switch (num)
				{
				case 2:
					num20 = num7;
					num21 = num6;
					obj14 = obj3;
					obj15 = null;
					goto IL_016c;
				case 3:
					num20 = num7;
					num21 = num6;
					obj14 = obj3;
					obj15 = ((IStoryFlowCameraBackend)(_backend)).GetHandleDisplayName((IStoryFlowCameraHandle)(_lastResolvedFrame.camA));
					goto IL_016c;
				case 7:
					num10 = num11;
					num12 = num13;
					obj7 = null;
					goto IL_013a;
				case 4:
					num9 = num19;
					num8 = num18;
					obj6 = obj13;
					obj5 = obj12;
					obj4 = ((IStoryFlowCameraBackend)(_backend)).GetHandleDisplayName((IStoryFlowCameraHandle)(_lastResolvedFrame.camB));
					goto IL_01a5;
				default:
				{
					bool isValid2 = _lastResolvedFrame.isValid;
					bool isBlend2 = _lastResolvedFrame.isBlend;
					if (!_lastResolvedFrame.isBlend)
					{
						num13 = (isBlend2 ? 1 : 0);
						num11 = (isValid2 ? 1 : 0);
						num = 5;
					}
					else
					{
						num13 = (isBlend2 ? 1 : 0);
						num11 = (isValid2 ? 1 : 0);
						num = 7;
					}
					break;
				}
				case 9:
					num9 = num19;
					num8 = num18;
					obj6 = obj13;
					obj5 = obj12;
					obj4 = null;
					goto IL_01a5;
				case 5:
					num10 = num11;
					num12 = num13;
					obj7 = ((IStoryFlowCameraBackend)(_backend)).GetHandleDisplayName((IStoryFlowCameraHandle)(_lastResolvedFrame.singleCamera));
					goto IL_013a;
				case 0:
				{
					int num14 = num15;
					int num16 = num17;
					object obj8 = obj9;
					object obj10 = obj11;
					if (!_lastResolvedFrame.isBlend)
					{
						obj12 = obj10;
						obj13 = obj8;
						num18 = num16;
						num19 = num14;
						num = 9;
					}
					else
					{
						obj12 = obj10;
						obj13 = obj8;
						num18 = num16;
						num19 = num14;
						num = 4;
					}
					break;
				}
				case 6:
				{
					int num2 = num3;
					int num4 = num5;
					object obj = obj2;
					if (!_lastResolvedFrame.isBlend)
					{
						obj3 = obj;
						num6 = num4;
						num7 = num2;
						num = 2;
					}
					else
					{
						obj3 = obj;
						num6 = num4;
						num7 = num2;
						num = 3;
					}
					break;
				}
				case 8:
					{
						return new StoryFlowCameraResolvedFrameDebugSnapshot((byte)isValid != 0, (byte)isBlend != 0, (string)singleCameraName, (string)cameraAName, (string)cameraBName, _lastResolvedFrame.weightB);
					}
					IL_01a5:
					cameraBName = obj4;
					cameraAName = obj5;
					singleCameraName = obj6;
					isBlend = num8;
					isValid = num9;
					num = 8;
					break;
					IL_013a:
					obj2 = obj7;
					num5 = num12;
					num3 = num10;
					num = 6;
					break;
					IL_016c:
					obj11 = obj15;
					obj9 = obj14;
					num17 = num21;
					num15 = num20;
					num = 0;
					break;
				}
			}
		}

		private string[] GetDebugOwnerNames()
		{
			int num = 0;
			UnityEngine.Object obj = default;
			int num4 = default;
			string[] array3 = default;
			object obj2 = default;
			int num6 = default;
			string[] array4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((StoryFlowDepartmentContextBase<StoryFlowCameraSubmission, StoryFlowCameraContext.StoredCameraSubmission>)(this)).submissionCount == 0)
					{
						return Array.Empty<string>();
					}
					break;
				case 1:
				{
					string[] array = new string[((StoryFlowDepartmentContextBase<StoryFlowCameraSubmission, StoryFlowCameraContext.StoredCameraSubmission>)(this)).submissionCount];
					int num2 = 0;
					Dictionary<object, StoredCameraSubmission>.Enumerator enumerator = ((StoryFlowDepartmentContextBase<StoryFlowCameraSubmission, StoryFlowCameraContext.StoredCameraSubmission>)(this)).storedSubmissionPairs.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								string[] array2;
								int num3;
								string text;
								switch (num)
								{
								default:
								{
									obj = enumerator.Current.Value.owner as UnityEngine.Object;
									int num5 = num2;
									num2 = num5 + (1);
									if (!(UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
									{
										num4 = num5;
										array3 = array;
										num = 4;
									}
									else
									{
										num4 = num5;
										array3 = array;
										num = 3;
									}
									continue;
								}
								case 2:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return array;
								case 4:
									array2 = array3;
									num3 = num4;
									text = "<非 Object owner>";
									break;
								case 3:
									array2 = array3;
									num3 = num4;
									text = ((UnityEngine.Object)(obj)).name;
									break;
								case 0:
									goto end_IL_0079;
								}
								obj2 = text;
								num6 = num3;
								array4 = array2;
								num = 0;
								continue;
								end_IL_0079:
								break;
							}
							array4[num6] = (string)obj2;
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

		protected override bool AreEquivalent(StoredCameraSubmission previousSubmission, StoryFlowCameraSubmission currentSubmission)
		{
			return (byte)(0) != 0;
		}

		protected unsafe override StoryFlowCameraSubmission PrepareSubmission(StoryFlowCameraSubmission submission)
		{
						goto __obf_state_131_default;
			__obf_state_131_0:
				if (((StoryFlowSubmissionBufferPool<StoryFlowCameraClipState>)(_statesPool)).Owns((IList<StoryFlowCameraClipState>)(submission.states)))
				{
					goto IL_0038;
				}
				goto __obf_state_131_1;
			__obf_state_131_default:
				if (submission.states != null)
				{
					goto __obf_state_131_2;
				}
				goto IL_0038;
			__obf_state_131_2:
				if (submission.states.Count != 0)
				{
					goto __obf_state_131_0;
				}
				goto IL_0038;
			__obf_state_131_1:
				{
					return ((StoryFlowCameraSubmission*)((nint)(&submission)))->WithClonedStates();
				}
			IL_0038:
				return submission;


		}

		protected override StoredCameraSubmission CreateStoredSubmission(object owner, StoryFlowCameraSubmission submission, int submitOrder)
		{
			return new StoredCameraSubmission(owner, submission, submitOrder);
		}

		protected override void OnSubmitted(StoryFlowDepartmentSubmitResult<StoryFlowCameraSubmission> result)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((StoryFlowDepartmentContextBase<StoryFlowCameraSubmission, StoryFlowCameraContext.StoredCameraSubmission>)(this)).EnqueuePendingCommit((result.owner), (result.submission));
					return;
				default:
					num = ((!result.stored) ? 1 : 0);
					break;
				case 1:
					((StoryFlowDepartmentContextBase<StoryFlowCameraSubmission, StoryFlowCameraContext.StoredCameraSubmission>)(this)).MarkPendingCommitPresent();
					return;
				}
			}
		}

		[Conditional("UNITY_EDITOR")]
		[Conditional("STORYFLOW_RUNTIME_DEBUG")]
		private void RecordSubmissionForDebug(StoryFlowCameraSubmission submission)
		{
			int num = 3;
			StoryFlowCameraContext storyFlowCameraContext3 = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId2 = default;
			object obj2 = default;
			float num3 = default;
			float num5 = default;
			StoryFlowCameraContext storyFlowCameraContext = default;
			StoryFlowFrameSourceId sourceId = default;
			object displayName = default;
			float rootTime = default;
			float previousRootTime = default;
			int clipStateCount = default;
			while (true)
			{
				StoryFlowCameraContext storyFlowCameraContext2;
				StoryFlowFrameSourceId storyFlowFrameSourceId;
				object obj;
				float num2;
				float num4;
				int num6;
				switch (num)
				{
				case 0:
					storyFlowCameraContext2 = storyFlowCameraContext3;
					storyFlowFrameSourceId = storyFlowFrameSourceId2;
					obj = obj2;
					num2 = num3;
					num4 = num5;
					num6 = submission.states.Count;
					goto IL_0092;
				case 1:
					storyFlowCameraContext2 = storyFlowCameraContext3;
					storyFlowFrameSourceId = storyFlowFrameSourceId2;
					obj = obj2;
					num2 = num3;
					num4 = num5;
					num6 = 0;
					goto IL_0092;
				case 2:
					{
						storyFlowCameraContext._lastSubmissionDebug = new StoryFlowCameraSubmissionDebugSnapshot(sourceId, (string)displayName, rootTime, previousRootTime, clipStateCount, submission.transitionRequest.mode);
						return;
					}
					IL_0092:
					clipStateCount = num6;
					previousRootTime = num4;
					rootTime = num2;
					displayName = obj;
					sourceId = storyFlowFrameSourceId;
					storyFlowCameraContext = storyFlowCameraContext2;
					num = 2;
					continue;
				}
				StoryFlowFrameSourceId sourceId2 = submission.sourceId;
				string displayName2 = submission.displayName;
				float rootTime2 = submission.rootTime;
				float previousRootTime2 = submission.previousRootTime;
				if (submission.states == null)
				{
					num5 = previousRootTime2;
					num3 = rootTime2;
					obj2 = displayName2;
					storyFlowFrameSourceId2 = sourceId2;
					storyFlowCameraContext3 = this;
					num = 1;
				}
				else
				{
					num5 = previousRootTime2;
					num3 = rootTime2;
					obj2 = displayName2;
					storyFlowFrameSourceId2 = sourceId2;
					storyFlowCameraContext3 = this;
					num = 0;
				}
			}
		}

		private unsafe void ApplyTimelineCameraOverride(IStoryFlowCameraBrain brain, object owner, in StoryFlowCameraSubmission submission)
		{
			int num = ((brain == null) ? 1 : 5);
			StoryFlowResolvedCameraFrame storyFlowResolvedCameraFrame = default;
			IList<StoryFlowCameraClipState> states = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((StoryFlowCameraContext)(this)).ReleaseTimelineCameraOverrideIfOwned((owner));
					goto IL_017c;
				case 6:
					((IStoryFlowCameraBackend)(_backend)).SetOverride((IStoryFlowCameraBrain)(brain), (owner), (IStoryFlowCameraHandle)(storyFlowResolvedCameraFrame.singleCamera), (IStoryFlowCameraHandle)(storyFlowResolvedCameraFrame.singleCamera), (1908845755));
					return;
				case 9:
					((IStoryFlowCameraBackend)(_backend)).SetOverride((IStoryFlowCameraBrain)(brain), (owner), (IStoryFlowCameraHandle)(storyFlowResolvedCameraFrame.camA), (IStoryFlowCameraHandle)(storyFlowResolvedCameraFrame.camB), (storyFlowResolvedCameraFrame.weightB));
					return;
				case 3:
					num = ((!storyFlowResolvedCameraFrame.isValid) ? 7 : 6);
					break;
				case 2:
					((StoryFlowCameraTransition)(_cameraTransition)).NotifyProducedOutput();
					storyFlowResolvedCameraFrame = ((StoryFlowCameraFrameResolver)(_frameResolver)).Resolve((IList<StoryFlowCameraClipState>)(states));
					storyFlowResolvedCameraFrame = (_lastResolvedFrame = StoryFlowCameraMoveBlendExpander.Expand((IStoryFlowCameraBackend)(_backend), (IList<StoryFlowCameraClipState>)(states), (storyFlowResolvedCameraFrame)));
					num = (storyFlowResolvedCameraFrame.isBlend ? 9 : 3);
					break;
				default:
					((StoryFlowCameraContext)(this)).ReleaseTimelineCameraOverrideIfOwned((owner));
					return;
				case 4:
					num = (((StoryFlowCameraTransition)(_cameraTransition)).TrySubmit((IStoryFlowCameraBrain)(brain), (owner), in *(StoryFlowCameraSubmission*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref submission))) ? 8 : 2);
					break;
				case 8:
					((StoryFlowCameraTransition)(_cameraTransition)).NotifyProducedOutput();
					return;
				case 5:
					states = submission.states;
					if (((StoryFlowCameraTransitionRequest*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref submission.transitionRequest)))->cancelsTransition)
					{
						num = 0;
						break;
					}
					goto IL_017c;
				case 7:
					{
						((StoryFlowCameraContext)(this)).ReleaseTimelineCameraOverrideIfOwned((owner));
						return;
					}
					IL_017c:
					num = 4;
					break;
				}
			}
		}

		private void ReleaseTimelineCameraOverrideIfOwned(object owner)
		{
			((StoryFlowCameraTransition)(_cameraTransition)).ReleaseIfOwned((owner));
			((IStoryFlowCameraBackend)(_backend)).ReleaseOverride((owner));
		}
	}
}
