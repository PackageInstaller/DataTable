namespace StoryFlowSequencer
{
	internal sealed class StoryFlowSceneObjectAnimationContext : StoryFlowDepartmentContextBase<StoryFlowSceneObjectAnimationSubmission, StoryFlowSceneObjectAnimationContext.StoredSceneObjectAnimationSubmission>
	{
		internal readonly struct StoredSceneObjectAnimationSubmission(object owner, StoryFlowSceneObjectAnimationSubmission submission, int submitOrder)
		{
			public readonly object owner = owner;

			public readonly StoryFlowSceneObjectAnimationSubmission submission = submission;

			public readonly int submitOrder = submitOrder;
		}

		private readonly StoryFlowObjectAnimationTransition _transition;

		private readonly List<StoryFlowDepartmentPendingCommit<StoryFlowSceneObjectAnimationSubmission>> _pendingCommitBuffer = new List<StoryFlowDepartmentPendingCommit<StoryFlowSceneObjectAnimationSubmission>>();

		private readonly List<StoredSceneObjectAnimationSubmission> _orderedStoredBuffer = new List<StoredSceneObjectAnimationSubmission>();

		private readonly List<StoryFlowAnimationClipState> _winnerClipStates = new List<StoryFlowAnimationClipState>();

		private readonly StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState> _clipStatesPool;

		public StoryFlowSceneObjectAnimationContext(StoryFlowObjectAnimationTransition transition)
		{
			_transition = transition;
			_clipStatesPool = ((StoryFlowDepartmentContextBase<StoryFlowSceneObjectAnimationSubmission, StoryFlowSceneObjectAnimationContext.StoredSceneObjectAnimationSubmission>)(this)).CreateBufferPool<StoryFlowAnimationClipState>();
		}

		public unsafe void SubmitSceneObjectAnimation(in StoryFlowSceneObjectAnimationSubmission submission, object owner)
		{
			int num;
			if (owner != null)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0083;
			IL_0083:
			num = 4;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState>)(_clipStatesPool)).CommitStored((owner));
					return;
				case 2:
				{
					List<StoryFlowAnimationClipState> list = ((StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState>)(_clipStatesPool)).BeginBuild((owner), (IList<StoryFlowAnimationClipState>)(submission.clipStates));
					if (((StoryFlowDepartmentContextBase<StoryFlowSceneObjectAnimationSubmission, StoryFlowSceneObjectAnimationContext.StoredSceneObjectAnimationSubmission>)(this)).Submit((((StoryFlowSceneObjectAnimationSubmission*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref submission)))->WithClipStates((IList<StoryFlowAnimationClipState>)(list))), (owner)).stored)
					{
						num = 0;
						continue;
					}
					return;
				}
				case 4:
					((StoryFlowDepartmentContextBase<StoryFlowSceneObjectAnimationSubmission, StoryFlowSceneObjectAnimationContext.StoredSceneObjectAnimationSubmission>)(this)).Submit((submission), (owner));
					return;
				default:
					if (submission.clipStates != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					if (submission.clipStates.Count != 0)
					{
						num = 2;
						continue;
					}
					break;
				}
				break;
			}
			goto IL_0083;
		}

		public void CommitPendingFrame()
		{
			int num = 1;
			StoryFlowSceneObjectAnimationSubmission storyFlowSceneObjectAnimationSubmission = default;
			int num2 = default;
			IList<StoryFlowAnimationClipState> clipStates = default;
			while (true)
			{
				bool flag;
				switch (num)
				{
				case 5:
					((StoryFlowDepartmentContextBase<StoryFlowSceneObjectAnimationSubmission, StoryFlowSceneObjectAnimationContext.StoredSceneObjectAnimationSubmission>)(this)).CollectOrderedSubmissions((List<StoryFlowSceneObjectAnimationContext.StoredSceneObjectAnimationSubmission>)(_orderedStoredBuffer));
					storyFlowSceneObjectAnimationSubmission = default;
					flag = (byte)(0) != 0;
					if (_orderedStoredBuffer.Count > 0)
					{
						num = 0;
						break;
					}
					goto IL_0148;
				default:
					if (!((StoryFlowDepartmentContextBase<StoryFlowSceneObjectAnimationSubmission, StoryFlowSceneObjectAnimationContext.StoredSceneObjectAnimationSubmission>)(this)).CollectPendingCommits((List<StoryFlowDepartmentPendingCommit<StoryFlowSceneObjectAnimationSubmission>>)(_pendingCommitBuffer)))
					{
						return;
					}
					num = 5;
					break;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a4;
				case 0:
					storyFlowSceneObjectAnimationSubmission = _orderedStoredBuffer[_orderedStoredBuffer.Count - (1)].submission;
					flag = (byte)(1) != 0;
					goto IL_0148;
				case 7:
					if (num2 >= clipStates.Count)
					{
						goto IL_010c;
					}
					num = 6;
					break;
				case 4:
					_winnerClipStates.Clear();
					clipStates = storyFlowSceneObjectAnimationSubmission.clipStates;
					if (clipStates != null)
					{
						num = 2;
						break;
					}
					goto IL_010c;
				case 6:
					_winnerClipStates.Add(clipStates[num2]);
					num2 += 1;
					goto IL_00a4;
				case 3:
					{
						((StoryFlowClipStateTransitionBase)(_transition)).SetPoseStates((IList<StoryFlowAnimationClipState>)(_winnerClipStates), (StoryFlowTransitionMode)((int)storyFlowSceneObjectAnimationSubmission.transitionMode), (storyFlowSceneObjectAnimationSubmission.transitionDuration), (AnimationCurve)(storyFlowSceneObjectAnimationSubmission.transitionCurve));
						return;
					}
					IL_0148:
					if (flag)
					{
						num = 4;
						break;
					}
					return;
					IL_010c:
					num = 3;
					break;
					IL_00a4:
					num = 7;
					break;
				}
			}
		}

		public void Destroy()
		{
			((StoryFlowDepartmentContextBase<StoryFlowSceneObjectAnimationSubmission, StoryFlowSceneObjectAnimationContext.StoredSceneObjectAnimationSubmission>)(this)).Clear();
		}

		public void GetDebugOwnerNames(List<string> results)
		{
			switch (0)
			{
			default:
			{
				results.Clear();
				Dictionary<object, StoredSceneObjectAnimationSubmission>.Enumerator enumerator = ((StoryFlowDepartmentContextBase<StoryFlowSceneObjectAnimationSubmission, StoryFlowSceneObjectAnimationContext.StoredSceneObjectAnimationSubmission>)(this)).storedSubmissionPairs.GetEnumerator();
				try
				{
					List<string> list2 = default;
					UnityEngine.Object obj = default;
					object item = default;
					List<string> list3 = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							List<string> list;
							string text;
							switch (num)
							{
							case 0:
								list = list2;
								text = ((UnityEngine.Object)(obj)).name;
								break;
							default:
								obj = enumerator.Current.Value.owner as UnityEngine.Object;
								if (!(UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
								{
									list2 = results;
									num = 2;
								}
								else
								{
									list2 = results;
									num = 0;
								}
								continue;
							case 2:
								list = list2;
								text = "<非 Object owner>";
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 4:
								goto end_IL_003c;
							}
							item = text;
							list3 = list;
							num = 4;
							continue;
							end_IL_003c:
							break;
						}
						list3.Add((string)item);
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

		protected override StoryFlowSceneObjectAnimationSubmission PrepareSubmission(StoryFlowSceneObjectAnimationSubmission submission)
		{
			int num = 0;
			IList<StoryFlowAnimationClipState> clipStates = default;
			List<StoryFlowAnimationClipState> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					clipStates = submission.clipStates;
					if (clipStates != null)
					{
						num = 6;
						break;
					}
					goto IL_002c;
				case 6:
					if (clipStates.Count == 0)
					{
						goto IL_002c;
					}
					num = 3;
					break;
				case 1:
					list.Add(clipStates[num2]);
					num2 += 1;
					goto IL_0081;
				case 2:
					num = ((num2 < clipStates.Count) ? 1 : 5);
					break;
				case 3:
					if (((StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState>)(_clipStatesPool)).Owns((IList<StoryFlowAnimationClipState>)(clipStates)))
					{
						return submission;
					}
					num = 4;
					break;
				case 4:
					list = new List<StoryFlowAnimationClipState>(clipStates.Count);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0081;
				case 5:
					{
						return new StoryFlowSceneObjectAnimationSubmission(submission.trackId, submission.sourceId, submission.rootTime, submission.previousRootTime, list, submission.transitionMode, submission.transitionDuration, submission.transitionCurve);
					}
					IL_0081:
					num = 2;
					break;
					IL_002c:
					return submission;
				}
			}
		}

		protected unsafe override bool AreEquivalent(StoredSceneObjectAnimationSubmission previousSubmission, StoryFlowSceneObjectAnimationSubmission currentSubmission)
		{
						goto __obf_state_189_default;
			__obf_state_189_default:
				if (((StoryFlowFrameSourceId*)((nint)(&previousSubmission.submission.sourceId)))->Equals((currentSubmission.sourceId)))
				{
					goto __obf_state_189_3;
				}
				goto IL_0046;
			__obf_state_189_1:
				return (byte)(0) != 0;
			__obf_state_189_3:
				if (previousSubmission.submission.transitionMode == currentSubmission.transitionMode)
				{
					goto __obf_state_189_0;
				}
				goto IL_0046;
			__obf_state_189_0:
				{
					return StoryFlowAnimationStateUtility.AreStatesEquivalent((IList<StoryFlowAnimationClipState>)(previousSubmission.submission.clipStates), (IList<StoryFlowAnimationClipState>)(currentSubmission.clipStates), (((byte)(0))) != 0);
				}
			IL_0046:
				goto __obf_state_189_1;


		}

		protected override StoredSceneObjectAnimationSubmission CreateStoredSubmission(object owner, StoryFlowSceneObjectAnimationSubmission submission, int submitOrder)
		{
			return new StoredSceneObjectAnimationSubmission(owner, submission, submitOrder);
		}

		protected override void OnSubmitted(StoryFlowDepartmentSubmitResult<StoryFlowSceneObjectAnimationSubmission> result)
		{
			int num = 0;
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
				case 1:
					((StoryFlowDepartmentContextBase<StoryFlowSceneObjectAnimationSubmission, StoryFlowSceneObjectAnimationContext.StoredSceneObjectAnimationSubmission>)(this)).EnqueuePendingCommit((result.owner), (result.submission));
					return;
				}
				num = 1;
			}
		}
	}
}
