namespace StoryFlowSequencer
{
	internal sealed class StoryFlowHandheldContext : StoryFlowDepartmentContextBase<StoryFlowHandheldSubmission, StoryFlowHandheldContext.StoredHandheldSubmission>
	{
		internal readonly struct StoredHandheldSubmission(object owner, StoryFlowHandheldSubmission submission, int submitOrder)
		{
			public readonly object owner = owner;

			public readonly StoryFlowHandheldSubmission submission = submission;

			public readonly int submitOrder = submitOrder;
		}

		private readonly IStoryFlowCharacterChannelPorts _ports;

		private readonly StoryFlowHandheldFrameResolver _frameResolver = new StoryFlowHandheldFrameResolver();

		private StoryFlowHandheldRuntime _runtime;

		private readonly StoryFlowCommitVersionCheckpoint _commitCheckpoint = new StoryFlowCommitVersionCheckpoint();

		private static readonly object DispatchTicketConsumer = new object();

		private readonly StoryFlowSubmissionBufferPool<StoryFlowHandheldSlotState> _slotStatesPool;

		private readonly StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState> _objectStatesPool;

		private readonly StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState> _overrideStatesPool;

		public StoryFlowResolvedHandheldFrame resolvedFrame => ((StoryFlowHandheldFrameResolver)(_frameResolver)).resolvedFrame;

		public StoryFlowHandheldRuntime runtime => _runtime;

		public StoryFlowHandheldContext(IStoryFlowCharacterChannelPorts ports)
		{
			_ports = ports;
			_slotStatesPool = ((StoryFlowDepartmentContextBase<StoryFlowHandheldSubmission, StoryFlowHandheldContext.StoredHandheldSubmission>)(this)).CreateBufferPool<StoryFlowHandheldSlotState>();
			_objectStatesPool = ((StoryFlowDepartmentContextBase<StoryFlowHandheldSubmission, StoryFlowHandheldContext.StoredHandheldSubmission>)(this)).CreateBufferPool<StoryFlowAnimationClipState>();
			_overrideStatesPool = ((StoryFlowDepartmentContextBase<StoryFlowHandheldSubmission, StoryFlowHandheldContext.StoredHandheldSubmission>)(this)).CreateBufferPool<StoryFlowAnimationClipState>();
		}

		public unsafe void SubmitHandheld(StoryFlowHandheldSubmission submission, object owner)
		{
						goto __obf_state_89_default;
			__obf_state_89_4:
				{
					List<StoryFlowHandheldSlotState> list = ((StoryFlowSubmissionBufferPool<StoryFlowHandheldSlotState>)(_slotStatesPool)).BeginBuild((owner), (IList<StoryFlowHandheldSlotState>)(submission.slotStates));
					List<StoryFlowAnimationClipState> list2 = ((StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState>)(_objectStatesPool)).BeginBuild((owner), (IList<StoryFlowAnimationClipState>)(submission.objectAnimationStates));
					List<StoryFlowAnimationClipState> list3 = ((StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState>)(_overrideStatesPool)).BeginBuild((owner), (IList<StoryFlowAnimationClipState>)(submission.handOverrideClipStates));
					if (((StoryFlowDepartmentContextBase<StoryFlowHandheldSubmission, StoryFlowHandheldContext.StoredHandheldSubmission>)(this)).Submit((((StoryFlowHandheldSubmission*)((nint)(&submission)))->WithLists((IList<StoryFlowHandheldSlotState>)(list), (IList<StoryFlowAnimationClipState>)(list2), (IList<StoryFlowAnimationClipState>)(list3))), (owner)).stored)
					{
						goto __obf_state_89_2;
					}
					return;
				}
			__obf_state_89_default:
				((StoryFlowHandheldContext)(this)).EnsureRuntime();
				if (owner != null)
				{
					goto __obf_state_89_1;
				}
				goto IL_0039;
			__obf_state_89_1:
				if (submission.slotStates != null)
				{
					goto __obf_state_89_0;
				}
				goto IL_0039;
			__obf_state_89_0:
				if (submission.slotStates.Count != 0)
				{
					goto __obf_state_89_4;
				}
				goto IL_0039;
			__obf_state_89_2:
				((StoryFlowSubmissionBufferPool<StoryFlowHandheldSlotState>)(_slotStatesPool)).CommitStored((owner));
				((StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState>)(_objectStatesPool)).CommitStored((owner));
				((StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState>)(_overrideStatesPool)).CommitStored((owner));
				return;
			__obf_state_89_3:
				{
					((StoryFlowDepartmentContextBase<StoryFlowHandheldSubmission, StoryFlowHandheldContext.StoredHandheldSubmission>)(this)).Submit((submission), (owner));
					return;
				}
			IL_0039:
				goto __obf_state_89_3;


		}

