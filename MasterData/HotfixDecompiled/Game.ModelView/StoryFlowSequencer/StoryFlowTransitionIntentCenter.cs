namespace StoryFlowSequencer
{
	public static class StoryFlowTransitionIntentCenter
	{
		private struct CutsceneModeRequest
		{
			public int id;

			public StoryFlowTransitionTrigger trigger;

			public bool appliesToNewSlots;

			public int firstConsumedFrame;
		}

		private sealed class TrackInteractionSlot
		{
			public int trackInstanceId;

			public bool forceJumpPending;

			public bool jumpStartedForCurrentPress;

			public int lastConsumedRequestId;

			public int lastConsumedRequestFrame = -1;

			public StoryFlowTransitionResolution lastResolution;

			public bool hasLastResolution;

			public float lastResolvedRootTime;

			public StoryFlowTimelineGuiInteractionKind lastGuiInteractionKind;

			public bool lastForceJumpConsumed;

			public int resolveCountThisBatch;

			public int lastResolveBatchVersion = -1;
		}

		private sealed class CutsceneScopeState
		{
			public bool editorPreviewSessionActive;

			public bool hasPreviewAdvanceTarget;

			public float previewAdvanceTargetTime;

			public int trackedSlotCount;

			public int creationOrder;
		}

		private readonly struct TrackKey(int cutsceneScopeId, int trackInstanceId) : IEquatable<TrackKey>
		{
			public readonly int cutsceneScopeId = cutsceneScopeId;

			public readonly int trackInstanceId = trackInstanceId;

			public bool Equals(TrackKey other)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return trackInstanceId == other.trackInstanceId;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((cutsceneScopeId != other.cutsceneScopeId) ? 2 : 1);
				}
			}

			public unsafe override bool Equals(object obj)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((obj is TrackKey) ? 1 : 2);
						break;
					case 1:
					{
						TrackKey trackKey = (TrackKey)obj;
						return ((StoryFlowTransitionIntentCenter.TrackKey*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Equals((trackKey));
					}
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				}
			}

			public override int GetHashCode()
			{
				return HashCode.Combine(cutsceneScopeId, trackInstanceId);
			}
		}

		private static readonly List<int> _scopeIdBuffer = new List<int>();

		private static StoryFlowTransitionRequestDebugSnapshot _lastRequestSnapshot;

		private static StoryFlowTransitionScopeReleaseDebugSnapshot _lastScopeReleaseSnapshot;

		private static readonly Dictionary<int, CutsceneModeRequest> _scopeRequests = new Dictionary<int, CutsceneModeRequest>();

		private static int _nextRequestId = 1;

		private static readonly Dictionary<TrackKey, TrackInteractionSlot> _slots = new Dictionary<TrackKey, TrackInteractionSlot>();

		private static readonly Dictionary<int, CutsceneScopeState> _scopeStates = new Dictionary<int, CutsceneScopeState>();

		private static int _nextScopeStateCreationOrder = 1;

		public static int trackedSlotCount => _slots.Count;

		public static int lastDomainReloadDiscardedRequestCount => ExprUtility.Multiply((-1691519837), (0));

		public static StoryFlowTimelineGuiInteractionKind ResolveGuiInteractionKind()
		{
			return StoryFlowTimelinePlaybackPolicy.ResolveTimelineGuiInteractionKind();
		}

		public static StoryFlowTransitionResolution ResolveTransition(StoryFlowTransitionResolveRequest request)
		{
			int num = StoryFlowTransitionIntentCenter.ResolveCutsceneScopeId((Slate.IDirector)(request.root));
			TrackInteractionSlot trackInteractionSlot = StoryFlowTransitionIntentCenter.GetOrCreateSlot((num), (request.trackInstanceId));
			CutsceneScopeState cutsceneScopeState = StoryFlowTransitionIntentCenter.GetScopeStateOrNull((num));
			int num2 = StoryFlowTransitionIntentCenter.AdvanceResolveOrdinalThisBatch((num), (StoryFlowTransitionIntentCenter.TrackInteractionSlot)(trackInteractionSlot));
			StoryFlowTimelineGuiInteractionKind storyFlowTimelineGuiInteractionKind = StoryFlowTransitionIntentCenter.ResolveGuiInteractionKind();
			bool flag = StoryFlowTimelinePlaybackPolicy.IsScrubbing((StoryFlowTimelineGuiInteractionKind)((int)storyFlowTimelineGuiInteractionKind));
			bool flag2 = StoryFlowTransitionIntentCenter.ConsumeForceJump((StoryFlowTransitionIntentCenter.TrackInteractionSlot)(trackInteractionSlot));
			StoryFlowTransitionTrigger trigger = StoryFlowTransitionIntentCenter.ConsumeTrigger((request), (StoryFlowTransitionIntentCenter.TrackInteractionSlot)(trackInteractionSlot), (num), (StoryFlowTransitionIntentCenter.CutsceneScopeState)(cutsceneScopeState), (StoryFlowTimelineGuiInteractionKind)((int)storyFlowTimelineGuiInteractionKind), ((flag ? ((byte)1) : ((byte)0))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0, (num2));
			return new StoryFlowTransitionResolution(trigger, request.configuredTransitionDuration);
		}

		private static int AdvanceResolveOrdinalThisBatch(int cutsceneScopeId, TrackInteractionSlot slot)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (slot.resolveCountThisBatch > (1))
					{
						num = 0;
						break;
					}
					goto IL_008c;
				case 5:
					slot.lastResolveBatchVersion = num2;
					slot.resolveCountThisBatch = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0081;
				case 0:
					StoryFlowTransitionDebugger.ShouldLogWarn((cutsceneScopeId));
					goto IL_008c;
				case 2:
					slot.resolveCountThisBatch += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0081;
				default:
					num2 = StoryFlowDeferredEvaluationDispatcher.currentBatchVersion;
					num = ((slot.lastResolveBatchVersion == num2) ? 2 : 5);
					break;
				case 3:
					{
						return slot.resolveCountThisBatch;
					}
					IL_008c:
					num = 3;
					break;
					IL_0081:
					num = 4;
					break;
				}
			}
		}

		private unsafe static StoryFlowTransitionTrigger ConsumeTrigger(StoryFlowTransitionResolveRequest request, TrackInteractionSlot slot, int cutsceneScopeId, CutsceneScopeState scopeState, StoryFlowTimelineGuiInteractionKind guiInteractionKind, bool isScrubbing, bool forceJump, int resolveOrdinalThisBatch)
		{
			int num = 6;
			bool flag2 = default;
			StoryFlowTransitionTrigger result = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 10:
					num2 = 0;
					goto IL_01e9;
				case 7:
					flag2 = StoryFlowTimelinePlaybackPolicy.IsTimelinePressing((StoryFlowTimelineGuiInteractionKind)((int)guiInteractionKind));
					if (request.hasContentCoverage)
					{
						num = 2;
						break;
					}
					goto IL_013c;
				default:
					if (StoryFlowTransitionIntentCenter.TryConsumeModeRequest((StoryFlowTransitionIntentCenter.TrackInteractionSlot)(slot), (cutsceneScopeId), (resolveOrdinalThisBatch), out *(StoryFlowTransitionTrigger*)((UIntPtr)(&result))))
					{
						return result;
					}
					num = ((!isScrubbing) ? 7 : 5);
					break;
				case 11:
					num2 = ((((!(request.rootTime >= request.effectivePreviousTime)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_01e9;
				case 1:
					num = ((!(request.timeDelta > 240918158)) ? 10 : 11);
					break;
				case 8:
					StoryFlowTransitionIntentCenter.MarkJumpStartedForCurrentPress((StoryFlowTransitionIntentCenter.TrackInteractionSlot)(slot), ((flag2 ? ((byte)1) : ((byte)0))) != 0);
					return (StoryFlowTransitionTrigger)2;
				case 9:
					if (!request.hasSharedIdentityWithLastFrame)
					{
						return (StoryFlowTransitionTrigger)3;
					}
					goto IL_00fa;
				case 2:
				{
					StoryFlowTimelineJumpSignals storyFlowTimelineJumpSignals = new StoryFlowTimelineJumpSignals(isScrubbing, forceJump, flag2, slot.jumpStartedForCurrentPress);
					num = ((!StoryFlowTimelinePlaybackPolicy.IsTimelineJump((Slate.IDirector)(request.root), (request.rootTime), (request.effectivePreviousTime), (request.timeDelta), (storyFlowTimelineJumpSignals))) ? 0 : 8);
					break;
				}
				case 4:
				{
					bool flag = (byte)num3 != 0;
					if (request.hasContentCoverage & flag)
					{
						num = 9;
						break;
					}
					goto IL_00fa;
				}
				case 5:
					return (StoryFlowTransitionTrigger)ExprUtility.Xor((-2097817526), (-2097817525));
				case 0:
					if (StoryFlowTransitionIntentCenter.IsEditorSeek((request), (StoryFlowTransitionIntentCenter.CutsceneScopeState)(scopeState)))
					{
						return (StoryFlowTransitionTrigger)5;
					}
					goto IL_013c;
				case 3:
					{
						return (StoryFlowTransitionTrigger)ExprUtility.Multiply((-1691519837), (0));
					}
					IL_01e9:
					num3 = num2;
					num = 4;
					break;
					IL_00fa:
					num = 3;
					break;
					IL_013c:
					num = 1;
					break;
				}
			}
		}

		private static bool IsEditorSeek(StoryFlowTransitionResolveRequest request, CutsceneScopeState scopeState)
		{
			return (byte)(0) != 0;
		}

		private static bool IsRuntimeDriven(Slate.IDirector root)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((Slate.IDirector)(root)).isActive;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!Application.isPlaying || root == null) ? 2 : 0);
			}
		}

		public static void NotifyLeftMouseUp(Slate.IDirector root, int trackInstanceId, bool wasDragging)
		{
		}

		public static void NotifyLoopAreaWrapped(Slate.IDirector root, int trackInstanceId)
		{
		}

		public static void NotifyEditorPreviewSession(Slate.IDirector root)
		{
		}

		public static void NotifyEditorPreviewSessionEnded()
		{
		}

		public static void NotifyEditorPreviewAdvance(Slate.IDirector root, float resolvedNextTime)
		{
		}

		public static void NotifySnapRequestForTrackedScopes(StoryFlowTransitionTrigger trigger)
		{
		}

		public static void NotifySegmentHandoff(object cutsceneOwner)
		{
			StoryFlowTransitionIntentCenter.NotifyScopeRequest((cutsceneOwner), (StoryFlowTransitionTrigger)(7));
		}

		private static void NotifyScopeRequest(object cutsceneOwner, StoryFlowTransitionTrigger trigger)
		{
			int num = 2;
			object obj = default;
			Slate.IDirector director = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 3:
				{
					string text2 = (string)obj;
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow 段级过渡请求被忽略：cutsceneOwner 不是 IDirector，trigger "), (string)(trigger.ToString()), (string)("，实际类型 "), (string)(text2))), (UnityEngine.Object)(null));
					StoryFlowTransitionDebugger.ShouldLogWarn((0));
					return;
				}
				case 0:
					text = cutsceneOwner.GetType().Name;
					goto IL_00a4;
				default:
					director = cutsceneOwner as Slate.IDirector;
					if (director == null)
					{
						if (cutsceneOwner != null)
						{
							num = 0;
							break;
						}
						text = "null";
						goto IL_00a4;
					}
					num = 1;
					break;
				case 1:
					{
						int num2 = StoryFlowTransitionIntentCenter.ResolveCutsceneScopeId((Slate.IDirector)(director));
						StoryFlowTransitionDebugger.ShouldLogRequest((num2));
						StoryFlowTransitionIntentCenter.RaiseModeRequest((num2), (StoryFlowTransitionTrigger)((int)trigger), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_00a4:
					obj = text;
					num = 3;
					break;
				}
			}
		}

		public static void NotifySegmentContextSwitch(object cutsceneOwner)
		{
			StoryFlowTransitionIntentCenter.NotifyScopeRequest((cutsceneOwner), (StoryFlowTransitionTrigger)(8));
		}

		public static void NotifyRuntimeTimelineJump(object cutsceneOwner)
		{
			StoryFlowTransitionIntentCenter.NotifyScopeRequest((cutsceneOwner), (StoryFlowTransitionTrigger)(2));
		}

		public static void ResetSessionState()
		{
			_slots.Clear();
			_scopeStates.Clear();
			_scopeRequests.Clear();
			_scopeIdBuffer.Clear();
			_lastRequestSnapshot = default;
			_lastScopeReleaseSnapshot = default;
		}

		private static int ResolveCutsceneScopeId(Slate.IDirector root)
		{
			int num;
			if (root != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 2:
					return ((UnityEngine.Object)(((Slate.IDirector)(root)).context)).GetInstanceID();
				}
				if (!(UnityEngine.Object)(((Slate.IDirector)(root)).context) != (UnityEngine.Object)(null))
				{
					break;
				}
				num = 2;
			}
			goto IL_001c;
		}

		private static bool ConsumeForceJump(TrackInteractionSlot slot)
		{
			return (byte)(0) != 0;
		}

		private static void MarkJumpStartedForCurrentPress(TrackInteractionSlot slot, bool isTimelinePressing)
		{
		}

		public static bool TryGetLastResolution(Slate.IDirector root, int trackInstanceId, out StoryFlowTransitionResolution resolution, out float resolvedRootTime, out StoryFlowTimelineGuiInteractionKind guiInteractionKind, out bool forceJumpConsumed)
		{
			TrackInteractionSlot value = default;
						goto __obf_state_197_default;
			__obf_state_197_default:
				resolution = default;
				resolvedRootTime = 1913848805;
				guiInteractionKind = (StoryFlowTimelineGuiInteractionKind)ExprUtility.Multiply((-1691519837), (0));
				forceJumpConsumed = (byte)(0) != 0;
				if (_slots.TryGetValue(new TrackKey(StoryFlowTransitionIntentCenter.ResolveCutsceneScopeId((Slate.IDirector)(root)), trackInstanceId), out value))
				{
					goto __obf_state_197_1;
				}
				goto IL_007a;
			__obf_state_197_1:
				if (!value.hasLastResolution)
				{
					goto IL_007a;
				}
				goto __obf_state_197_2;
			__obf_state_197_3:
				return (byte)(0) != 0;
			__obf_state_197_2:
				{
					resolution = value.lastResolution;
					resolvedRootTime = value.lastResolvedRootTime;
					guiInteractionKind = value.lastGuiInteractionKind;
					forceJumpConsumed = value.lastForceJumpConsumed;
					return (byte)(1) != 0;
				}
			IL_007a:
				goto __obf_state_197_3;


		}

		public static void CollectDebugEntries(List<StoryFlowTransitionIntentDebugEntry> results)
		{
			if (results == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				results.Clear();
				Dictionary<TrackKey, TrackInteractionSlot>.Enumerator enumerator = _slots.GetEnumerator();
				try
				{
					KeyValuePair<TrackKey, TrackInteractionSlot> current = default;
					TrackInteractionSlot value = default;
					List<StoryFlowTransitionIntentDebugEntry> list7 = default;
					int num49 = default;
					int num51 = default;
					StoryFlowTransitionResolution storyFlowTransitionResolution6 = default;
					float num53 = default;
					int num55 = default;
					int num57 = default;
					int num59 = default;
					int num61 = default;
					int num63 = default;
					int num65 = default;
					int num67 = default;
					int num69 = default;
					int num46 = default;
					int num44 = default;
					int num42 = default;
					int num40 = default;
					int num38 = default;
					int num36 = default;
					int num34 = default;
					int num32 = default;
					int num30 = default;
					float num28 = default;
					StoryFlowTransitionResolution storyFlowTransitionResolution4 = default;
					int num26 = default;
					int num24 = default;
					List<StoryFlowTransitionIntentDebugEntry> list5 = default;
					List<StoryFlowTransitionIntentDebugEntry> list2 = default;
					int num3 = default;
					int num5 = default;
					StoryFlowTransitionResolution storyFlowTransitionResolution2 = default;
					float num7 = default;
					int num9 = default;
					int num11 = default;
					int num13 = default;
					int num15 = default;
					int num17 = default;
					int num19 = default;
					int num21 = default;
					CutsceneScopeState cutsceneScopeState = default;
					List<StoryFlowTransitionIntentDebugEntry> list3 = default;
					int cutsceneScopeId = default;
					int trackInstanceId = default;
					StoryFlowTransitionResolution resolution = default;
					float resolvedRootTime = default;
					int guiInteractionKind = default;
					int forceJumpConsumed = default;
					int forceJumpPending = default;
					int jumpStartedForCurrentPress = default;
					int pendingRequestId = default;
					int pendingRequestTrigger = default;
					int pendingRequestAppliesToNewSlots = default;
					int scopeStateCreationOrder = default;
					int lastConsumedRequestId = default;
					int resolveCountThisBatch = default;
					while (true)
					{
						int num = 4;
						while (true)
						{
							List<StoryFlowTransitionIntentDebugEntry> list4;
							int num23;
							int num25;
							StoryFlowTransitionResolution storyFlowTransitionResolution3;
							float num27;
							int num29;
							int num31;
							int num33;
							int num35;
							int num37;
							int num39;
							int num41;
							int num43;
							int num45;
							int num47;
							List<StoryFlowTransitionIntentDebugEntry> list;
							int num2;
							int num4;
							StoryFlowTransitionResolution storyFlowTransitionResolution;
							float num6;
							int num8;
							int num10;
							int num12;
							int num14;
							int num16;
							int num18;
							int num20;
							int num22;
							switch (num)
							{
							default:
								current = enumerator.Current;
								value = current.Value;
								if (value.hasLastResolution)
								{
									num = 1;
									continue;
								}
								break;
							case 8:
							{
								List<StoryFlowTransitionIntentDebugEntry> list6 = list7;
								int num48 = num49;
								int num50 = num51;
								StoryFlowTransitionResolution storyFlowTransitionResolution5 = storyFlowTransitionResolution6;
								float num52 = num53;
								int num54 = num55;
								int num56 = num57;
								int num58 = num59;
								int num60 = num61;
								int num62 = num63;
								int num64 = num65;
								int num66 = num67;
								int num68 = num69;
								int lastConsumedRequestId2 = value.lastConsumedRequestId;
								if (value.lastResolveBatchVersion != StoryFlowDeferredEvaluationDispatcher.currentBatchVersion)
								{
									num46 = lastConsumedRequestId2;
									num44 = num68;
									num42 = num66;
									num40 = num64;
									num38 = num62;
									num36 = num60;
									num34 = num58;
									num32 = num56;
									num30 = num54;
									num28 = num52;
									storyFlowTransitionResolution4 = storyFlowTransitionResolution5;
									num26 = num50;
									num24 = num48;
									list5 = list6;
									num = 2;
								}
								else
								{
									num46 = lastConsumedRequestId2;
									num44 = num68;
									num42 = num66;
									num40 = num64;
									num38 = num62;
									num36 = num60;
									num34 = num58;
									num32 = num56;
									num30 = num54;
									num28 = num52;
									storyFlowTransitionResolution4 = storyFlowTransitionResolution5;
									num26 = num50;
									num24 = num48;
									list5 = list6;
									num = 0;
								}
								continue;
							}
							case 2:
								list4 = list5;
								num23 = num24;
								num25 = num26;
								storyFlowTransitionResolution3 = storyFlowTransitionResolution4;
								num27 = num28;
								num29 = num30;
								num31 = num32;
								num33 = num34;
								num35 = num36;
								num37 = num38;
								num39 = num40;
								num41 = num42;
								num43 = num44;
								num45 = num46;
								num47 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_032c;
							case 7:
								list = list2;
								num2 = num3;
								num4 = num5;
								storyFlowTransitionResolution = storyFlowTransitionResolution2;
								num6 = num7;
								num8 = num9;
								num10 = num11;
								num12 = num13;
								num14 = num15;
								num16 = num17;
								num18 = num19;
								num20 = num21;
								num22 = cutsceneScopeState.creationOrder;
								goto IL_02b6;
							case 4:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 6;
								continue;
							case 1:
							{
								cutsceneScopeState = StoryFlowTransitionIntentCenter.GetScopeStateOrNull((current.Key.cutsceneScopeId));
								_scopeRequests.TryGetValue(current.Key.cutsceneScopeId, out var value2);
								int cutsceneScopeId2 = current.Key.cutsceneScopeId;
								int trackInstanceId2 = current.Key.trackInstanceId;
								StoryFlowTransitionResolution lastResolution = value.lastResolution;
								float lastResolvedRootTime = value.lastResolvedRootTime;
								StoryFlowTimelineGuiInteractionKind lastGuiInteractionKind = value.lastGuiInteractionKind;
								bool lastForceJumpConsumed = value.lastForceJumpConsumed;
								bool forceJumpPending2 = value.forceJumpPending;
								bool jumpStartedForCurrentPress2 = value.jumpStartedForCurrentPress;
								int id = value2.id;
								StoryFlowTransitionTrigger trigger = value2.trigger;
								bool appliesToNewSlots = value2.appliesToNewSlots;
								if (cutsceneScopeState == null)
								{
									num21 = (appliesToNewSlots ? 1 : 0);
									num19 = (int)trigger;
									num17 = id;
									num15 = (jumpStartedForCurrentPress2 ? 1 : 0);
									num13 = (forceJumpPending2 ? 1 : 0);
									num11 = (lastForceJumpConsumed ? 1 : 0);
									num9 = (int)lastGuiInteractionKind;
									num7 = lastResolvedRootTime;
									storyFlowTransitionResolution2 = lastResolution;
									num5 = trackInstanceId2;
									num3 = cutsceneScopeId2;
									list2 = results;
									num = 5;
								}
								else
								{
									num21 = (appliesToNewSlots ? 1 : 0);
									num19 = (int)trigger;
									num17 = id;
									num15 = (jumpStartedForCurrentPress2 ? 1 : 0);
									num13 = (forceJumpPending2 ? 1 : 0);
									num11 = (lastForceJumpConsumed ? 1 : 0);
									num9 = (int)lastGuiInteractionKind;
									num7 = lastResolvedRootTime;
									storyFlowTransitionResolution2 = lastResolution;
									num5 = trackInstanceId2;
									num3 = cutsceneScopeId2;
									list2 = results;
									num = 7;
								}
								continue;
							}
							case 0:
								list4 = list5;
								num23 = num24;
								num25 = num26;
								storyFlowTransitionResolution3 = storyFlowTransitionResolution4;
								num27 = num28;
								num29 = num30;
								num31 = num32;
								num33 = num34;
								num35 = num36;
								num37 = num38;
								num39 = num40;
								num41 = num42;
								num43 = num44;
								num45 = num46;
								num47 = value.resolveCountThisBatch;
								goto IL_032c;
							case 3:
								list3.Add(new StoryFlowTransitionIntentDebugEntry(cutsceneScopeId, trackInstanceId, resolution, resolvedRootTime, (StoryFlowTimelineGuiInteractionKind)guiInteractionKind, (byte)forceJumpConsumed != 0, (byte)forceJumpPending != 0, (byte)jumpStartedForCurrentPress != 0, pendingRequestId, (StoryFlowTransitionTrigger)pendingRequestTrigger, (byte)pendingRequestAppliesToNewSlots != 0, scopeStateCreationOrder, lastConsumedRequestId, resolveCountThisBatch, StoryFlowTransitionIntentCenter.IsEditorPreviewSessionActive((current.Key.cutsceneScopeId))));
								break;
							case 5:
								{
									list = list2;
									num2 = num3;
									num4 = num5;
									storyFlowTransitionResolution = storyFlowTransitionResolution2;
									num6 = num7;
									num8 = num9;
									num10 = num11;
									num12 = num13;
									num14 = num15;
									num16 = num17;
									num18 = num19;
									num20 = num21;
									num22 = 0;
									goto IL_02b6;
								}
								IL_032c:
								resolveCountThisBatch = num47;
								lastConsumedRequestId = num45;
								scopeStateCreationOrder = num43;
								pendingRequestAppliesToNewSlots = num41;
								pendingRequestTrigger = num39;
								pendingRequestId = num37;
								jumpStartedForCurrentPress = num35;
								forceJumpPending = num33;
								forceJumpConsumed = num31;
								guiInteractionKind = num29;
								resolvedRootTime = num27;
								resolution = storyFlowTransitionResolution3;
								trackInstanceId = num25;
								cutsceneScopeId = num23;
								list3 = list4;
								num = 3;
								continue;
								IL_02b6:
								num69 = num22;
								num67 = num20;
								num65 = num18;
								num63 = num16;
								num61 = num14;
								num59 = num12;
								num57 = num10;
								num55 = num8;
								num53 = num6;
								storyFlowTransitionResolution6 = storyFlowTransitionResolution;
								num51 = num4;
								num49 = num2;
								list7 = list;
								num = 8;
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

		public static StoryFlowTransitionRequestDebugSnapshot GetLastRequestDebugSnapshot()
		{
			return _lastRequestSnapshot;
		}

		public static StoryFlowTransitionScopeReleaseDebugSnapshot GetLastScopeReleaseDebugSnapshot()
		{
			return _lastScopeReleaseSnapshot;
		}

		internal static void RecordPendingRequestsBeforeAssemblyReload()
		{
		}

		private static bool IsEditorPreviewSessionActive(int cutsceneScopeId)
		{
			int num = 2;
			CutsceneScopeState cutsceneScopeState = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return cutsceneScopeState.editorPreviewSessionActive;
				case 1:
					return (byte)(0) != 0;
				}
				cutsceneScopeState = StoryFlowTransitionIntentCenter.GetScopeStateOrNull((cutsceneScopeId));
				num = ((cutsceneScopeState == null) ? 1 : 0);
			}
		}

		[Conditional("UNITY_EDITOR")]
		[Conditional("STORYFLOW_RUNTIME_DEBUG")]
		private static void RecordForDebug(TrackInteractionSlot slot, StoryFlowTransitionResolution resolution, float rootTime, StoryFlowTimelineGuiInteractionKind guiInteractionKind, bool forceJumpConsumed)
		{
			slot.lastResolution = resolution;
			slot.hasLastResolution = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			slot.lastResolvedRootTime = rootTime;
			slot.lastGuiInteractionKind = guiInteractionKind;
			slot.lastForceJumpConsumed = forceJumpConsumed;
		}

		[Conditional("UNITY_EDITOR")]
		[Conditional("STORYFLOW_RUNTIME_DEBUG")]
		private static void RecordRequestForDebug(StoryFlowTransitionTrigger trigger, int cutsceneScopeId, int requestId, bool appliesToNewSlots, string rejectReason)
		{
			int num = 1;
			int num3 = default;
			int num5 = default;
			CutsceneScopeState cutsceneScopeState = default;
			int trigger2 = default;
			int scopeId = default;
			int scopeStateCreationOrder = default;
			while (true)
			{
				int num2;
				int num4;
				int num6;
				switch (num)
				{
				case 2:
					num2 = num3;
					num4 = num5;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_006f;
				case 0:
					num2 = num3;
					num4 = num5;
					num6 = cutsceneScopeState.creationOrder;
					goto IL_006f;
				case 3:
					{
						_lastRequestSnapshot = new StoryFlowTransitionRequestDebugSnapshot((StoryFlowTransitionTrigger)trigger2, scopeId, scopeStateCreationOrder, requestId, appliesToNewSlots, rejectReason);
						return;
					}
					IL_006f:
					scopeStateCreationOrder = num6;
					scopeId = num4;
					trigger2 = num2;
					num = 3;
					continue;
				}
				cutsceneScopeState = StoryFlowTransitionIntentCenter.GetScopeStateOrNull((cutsceneScopeId));
				if (cutsceneScopeState == null)
				{
					num5 = cutsceneScopeId;
					num3 = (int)trigger;
					num = 2;
				}
				else
				{
					num5 = cutsceneScopeId;
					num3 = (int)trigger;
					num = 0;
				}
			}
		}

		[Conditional("UNITY_EDITOR")]
		[Conditional("STORYFLOW_RUNTIME_DEBUG")]
		private static void RecordScopeReleaseForDebug(int cutsceneScopeId, CutsceneScopeState scopeState, string releaseEntry, bool released)
		{
			_scopeRequests.TryGetValue(cutsceneScopeId, out var value);
			_lastScopeReleaseSnapshot = new StoryFlowTransitionScopeReleaseDebugSnapshot(cutsceneScopeId, scopeState.creationOrder, releaseEntry, released, scopeState.trackedSlotCount, value.id, value.trigger);
		}

		private static void RaiseModeRequest(int cutsceneScopeId, StoryFlowTransitionTrigger trigger, bool appliesToNewSlots)
		{
			int num = 2;
			CutsceneScopeState cutsceneScopeState = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 4;
					break;
				case 5:
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow 过渡方式请求的判定依据必须推导出 Snap 或 Blend，已忽略："), (string)(trigger.ToString()))), (UnityEngine.Object)(null));
					return;
				case 0:
					_ = cutsceneScopeState.trackedSlotCount;
					goto case 1;
				case 3:
				{
					CutsceneModeRequest cutsceneModeRequest = default;
					int nextRequestId = _nextRequestId;
					_nextRequestId = nextRequestId + (1);
					cutsceneModeRequest.id = nextRequestId;
					cutsceneModeRequest.trigger = trigger;
					cutsceneModeRequest.appliesToNewSlots = appliesToNewSlots;
					cutsceneModeRequest.firstConsumedFrame = -1;
					CutsceneModeRequest value = cutsceneModeRequest;
					_scopeRequests[cutsceneScopeId] = value;
					CutsceneScopeState cutsceneScopeState2 = StoryFlowTransitionIntentCenter.GetScopeStateOrNull((cutsceneScopeId));
					if (cutsceneScopeState2 == null)
					{
						cutsceneScopeState = cutsceneScopeState2;
						num = 1;
					}
					else
					{
						cutsceneScopeState = cutsceneScopeState2;
						num = 0;
					}
					break;
				}
				default:
					num = (((StoryFlowTransitionMode)((int)StoryFlowTransitionResolution.ResolveModeForTrigger((StoryFlowTransitionTrigger)((int)trigger)))).IsContinuous() ? 5 : 3);
					break;
				case 4:
					StoryFlowTransitionDebugger.ShouldLogRequest((cutsceneScopeId));
					return;
				}
			}
		}

		private static bool TryConsumeModeRequest(TrackInteractionSlot slot, int cutsceneScopeId, int resolveOrdinalThisBatch, out StoryFlowTransitionTrigger trigger)
		{
			int num = 6;
			CutsceneModeRequest value = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((slot.lastConsumedRequestId != value.id) ? 5 : 9);
					break;
				case 7:
					StoryFlowTransitionDebugger.ShouldLogRequest((cutsceneScopeId));
					goto IL_00ac;
				case 9:
					return (byte)(0) != 0;
				case 1:
					if (value.firstConsumedFrame != Time.frameCount)
					{
						num = 8;
						break;
					}
					goto IL_0193;
				case 10:
					return (byte)(0) != 0;
				case 2:
					if (value.firstConsumedFrame >= 0)
					{
						num = 1;
						break;
					}
					goto IL_0193;
				default:
					trigger = (StoryFlowTransitionTrigger)(0);
					num = (_scopeRequests.TryGetValue(cutsceneScopeId, out value) ? 2 : 10);
					break;
				case 8:
					StoryFlowTransitionDebugger.ShouldLogRequest((cutsceneScopeId));
					_scopeRequests.Remove(cutsceneScopeId);
					return (byte)(0) != 0;
				case 5:
					slot.lastConsumedRequestId = value.id;
					slot.lastConsumedRequestFrame = Time.frameCount;
					num = ((value.firstConsumedFrame < 0) ? 0 : 7);
					break;
				case 0:
					value.firstConsumedFrame = Time.frameCount;
					_scopeRequests[cutsceneScopeId] = value;
					if (!StoryFlowTransitionDebugger.ShouldLogRequest((cutsceneScopeId)))
					{
					}
					goto IL_00ac;
				case 3:
					{
						trigger = value.trigger;
						return (byte)(1) != 0;
					}
					IL_0193:
					num = 4;
					break;
					IL_00ac:
					num = 3;
					break;
				}
			}
		}

		public static void ReleaseTrack(Slate.IDirector root, int trackInstanceId)
		{
			int num = 0;
			int num2 = default;
			CutsceneScopeState value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!_scopeStates.TryGetValue(num2, out value))
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					value.trackedSlotCount -= 1;
					StoryFlowTransitionIntentCenter.TryReleaseScopeState((num2), (StoryFlowTransitionIntentCenter.CutsceneScopeState)(value), (string)("ReleaseTrack"));
					return;
				}
				num2 = StoryFlowTransitionIntentCenter.ResolveCutsceneScopeId((Slate.IDirector)(root));
				if (_slots.Remove(new TrackKey(num2, trackInstanceId)))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		public static void ReleaseCutsceneScope(object cutsceneOwner)
		{
			int num2 = default;
			CutsceneScopeState value = default;
			Slate.IDirector director = default;
						goto __obf_state_198_default;
			__obf_state_198_0:
				StoryFlowTransitionIntentCenter.TryReleaseScopeState((num2), (StoryFlowTransitionIntentCenter.CutsceneScopeState)(value), (string)("ReleaseCutsceneScope"));
				return;
			__obf_state_198_default:
				director = cutsceneOwner as Slate.IDirector;
				if (director == null)
				{
					return;
				}
				goto __obf_state_198_2;
			__obf_state_198_2:
				num2 = StoryFlowTransitionIntentCenter.ResolveCutsceneScopeId((Slate.IDirector)(director));
				_scopeRequests.Remove(num2);
				StoryFlowTransitionDebugger.ShouldLogHandoff((num2));
				if (_scopeStates.TryGetValue(num2, out value))
				{
					goto __obf_state_198_0;
				}
				return;


		}

		private static void TryReleaseScopeState(int cutsceneScopeId, CutsceneScopeState scopeState, string releaseEntry)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					num = ((scopeState.trackedSlotCount <= 0) ? 1 : 0);
					break;
				case 2:
					_scopeStates.Remove(cutsceneScopeId);
					return;
				case 0:
					num3 = 0;
					goto IL_0095;
				case 1:
					num3 = (((scopeState.editorPreviewSessionActive ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0095;
				case 4:
					{
						if (num2 != 0)
						{
							num = 2;
							break;
						}
						return;
					}
					IL_0095:
					num2 = num3;
					num = 4;
					break;
				}
			}
		}

		private static TrackInteractionSlot GetOrCreateSlot(int cutsceneScopeId, int trackInstanceId)
		{
			int num = 4;
			CutsceneScopeState cutsceneScopeState4 = default;
			TrackInteractionSlot trackInteractionSlot3 = default;
			CutsceneModeRequest value2 = default;
			TrackKey key = default;
			TrackInteractionSlot value = default;
			CutsceneScopeState cutsceneScopeState2 = default;
			TrackInteractionSlot trackInteractionSlot = default;
			int lastConsumedRequestId = default;
			while (true)
			{
				CutsceneScopeState cutsceneScopeState5;
				TrackInteractionSlot trackInteractionSlot4;
				int num2;
				CutsceneScopeState cutsceneScopeState3;
				TrackInteractionSlot trackInteractionSlot2;
				switch (num)
				{
				case 1:
					cutsceneScopeState5 = cutsceneScopeState4;
					trackInteractionSlot4 = trackInteractionSlot3;
					num2 = value2.id;
					goto IL_00da;
				default:
					key = new TrackKey(cutsceneScopeId, trackInstanceId);
					if (!_slots.TryGetValue(key, out value))
					{
						num = 3;
						break;
					}
					return value;
				case 0:
					cutsceneScopeState5 = cutsceneScopeState4;
					trackInteractionSlot4 = trackInteractionSlot3;
					num2 = 0;
					goto IL_00da;
				case 2:
					cutsceneScopeState3 = cutsceneScopeState4;
					trackInteractionSlot2 = trackInteractionSlot3;
					if (value2.appliesToNewSlots)
					{
						goto IL_00bc;
					}
					trackInteractionSlot3 = trackInteractionSlot2;
					cutsceneScopeState4 = cutsceneScopeState3;
					num = 1;
					break;
				case 3:
					value = new TrackInteractionSlot();
					value.trackInstanceId = trackInstanceId;
					cutsceneScopeState3 = StoryFlowTransitionIntentCenter.GetOrCreateScopeState((cutsceneScopeId));
					trackInteractionSlot2 = value;
					if (_scopeRequests.TryGetValue(cutsceneScopeId, out value2))
					{
						trackInteractionSlot3 = trackInteractionSlot2;
						cutsceneScopeState4 = cutsceneScopeState3;
						num = 2;
						break;
					}
					goto IL_00bc;
				case 5:
					{
						CutsceneScopeState cutsceneScopeState = cutsceneScopeState2;
						trackInteractionSlot.lastConsumedRequestId = lastConsumedRequestId;
						cutsceneScopeState.trackedSlotCount += ExprUtility.Xor((-2097817526), (-2097817525));
						_slots[key] = value;
						return value;
					}
					IL_00bc:
					trackInteractionSlot3 = trackInteractionSlot2;
					cutsceneScopeState4 = cutsceneScopeState3;
					num = 0;
					break;
					IL_00da:
					lastConsumedRequestId = num2;
					trackInteractionSlot = trackInteractionSlot4;
					cutsceneScopeState2 = cutsceneScopeState5;
					num = 5;
					break;
				}
			}
		}

		private static CutsceneScopeState GetOrCreateScopeState(int cutsceneScopeId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					if (_scopeStates.TryGetValue(cutsceneScopeId, out var cutsceneScopeState))
					{
						return cutsceneScopeState;
					}
					break;
				}
				case 0:
				{
					CutsceneScopeState cutsceneScopeState = new CutsceneScopeState();
					CutsceneScopeState cutsceneScopeState2 = cutsceneScopeState;
					int nextScopeStateCreationOrder = _nextScopeStateCreationOrder;
					_nextScopeStateCreationOrder = ExprUtility.Add((nextScopeStateCreationOrder), (1));
					cutsceneScopeState2.creationOrder = nextScopeStateCreationOrder;
					_scopeStates[cutsceneScopeId] = cutsceneScopeState;
					return cutsceneScopeState;
				}
				}
				num = 0;
			}
		}

		private static CutsceneScopeState GetScopeStateOrNull(int cutsceneScopeId)
		{
			switch (0)
			{
			default:
			{
				if (!_scopeStates.TryGetValue(cutsceneScopeId, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}
	}
}
