namespace StoryFlowSequencer
{
	internal sealed class StoryFlowLookAtContext : StoryFlowDepartmentContextBase<StoryFlowLookAtSubmission, StoryFlowLookAtContext.StoredLookAtSubmission>
	{
		internal readonly struct StoredLookAtSubmission(object owner, StoryFlowLookAtSubmission submission, int submitOrder)
		{
			public readonly object owner = owner;

			public readonly StoryFlowLookAtSubmission submission = submission;

			public readonly int submitOrder = submitOrder;
		}

		private readonly GameObject _actor;

		private readonly IStoryFlowLookAtBackend _backend;

		private readonly StoryFlowLookAtFrameResolver _frameResolver;

		private readonly List<StoryFlowDepartmentPendingCommit<StoryFlowLookAtSubmission>> _pendingCommitBuffer = new List<StoryFlowDepartmentPendingCommit<StoryFlowLookAtSubmission>>();

		private readonly List<StoryFlowLookAtSubmission> _resolveBuffer = new List<StoryFlowLookAtSubmission>();

		private readonly List<StoredLookAtSubmission> _orderedStoredBuffer = new List<StoredLookAtSubmission>();

		private Transform _lastResolvedTarget;

		private bool _hasResolvedTarget;

		private StoryFlowLookAtGameObjectMessage _gameObjectTagCache;

		public StoryFlowLookAtContext(GameObject actor, IStoryFlowLookAtBackend backend)
		{
			_actor = actor;
			_backend = backend;
			_frameResolver = new StoryFlowLookAtFrameResolver();
		}

		public StoryFlowLookAtDebugSnapshot GetDebugSnapshot()
		{
			int num = 0;
			int num3 = default;
			int num5 = default;
			int num7 = default;
			int isInitialized = default;
			int hasLookAnimator = default;
			int hasEyeAnimator = default;
			object currentTargetName = default;
			while (true)
			{
				int num2;
				int num4;
				int num6;
				object obj;
				switch (num)
				{
				case 1:
					num2 = num3;
					num4 = num5;
					num6 = num7;
					obj = null;
					goto IL_00bc;
				case 3:
					num2 = num3;
					num4 = num5;
					num6 = num7;
					obj = ((UnityEngine.Object)(((IStoryFlowLookAtBackend)(_backend)).currentTarget)).name;
					goto IL_00bc;
				case 2:
					{
						return new StoryFlowLookAtDebugSnapshot((byte)isInitialized != 0, (byte)hasLookAnimator != 0, (byte)hasEyeAnimator != 0, (string)currentTargetName, ((IStoryFlowLookAtBackend)(_backend)).currentBodyLookAtStrength, ((IStoryFlowLookAtBackend)(_backend)).currentEyesLookAtStrength, ((StoryFlowDepartmentContextBase<StoryFlowLookAtSubmission, StoryFlowLookAtContext.StoredLookAtSubmission>)(this)).submissionCount);
					}
					IL_00bc:
					currentTargetName = obj;
					hasEyeAnimator = num6;
					hasLookAnimator = num4;
					isInitialized = num2;
					num = 2;
					continue;
				}
				bool flag = ((IStoryFlowLookAtBackend)(_backend)).isInitialized;
				bool flag2 = ((IStoryFlowLookAtBackend)(_backend)).hasLookAnimator;
				bool flag3 = ((IStoryFlowLookAtBackend)(_backend)).hasEyeAnimator;
				if (!(UnityEngine.Object)(((IStoryFlowLookAtBackend)(_backend)).currentTarget) != (UnityEngine.Object)(null))
				{
					num7 = (flag3 ? 1 : 0);
					num5 = (flag2 ? 1 : 0);
					num3 = (flag ? 1 : 0);
					num = 1;
				}
				else
				{
					num7 = (flag3 ? 1 : 0);
					num5 = (flag2 ? 1 : 0);
					num3 = (flag ? 1 : 0);
					num = 3;
				}
			}
		}

		public void SubmitLookAt(in StoryFlowLookAtSubmission submission, object owner)
		{
			((StoryFlowDepartmentContextBase<StoryFlowLookAtSubmission, StoryFlowLookAtContext.StoredLookAtSubmission>)(this)).Submit((submission), (owner));
		}

		internal bool TryGetActiveTarget(out Transform target)
		{
			target = _lastResolvedTarget;
			return _hasResolvedTarget;
		}