		public void CommitPendingFrame(int commitVersion)
		{
			int num = 0;
			StoryFlowHandheldRuntime storyFlowHandheldRuntime = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					((StoryFlowHandheldFrameResolver)(_frameResolver)).Resolve((Dictionary<object, StoryFlowHandheldContext.StoredHandheldSubmission>.ValueCollection)(((StoryFlowDepartmentContextBase<StoryFlowHandheldSubmission, StoryFlowHandheldContext.StoredHandheldSubmission>)(this)).storedSubmissions));
					bool flag = ((StoryFlowDepartmentContextBase<StoryFlowHandheldSubmission, StoryFlowHandheldContext.StoredHandheldSubmission>)(this)).TryConsumeFreshInput((null), (DispatchTicketConsumer));
					StoryFlowHandheldContext.DowngradeReplayedSlotBlends((IList<StoryFlowResolvedHandheldSlotFrame>)(((StoryFlowHandheldFrameResolver)(_frameResolver)).resolvedFrame.slots), ((flag ? ((byte)1) : ((byte)0))) != 0);
					((IStoryFlowChannelWritePorts)(_ports)).SetHandheldDerivedOverride((StoryFlowHandheldContext.DowngradeReplayedBlend((((StoryFlowHandheldFrameResolver)(_frameResolver)).resolvedFrame.derivedRight), ((flag ? ((byte)1) : ((byte)0))) != 0)), (StoryFlowHandheldContext.DowngradeReplayedBlend((((StoryFlowHandheldFrameResolver)(_frameResolver)).resolvedFrame.derivedLeft), ((flag ? ((byte)1) : ((byte)0))) != 0)));
					StoryFlowHandheldRuntime storyFlowHandheldRuntime2 = _runtime;
					if ((object)storyFlowHandheldRuntime2 == null)
					{
						storyFlowHandheldRuntime = storyFlowHandheldRuntime2;
						num = 1;
					}
					else
					{
						storyFlowHandheldRuntime = storyFlowHandheldRuntime2;
						num = 2;
					}
					break;
				}
				default:
					if (((StoryFlowCommitVersionCheckpoint)(_commitCheckpoint)).TryBegin((commitVersion)))
					{
						num = 3;
						break;
					}
					return;
				case 1:
					return;
				case 2:
					((StoryFlowHandheldRuntime)(storyFlowHandheldRuntime)).StageResolvedFrame((((StoryFlowHandheldFrameResolver)(_frameResolver)).resolvedFrame));
					return;
				}
			}
		}

		private static StoryFlowHandOverrideSubmission? DowngradeReplayedBlend(StoryFlowHandOverrideSubmission? submission, bool hasFreshSubmission)
		{
						goto __obf_state_90_default;
			__obf_state_90_1:
				if (!((StoryFlowTransitionMode)((int)submission.Value.transitionMode)).StartsNewTransition())
				{
					goto IL_003c;
				}
				goto __obf_state_90_2;
			__obf_state_90_default:
				if (!(((submission.HasValue ? 1 : 0) == 0) | hasFreshSubmission))
				{
					goto __obf_state_90_1;
				}
				goto IL_003c;
			__obf_state_90_2:
				{
					StoryFlowHandOverrideSubmission value = submission.Value;
					return new StoryFlowHandOverrideSubmission(value.sourceId, value.rootTime, value.previousRootTime, value.displayName, value.sourceKind, value.targetHands, value.clipStates, value.weight, (StoryFlowTransitionMode)(0), value.transitionDuration, value.transitionCurve);
				}
			IL_003c:
				return submission;


		}

		private static void DowngradeReplayedSlotBlends(IList<StoryFlowResolvedHandheldSlotFrame> slots, bool hasFreshSubmission)
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (ExprUtility.Or(((slots == null) ? 1 : 0), (hasFreshSubmission ? 1 : 0)) != 0)
					{
						return;
					}
					num = 5;
					continue;
				case 3:
				{
					StoryFlowResolvedHandheldSlotFrame storyFlowResolvedHandheldSlotFrame = slots[num2];
					slots[num2] = new StoryFlowResolvedHandheldSlotFrame(storyFlowResolvedHandheldSlotFrame.slotId, storyFlowResolvedHandheldSlotFrame.slotState, storyFlowResolvedHandheldSlotFrame.objectAnimationStates, storyFlowResolvedHandheldSlotFrame.handOverrideClipStates, storyFlowResolvedHandheldSlotFrame.sourceId, storyFlowResolvedHandheldSlotFrame.sourceKind, (StoryFlowTransitionMode)(0), storyFlowResolvedHandheldSlotFrame.transitionDuration, storyFlowResolvedHandheldSlotFrame.transitionCurve);
					goto IL_008d;
				}
				case 5:
					num2 = 0;
					break;
				case 1:
					if (num2 < slots.Count)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if (((StoryFlowTransitionMode)((int)slots[num2].transitionMode)).StartsNewTransition())
					{
						num = 3;
						continue;
					}
					goto IL_008d;
				case 0:
					{
						num2 += 1;
						break;
					}
					IL_008d:
					num = 0;
					continue;
				}
				num = 1;
			}
		}

		public void HandleOwnerSubmissionRemoved()
		{
			((StoryFlowCommitVersionCheckpoint)(_commitCheckpoint)).Reset();
		}

		public unsafe StoryFlowHandheldDebugSnapshot GetDebugSnapshot()
		{
			int num = 0;
			StoryFlowResolvedHandheldSlotFrame storyFlowResolvedHandheldSlotFrame = default;
			IList<StoryFlowResolvedHandheldSlotFrame> slots = default;
			int num9 = default;
			StoryFlowHandheldSlotState slotState = default;
			StoryFlowHandheldDebugSnapshot.SlotInfo[] array = default;
			int num7 = default;
			int num5 = default;
			int num3 = default;
			StoryFlowHandheldDebugSnapshot.SlotInfo[] array3 = default;
			StoryFlowHandheldDebugSnapshot.SlotInfo[] array5 = default;
			int num12 = default;
			int slotId2 = default;
			int hasHandheld = default;
			object instanceKeyText = default;
			int num11 = default;
			while (true)
			{
				StoryFlowHandheldDebugSnapshot.SlotInfo[] array2;
				int num2;
				int num4;
				int num6;
				string text;
				int num8;
				switch (num)
				{
				case 7:
				{
					storyFlowResolvedHandheldSlotFrame = slots[num9];
					slotState = storyFlowResolvedHandheldSlotFrame.slotState;
					StoryFlowHandheldDebugSnapshot.SlotInfo[] array4 = array;
					int num10 = num9;
					int slotId = storyFlowResolvedHandheldSlotFrame.slotId;
					bool flag = ((StoryFlowHandheldSlotState*)((nint)(&slotState)))->hasHandheld;
					if (!((StoryFlowHandheldSlotState*)((nint)(&slotState)))->hasHandheld)
					{
						num7 = (flag ? 1 : 0);
						num5 = slotId;
						num3 = num10;
						array3 = array4;
						num = 3;
					}
					else
					{
						num7 = (flag ? 1 : 0);
						num5 = slotId;
						num3 = num10;
						array3 = array4;
						num = 2;
					}
					break;
				}
				case 1:
					num = ((num9 >= array.Length) ? 6 : 7);
					break;
				case 2:
					array2 = array3;
					num2 = num3;
					num4 = num5;
					num6 = num7;
					text = slotState.instanceKey.ToString();
					goto IL_01aa;
				case 4:
					array5[num12] = new StoryFlowHandheldDebugSnapshot.SlotInfo(slotId2, (byte)hasHandheld != 0, (string)instanceKeyText, storyFlowResolvedHandheldSlotFrame.sourceKind, slotState.objectStateCount, ((StoryFlowHandheldHandOverrideConfig*)((nint)(&slotState.handOverride)))->hasOverride);
					num9 += 1;
					goto IL_0079;
				case 8:
					array = new StoryFlowHandheldDebugSnapshot.SlotInfo[num11];
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0079;
				default:
					slots = ((StoryFlowHandheldFrameResolver)(_frameResolver)).resolvedFrame.slots;
					if (slots != null)
					{
						num8 = slots.Count;
						goto IL_0174;
					}
					num = 5;
					break;
				case 5:
					num8 = 0;
					goto IL_0174;
				case 3:
					array2 = array3;
					num2 = num3;
					num4 = num5;
					num6 = num7;
					text = "<无>";
					goto IL_01aa;
				case 6:
					{
						return new StoryFlowHandheldDebugSnapshot((UnityEngine.Object)(_runtime) != (UnityEngine.Object)(null), ((StoryFlowDepartmentContextBase<StoryFlowHandheldSubmission, StoryFlowHandheldContext.StoredHandheldSubmission>)(this)).submissionCount, array);
					}
					IL_0174:
					num11 = num8;
					num = 8;
					break;
					IL_0079:
					num = 1;
					break;
					IL_01aa:
					instanceKeyText = text;
					hasHandheld = num6;
					slotId2 = num4;
					num12 = num2;
					array5 = array2;
					num = 4;
					break;
				}
			}
		}

		public void Destroy()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((StoryFlowDepartmentContextBase<StoryFlowHandheldSubmission, StoryFlowHandheldContext.StoredHandheldSubmission>)(this)).Clear();
					((StoryFlowHandheldFrameResolver)(_frameResolver)).Clear();
					((StoryFlowCommitVersionCheckpoint)(_commitCheckpoint)).Reset();
					if ((UnityEngine.Object)(_runtime) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((StoryFlowHandheldRuntime)(_runtime)).BindContext((StoryFlowHandheldContext)(null));
					_runtime = null;
					return;
				}
				num = 0;
			}
		}

		private void EnsureRuntime()
		{
			GameObject gameObject = default;
						goto __obf_state_91_default;
			__obf_state_91_default:
				if ((UnityEngine.Object)(_runtime) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_91_1;
			__obf_state_91_0:
				_runtime = ((GameObject)(gameObject)).AddComponent<StoryFlowHandheldRuntime>();
				goto IL_0022;
			__obf_state_91_3:
				_runtime = ((GameObject)(gameObject)).GetComponent<StoryFlowHandheldRuntime>();
				if ((UnityEngine.Object)(_runtime) == (UnityEngine.Object)(null))
				{
					goto __obf_state_91_0;
				}
				goto IL_0022;
			__obf_state_91_1:
				gameObject = ((IStoryFlowActorScope)(_ports)).actor;
				if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_91_3;
				}
				return;
			__obf_state_91_2:
				{
					((StoryFlowHandheldRuntime)(_runtime)).BindContext((StoryFlowHandheldContext)(this));
					return;
				}
			IL_0022:
				goto __obf_state_91_2;


		}

		protected unsafe override StoryFlowHandheldSubmission PrepareSubmission(StoryFlowHandheldSubmission submission)
		{
			int num = 3;
			ref StoryFlowHandheldSubmission reference4 = default;
			List<StoryFlowHandheldSlotState> list9 = default;
			IList<StoryFlowAnimationClipState> list8 = default;
			ref StoryFlowHandheldSubmission reference6 = default;
			List<StoryFlowHandheldSlotState> list11 = default;
			ref StoryFlowHandheldSubmission reference3 = default;
			List<StoryFlowHandheldSlotState> list5 = default;
			IList<StoryFlowAnimationClipState> list7 = default;
			ref StoryFlowHandheldSubmission reference = default;
			List<StoryFlowHandheldSlotState> list = default;
			IList<StoryFlowAnimationClipState> list2 = default;
			IList<StoryFlowAnimationClipState> list3 = default;
			while (true)
			{
				ref StoryFlowHandheldSubmission reference7;
				List<StoryFlowHandheldSlotState> list13;
				IList<StoryFlowAnimationClipState> list14;
				IList<StoryFlowAnimationClipState> list15;
				ref StoryFlowHandheldSubmission reference5;
				List<StoryFlowHandheldSlotState> list10;
				IList<StoryFlowAnimationClipState> list12;
				switch (num)
				{
				case 11:
					if (StoryFlowHandheldContext.IsListSafe<StoryFlowAnimationClipState>((IList<StoryFlowAnimationClipState>)(submission.handOverrideClipStates), (StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState>)(_overrideStatesPool)))
					{
						return submission;
					}
					goto IL_0166;
				case 5:
					if (((StoryFlowSubmissionBufferPool<StoryFlowHandheldSlotState>)(_slotStatesPool)).Owns((IList<StoryFlowHandheldSlotState>)(submission.slotStates)))
					{
						num = 10;
						break;
					}
					goto IL_0166;
				case 1:
					reference7 = ref reference4;
					list13 = list9;
					list14 = list8;
					list15 = StoryFlowAnimationStateUtility.CopyList((IList<StoryFlowAnimationClipState>)(submission.handOverrideClipStates));
					goto IL_01dc;
				case 7:
					reference5 = ref reference6;
					list10 = list11;
					list12 = StoryFlowAnimationStateUtility.CopyList((IList<StoryFlowAnimationClipState>)(submission.objectAnimationStates));
					goto IL_01aa;
				case 4:
					reference7 = ref reference4;
					list13 = list9;
					list14 = list8;
					list15 = submission.handOverrideClipStates;
					goto IL_01dc;
				default:
					if (submission.slotStates != null)
					{
						num = 6;
						break;
					}
					goto IL_0043;
				case 6:
					if (submission.slotStates.Count != 0)
					{
						num = 5;
						break;
					}
					goto IL_0043;
				case 9:
				{
					List<StoryFlowHandheldSlotState> list16 = new List<StoryFlowHandheldSlotState>(submission.slotStates);
					if (!StoryFlowHandheldContext.IsListSafe<StoryFlowAnimationClipState>((IList<StoryFlowAnimationClipState>)(submission.objectAnimationStates), (StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState>)(_objectStatesPool)))
					{
						list11 = list16;
						reference6 = ref submission;
						num = 7;
					}
					else
					{
						list11 = list16;
						reference6 = ref submission;
						num = 2;
					}
					break;
				}
				case 2:
					reference5 = ref reference6;
					list10 = list11;
					list12 = submission.objectAnimationStates;
					goto IL_01aa;
				case 10:
					if (StoryFlowHandheldContext.IsListSafe<StoryFlowAnimationClipState>((IList<StoryFlowAnimationClipState>)(submission.objectAnimationStates), (StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState>)(_objectStatesPool)))
					{
						num = 11;
						break;
					}
					goto IL_0166;
				case 0:
				{
					ref StoryFlowHandheldSubmission reference2 = ref reference3;
					List<StoryFlowHandheldSlotState> list4 = list5;
					IList<StoryFlowAnimationClipState> list6 = list7;
					if (!StoryFlowHandheldContext.IsListSafe<StoryFlowAnimationClipState>((IList<StoryFlowAnimationClipState>)(submission.handOverrideClipStates), (StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState>)(_overrideStatesPool)))
					{
						list8 = list6;
						list9 = list4;
						reference4 = ref reference2;
						num = 1;
					}
					else
					{
						list8 = list6;
						list9 = list4;
						reference4 = ref reference2;
						num = 4;
					}
					break;
				}
				case 8:
					{
						return ((StoryFlowHandheldSubmission*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->WithLists((IList<StoryFlowHandheldSlotState>)(list), (IList<StoryFlowAnimationClipState>)(list2), (IList<StoryFlowAnimationClipState>)(list3));
					}
					IL_01aa:
					list7 = list12;
					list5 = list10;
					reference3 = ref reference5;
					num = 0;
					break;
					IL_01dc:
					list3 = list15;
					list2 = list14;
					list = list13;
					reference = ref reference7;
					num = 8;
					break;
					IL_0166:
					num = 9;
					break;
					IL_0043:
					return submission;
				}
			}
		}

		private static bool IsListSafe<TState>(IList<TState> list, StoryFlowSubmissionBufferPool<TState> pool)
		{
			if (list != null && list.Count != 0)
			{
				return pool.Owns(list);
			}
			return (byte)(1) != 0;
		}

		protected unsafe override bool AreEquivalent(StoredHandheldSubmission previousSubmission, StoryFlowHandheldSubmission currentSubmission)
		{
			int num = 5;
			IList<StoryFlowHandheldSlotState> slotStates = default;
			IList<StoryFlowHandheldSlotState> slotStates2 = default;
			int num2 = default;
			StoryFlowHandheldSubmission submission = default;
			StoryFlowHandheldSubmission storyFlowHandheldSubmission = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					return slotStates == slotStates2;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01b8;
				case 4:
					num = ((slotStates.Count == slotStates2.Count) ? 0 : 6);
					break;
				case 3:
					if (submission.sourceKind == storyFlowHandheldSubmission.sourceKind)
					{
						num = 7;
						break;
					}
					goto IL_014c;
				case 12:
					num = ((num2 < slotStates.Count) ? 1 : 11);
					break;
				case 1:
				{
					StoryFlowHandheldSlotState storyFlowHandheldSlotState = slotStates[num2];
					StoryFlowHandheldSlotState storyFlowHandheldSlotState2 = slotStates2[num2];
					num = (StoryFlowHandheldContext.AreSlotStatesEquivalent(in *(StoryFlowHandheldSlotState*)((UIntPtr)(&storyFlowHandheldSlotState)), in *(StoryFlowHandheldSubmission*)((UIntPtr)(&submission)), in *(StoryFlowHandheldSlotState*)((UIntPtr)(&storyFlowHandheldSlotState2)), in *(StoryFlowHandheldSubmission*)((UIntPtr)(&storyFlowHandheldSubmission))) ? 2 : 13);
					break;
				}
				case 0:
					num2 = 0;
					goto IL_01b8;
				case 8:
					slotStates = submission.slotStates;
					slotStates2 = storyFlowHandheldSubmission.slotStates;
					num = ((slotStates != null && slotStates2 != null) ? 4 : 10);
					break;
				case 7:
					if (submission.transitionMode != storyFlowHandheldSubmission.transitionMode)
					{
						goto IL_014c;
					}
					num = 8;
					break;
				case 13:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				default:
					submission = previousSubmission.submission;
					storyFlowHandheldSubmission = currentSubmission;
					if (((StoryFlowFrameSourceId*)((nint)(&submission.sourceId)))->Equals((storyFlowHandheldSubmission.sourceId)))
					{
						num = 3;
						break;
					}
					goto IL_014c;
				case 11:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_01b8:
					num = 12;
					break;
					IL_014c:
					num = 9;
					break;
				}
			}
		}

		private unsafe static bool AreSlotStatesEquivalent(in StoryFlowHandheldSlotState previous, in StoryFlowHandheldSubmission previousSubmission, in StoryFlowHandheldSlotState current, in StoryFlowHandheldSubmission currentSubmission)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((!StoryFlowHandheldContext.AreHandOverrideConfigsEquivalent(in *(StoryFlowHandheldSlotState*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref previous)), in *(StoryFlowHandheldSubmission*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref previousSubmission)), in *(StoryFlowHandheldSlotState*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref current)), in *(StoryFlowHandheldSubmission*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref currentSubmission)))) ? 4 : 1);
					break;
				case 2:
					num = ((!((StoryFlowHandheldInstanceKey*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref previous.instanceKey)))->Equals((current.instanceKey))) ? 3 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				case 6:
					if (previous.isEmpty == current.isEmpty)
					{
						num = 2;
						break;
					}
					goto IL_00c9;
				default:
					if (previous.slotId == current.slotId)
					{
						num = 6;
						break;
					}
					goto IL_00c9;
				case 1:
					{
						return StoryFlowAnimationStateUtility.AreStateRangesEquivalent((IList<StoryFlowAnimationClipState>)(previousSubmission.objectAnimationStates), (previous.objectStateStart), (previous.objectStateCount), (IList<StoryFlowAnimationClipState>)(currentSubmission.objectAnimationStates), (current.objectStateStart), (current.objectStateCount), (((byte)(0))) != 0);
					}
					IL_00c9:
					num = 5;
					break;
				}
			}
		}

		private static bool AreHandOverrideConfigsEquivalent(in StoryFlowHandheldSlotState previous, in StoryFlowHandheldSubmission previousSubmission, in StoryFlowHandheldSlotState current, in StoryFlowHandheldSubmission currentSubmission)
		{
			int num = 2;
			StoryFlowHandheldHandOverrideConfig handOverride = default;
			StoryFlowHandheldHandOverrideConfig handOverride2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return StoryFlowAnimationStateUtility.AreStateRangesEquivalent((IList<StoryFlowAnimationClipState>)(previousSubmission.handOverrideClipStates), (handOverride.clipStateStart), (handOverride.clipStateCount), (IList<StoryFlowAnimationClipState>)(currentSubmission.handOverrideClipStates), (handOverride2.clipStateStart), (handOverride2.clipStateCount), (((byte)(0))) != 0);
				case 1:
					return (byte)(0) != 0;
				}
				handOverride = previous.handOverride;
				handOverride2 = current.handOverride;
				num = ((handOverride.targetHands != handOverride2.targetHands) ? 1 : 0);
			}
		}

		protected override StoredHandheldSubmission CreateStoredSubmission(object owner, StoryFlowHandheldSubmission submission, int submitOrder)
		{
			return new StoredHandheldSubmission(owner, submission, submitOrder);
		}
	}
}