		public unsafe void CommitPendingFrame()
		{
			int num = 0;
			StoryFlowResolvedLookAtFrame storyFlowResolvedLookAtFrame = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((_resolveBuffer.Count != 0) ? 6 : 8);
					break;
				case 6:
					storyFlowResolvedLookAtFrame = ((StoryFlowLookAtFrameResolver)(_frameResolver)).Resolve((IList<StoryFlowLookAtSubmission>)(_resolveBuffer));
					num = ((!storyFlowResolvedLookAtFrame.isValid) ? 4 : 7);
					break;
				case 1:
				{
					List<StoryFlowLookAtSubmission> resolveBuffer = _resolveBuffer;
					StoredLookAtSubmission storedLookAtSubmission = _orderedStoredBuffer[num2];
					resolveBuffer.Add(((StoryFlowLookAtContext)(this)).ResolveSubmissionTarget(in *(StoryFlowLookAtSubmission*)((UIntPtr)(&storedLookAtSubmission.submission))));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0084;
				}
				case 8:
					((IStoryFlowLookAtBackend)(_backend)).ResetLookAtState();
					_lastResolvedTarget = null;
					_hasResolvedTarget = (byte)(0) != 0;
					return;
				case 3:
					((StoryFlowDepartmentContextBase<StoryFlowLookAtSubmission, StoryFlowLookAtContext.StoredLookAtSubmission>)(this)).CollectOrderedSubmissions((List<StoryFlowLookAtContext.StoredLookAtSubmission>)(_orderedStoredBuffer));
					_resolveBuffer.Clear();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0084;
				case 2:
					num = ((num2 >= _orderedStoredBuffer.Count) ? 5 : 1);
					break;
				case 7:
					_lastResolvedTarget = storyFlowResolvedLookAtFrame.singleTarget;
					_hasResolvedTarget = (byte)(1) != 0;
					((IStoryFlowLookAtBackend)(_backend)).ApplyLookAtState(in *(StoryFlowResolvedLookAtFrame*)((UIntPtr)(&storyFlowResolvedLookAtFrame)));
					return;
				default:
					if (!((StoryFlowDepartmentContextBase<StoryFlowLookAtSubmission, StoryFlowLookAtContext.StoredLookAtSubmission>)(this)).CollectPendingCommits((List<StoryFlowDepartmentPendingCommit<StoryFlowLookAtSubmission>>)(_pendingCommitBuffer)))
					{
						return;
					}
					num = 3;
					break;
				case 4:
					{
						((IStoryFlowLookAtBackend)(_backend)).ResetLookAtState();
						return;
					}
					IL_0084:
					num = 2;
					break;
				}
			}
		}

		private unsafe StoryFlowLookAtSubmission ResolveSubmissionTarget(in StoryFlowLookAtSubmission submission)
		{
			int num = 20;
			StoryFlowLookAtGameObjectMessage[] array = default;
			int num2 = default;
			GameObject gameObject = default;
			string text = default;
			Transform transform = default;
			object obj = default;
			StoryFlowLookAtGameObjectMessage storyFlowLookAtGameObjectMessage = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 18:
					num = ((((StoryFlowSequencer.StoryFlowLookAtGameObjectMessage)(array[num2])).CEditorLookAtTag == submission.targetTag) ? 28 : 11);
					break;
				case 5:
					num = ((submission.targetKind != (StoryFlowLookAtTargetKind)2) ? 26 : 10);
					break;
				case 2:
				{
					Transform transform2 = StoryFlowTransformUtility.FindChildRecursive((Transform)(((GameObject)(gameObject)).transform), (string)(text));
					return StoryFlowLookAtContext.WithResolvedTarget(in *(StoryFlowLookAtSubmission*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref submission)), (Transform)(transform2));
				}
				case 13:
					transform = (Transform)obj;
					goto IL_03dd;
				case 24:
					text = StoryFlowSequencerConfigManager.GetAnchorBoneNameMapping((string)(((StoryFlowLookAtBodyTarget)((int)submission.bodyTarget)).ToHangingName()));
					num = (string.IsNullOrEmpty(text) ? 19 : 2);
					break;
				case 7:
					transform = ((UnityEngine.Component)(_gameObjectTagCache)).transform;
					goto IL_03dd;
				case 0:
					array = UnityEngine.Object.FindObjectsOfType<StoryFlowSequencer.StoryFlowLookAtGameObjectMessage>();
					storyFlowLookAtGameObjectMessage = null;
					num2 = 0;
					goto IL_00f0;
				case 12:
					return submission;
				case 27:
					if (num2 >= array.Length)
					{
						goto IL_0326;
					}
					num = 18;
					break;
				default:
					num = ((!((StoryFlowLookAtSubmission*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref submission)))->isNoneSubmission) ? 14 : 12);
					break;
				case 4:
					if (StoryFlowCharacterSceneQueries.TryGetActorBySlotId((submission.targetSlotId), out *(GameObject*)((UIntPtr)(&gameObject))))
					{
						num = 15;
						break;
					}
					goto IL_01c8;
				case 10:
					transform = null;
					if ((UnityEngine.Object)(_gameObjectTagCache) != (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_0093;
				case 14:
					num = ((submission.targetKind == StoryFlowLookAtTargetKind.Camera) ? 25 : 9);
					break;
				case 9:
					num = ((submission.targetKind != (StoryFlowLookAtTargetKind)ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 4);
					break;
				case 16:
					if (((StoryFlowSequencer.StoryFlowLookAtGameObjectMessage)(_gameObjectTagCache)).CEditorLookAtTag == submission.targetTag)
					{
						num = 17;
						break;
					}
					goto IL_0093;
				case 17:
					if ((UnityEngine.Object)(((UnityEngine.Component)(_gameObjectTagCache)).transform) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0093;
				case 25:
					return StoryFlowLookAtContext.WithResolvedTarget(in *(StoryFlowLookAtSubmission*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref submission)), (Transform)(StoryFlowCharacterSceneQueries.GetLookAtCameraTransform()));
				case 3:
					return StoryFlowLookAtContext.WithResolvedTarget(in *(StoryFlowLookAtSubmission*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref submission)), (Transform)(transform));
				case 22:
					obj2 = ((UnityEngine.Component)(storyFlowLookAtGameObjectMessage)).transform;
					goto IL_045d;
				case 19:
					return StoryFlowLookAtContext.WithResolvedTarget(in *(StoryFlowLookAtSubmission*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref submission)), (Transform)(null));
				case 8:
					return StoryFlowLookAtContext.WithResolvedTarget(in *(StoryFlowLookAtSubmission*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref submission)), (Transform)(null));
				case 11:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00f0;
				case 21:
					_gameObjectTagCache = storyFlowLookAtGameObjectMessage;
					if ((UnityEngine.Object)(storyFlowLookAtGameObjectMessage) != (UnityEngine.Object)(null))
					{
						num = 22;
						break;
					}
					obj2 = null;
					goto IL_045d;
				case 23:
					return StoryFlowLookAtContext.WithResolvedTarget(in *(StoryFlowLookAtSubmission*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref submission)), (Transform)(null));
				case 28:
					storyFlowLookAtGameObjectMessage = array[num2];
					goto IL_0326;
				case 15:
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_01c8;
				case 1:
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(_actor))
					{
						num = 23;
						break;
					}
					goto IL_023b;
				case 6:
					if (submission.bodyTarget == StoryFlowLookAtBodyTarget.Head)
					{
						num = 1;
						break;
					}
					goto IL_023b;
				case 26:
					{
						return StoryFlowLookAtContext.WithResolvedTarget(in *(StoryFlowLookAtSubmission*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref submission)), (Transform)(null));
					}
					IL_023b:
					num = 24;
					break;
					IL_03dd:
					num = 3;
					break;
					IL_0326:
					num = 21;
					break;
					IL_045d:
					obj = obj2;
					num = 13;
					break;
					IL_00f0:
					num = 27;
					break;
					IL_0093:
					num = 0;
					break;
					IL_01c8:
					num = 8;
					break;
				}
			}
		}

		private static StoryFlowLookAtSubmission WithResolvedTarget(in StoryFlowLookAtSubmission source, Transform target)
		{
			return new StoryFlowLookAtSubmission(source.sourceId, source.rootTime, source.previousRootTime, source.displayName, source.clipKey, source.targetKind, source.bodyTarget, source.targetSlotId, source.targetTag, target, (UnityEngine.Object)(target) != (UnityEngine.Object)(null), source.lookAtParams, source.isNone, source.recaptureReferencePose);
		}

		public void RefreshLookAtFrame()
		{
			((StoryFlowLookAtContext)(this)).CommitPendingFrame();
		}

		public void Destroy()
		{
			((StoryFlowDepartmentContextBase<StoryFlowLookAtSubmission, StoryFlowLookAtContext.StoredLookAtSubmission>)(this)).Clear();
			_lastResolvedTarget = null;
			_hasResolvedTarget = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		protected override bool AreEquivalent(StoredLookAtSubmission previousSubmission, StoryFlowLookAtSubmission currentSubmission)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((previousSubmission.submission.recaptureReferencePose == currentSubmission.recaptureReferencePose) ? 1 : 2);
					break;
				default:
					num = ((previousSubmission.submission.clipKey) != (currentSubmission.clipKey) ? 3 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		protected override StoryFlowLookAtSubmission PrepareSubmission(StoryFlowLookAtSubmission submission)
		{
			return submission;
		}

		protected override StoredLookAtSubmission CreateStoredSubmission(object owner, StoryFlowLookAtSubmission submission, int submitOrder)
		{
			return new StoredLookAtSubmission(owner, submission, submitOrder);
		}

		protected override void OnSubmitted(StoryFlowDepartmentSubmitResult<StoryFlowLookAtSubmission> result)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (result.stored)
					{
						break;
					}
					return;
				case 0:
					((StoryFlowDepartmentContextBase<StoryFlowLookAtSubmission, StoryFlowLookAtContext.StoredLookAtSubmission>)(this)).EnqueuePendingCommit((result.owner), (result.submission));
					return;
				}
				num = 0;
			}
		}
	}
}
