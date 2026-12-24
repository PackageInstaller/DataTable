namespace VGame.Function
{
	[FriendOf(typeof(StoryComponent))]
	[FriendOf(typeof(StoryComponent))]
	[FriendOf(typeof(StoryComponent))]
	[FriendOf(typeof(StoryComponent))]
	public static class StoryComponentSystem
	{
		private enum RelationTarget
		{
			None = -1,
			Any = 0,
			All = 2,
			Player = 3
		}

		[EntitySystem]
		public class VGame_Model_StoryComponent_bool_AwakeSystem : AwakeSystem<StoryComponent, bool>
		{
			protected override void Awake(StoryComponent self, bool a)
			{
				StoryComponentSystem.Awake((StoryComponent)(self), ((a ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		[EntitySystem]
		public class VGame_Model_StoryComponent_DestroySystem : DestroySystem<StoryComponent>
		{
			protected override void Destroy(StoryComponent self)
			{
				StoryComponentSystem.Destroy((StoryComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Model_StoryComponent_UpdateSystem : UpdateSystem<StoryComponent>
		{
			protected override void Update(StoryComponent self)
			{
				StoryComponentSystem.Update((StoryComponent)(self));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<BubbleDialogue, int> <>9__6_0;

			public static Predicate<BubbleDialogue> <>9__17_0;

			public static Predicate<BubbleDialogue> <>9__18_0;

			public static Predicate<BubbleDialogue> <>9__19_0;

			public static Predicate<BubbleDialogue> <>9__20_0;

			public static Predicate<BubbleDialogue> <>9__21_0;

			public static Predicate<BubbleDialogue> <>9__22_0;

			public static Predicate<BubbleDialogue> <>9__23_0;

			public static Predicate<BubbleDialogue> <>9__24_0;

			public static Predicate<BubbleDialogue> <>9__25_0;

			public static Predicate<BubbleDialogue> <>9__30_0;

			public static Predicate<BubbleDialogue> <>9__31_0;

			public static Predicate<BubbleDialogue> <>9__33_0;

			public static Func<CharacterTeamSlot, CharacterTeamSlot> <>9__62_0;

			public static Comparison<CStoryLogicParam> <>9__64_0;

			public static Func<CharacterTeamSlot, CharacterTeamSlot> <>9__69_0;

			public static Func<CStoryLoading, bool> <>9__135_0;

			public static Func<CStoryLoading, bool> <>9__137_0;

			public static Func<CStoryLoading, bool> <>9__138_0;

			public static Func<CStoryLoading, bool> <>9__143_1;

			public static Func<CStoryLoading, bool> <>9__143_2;

			public static Func<CStoryLoading, bool> <>9__143_3;

			public static Func<CStoryLoading, bool> <>9__143_4;

			public static Func<CStoryLoading, bool> <>9__143_5;

			public static Func<CStoryLoading, bool> <>9__143_6;

			public static Func<CStoryLoading, bool> <>9__145_0;

			public static Func<CharacterTeamSlot, CharacterTeamSlot> <>9__158_0;

			internal int <GetCharacterTriggerBubble>b__6_0(BubbleDialogue x)
			{
				return ((BubbleDialogue)(x)).Priority;
			}

			internal bool <OnBubbleFinish>b__17_0(BubbleDialogue x)
			{
				return ((BubbleDialogue)(x)).Condition == (Condition)(1);
			}

			internal bool <OnGlobalValueChange>b__18_0(BubbleDialogue x)
			{
				return ((BubbleDialogue)(x)).Condition == (Condition)2;
			}

			internal bool <OnCharacterRelationChange>b__19_0(BubbleDialogue x)
			{
				return ((BubbleDialogue)(x)).Condition == (Condition)3;
			}

			internal bool <OnCharacterRelationChange>b__20_0(BubbleDialogue x)
			{
				return ((BubbleDialogue)(x)).Condition == (Condition)3;
			}

			internal bool <OnCharacterPressureChange>b__21_0(BubbleDialogue x)
			{
				return ((BubbleDialogue)(x)).Condition == (Condition)ExprUtility.Add((2018297415), (-2018297411));
			}

			internal bool <OnCharacterStateChange>b__22_0(BubbleDialogue x)
			{
				return ((BubbleDialogue)(x)).Condition == (Condition)5;
			}

			internal bool <OnPanelClose>b__23_0(BubbleDialogue x)
			{
				return ((BubbleDialogue)(x)).Condition == (Condition)7;
			}

			internal bool <OnBattleFinishEvt>b__24_0(BubbleDialogue x)
			{
				return ((BubbleDialogue)(x)).Condition == (Condition)6;
			}

			internal bool <OnOrderScheduleEvt>b__25_0(BubbleDialogue x)
			{
				return ((BubbleDialogue)(x)).Condition == (Condition)8;
			}

			internal bool <CheckStoryEndBubble>b__30_0(BubbleDialogue x)
			{
				return ((BubbleDialogue)(x)).Condition == (Condition)9;
			}

			internal bool <OnInvokeDateBubbleEvt>b__31_0(BubbleDialogue x)
			{
				return ((BubbleDialogue)(x)).Condition == (Condition)(10);
			}

			internal bool <CheckGuideSuccessBubble>b__33_0(BubbleDialogue x)
			{
				return ((BubbleDialogue)(x)).Condition == (Condition)ExprUtility.Multiply((-1698596379), (-1555418321));
			}

			internal CharacterTeamSlot <LoadAndStartStoryLogic>b__62_0(CharacterTeamSlot item)
			{
				return (CharacterTeamSlot)((CharacterTeamSlot)(item)).Clone();
			}

			internal int <GetStoryListFormLogicId>b__64_0(CStoryLogicParam a, CStoryLogicParam b)
			{
				return ((CStoryLogicParam)(b)).Priority.CompareTo(((CStoryLogicParam)(a)).Priority);
			}

			internal CharacterTeamSlot <LoadAndStartStoryList_TEST>b__69_0(CharacterTeamSlot item)
			{
				return (CharacterTeamSlot)((CharacterTeamSlot)(item)).Clone();
			}

			internal bool <TriggerSwitchStoryLoading>b__135_0(CStoryLoading r)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return StoryComponentSystem.CheckLoadLevelInterrupt((CStoryLoading)(r));
					case 2:
						return (byte)(1) != 0;
					}
					num = (StoryComponentSystem.CheckPreLevelInterrupt((CStoryLoading)(r)) ? 2 : 1);
				}
			}

			internal bool <GetSwitchStoryLoading>b__137_0(CStoryLoading r)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return StoryComponentSystem.CheckLoadLevelInterrupt((CStoryLoading)(r));
					case 2:
						return (byte)(1) != 0;
					}
					num = ((!StoryComponentSystem.CheckPreLevelInterrupt((CStoryLoading)(r))) ? 1 : 2);
				}
			}

			internal bool <TriggerSwitchStorySceneLoading>b__138_0(CStoryLoading r)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return StoryComponentSystem.CheckLoadLevelInterrupt((CStoryLoading)(r));
					case 0:
						return (byte)(1) != 0;
					}
					num = ((!StoryComponentSystem.CheckPreLevelInterrupt((CStoryLoading)(r))) ? 2 : 0);
				}
			}

			internal bool <CommonFilter>b__143_1(CStoryLoading r)
			{
				return ((CStoryLoading)(r)).PreCusceneID != null;
			}

			internal bool <CommonFilter>b__143_2(CStoryLoading r)
			{
				return ((CStoryLoading)(r)).LoadCusceneID != null;
			}

			internal bool <CommonFilter>b__143_3(CStoryLoading r)
			{
				return ((CStoryLoading)(r)).PreLevelID != null;
			}

			internal bool <CommonFilter>b__143_4(CStoryLoading r)
			{
				return ((CStoryLoading)(r)).LoadLevelID != null;
			}

			internal bool <CommonFilter>b__143_5(CStoryLoading r)
			{
				return (uint)((CStoryLoading)(r)).PreGameSceneID > (uint)ExprUtility.Multiply((-1691519837), (0));
			}

			internal bool <CommonFilter>b__143_6(CStoryLoading r)
			{
				return (uint)((CStoryLoading)(r)).LoadGameSceneID > (uint)(0);
			}

			internal bool <GetStorySceneValidList>b__145_0(CStoryLoading r)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((CStoryLoading)(r)).LoadGameSceneID == ExprUtility.Multiply((-1691519837), (0));
					case 2:
						return (byte)(0) != 0;
					}
					num = ((((CStoryLoading)(r)).PreGameSceneID == 0) ? 0 : 2);
				}
			}

			internal CharacterTeamSlot <PlayStoryList>b__158_0(CharacterTeamSlot item)
			{
				return (CharacterTeamSlot)((CharacterTeamSlot)(item)).Clone();
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass107_0
		{
			public int teamCharacterID;

			internal bool <SetCharacterSlots>b__0(CCharacter c)
			{
				return ((CUnit)(c)).Id == teamCharacterID;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass127_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<GM_PlayStory>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass127_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass127_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 0 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
							{
								CultivationStoryPlayerBase.GMInterrupted = (((byte)(1))) != 0;
								EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
								Scene scene2 = obj.clientScene;
								Evt_DisposeAllLogicStories evt_DisposeAllLogicStories = new Evt_DisposeAllLogicStories
								{
									DisposeMode = (EStoryDisposeMode)2
								};
								TraceRt.ViewEnter((510012947));
								ETTask eTTask2 = ((EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (evt_DisposeAllLogicStories));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_00eb;
							}
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00eb;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									EventSystem eventSystem = Singleton<EventSystem>.Instance;
									Scene scene = obj.clientScene;
									TraceRt.ViewEnter((217878546));
									((EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
									TraceRt.ViewExit();
									break;
								}
								IL_00eb:
								num2 = 2;
								continue;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						<>1__state = -2;
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
						return;
					}
					switch (0)
					{
					}
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				[DebuggerHidden]
				private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			public bool isCultivationEntered;

			public Scene clientScene;

			internal void <GM_PlayStory>b__1(LogicFinishInfo _)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Scene scene2 = clientScene;
						int num2 = 2;
						TraceRt.ViewEnter((163344675));
						ETTask eTTask2 = SystemDomainChangeHelper.GotoDomainAsync((Scene)(scene2), (ESystemDomainType)(num2), (string)(""), (default));
						TraceRt.ViewExit();
						((ETTask)(eTTask2)).Coroutine();
						return;
					}
					default:
						num = ((!isCultivationEntered) ? 0 : 1);
						break;
					case 0:
					{
						Scene scene = clientScene;
						TraceRt.ViewEnter((520708406));
						ETTask eTTask = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(scene), (string)(""));
						TraceRt.ViewExit();
						((ETTask)(eTTask)).Coroutine();
						return;
					}
					}
				}
			}

			[AsyncStateMachine(typeof(<<GM_PlayStory>b__0>d))]
			internal unsafe ETTask <GM_PlayStory>b__0()
			{
				<<GM_PlayStory>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<>c__DisplayClass127_0.<<GM_PlayStory>b__0>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass158_0
		{
			public LogicStartArgs args;

			public string branchId;

			public StoryComponent self;

			public Dictionary<int, StoryFinishInfo> allStoryLs;

			public List<PlayStoryData> storyIdList;

			public Action<StoryFinishInfo> <>9__3;

			internal void <PlayStoryList>b__3(StoryFinishInfo finishInfo)
			{
				int num = 0;
				string text = default;
				Action<LogicFinishInfo> action = default;
				while (true)
				{
					switch (num)
					{
					case 4:
					{
						text = ZString.Format((string)("{0}_{1}"), (finishInfo.StoryId), (finishInfo.BranchId));
						Action<LogicFinishInfo> onAllCmdNodesFinish = args.OnAllCmdNodesFinish;
						if (onAllCmdNodesFinish == null)
						{
							action = onAllCmdNodesFinish;
							num = 3;
						}
						else
						{
							action = onAllCmdNodesFinish;
							num = 1;
						}
						break;
					}
					case 1:
						action(new LogicFinishInfo(args.LogicID, allStoryLs, text));
						goto case 3;
					default:
						allStoryLs[finishInfo.StoryId] = finishInfo;
						if (allStoryLs.Count == storyIdList.Count)
						{
							num = 4;
							break;
						}
						return;
					case 2:
						Log.Info((string)(ZString.Format((string)("[Cultivation][Story] 养成系统剧情 {0} 带功能的节点完成"), (args.LogicID))));
						Log.Info((string)(ZString.Format((string)("[Cultivation][Story] cmdNodeFinishArgs:{0}"), (string)(finishInfo.ToString()))));
						return;
					case 3:
						num = 2;
						break;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass158_1
		{
			public bool signaled;

			public bool finishedNaturally;

			public ETTask tcs;

			public <>c__DisplayClass158_0 CS$<>8__locals1;

			internal void <PlayStoryList>b__1(StoryFinishInfo storyFinishInfo)
			{
				int num = 3;
				Action<StoryFinishInfo> action = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = 0;
						break;
					case 0:
						if (!signaled)
						{
							num = 7;
							break;
						}
						goto IL_003e;
					case 7:
						signaled = (byte)(1) != 0;
						finishedNaturally = (byte)(1) != 0;
						goto IL_003e;
					case 5:
						action(storyFinishInfo);
						goto case 2;
					default:
					{
						Action<StoryFinishInfo> onStoryFinish = CS$<>8__locals1.args.OnStoryFinish;
						if (onStoryFinish == null)
						{
							action = onStoryFinish;
							num = 2;
						}
						else
						{
							action = onStoryFinish;
							num = 5;
						}
						break;
					}
					case 4:
						CS$<>8__locals1.branchId = ZString.Format((string)("{0}_{1}"), (storyFinishInfo.StoryId), (storyFinishInfo.BranchId));
						goto IL_002e;
					case 6:
						if (storyFinishInfo.BranchId != 0)
						{
							num = 4;
							break;
						}
						goto IL_002e;
					case 1:
						{
							((StoryComponent)(CS$<>8__locals1.self)).DisposeStory((storyFinishInfo.StoryId));
							((ETTask)(tcs)).SetResult();
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(CS$<>8__locals1.self)).ClientScene();
							Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
							{
								Type = (EGuideTriggerType)ExprUtility.Xor((-2097817526), (-2097817525)),
								Args = GuideTriggerArgs.ForStoryFinished((storyFinishInfo.StoryId))
							};
							TraceRt.ViewEnter((520732489));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_NewbieGuideTrigger));
							TraceRt.ViewExit();
							return;
						}
						IL_002e:
						num = 1;
						break;
						IL_003e:
						num = 6;
						break;
					}
				}
			}

			internal void <PlayStoryList>b__2()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						signaled = (byte)(1) != 0;
						finishedNaturally = (byte)(0) != 0;
						((ETTask)(tcs)).SetResult();
						return;
					}
					if (!signaled)
					{
						num = 0;
						continue;
					}
					return;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass17_0
		{
			public int bubbleId;

			internal bool <OnBubbleFinish>b__1(BubbleDialogue x)
			{
				return Convert.ToInt32(((BubbleDialogue)(x)).ConditionParam) == bubbleId;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass18_0
		{
			public Evt_GlobalValueChange obj;

			internal bool <OnGlobalValueChange>b__1(BubbleDialogue x)
			{
				int num = 3;
				int num2 = default;
				string[] array = default;
				int num3 = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						num2 = Convert.ToInt32(array[1]);
						num3 = Convert.ToInt32(array[1]);
						goto IL_005a;
					case 8:
					{
						Enum.TryParse<GlobalStoryFieldType>(array[0], out var result);
						num = ((obj.Key == result) ? 10 : 1);
						break;
					}
					case 7:
						return (byte)(0) != 0;
					case 0:
						if (array.Length == 3)
						{
							num = 5;
							break;
						}
						goto IL_005a;
					default:
						array = ((BubbleDialogue)(x)).ConditionParam.Split((char)(44), (StringSplitOptions)(0));
						num = ((array.Length >= 2) ? 8 : 7);
						break;
					case 1:
						return (byte)(0) != 0;
					case 5:
						num2 = Convert.ToInt32(array[1]);
						num3 = Convert.ToInt32(array[2]);
						goto IL_005a;
					case 9:
						num = ((obj.Value < num2) ? 6 : 2);
						break;
					case 2:
						return ((obj.Value > num3) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					case 10:
						num2 = 0;
						num3 = 0;
						num = ((array.Length == 2) ? 4 : 0);
						break;
					case 6:
						{
							return (byte)(0) != 0;
						}
						IL_005a:
						num = 9;
						break;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass20_0
		{
			public CultivationScriptComponent scriptComp;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass23_0
		{
			public string panelName;

			internal bool <OnPanelClose>b__1(BubbleDialogue x)
			{
				return ((BubbleDialogue)(x)).ConditionParam == panelName;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass24_0
		{
			public Evt_BattleFinish obj;

			internal bool <OnBattleFinishEvt>b__1(BubbleDialogue x)
			{
				int num = 3;
				bool flag = default;
				string[] array = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (byte)(0) != 0;
					default:
						num = ((((BubbleDialogue)(x)).Condition != (Condition)6) ? 4 : 7);
						break;
					case 0:
						flag = (obj.IsWin ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
						goto IL_0052;
					case 7:
						array = ((BubbleDialogue)(x)).ConditionParam.Split((char)(44), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
						num = ((array.Length == 2) ? 2 : 1);
						break;
					case 2:
					{
						num2 = Convert.ToInt32(array[ExprUtility.Multiply((-1691519837), (0))]);
						int num3 = Convert.ToInt32(array[1]);
						flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						switch (num3)
						{
						case 1:
							num = 6;
							goto end_IL_0009;
						case 2:
							num = 0;
							goto end_IL_0009;
						case 0:
							num = 5;
							goto end_IL_0009;
						}
						goto IL_0052;
					}
					case 4:
						return (byte)(0) != 0;
					case 5:
						flag = (byte)(1) != 0;
						goto IL_0052;
					case 6:
						flag = obj.IsWin;
						goto IL_0052;
					case 8:
						{
							return (num2 == obj.BattleId) & flag;
						}
						IL_0052:
						num = 8;
						break;
						end_IL_0009:
						break;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass30_0
		{
			public int pIdType;

			public int pIdVal;

			internal bool <CheckStoryEndBubble>b__1(BubbleDialogue x)
			{
				int num = 2;
				string[] array = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						int num3 = Convert.ToInt32(array[0]);
						num2 = Convert.ToInt32(array[1]);
						num = ((num3 == pIdType) ? 0 : 4);
						break;
					}
					default:
						array = ((BubbleDialogue)(x)).ConditionParam.Split((char)(44), (StringSplitOptions)(0));
						num = ((array.Length != 2) ? 3 : 1);
						break;
					case 3:
						return (byte)(0) != 0;
					case 0:
						return num2 == pIdVal;
					case 4:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass31_0
		{
			public Evt_InvokeDateBubble obj;

			internal bool <OnInvokeDateBubbleEvt>b__1(BubbleDialogue x)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (byte)(0) != 0;
					case 2:
						return Convert.ToInt32(((BubbleDialogue)(x)).ConditionParam) == obj.StoryId;
					}
					num = ((!string.IsNullOrEmpty(((BubbleDialogue)(x)).ConditionParam)) ? 2 : 0);
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass33_0
		{
			public int pIdVal;

			internal bool <CheckGuideSuccessBubble>b__1(BubbleDialogue x)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 2:
						return Convert.ToInt32(((BubbleDialogue)(x)).ConditionParam) == pIdVal;
					}
					num = ((!string.IsNullOrEmpty(((BubbleDialogue)(x)).ConditionParam)) ? 2 : 1);
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass58_0
		{
			public LogicStartArgs args;

			public StoryComponent self;

			public int storyId;

			internal void <LoadAndStartStory_TEST>b__0(StoryFinishInfo storyFinishInfo)
			{
				int num = 4;
				Action<LogicFinishInfo> action = default;
				string branchId = default;
				Action<StoryFinishInfo> action2 = default;
				while (true)
				{
					switch (num)
					{
					case 5:
						action(new LogicFinishInfo(args.LogicID, null, branchId));
						goto case 3;
					default:
					{
						Action<StoryFinishInfo> onStoryFinish = args.OnStoryFinish;
						if (onStoryFinish == null)
						{
							action2 = onStoryFinish;
							num = 2;
						}
						else
						{
							action2 = onStoryFinish;
							num = 1;
						}
						break;
					}
					case 1:
						action2(storyFinishInfo);
						goto case 2;
					case 3:
						num = 0;
						break;
					case 2:
						num = 6;
						break;
					case 6:
					{
						branchId = ZString.Format((string)("{0}_{1}"), (storyFinishInfo.StoryId), (storyFinishInfo.BranchId));
						Action<LogicFinishInfo> onStoryLogicFinish = args.OnStoryLogicFinish;
						if (onStoryLogicFinish == null)
						{
							action = onStoryLogicFinish;
							num = 3;
						}
						else
						{
							action = onStoryLogicFinish;
							num = 5;
						}
						break;
					}
					case 0:
						((StoryComponent)(self)).DisposeStory((storyId));
						return;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass61_0
		{
			public StoryComponent self;

			public Story story;

			internal ETTask <InitializeStoryPlayback>b__0(StoryFinishInfo finishInfo)
			{
				return StoryComponentSystem.SaveStoryDetailToServer((StoryComponent)(self), (Story)(story), (StoryFinishInfo)(finishInfo));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass62_0
		{
			public LogicStartArgs args;

			public string branchId;

			public StoryComponent self;

			public Dictionary<int, StoryFinishInfo> allStoryLs;

			public List<CStoryLogicParam> storyLogicCfgs;

			public Action<StoryFinishInfo> <>9__3;

			internal void <LoadAndStartStoryLogic>b__3(StoryFinishInfo finishInfo)
			{
				int num = 2;
				Action<LogicFinishInfo> action = default;
				string text = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						action(new LogicFinishInfo(args.LogicID, allStoryLs, text));
						goto case 1;
					default:
						allStoryLs[finishInfo.StoryId] = finishInfo;
						if (allStoryLs.Count == storyLogicCfgs.Count)
						{
							num = 4;
							break;
						}
						return;
					case 1:
						num = 3;
						break;
					case 3:
						Log.Info((string)(ZString.Format((string)("[Cultivation][Story] 养成系统剧情 {0} 带功能的节点完成"), (args.LogicID))));
						Log.Info((string)(ZString.Format((string)("[Cultivation][Story] cmdNodeFinishArgs:{0}"), (string)(finishInfo.ToString()))));
						return;
					case 4:
					{
						text = ZString.Format((string)("{0}_{1}"), (finishInfo.StoryId), (finishInfo.BranchId));
						Action<LogicFinishInfo> onAllCmdNodesFinish = args.OnAllCmdNodesFinish;
						if (onAllCmdNodesFinish == null)
						{
							action = onAllCmdNodesFinish;
							num = 1;
						}
						else
						{
							action = onAllCmdNodesFinish;
							num = 0;
						}
						break;
					}
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass62_1
		{
			public bool signaled;

			public bool finishedNaturally;

			public ETTask tcs;

			public <>c__DisplayClass62_0 CS$<>8__locals1;

			internal void <LoadAndStartStoryLogic>b__1(StoryFinishInfo storyFinishInfo)
			{
				int num = 2;
				Action<StoryFinishInfo> action = default;
				while (true)
				{
					switch (num)
					{
					case 6:
						signaled = (byte)(1) != 0;
						finishedNaturally = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						goto IL_008e;
					case 3:
						num = 0;
						continue;
					case 0:
						if (!signaled)
						{
							num = 6;
							continue;
						}
						goto IL_008e;
					case 1:
						action(storyFinishInfo);
						goto case 3;
					case 7:
						if (storyFinishInfo.BranchId != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00a2;
					case 4:
						CS$<>8__locals1.branchId = ZString.Format((string)("{0}_{1}"), (storyFinishInfo.StoryId), (storyFinishInfo.BranchId));
						goto IL_00a2;
					case 5:
						{
							((StoryComponent)(CS$<>8__locals1.self)).DisposeStory((storyFinishInfo.StoryId));
							((ETTask)(tcs)).SetResult();
							return;
						}
						IL_008e:
						num = 7;
						continue;
						IL_00a2:
						num = 5;
						continue;
					}
					Action<StoryFinishInfo> onStoryFinish = CS$<>8__locals1.args.OnStoryFinish;
					if (onStoryFinish == null)
					{
						action = onStoryFinish;
						num = 3;
					}
					else
					{
						action = onStoryFinish;
						num = 1;
					}
				}
			}

			internal void <LoadAndStartStoryLogic>b__2()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!signaled)
						{
							break;
						}
						return;
					case 1:
						signaled = (byte)(1) != 0;
						finishedNaturally = (byte)(0) != 0;
						((ETTask)(tcs)).SetResult();
						return;
					}
					num = 1;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass69_0
		{
			public ETTask tcs;

			internal void <LoadAndStartStoryList_TEST>b__1(StoryFinishInfo storyFinishInfo)
			{
				((ETTask)(tcs)).SetResult();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CheckHasLoadingExecute>d__119 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public StoryComponent self;

			public int nodeID;

			private List<CMiniStoryLoading>.Enumerator <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2;
					if (num != 0)
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (self.CurrentNodeID.HasValue)
								{
									num2 = 2;
									continue;
								}
								goto IL_004e;
							case 1:
								break;
							case 2:
								self.PreviousNodeID = self.CurrentNodeID;
								goto IL_004e;
							case 3:
								goto IL_00cc;
								IL_004e:
								num2 = 3;
								continue;
							}
							break;
							IL_00cc:
							self.CurrentNodeID = nodeID;
							if (self.PreviousNodeID.HasValue)
							{
								num2 = 1;
								continue;
							}
							goto IL_03f3;
						}
						<>7__wrap1 = ((TBMiniStoryLoading)(((Tables)(CfgManager.tables)).TBMiniStoryLoading)).DataList.GetEnumerator();
					}
					try
					{
						if (num == 0)
						{
							num2 = 0;
							goto IL_0106;
						}
						goto IL_0247;
						IL_0106:
						CMiniStoryLoading current = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								current = <>7__wrap1.Current;
								if (((CMiniStoryLoading)(current)).PreLoadingId == 0)
								{
									num2 = 1;
									continue;
								}
								goto IL_0376;
							case 6:
								if (<>7__wrap1.MoveNext())
								{
									num2 = 5;
									continue;
								}
								goto IL_03ea;
							case 3:
							{
								EventSystem eventSystem = Singleton<EventSystem>.Instance;
								Scene scene = ((Entity)(self)).ClientScene();
								Evt_ShowLoading evt_ShowLoading = new Evt_ShowLoading
								{
									UIPath = ((CMiniStoryLoading)(current)).UIPath
								};
								TraceRt.ViewEnter((462610162));
								ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowLoading));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 9;
									continue;
								}
								goto IL_0173;
							}
							case 8:
							{
								int num3 = ((CMiniStoryLoading)(current)).LoadingID;
								int? currentNodeID = self.CurrentNodeID;
								if (ExprUtility.And(((num3 == currentNodeID.GetValueOrDefault()) ? 1 : 0), (currentNodeID.HasValue ? 1 : 0)) == 0)
								{
									break;
								}
								goto IL_02a4;
							}
							case 7:
								if (((CMiniStoryLoading)(current)).PreLoadingId == self.PreviousNodeID)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								if (((CMiniStoryLoading)(current)).LoadingID != 0)
								{
									num2 = 8;
									continue;
								}
								goto IL_02a4;
							case 4:
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								goto end_IL_0106;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0173;
							case 9:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								{
									if (((CMiniStoryLoading)(current)).LoadingID == self.CurrentNodeID)
									{
										goto IL_02a4;
									}
									goto IL_0376;
								}
								IL_0376:
								num2 = 7;
								continue;
								IL_02a4:
								num2 = 3;
								continue;
								IL_0173:
								num2 = 4;
								continue;
							}
							goto IL_0247;
							continue;
							end_IL_0106:
							break;
						}
						goto end_IL_00fa;
						IL_0247:
						num2 = 6;
						goto IL_0106;
						end_IL_00fa:;
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
					goto end_IL_0024;
					IL_03ea:
					num2 = 0;
					goto IL_03d9;
					IL_03f3:
					num2 = 1;
					goto IL_03d9;
					IL_03d9:
					switch (num2)
					{
					default:
						<>7__wrap1 = default;
						break;
					case 1:
						flag = (byte)(0) != 0;
						goto end_IL_0024;
					}
					goto IL_03f3;
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GMCollectStoryNodeIndices>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<List<int>> <>t__builder;

			public StoryComponent self;

			public int storyId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				List<int> list;
				try
				{
					int num2 = ((num == 0) ? 5 : 3);
					ETTask<StoryInfo> eTTask = default;
					StoryInfo storyInfo = default;
					HashSet<int> hashSet = default;
					object obj3 = default;
					TriggerGroupInfo current = default;
					TriggerGraph current2 = default;
					object obj = default;
					INodeIndex nodeIndex = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							string text = ((StoryComponent)(self)).GetStoryGraphPath((storyId));
							eTTask = ((ETTask<StoryInfo>)(StoryComponentSystem.LoadStoryGraphAsync((StoryComponent)(self), (string)(text)))).GetAwaiter();
							if (!((ETTask<StoryInfo>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_018b;
						}
						case 2:
							Log.LogError((string)(ZString.Format((string)("[GM][StoryArchive] 剧情文件加载失败 storyId:{0}"), (storyId))));
							list = null;
							goto end_IL_002d;
						case 5:
							eTTask = (ETTask<StoryInfo>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018b;
						case 0:
							storyInfo = ((ETTask<StoryInfo>)(eTTask)).GetResult();
							num2 = ((storyInfo != null) ? 6 : 2);
							continue;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<List<int>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<StoryInfo>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							hashSet = new HashSet<int>();
							if (storyInfo.triggerGroups != null)
							{
								num2 = 4;
								continue;
							}
							break;
						case 4:
							{
								List<TriggerGroupInfo>.Enumerator enumerator = storyInfo.triggerGroups.GetEnumerator();
								try
								{
									while (true)
									{
										switch (0)
										{
										default:
											if (!enumerator.MoveNext())
											{
												break;
											}
											num2 = 0;
											while (true)
											{
												switch (num2)
												{
												case 1:
													if (obj3 != null)
													{
														num2 = 2;
														continue;
													}
													break;
												default:
													current = enumerator.Current;
													obj3 = current?.graphs;
													num2 = 1;
													continue;
												case 2:
												{
													List<TriggerGraph>.Enumerator enumerator2 = current.graphs.GetEnumerator();
													try
													{
														while (true)
														{
															switch (0)
															{
															default:
																if (!enumerator2.MoveNext())
																{
																	break;
																}
																num2 = 0;
																while (true)
																{
																	object obj2;
																	switch (num2)
																	{
																	default:
																		current2 = enumerator2.Current;
																		if (current2 == null)
																		{
																			obj2 = null;
																			goto IL_0281;
																		}
																		num2 = 3;
																		continue;
																	case 3:
																		obj2 = ((Graph)(current2)).allNodes;
																		goto IL_0281;
																	case 2:
																		if (obj != null)
																		{
																			num2 = 1;
																			continue;
																		}
																		break;
																	case 1:
																		{
																			List<Node>.Enumerator enumerator3 = ((Graph)(current2)).allNodes.GetEnumerator();
																			try
																			{
																				while (true)
																				{
																					IL_030f:
																					num2 = 2;
																					while (true)
																					{
																						switch (num2)
																						{
																						case 2:
																							if (enumerator3.MoveNext())
																							{
																								num2 = 1;
																								continue;
																							}
																							goto end_IL_02a8;
																						case 0:
																							((HashSet<int>)(hashSet)).Add((((INodeIndex)(nodeIndex)).NodeIndex));
																							break;
																						default:
																							nodeIndex = enumerator3.Current as INodeIndex;
																							if (nodeIndex != null)
																							{
																								num2 = 3;
																								continue;
																							}
																							break;
																						case 3:
																							if (((INodeIndex)(nodeIndex)).NodeIndex >= 0)
																							{
																								num2 = 0;
																								continue;
																							}
																							break;
																						}
																						goto IL_030f;
																						continue;
																						end_IL_02a8:
																						break;
																					}
																					break;
																				}
																			}
																			finally
																			{
																				num2 = 1;
																				while (true)
																				{
																					switch (num2)
																					{
																					default:
																						if (num < 0)
																						{
																							goto IL_036f;
																						}
																						break;
																					case 0:
																						((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
																						break;
																					}
																					break;
																					IL_036f:
																					num2 = 0;
																				}
																			}
																			break;
																		}
																		IL_0281:
																		obj = obj2;
																		num2 = 2;
																		continue;
																	}
																	break;
																}
																continue;
															}
															break;
														}
													}
													finally
													{
														num2 = 1;
														while (true)
														{
															switch (num2)
															{
															default:
																if (num < 0)
																{
																	goto IL_03e6;
																}
																break;
															case 0:
																((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																break;
															}
															break;
															IL_03e6:
															num2 = 0;
														}
													}
													break;
												}
												}
												break;
											}
											continue;
										}
										break;
									}
								}
								finally
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num < 0)
											{
												goto IL_0444;
											}
											break;
										case 1:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_0444:
										num2 = 1;
									}
								}
								break;
							}
							IL_018b:
							num2 = 0;
							continue;
						}
						list = 0 switch
						{
							_ => new List<int>(hashSet), 
						};
						break;
						continue;
						end_IL_002d:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<List<int>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<List<int>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((List<int>)(list));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<List<int>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GMLoadStoryArchive>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<StoryDetailData> <>t__builder;

			public int storyId;

			public NetworkComponent network;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryDetailData storyDetailData;
				try
				{
					int num2 = ((num == 0) ? 1 : 7);
					NetworkResult<ZoneStoryArchiveLoadStoryDetailResp> networkResult = default;
					StoryDetailData storyDetailData2 = default;
					ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>> eTTask = default;
					while (true)
					{
						StoryDetailData storyDetailData3;
						switch (num2)
						{
						case 5:
							storyDetailData3 = new StoryDetailData();
							goto IL_021c;
						case 2:
							((VideoManager)(VideoManager.Instance)).RecordVideoSecretKey((VideoSecretKeyInfoMsg)(((ZoneStoryArchiveLoadStoryDetailResp)(((NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>*)((nint)(&networkResult)))->Data)).VideoKeyInfo), (string)("ZoneCsStoryArchiveLoadStoryDetail"));
							storyDetailData3 = StoryDetailData.FromByteString((ByteString)(((ZoneStoryArchiveLoadStoryDetailResp)(((NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>*)((nint)(&networkResult)))->Data)).StoryDetail));
							if (storyDetailData3 == null)
							{
								storyDetailData2 = storyDetailData3;
								num2 = 5;
								continue;
							}
							goto IL_021c;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<StoryDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 2 : 6);
							continue;
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f6;
						case 6:
							storyDetailData = null;
							break;
						default:
						{
							ZoneStoryArchiveLoadStoryDetailReq zoneStoryArchiveLoadStoryDetailReq = new ZoneStoryArchiveLoadStoryDetailReq();
							((ZoneStoryArchiveLoadStoryDetailReq)(zoneStoryArchiveLoadStoryDetailReq)).StoryId = (storyId);
							ZoneStoryArchiveLoadStoryDetailReq zoneStoryArchiveLoadStoryDetailReq2 = zoneStoryArchiveLoadStoryDetailReq;
							eTTask = ((ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>>)(((NetworkComponent)(network)).SendAsync<ZoneStoryArchiveLoadStoryDetailResp>(((uint)ExprUtility.Add((-1283459602), (1334917655))), (IMsg)(zoneStoryArchiveLoadStoryDetailReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01f6;
						}
						case 4:
							{
								storyDetailData = storyDetailData2;
								break;
							}
							IL_01f6:
							num2 = 0;
							continue;
							IL_021c:
							storyDetailData2 = storyDetailData3;
							num2 = 4;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<StoryDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<StoryDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((StoryDetailData)(storyDetailData));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<StoryDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GMSaveStoryArchive>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public List<int> triggeredNodes;

			public int storyId;

			public NetworkComponent network;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask<NetworkResult<ZoneStoryArchiveSaveStoryDetailResp>> eTTask = default;
					List<int> list = default;
					StoryDetailData storyDetailData3 = default;
					StoryDetailData storyDetailData2 = default;
					while (true)
					{
						StoryDetailData storyDetailData5;
						StoryDetailData storyDetailData6;
						List<int> list2;
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<NetworkResult<ZoneStoryArchiveSaveStoryDetailResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0180;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneStoryArchiveSaveStoryDetailResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							storyDetailData5 = new StoryDetailData();
							storyDetailData6 = storyDetailData5;
							list2 = triggeredNodes;
							if (list2 == null)
							{
								list = list2;
								storyDetailData3 = storyDetailData6;
								storyDetailData2 = storyDetailData5;
								num2 = 3;
								continue;
							}
							goto IL_019e;
						case 3:
							storyDetailData5 = storyDetailData2;
							storyDetailData6 = storyDetailData3;
							list2 = new List<int>();
							goto IL_019e;
						case 5:
						{
							StoryDetailData storyDetailData = storyDetailData2;
							storyDetailData3.TriggeredNodes = list;
							StoryDetailData storyDetailData4 = storyDetailData;
							ZoneStoryArchiveSaveStoryDetailReq zoneStoryArchiveSaveStoryDetailReq = new ZoneStoryArchiveSaveStoryDetailReq();
							((ZoneStoryArchiveSaveStoryDetailReq)(zoneStoryArchiveSaveStoryDetailReq)).StoryId = (storyId);
							((ZoneStoryArchiveSaveStoryDetailReq)(zoneStoryArchiveSaveStoryDetailReq)).StoryDetail = (ByteString)(((StoryDetailData)(storyDetailData4)).ToByteString());
							ZoneStoryArchiveSaveStoryDetailReq zoneStoryArchiveSaveStoryDetailReq2 = zoneStoryArchiveSaveStoryDetailReq;
							eTTask = ((ETTask<NetworkResult<ZoneStoryArchiveSaveStoryDetailResp>>)(((NetworkComponent)(network)).SendAsync<ZoneStoryArchiveSaveStoryDetailResp>(((uint)(51458052)), (IMsg)(zoneStoryArchiveSaveStoryDetailReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneStoryArchiveSaveStoryDetailResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0180;
						}
						case 1:
							{
								NetworkResult<ZoneStoryArchiveSaveStoryDetailResp> networkResult = ((ETTask<NetworkResult<ZoneStoryArchiveSaveStoryDetailResp>>)(eTTask)).GetResult();
								flag = ((NetworkResult<ZoneStoryArchiveSaveStoryDetailResp>*)((nint)(&networkResult)))->IsCompleteSuccess;
								break;
							}
							IL_0180:
							num2 = 1;
							continue;
							IL_019e:
							list = list2;
							storyDetailData3 = storyDetailData6;
							storyDetailData2 = storyDetailData5;
							num2 = 5;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GMSetStoryArchiveUnlock>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public List<int> storyIds;

			public StoryComponent self;

			public bool unlock;

			private NetworkComponent <network>5__2;

			private bool <allOk>5__3;

			private List<int>.Enumerator <>7__wrap3;

			private int <storyId>5__5;

			private List<int> <triggeredNodes>5__6;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = 9;
					Scene scene = default;
					ref <GMSetStoryArchiveUnlock>d__40 reference2 = default;
					ref <GMSetStoryArchiveUnlock>d__40 reference3 = default;
					object obj2 = default;
					object obj13 = default;
					object obj14 = default;
					int num8 = default;
					int num9 = default;
					object obj15 = default;
					object obj12 = default;
					ETTask<List<int>> eTTask = default;
					ETTask<bool> eTTask2 = default;
					object obj4 = default;
					object obj6 = default;
					int num4 = default;
					int num6 = default;
					bool flag2 = default;
					object obj8 = default;
					object obj10 = default;
					while (true)
					{
						ref <GMSetStoryArchiveUnlock>d__40 reference;
						object obj;
						switch (num2)
						{
						case 2:
							Log.LogError((string)("[GM][StoryArchive] NetworkComponent 为空，终止"));
							flag = (byte)(0) != 0;
							goto end_IL_002b;
						case 1:
							if (storyIds.Count == 0)
							{
								goto IL_0097;
							}
							num2 = 5;
							continue;
						case 8:
							Log.LogError((string)("[GM][StoryArchive] 剧情 id 列表为空"));
							flag = (byte)(0) != 0;
							goto end_IL_002b;
						case 3:
							if (storyIds != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0097;
						case 5:
						{
							Scene scene2 = ((Entity)(self)).ClientScene();
							if (scene2 == null)
							{
								scene = scene2;
								reference2 = ref this;
								num2 = 4;
							}
							else
							{
								scene = scene2;
								reference2 = ref this;
								num2 = 6;
							}
							continue;
						}
						case 7:
							reference3.<network>5__2 = (NetworkComponent)obj2;
							num2 = ((<network>5__2 != null) ? 0 : 2);
							continue;
						case 0:
							<allOk>5__3 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							<>7__wrap3 = storyIds.GetEnumerator();
							break;
						case 4:
							reference = ref reference2;
							obj = null;
							goto IL_01bc;
						case 6:
							reference = ref reference2;
							obj = ((Entity)(scene)).GetComponent<NetworkComponent>();
							goto IL_01bc;
						default:
							{
								if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									num2 = 3;
									continue;
								}
								break;
							}
							IL_01bc:
							obj2 = obj;
							reference3 = ref reference;
							num2 = 7;
							continue;
							IL_0097:
							num2 = 8;
							continue;
						}
						try
						{
							num2 = ((num != 0) ? 9 : 11);
							while (true)
							{
								object obj11;
								string text2;
								object obj3;
								object obj5;
								int num3;
								int num5;
								string text;
								switch (num2)
								{
								case 4:
									Log.Info((string)(ZString.Format((string)(obj13), (string)(obj14), (num8), (num9), (string)(obj15))));
									<triggeredNodes>5__6 = null;
									goto IL_0385;
								case 3:
									if (!unlock)
									{
										obj12 = "[GM][StoryArchive] 整体{0} storyId:{1} 节点数:{2} 结果:{3}";
										num2 = 12;
									}
									else
									{
										obj12 = "[GM][StoryArchive] 整体{0} storyId:{1} 节点数:{2} 结果:{3}";
										num2 = 2;
									}
									continue;
								case 11:
									eTTask = (ETTask<List<int>>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_051b;
								case 2:
									obj11 = obj12;
									text2 = "解锁";
									goto IL_05b6;
								case 16:
									num = (<>1__state = 1);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
									return;
								case 8:
									obj3 = obj4;
									obj5 = obj6;
									num3 = num4;
									num5 = num6;
									text = "成功";
									break;
								case 20:
									flag2 = ((ETTask<bool>)(eTTask2)).GetResult();
									<allOk>5__3 = (byte)ExprUtility.And((<allOk>5__3 ? 1 : 0), (flag2 ? 1 : 0)) != 0;
									if (flag2)
									{
										num2 = 10;
										continue;
									}
									goto IL_03e8;
								case 0:
									eTTask2 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_031e;
								case 12:
									obj11 = obj12;
									text2 = "锁定";
									goto IL_05b6;
								case 6:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<List<int>>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 13:
									<storyId>5__5 = <>7__wrap3.Current;
									num2 = (unlock ? 1 : 7);
									continue;
								case 14:
									if (<>7__wrap3.MoveNext())
									{
										num2 = 13;
										continue;
									}
									goto end_IL_01d9;
								default:
									if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
									{
										goto IL_0385;
									}
									num2 = 0;
									continue;
								case 17:
								{
									List<int> list = ((ETTask<List<int>>)(eTTask)).GetResult();
									<triggeredNodes>5__6 = list;
									if (<triggeredNodes>5__6 == null)
									{
										num2 = 15;
										continue;
									}
									goto IL_032a;
								}
								case 15:
									<allOk>5__3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									goto IL_0385;
								case 19:
								{
									object obj7 = obj8;
									object obj9 = obj10;
									int num7 = <storyId>5__5;
									int count = <triggeredNodes>5__6.Count;
									if (!flag2)
									{
										num6 = count;
										num4 = num7;
										obj6 = obj9;
										obj4 = obj7;
										num2 = 18;
									}
									else
									{
										num6 = count;
										num4 = num7;
										obj6 = obj9;
										obj4 = obj7;
										num2 = 8;
									}
									continue;
								}
								case 7:
									<triggeredNodes>5__6 = new List<int>();
									goto IL_032a;
								case 5:
									eTTask2 = ((ETTask<bool>)(StoryComponentSystem.GMSaveStoryArchive((NetworkComponent)(<network>5__2), (<storyId>5__5), (List<int>)(<triggeredNodes>5__6)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask2)).IsCompleted)
									{
										num2 = 16;
										continue;
									}
									goto IL_031e;
								case 10:
									StoryComponentSystem.GMRefreshPlotRecapReadNodes((StoryComponent)(self), (<storyId>5__5), (List<int>)(<triggeredNodes>5__6));
									goto IL_03e8;
								case 18:
									obj3 = obj4;
									obj5 = obj6;
									num3 = num4;
									num5 = num6;
									text = "失败";
									break;
								case 1:
									{
										eTTask = ((ETTask<List<int>>)(StoryComponentSystem.GMCollectStoryNodeIndices((StoryComponent)(self), (<storyId>5__5)))).GetAwaiter();
										if (!((ETTask<List<int>>)(eTTask)).IsCompleted)
										{
											num2 = 6;
											continue;
										}
										goto IL_051b;
									}
									IL_03e8:
									num2 = 3;
									continue;
									IL_05b6:
									obj10 = text2;
									obj8 = obj11;
									num2 = 19;
									continue;
									IL_032a:
									num2 = 5;
									continue;
									IL_051b:
									num2 = 17;
									continue;
									IL_031e:
									num2 = 20;
									continue;
									IL_0385:
									num2 = 14;
									continue;
								}
								obj15 = text;
								num9 = num5;
								num8 = num3;
								obj14 = obj5;
								obj13 = obj3;
								num2 = 4;
								continue;
								end_IL_01d9:
								break;
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										goto IL_062e;
									}
									break;
								case 1:
									((IDisposable)<>7__wrap3/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_062e:
								num2 = 1;
							}
						}
						switch (0)
						{
						default:
							<>7__wrap3 = default;
							flag = <allOk>5__3;
							break;
						}
						break;
						continue;
						end_IL_002b:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<network>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<network>5__2 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GMSetStoryNodeArchiveUnlock>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public List<int> nodeIds;

			public int storyId;

			public StoryComponent self;

			public bool unlock;

			private NetworkComponent <network>5__2;

			private List<int> <triggeredNodes>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 12);
					ref <GMSetStoryNodeArchiveUnlock>d__41 reference3 = default;
					Scene scene = default;
					ETTask<StoryDetailData> eTTask = default;
					ref <GMSetStoryNodeArchiveUnlock>d__41 reference = default;
					object obj = default;
					HashSet<int> hashSet = default;
					StoryDetailData storyDetailData = default;
					object obj15 = default;
					object obj14 = default;
					int num7 = default;
					object obj13 = default;
					int num6 = default;
					object obj10 = default;
					object obj12 = default;
					bool flag2 = default;
					object obj8 = default;
					ETTask<bool> eTTask2 = default;
					object obj3 = default;
					object obj4 = default;
					int num3 = default;
					object obj5 = default;
					int num4 = default;
					object obj6 = default;
					while (true)
					{
						ref <GMSetStoryNodeArchiveUnlock>d__41 reference2;
						object obj2;
						switch (num2)
						{
						case 11:
							Log.LogError((string)("[GM][StoryArchive] 操作节点列表为空 storyId:{0}"), (storyId));
							flag = (byte)(0) != 0;
							goto end_IL_0030;
						case 5:
							if (nodeIds != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0104;
						case 6:
							reference2 = ref reference3;
							obj2 = null;
							goto IL_0338;
						case 9:
						{
							Scene scene2 = ((Entity)(self)).ClientScene();
							if (scene2 == null)
							{
								scene = scene2;
								reference3 = ref this;
								num2 = 6;
							}
							else
							{
								scene = scene2;
								reference3 = ref this;
								num2 = 15;
							}
							continue;
						}
						case 10:
							eTTask = ((ETTask<StoryDetailData>)(StoryComponentSystem.GMLoadStoryArchive((NetworkComponent)(<network>5__2), (storyId)))).GetAwaiter();
							if (!((ETTask<StoryDetailData>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d4;
						case 14:
							reference.<network>5__2 = (NetworkComponent)obj;
							num2 = ((<network>5__2 == null) ? 4 : 10);
							continue;
						default:
							if (num != (1))
							{
								num2 = 5;
								continue;
							}
							num2 = 7;
							break;
						case 8:
							Log.LogError((string)(ZString.Format((string)("[GM][StoryArchive] 拉取 detail 失败 storyId:{0}"), (storyId))));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto end_IL_0030;
						case 13:
							hashSet = new HashSet<int>(storyDetailData.TriggeredNodes);
							num2 = ((!unlock) ? 0 : 3);
							continue;
						case 15:
							reference2 = ref reference3;
							obj2 = ((Entity)(scene)).GetComponent<NetworkComponent>();
							goto IL_0338;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<StoryDetailData>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 12:
							eTTask = (ETTask<StoryDetailData>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d4;
						case 4:
							Log.LogError((string)("[GM][StoryArchive] NetworkComponent 为空，终止"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto end_IL_0030;
						case 7:
							if (nodeIds.Count != 0)
							{
								num2 = 9;
								continue;
							}
							goto IL_0104;
						case 3:
							((HashSet<int>)(hashSet)).UnionWith((IEnumerable<int>)(nodeIds));
							goto IL_0456;
						case 16:
							storyDetailData = ((ETTask<StoryDetailData>)(eTTask)).GetResult();
							num2 = ((storyDetailData == null) ? 8 : 13);
							continue;
						case 0:
							{
								List<int>.Enumerator enumerator = nodeIds.GetEnumerator();
								try
								{
									while (true)
									{
										IL_036f:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (!enumerator.MoveNext())
												{
													goto end_IL_035e;
												}
												num2 = 0;
												continue;
											}
											int current = enumerator.Current;
											((HashSet<int>)(hashSet)).Remove((current));
											goto IL_036f;
											continue;
											end_IL_035e:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num < ExprUtility.Multiply((-1691519837), (0)))
											{
												goto IL_03dd;
											}
											break;
										case 1:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_03dd:
										num2 = 1;
									}
								}
								goto IL_0456;
							}
							IL_0338:
							obj = obj2;
							reference = ref reference2;
							num2 = 14;
							continue;
							IL_0456:
							num2 = 10;
							break;
							IL_00d4:
							num2 = 16;
							continue;
							IL_0104:
							num2 = 11;
							continue;
						}
						while (true)
						{
							object obj16;
							object obj17;
							int num8;
							object obj18;
							int num9;
							string text3;
							object obj7;
							string text;
							switch (num2)
							{
							case 11:
								obj16 = obj15;
								obj17 = obj14;
								num8 = num7;
								obj18 = obj13;
								num9 = num6;
								text3 = "失败";
								goto IL_063f;
							case 0:
							{
								object obj9 = obj10;
								object obj11 = obj12;
								int num5 = storyId;
								string text2 = ZString.Join((char)(((ushort)(44))), (List<int>)(nodeIds));
								int count = <triggeredNodes>5__3.Count;
								if (!flag2)
								{
									num6 = count;
									obj13 = text2;
									num7 = num5;
									obj14 = obj11;
									obj15 = obj9;
									num2 = 11;
								}
								else
								{
									num6 = count;
									obj13 = text2;
									num7 = num5;
									obj14 = obj11;
									obj15 = obj9;
									num2 = 3;
								}
								continue;
							}
							case 6:
								StoryComponentSystem.GMRefreshPlotRecapReadNodes((StoryComponent)(self), (storyId), (List<int>)(<triggeredNodes>5__3));
								goto IL_0500;
							case 1:
								if (!unlock)
								{
									obj8 = "[GM][StoryArchive] 节点{0} storyId:{1} 操作节点:[{2}] 合并后节点数:{3} 结果:{4}";
									num2 = 8;
								}
								else
								{
									obj8 = "[GM][StoryArchive] 节点{0} storyId:{1} 操作节点:[{2}] 合并后节点数:{3} 结果:{4}";
									num2 = 5;
								}
								continue;
							case 7:
								eTTask2 = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0588;
							case 8:
								obj7 = obj8;
								text = "锁定";
								goto IL_0603;
							case 3:
								obj16 = obj15;
								obj17 = obj14;
								num8 = num7;
								obj18 = obj13;
								num9 = num6;
								text3 = "成功";
								goto IL_063f;
							default:
								<triggeredNodes>5__3 = new List<int>(hashSet);
								eTTask2 = ((ETTask<bool>)(StoryComponentSystem.GMSaveStoryArchive((NetworkComponent)(<network>5__2), (storyId), (List<int>)(<triggeredNodes>5__3)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask2)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_0588;
							case 9:
								flag2 = ((ETTask<bool>)(eTTask2)).GetResult();
								if (flag2)
								{
									num2 = 6;
									continue;
								}
								goto IL_0500;
							case 4:
								num = (<>1__state = 1);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 5:
								obj7 = obj8;
								text = "解锁";
								goto IL_0603;
							case 2:
								{
									Log.Info((string)(ZString.Format((string)(obj3), (string)(obj4), (num3), (string)(obj5), (num4), (string)(obj6))));
									flag = flag2;
									break;
								}
								IL_0500:
								num2 = 1;
								continue;
								IL_0603:
								obj12 = text;
								obj10 = obj7;
								num2 = 0;
								continue;
								IL_0588:
								num2 = 9;
								continue;
								IL_063f:
								obj6 = text3;
								num4 = num9;
								obj5 = obj18;
								num3 = num8;
								obj4 = obj17;
								obj3 = obj16;
								num2 = 2;
								continue;
							}
							break;
						}
						break;
						continue;
						end_IL_0030:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<network>5__2 = null;
					<triggeredNodes>5__3 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<network>5__2 = null;
				<triggeredNodes>5__3 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAndStartStory>d__59 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LogicStartArgs args;

			public StoryComponent self;

			public int storyId;

			public bool force;

			public List<int> allowDynamicChoices;

			public System.Action onStoryDispose;

			public bool isFirstStory;

			public Action<StoryFinishInfo> onStoryFinish;

			public Action<StoryFinishInfo> onStoryCmdNodesFinish;

			private bool <hasLoading>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					ETTask<bool> eTTask3 = default;
					ETTask eTTask = default;
					bool flag3 = default;
					ETTask<Story> eTTask2 = default;
					System.Action action = default;
					Story story = default;
					StoryVariableComponent storyVariableComponent = default;
					KeyValuePair<string, Variable> current = default;
					GlobalStoryFieldType result = default;
					int num2;
					switch (num)
					{
					default:
						num2 = 7;
						goto IL_0030;
					case 2:
						num2 = 20;
						goto IL_0030;
					case 0:
						num2 = 8;
						goto IL_0030;
					case 1:
						num2 = 14;
						goto IL_0030;
					case 3:
						num2 = 14;
						break;
					case 4:
						{
							num2 = 17;
							break;
						}
						IL_0030:
						while (true)
						{
							switch (num2)
							{
							case 19:
								if (args.CanStart != null)
								{
									num2 = 9;
									continue;
								}
								goto IL_026a;
							case 9:
								if (!args.CanStart())
								{
									num2 = 23;
									continue;
								}
								goto IL_026a;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask3;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask3)), ref this);
								return;
							case 20:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_025e;
							case 1:
								flag3 = ((ETTask<bool>)(eTTask3)).GetResult();
								goto IL_00e3;
							case 0:
								num = (<>1__state = 1);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Story>*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 21:
								eTTask3 = ((ETTask<bool>)(((StoryComponent)(self)).TriggerSwitchStoryLoading((storyId)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask3)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_01b5;
							case 8:
								eTTask3 = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01b5;
							case 16:
							{
								System.Action firstStoryLoadFinish = args.FirstStoryLoadFinish;
								if (firstStoryLoadFinish == null)
								{
									action = firstStoryLoadFinish;
									num2 = 4;
								}
								else
								{
									action = firstStoryLoadFinish;
									num2 = 22;
								}
								continue;
							}
							case 5:
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								goto end_IL_0030;
							case 23:
								Log.Info((string)(ZString.Format((string)("[Story] CanStart 校验未通过，放弃启动剧情 storyId:{0}"), (storyId))));
								((Story)(story)).OnStoryDisposed = (System.Action)(onStoryDispose);
								((StoryComponent)(self)).DisposeStory((storyId));
								if (<hasLoading>5__2)
								{
									num2 = 10;
									continue;
								}
								goto IL_0482;
							case 14:
								eTTask2 = (ETTask<Story>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00d7;
							case 22:
								action();
								goto case 4;
							case 4:
								num2 = 15;
								continue;
							case 12:
								<hasLoading>5__2 = flag3;
								eTTask2 = ((ETTask<Story>)(((StoryComponent)(self)).LoadStory((storyId), ((force ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask<Story>)(eTTask2)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00d7;
							case 6:
								flag3 = (byte)(0) != 0;
								goto IL_00e3;
							case 13:
								((ETTask)(eTTask)).GetResult();
								goto IL_0482;
							default:
								num2 = (args.IsPhoneStory ? 6 : 21);
								continue;
							case 15:
								Log.Info((string)("[Story]FirstStoryLoadFinish invoke"));
								goto IL_0542;
							case 10:
							{
								EventSystem eventSystem = Singleton<EventSystem>.Instance;
								Scene scene = ((Entity)(self)).ClientScene();
								TraceRt.ViewEnter((31934613));
								ETTask eTTask4 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (default));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask4)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 17;
									continue;
								}
								goto IL_025e;
							}
							case 11:
								((Story)(story)).AllowDynamicOptionIds.AddRange(allowDynamicChoices);
								goto IL_0476;
							case 18:
								if (isFirstStory)
								{
									num2 = 16;
									continue;
								}
								goto IL_0542;
							case 3:
								story = ((ETTask<Story>)(eTTask2)).GetResult();
								((Story)(story)).AllowDynamicOptionIds.Clear();
								if (allowDynamicChoices != null)
								{
									num2 = 11;
									continue;
								}
								goto IL_0476;
							case 17:
								{
									num = (<>1__state = 2);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								}
								IL_0476:
								num2 = 19;
								continue;
								IL_01b5:
								num2 = 1;
								continue;
								IL_0542:
								try
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										default:
											storyVariableComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<StoryVariableComponent>();
											num2 = ((storyVariableComponent == null) ? 2 : 1);
											continue;
										case 2:
											Log.Error((string)("StoryVariableComponent is null"));
											flag = (byte)(0) != 0;
											break;
										case 1:
										{
											Dictionary<string, Variable>.Enumerator enumerator = ((BlackboardSource)(((Story)(story)).StoryInfo.localBlackboard)).variables.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0799:
													num2 = 0;
													while (true)
													{
														switch (num2)
														{
														case 4:
															num2 = (Enum.TryParse<GlobalStoryFieldType>(current.Key, out result) ? 2 : 3);
															continue;
														case 0:
															if (enumerator.MoveNext())
															{
																num2 = 0;
																while (true)
																{
																	switch (num2)
																	{
																	case 1:
																		goto end_IL_05e5;
																	}
																	current = enumerator.Current;
																	if (!(((Variable)(current.Value)).varType == typeof(StoryVariable)))
																	{
																		goto end_IL_0757;
																	}
																	num2 = 1;
																	continue;
																	end_IL_05e5:
																	break;
																}
																bool flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
																List<cfg.story.GlobalStoryField>.Enumerator enumerator2 = ((TbGlobalStoryField)(((Tables)(CfgManager.tables)).TbGlobalStoryField)).DataList.GetEnumerator();
																try
																{
																	while (true)
																	{
																		IL_06e0:
																		num2 = 0;
																		while (true)
																		{
																			switch (num2)
																			{
																			case 2:
																				flag2 = (byte)(0) != 0;
																				goto end_IL_0681;
																			case 0:
																				if (enumerator2.MoveNext())
																				{
																					num2 = 1;
																					continue;
																				}
																				goto end_IL_0681;
																			}
																			if (((cfg.story.GlobalStoryField)(enumerator2.Current)).GlobalStoryVarName.ToString() == current.Key)
																			{
																				num2 = 2;
																				continue;
																			}
																			goto IL_06e0;
																			continue;
																			end_IL_0681:
																			break;
																		}
																		break;
																	}
																}
																finally
																{
																	num2 = 1;
																	while (true)
																	{
																		switch (num2)
																		{
																		case 0:
																			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																			break;
																		default:
																			if (num < 0)
																			{
																				num2 = 0;
																				continue;
																			}
																			break;
																		}
																		break;
																	}
																}
																num2 = (flag2 ? 1 : 4);
																continue;
															}
															goto end_IL_05dc;
														case 3:
															flag = (byte)(0) != 0;
															goto end_IL_0755;
														case 2:
															((Variable<StoryVariable>)(((IBlackboard)(((Story)(story)).StoryInfo.localBlackboard)).GetVariable<StoryVariable>((string)(current.Key)))).value.Value = ((StoryVariableComponent)(storyVariableComponent)).GetVariableValue((GlobalStoryFieldType)((int)result));
															break;
														default:
															{
																Log.Error((string)(ZString.Format((string)("Variable name:{0} not exist in TbGlobalStoryVarConfig"), (string)(current.Key))));
																flag = (byte)(0) != 0;
																goto end_IL_0755;
															}
															end_IL_0757:
															break;
														}
														goto IL_0799;
														continue;
														end_IL_0755:
														break;
													}
													break;
												}
												break;
												end_IL_05dc:;
											}
											finally
											{
												num2 = 1;
												while (true)
												{
													switch (num2)
													{
													default:
														if (num < 0)
														{
															goto IL_0873;
														}
														break;
													case 0:
														((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
														break;
													}
													break;
													IL_0873:
													num2 = 0;
												}
											}
											switch (0)
											{
											default:
											{
												int num3 = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).DELAYFINISHINSECONDS;
												BlackboardSource localBlackboard = ((Story)(story)).StoryInfo.localBlackboard;
												TraceRt.ViewEnter((216203002));
												((IBlackboard)(localBlackboard)).AddVariable((string)("DELAY_FINISH_IN_SECONDS"), (num3));
												TraceRt.ViewExit();
												break;
											}
											}
											goto IL_0c3f;
										}
										}
										break;
									}
								}
								catch (Exception ex)
								{
									switch (0)
									{
									default:
										Log.Error((Exception)(ex));
										break;
									}
									goto IL_0c3f;
								}
								goto end_IL_0030;
								IL_0c3f:
								num2 = ((story != null) ? 10 : 9);
								break;
								IL_00e3:
								num2 = 12;
								continue;
								IL_025e:
								num2 = 13;
								continue;
								IL_00d7:
								num2 = 3;
								continue;
								IL_0482:
								num2 = 5;
								continue;
								IL_026a:
								num2 = 18;
								continue;
							}
							goto end_IL_0164;
							continue;
							end_IL_0030:
							break;
						}
						goto end_IL_0024;
						end_IL_0164:
						break;
					}
					Dictionary<string, object> value = default;
					while (true)
					{
						switch (num2)
						{
						case 19:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 16:
							num2 = ((onStoryFinish == null) ? 5 : 0);
							continue;
						case 5:
							((Story)(story)).OnStoryFinish = (Action<StoryFinishInfo>)(args.OnStoryFinish);
							goto IL_0d33;
						case 18:
							((Story)(story)).SystemType = (ESystemType)((int)args.SystemType);
							((Story)(story)).LogicID = (args.LogicID);
							((Story)(story)).InstanceID = (args.InstanceID);
							((Story)(story)).isPhoneStory = ((args.IsPhoneStory ? ((byte)1) : ((byte)0))) != 0;
							StoryComponentSystem.InitializeStoryPlayback((StoryComponent)(self), (Story)(story), (storyId), (args));
							((Story)(story)).Start();
							if (<hasLoading>5__2)
							{
								num2 = 4;
								continue;
							}
							goto IL_0b2f;
						case 4:
						{
							EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
							Scene scene3 = ((Entity)(self)).ClientScene();
							TraceRt.ViewEnter((281109912));
							ETTask eTTask6 = ((EventSystem)(eventSystem3)).PublishAsync((Scene)(scene3), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask6)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_0bb2;
						}
						case 8:
							((ETTask)(eTTask)).GetResult();
							goto IL_0b2f;
						case 17:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0b78;
						case 3:
							if (args.StoryBlackBoardParams.TryGetValue(storyId, out value))
							{
								num2 = 11;
								continue;
							}
							goto IL_0c4a;
						case 12:
							flag = (byte)(1) != 0;
							break;
						case 6:
							((Story)(story)).OnAllCmdNodeFinish = (Action<StoryFinishInfo>)(args.OnStoryCmdNodesFinish);
							goto IL_0d99;
						case 20:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							((Story)(story)).OnAllCmdNodeFinish = (Action<StoryFinishInfo>)(onStoryCmdNodesFinish);
							goto IL_0d99;
						default:
							self.StoryStringReplacer = new StringReplacer(new ReplacementMethods(self, ((Story)(story)).StoryInfo.localBlackboard));
							if (args.StoryBlackBoardParams != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_0c4a;
						case 0:
							((Story)(story)).OnStoryFinish = (Action<StoryFinishInfo>)(onStoryFinish);
							goto IL_0d33;
						case 13:
							((ETTask)(eTTask)).GetResult();
							goto IL_0b6c;
						case 15:
							((Story)(story)).OnStoryDisposed = (System.Action)(onStoryDispose);
							num2 = ((onStoryCmdNodesFinish == null) ? 6 : 1);
							continue;
						case 11:
						{
							Dictionary<string, object> dictionary = value;
							BlackboardSource localBlackboard2 = ((Story)(story)).StoryInfo.localBlackboard;
							TraceRt.ViewEnter((190837518));
							BParamUtility.SetToBlackboard((Dictionary<string, object>)(dictionary), (IBlackboard)(localBlackboard2));
							TraceRt.ViewExit();
							goto IL_0c4a;
						}
						case 9:
							if (<hasLoading>5__2)
							{
								num2 = 2;
								continue;
							}
							goto IL_0b6c;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0bb2;
						case 2:
						{
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = ((Entity)(self)).ClientScene();
							TraceRt.ViewEnter((270241833));
							ETTask eTTask5 = ((EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask5)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_0b78;
						}
						case 7:
							{
								flag = (byte)(0) != 0;
								break;
							}
							IL_0bb2:
							num2 = 8;
							continue;
							IL_0b2f:
							num2 = 12;
							continue;
							IL_0b6c:
							num2 = 7;
							continue;
							IL_0d99:
							num2 = 18;
							continue;
							IL_0d33:
							num2 = 15;
							continue;
							IL_0c4a:
							num2 = 16;
							continue;
							IL_0b78:
							num2 = 13;
							continue;
						}
						break;
					}
					end_IL_0024:;
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAndStartStory>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PlayStoryData storyData;

			public LogicStartArgs args;

			public StoryComponent self;

			public bool force;

			public Action<StoryFinishInfo> onStoryFinish;

			public bool isFirstStory;

			public System.Action onStoryDispose;

			public Action<StoryFinishInfo> onStoryCmdNodesFinish;

			private int <storyId>5__2;

			private bool <hasLoading>5__3;

			private Story <story>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					ETTask<Story> eTTask3 = default;
					Action<StoryFinishInfo> action = default;
					System.Action action2 = default;
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					bool flag3 = default;
					int num3 = default;
					Story story = default;
					StoryVariableComponent storyVariableComponent = default;
					object obj = default;
					KeyValuePair<string, Variable> current = default;
					GlobalStoryFieldType result = default;
					int num2;
					object obj3 = default;
					switch (num)
					{
					case 0:
						num2 = 3;
						goto IL_0030;
					default:
						num2 = 18;
						goto IL_0030;
					case 1:
						num2 = 9;
						goto IL_0030;
					case 2:
						num2 = 24;
						goto IL_0030;
					case 4:
						num2 = 32;
						break;
					case 5:
						num2 = 27;
						break;
					case 3:
						{
							num2 = 5;
							break;
						}
						IL_0030:
						while (true)
						{
							switch (num2)
							{
							case 5:
								if (isFirstStory)
								{
									num2 = 17;
									continue;
								}
								goto IL_0199;
							case 9:
								eTTask3 = (ETTask<Story>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0499;
							case 15:
								Log.Error((string)(ZString.Format((string)("[Story]LoadAndStartStory, story is null, storyId: {0}"), (<storyId>5__2))));
								((StoryComponent)(self)).DisposeStory((<storyId>5__2));
								if (<hasLoading>5__3)
								{
									num2 = 8;
									continue;
								}
								goto IL_018d;
							case 1:
							{
								Action<StoryFinishInfo> action3 = onStoryFinish;
								if (action3 == null)
								{
									action = action3;
									num2 = 19;
								}
								else
								{
									action = action3;
									num2 = 14;
								}
								continue;
							}
							case 17:
							{
								System.Action firstStoryLoadFinish = args.FirstStoryLoadFinish;
								if (firstStoryLoadFinish == null)
								{
									action2 = firstStoryLoadFinish;
									num2 = 13;
								}
								else
								{
									action2 = firstStoryLoadFinish;
									num2 = 2;
								}
								continue;
							}
							case 7:
								flag = (byte)(0) != 0;
								goto end_IL_0030;
							case 16:
								Log.Info((string)("[Story]FirstStoryLoadFinish invoke"));
								goto IL_0199;
							case 22:
								num = (<>1__state = 0);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 0:
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask3;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Story>*)((UIntPtr)(&eTTask3)), ref this);
								return;
							case 20:
								((ETTask)(eTTask)).GetResult();
								goto IL_018d;
							case 6:
								<hasLoading>5__3 = flag3;
								eTTask3 = ((ETTask<Story>)(((StoryComponent)(self)).LoadStory((<storyId>5__2), ((force ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask<Story>)(eTTask3)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0499;
							case 12:
							{
								Story story3 = ((ETTask<Story>)(eTTask3)).GetResult();
								<story>5__4 = story3;
								num2 = ((<story>5__4 != null) ? 5 : 1);
								continue;
							}
							case 23:
								flag3 = ((ETTask<bool>)(eTTask2)).GetResult();
								goto IL_03b9;
							case 8:
							{
								EventSystem eventSystem = Singleton<EventSystem>.Instance;
								Scene scene = ((Entity)(self)).ClientScene();
								TraceRt.ViewEnter((409657927));
								ETTask eTTask4 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (default));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask4)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_00df;
							}
							default:
								<storyId>5__2 = storyData.StoryID;
								num2 = ((!args.IsPhoneStory) ? 11 : 4);
								continue;
							case 13:
								num2 = 16;
								continue;
							case 3:
								eTTask2 = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03d1;
							case 2:
								action2();
								goto case 13;
							case 14:
								action(new StoryFinishInfo(<storyId>5__2));
								goto case 19;
							case 24:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00df;
							case 11:
								eTTask2 = ((ETTask<bool>)(((StoryComponent)(self)).TriggerSwitchStoryLoading((<storyId>5__2)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask2)).IsCompleted)
								{
									num2 = 22;
									continue;
								}
								goto IL_03d1;
							case 19:
								num2 = 15;
								continue;
							case 10:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 4:
								flag3 = (byte)(0) != 0;
								goto IL_03b9;
							case 21:
								{
									num3 = 0;
									try
									{
										num2 = 5;
										while (true)
										{
											object obj2;
											switch (num2)
											{
											case 4:
												flag = (byte)(0) != 0;
												break;
											case 6:
												obj2 = ((Story)(story)).StoryInfo;
												goto IL_0631;
											case 0:
												obj2 = null;
												goto IL_0631;
											case 1:
											{
												Story story2 = <story>5__4;
												if (story2 == null)
												{
													story = story2;
													num2 = 0;
												}
												else
												{
													story = story2;
													num2 = 6;
												}
												continue;
											}
											default:
												storyVariableComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<StoryVariableComponent>();
												num2 = ((storyVariableComponent == null) ? 7 : 1);
												continue;
											case 7:
												Log.Error((string)("StoryVariableComponent is null"));
												flag = (byte)(0) != 0;
												break;
											case 2:
												num2 = ((obj != null) ? 3 : 4);
												continue;
											case 3:
												{
													Dictionary<string, Variable>.Enumerator enumerator = ((BlackboardSource)(((Story)(<story>5__4)).StoryInfo.localBlackboard)).variables.GetEnumerator();
													try
													{
														while (true)
														{
															IL_0804:
															num2 = 4;
															while (true)
															{
																switch (num2)
																{
																case 4:
																	if (enumerator.MoveNext())
																	{
																		num2 = 1;
																		while (true)
																		{
																			switch (num2)
																			{
																			case 0:
																				goto end_IL_066e;
																			}
																			current = enumerator.Current;
																			if (!(((Variable)(current.Value)).varType == typeof(StoryVariable)))
																			{
																				goto end_IL_07e0;
																			}
																			num2 = 0;
																			continue;
																			end_IL_066e:
																			break;
																		}
																		bool flag2 = (byte)(1) != 0;
																		List<cfg.story.GlobalStoryField>.Enumerator enumerator2 = ((TbGlobalStoryField)(((Tables)(CfgManager.tables)).TbGlobalStoryField)).DataList.GetEnumerator();
																		try
																		{
																			while (true)
																			{
																				IL_0721:
																				num2 = 1;
																				while (true)
																				{
																					switch (num2)
																					{
																					case 1:
																						if (!enumerator2.MoveNext())
																						{
																							goto end_IL_0701;
																						}
																						num2 = 2;
																						continue;
																					case 0:
																						flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
																						goto end_IL_0701;
																					}
																					if (((cfg.story.GlobalStoryField)(enumerator2.Current)).GlobalStoryVarName.ToString() == current.Key)
																					{
																						num2 = 0;
																						continue;
																					}
																					goto IL_0721;
																					continue;
																					end_IL_0701:
																					break;
																				}
																				break;
																			}
																		}
																		finally
																		{
																			num2 = 1;
																			while (true)
																			{
																				switch (num2)
																				{
																				default:
																					if (num < 0)
																					{
																						goto IL_07b3;
																					}
																					break;
																				case 0:
																					((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																					break;
																				}
																				break;
																				IL_07b3:
																				num2 = 0;
																			}
																		}
																		num2 = (flag2 ? 0 : 3);
																		continue;
																	}
																	goto IL_0947;
																case 3:
																	num2 = ((!Enum.TryParse<GlobalStoryFieldType>(current.Key, out result)) ? 2 : 1);
																	continue;
																case 2:
																	flag = (byte)(0) != 0;
																	goto end_IL_07de;
																default:
																	Log.Error((string)(ZString.Format((string)("Variable name:{0} not exist in TbGlobalStoryVarConfig"), (string)(current.Key))));
																	flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
																	goto end_IL_07de;
																case 1:
																	{
																		((Variable<StoryVariable>)(((IBlackboard)(((Story)(<story>5__4)).StoryInfo.localBlackboard)).GetVariable<StoryVariable>((string)(current.Key)))).value.Value = ((StoryVariableComponent)(storyVariableComponent)).GetVariableValue((GlobalStoryFieldType)((int)result));
																		break;
																	}
																	end_IL_07e0:
																	break;
																}
																goto IL_0804;
																continue;
																end_IL_07de:
																break;
															}
															break;
														}
													}
													finally
													{
														num2 = 1;
														while (true)
														{
															switch (num2)
															{
															case 0:
																((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
																break;
															default:
																if (num < 0)
																{
																	num2 = 0;
																	continue;
																}
																break;
															}
															break;
														}
													}
													break;
												}
												IL_0947:
												switch (0)
												{
												default:
												{
													int num4 = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).DELAYFINISHINSECONDS;
													BlackboardSource localBlackboard = ((Story)(<story>5__4)).StoryInfo.localBlackboard;
													TraceRt.ViewEnter((296085262));
													((IBlackboard)(localBlackboard)).AddVariable((string)("DELAY_FINISH_IN_SECONDS"), (num4));
													TraceRt.ViewExit();
													break;
												}
												}
												goto IL_11da;
												IL_0631:
												obj = obj2;
												num2 = 2;
												continue;
											}
											break;
										}
									}
									catch (Exception ex)
									{
										switch (0)
										{
										default:
											obj3 = ex;
											num3 = 1;
											break;
										}
										goto IL_11da;
									}
									goto end_IL_0030;
								}
								IL_11da:
								num2 = 11;
								break;
								IL_018d:
								num2 = 7;
								continue;
								IL_03d1:
								num2 = 23;
								continue;
								IL_0499:
								num2 = 12;
								continue;
								IL_00df:
								num2 = 20;
								continue;
								IL_03b9:
								num2 = 6;
								continue;
								IL_0199:
								num2 = 21;
								continue;
							}
							goto end_IL_01db;
							continue;
							end_IL_0030:
							break;
						}
						goto end_IL_0024;
						end_IL_01db:
						break;
					}
					Dictionary<string, object> value = default;
					CStoryLogicParam cStoryLogicParam = default;
					while (true)
					{
						switch (num2)
						{
						case 30:
							Log.Error((Exception)((Exception)obj3));
							if (<hasLoading>5__3)
							{
								num2 = 2;
								continue;
							}
							goto IL_108a;
						case 6:
							((Story)(<story>5__4)).Start();
							goto IL_1154;
						case 7:
							((Story)(<story>5__4)).AllowDynamicOptionIds.Clear();
							if (storyData.RandomChoiceList != null)
							{
								num2 = 20;
								continue;
							}
							goto IL_1115;
						case 18:
							((Story)(<story>5__4)).SystemType = (ESystemType)((int)args.SystemType);
							((Story)(<story>5__4)).LogicID = (storyData.LogicID);
							((Story)(<story>5__4)).InstanceID = (args.InstanceID);
							((Story)(<story>5__4)).isPhoneStory = ((args.IsPhoneStory ? ((byte)1) : ((byte)0))) != 0;
							StoryComponentSystem.InitializeStoryPlayback((StoryComponent)(self), (Story)(<story>5__4), (<storyId>5__2), (args));
							num2 = ((!((Story)(<story>5__4)).IsReviewing) ? 31 : 6);
							continue;
						case 20:
							if (storyData.RandomChoiceList.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 1;
								continue;
							}
							goto IL_1115;
						case 9:
							Log.Info((string)(ZString.Format((string)("[Story][AllowDynamicOptions] StoryId:{0} LogicInstanceId:{1} AllowDynamicOptionIds:[{2}]"), (<storyId>5__2), (((Story)(<story>5__4)).InstanceID), (string)(ZString.Join((char)(((ushort)(44))), (List<int>)(((Story)(<story>5__4)).AllowDynamicOptionIds))))));
							((Story)(<story>5__4)).Start();
							goto IL_1154;
						case 28:
							((Story)(<story>5__4)).OnStoryFinish = (Action<StoryFinishInfo>)(onStoryFinish);
							goto IL_1231;
						case 0:
						{
							Dictionary<string, object> dictionary = value;
							BlackboardSource localBlackboard2 = ((Story)(<story>5__4)).StoryInfo.localBlackboard;
							TraceRt.ViewEnter((510854120));
							BParamUtility.SetToBlackboard((Dictionary<string, object>)(dictionary), (IBlackboard)(localBlackboard2));
							TraceRt.ViewExit();
							goto IL_0ea4;
						}
						case 2:
						{
							EventSystem eventSystem4 = Singleton<EventSystem>.Instance;
							Scene scene4 = ((Entity)(self)).ClientScene();
							TraceRt.ViewEnter((192751004));
							ETTask eTTask7 = ((EventSystem)(eventSystem4)).PublishAsync((Scene)(scene4), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask7)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_1225;
						}
						case 12:
							flag = (byte)(1) != 0;
							break;
						case 23:
							num = (<>1__state = 5);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 24:
						{
							EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
							Scene scene3 = ((Entity)(self)).ClientScene();
							TraceRt.ViewEnter((285173921));
							ETTask eTTask6 = ((EventSystem)(eventSystem3)).PublishAsync((Scene)(scene3), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask6)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 23;
								continue;
							}
							goto IL_1056;
						}
						case 19:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 22:
							((Story)(<story>5__4)).IsCanSkip = ((((((CStoryLogicParam)(cStoryLogicParam)).SkipOne ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
							goto IL_11c2;
						case 26:
							((ETTask)(eTTask)).GetResult();
							goto IL_108a;
						case 17:
							if (args.StoryBlackBoardParams.TryGetValue(<storyId>5__2, out value))
							{
								num2 = 0;
								continue;
							}
							goto IL_0ea4;
						case 16:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 32:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0fed;
						case 31:
							cStoryLogicParam = ((StoryComponent)(self)).GetStoryFromLogicAndStoryId((storyData.LogicID), (<storyId>5__2));
							if (cStoryLogicParam != null)
							{
								num2 = 22;
								continue;
							}
							goto IL_11c2;
						default:
							if (num3 == ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 30;
								continue;
							}
							goto IL_108a;
						case 21:
							((Story)(<story>5__4)).OnAllCmdNodeFinish = (Action<StoryFinishInfo>)(args.OnStoryCmdNodesFinish);
							goto IL_1160;
						case 34:
						{
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = ((Entity)(self)).ClientScene();
							TraceRt.ViewEnter((239304081));
							ETTask eTTask5 = ((EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask5)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_0fed;
						}
						case 13:
							self.StoryStringReplacer = new StringReplacer(new ReplacementMethods(self, ((Story)(<story>5__4)).StoryInfo.localBlackboard));
							if (args.StoryBlackBoardParams != null)
							{
								num2 = 17;
								continue;
							}
							goto IL_0ea4;
						case 3:
							num2 = ((onStoryFinish != null) ? 28 : 33);
							continue;
						case 33:
							((Story)(<story>5__4)).OnStoryFinish = (Action<StoryFinishInfo>)(args.OnStoryFinish);
							goto IL_1231;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_1225;
						case 35:
							if (<hasLoading>5__3)
							{
								num2 = 24;
								continue;
							}
							goto IL_124d;
						case 15:
							((ETTask)(eTTask)).GetResult();
							goto IL_124d;
						case 25:
							((ETTask)(eTTask)).GetResult();
							goto IL_0fe1;
						case 1:
							((Story)(<story>5__4)).AllowDynamicOptionIds.AddRange(storyData.RandomChoiceList);
							goto IL_1115;
						case 14:
							((Story)(<story>5__4)).OnAllCmdNodeFinish = (Action<StoryFinishInfo>)(onStoryCmdNodesFinish);
							goto IL_1160;
						case 27:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_1056;
						case 29:
							((Story)(<story>5__4)).OnStoryDisposed = (System.Action)(onStoryDispose);
							num2 = ((onStoryCmdNodesFinish == null) ? 21 : 14);
							continue;
						case 10:
							if (<hasLoading>5__3)
							{
								num2 = 34;
								continue;
							}
							goto IL_0fe1;
						case 4:
							num2 = ((<story>5__4 != null) ? 13 : 35);
							continue;
						case 8:
							{
								flag = (byte)(0) != 0;
								break;
							}
							IL_1115:
							num2 = 9;
							continue;
							IL_1225:
							num2 = 26;
							continue;
							IL_0ea4:
							num2 = 3;
							continue;
							IL_0fe1:
							num2 = 12;
							continue;
							IL_1231:
							num2 = 29;
							continue;
							IL_124d:
							num2 = 8;
							continue;
							IL_1160:
							num2 = 18;
							continue;
							IL_1154:
							num2 = 10;
							continue;
							IL_0fed:
							num2 = 25;
							continue;
							IL_11c2:
							num2 = 7;
							continue;
							IL_108a:
							num2 = 4;
							continue;
							IL_1056:
							num2 = 15;
							continue;
						}
						break;
					}
					end_IL_0024:;
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					<story>5__4 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<story>5__4 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAndStartStoryList_TEST>d__69 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<int> storyIDs;

			public StoryComponent self;

			private List<int>.Enumerator <>7__wrap1;

			private List<CharacterTeamSlot> <copySlots>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<>7__wrap1 = storyIDs.GetEnumerator();
					}
					try
					{
						int num2;
						if (num == 0)
						{
							num2 = 1;
							goto IL_0065;
						}
						goto IL_0151;
						IL_0065:
						ETTask eTTask = default;
						ref <LoadAndStartStoryList_TEST>d__69 reference2 = default;
						List<CharacterTeamSlot> list2 = default;
						Func<CharacterTeamSlot, CharacterTeamSlot> func2 = default;
						int current = default;
						<>c__DisplayClass69_0 obj = default;
						while (true)
						{
							ref <LoadAndStartStoryList_TEST>d__69 reference;
							List<CharacterTeamSlot> list;
							Func<CharacterTeamSlot, CharacterTeamSlot> func;
							switch (num2)
							{
							case 6:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 5:
								((ETTask)(eTTask)).GetResult();
								((StoryComponent)(self)).CharacterSlots = (List<CharacterTeamSlot>)(<copySlots>5__3);
								<copySlots>5__3 = null;
								break;
							case 0:
								if (!<>7__wrap1.MoveNext())
								{
									goto end_IL_0065;
								}
								num2 = 2;
								continue;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0109;
							case 3:
								reference2.<copySlots>5__3 = ((IEnumerable<CharacterTeamSlot>)(((IEnumerable<CharacterTeamSlot>)(list2)).Select((Func<CharacterTeamSlot, CharacterTeamSlot>)(func2)))).ToList();
								((ETTask<bool>)(StoryComponentSystem.LoadAndStartStory((StoryComponent)(self), (current), (((byte)(0))) != 0, (new LogicStartArgs(0, (ESystemType)(0), ExprUtility.Multiply((-1691519837), (0)), 0, obj.<LoadAndStartStoryList_TEST>b__1, null, null, null, null, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0)), (Action<StoryFinishInfo>)(null), (System.Action)(null), (Action<StoryFinishInfo>)(null), (((byte)(1))) != 0, (List<int>)(null)))).Coroutine();
								eTTask = ((ETTask)(obj.tcs)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_0109;
							default:
								current = <>7__wrap1.Current;
								obj = new <>c__DisplayClass69_0();
								obj.tcs = ETTask.Create((((byte)(0))) != 0);
								reference = ref this;
								list = ((StoryComponent)(self)).CharacterSlots;
								func = <>c.<>9__69_0;
								if (func == null)
								{
									func2 = func;
									list2 = list;
									reference2 = ref reference;
									num2 = 4;
									continue;
								}
								goto IL_02af;
							case 4:
								{
									reference = ref reference2;
									list = list2;
									func = (<>c.<>9__69_0 = (CharacterTeamSlot item) => (CharacterTeamSlot)((CharacterTeamSlot)(item)).Clone());
									goto IL_02af;
								}
								IL_02af:
								func2 = func;
								list2 = list;
								reference2 = ref reference;
								num2 = 3;
								continue;
								IL_0109:
								num2 = 5;
								continue;
							}
							goto IL_0151;
							continue;
							end_IL_0065:
							break;
						}
						goto end_IL_005c;
						IL_0151:
						num2 = 0;
						goto IL_0065;
						end_IL_005c:;
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap1 = default;
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAndStartStoryLogic>d__62 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LogicStartArgs args;

			public StoryComponent self;

			public List<CStoryLogicParam> storyLogicCfgs;

			private <>c__DisplayClass62_0 <>8__1;

			private <>c__DisplayClass62_1 <>8__2;

			private CStoryLogicParam <firstStoryCfg>5__2;

			private bool <triggerCommandWhenAllEnd>5__3;

			private int <i>5__4;

			private CStoryLogicParam <cfg>5__5;

			private List<CharacterTeamSlot> <copySlots>5__6;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					ETTask eTTask = default;
					ref <LoadAndStartStoryLogic>d__62 reference8 = default;
					object obj2 = default;
					ref <LoadAndStartStoryLogic>d__62 reference2 = default;
					ref <LoadAndStartStoryLogic>d__62 reference7 = default;
					StoryComponent storyComponent2 = default;
					int num10 = default;
					int num9 = default;
					LogicStartArgs logicStartArgs2 = default;
					Action<StoryFinishInfo> action6 = default;
					System.Action action5 = default;
					int num5 = default;
					ref <LoadAndStartStoryLogic>d__62 reference4 = default;
					List<CharacterTeamSlot> list2 = default;
					Func<CharacterTeamSlot, CharacterTeamSlot> func2 = default;
					Action<StoryFinishInfo> action4 = default;
					ref <LoadAndStartStoryLogic>d__62 reference5 = default;
					int num4 = default;
					int num2;
					switch (num)
					{
					case 1:
						num2 = 14;
						goto IL_0030;
					default:
						num2 = 0;
						goto IL_0030;
					case 0:
						num2 = 4;
						goto IL_0030;
					case 2:
						{
							num2 = 5;
							break;
						}
						IL_0030:
						while (true)
						{
							ref <LoadAndStartStoryLogic>d__62 reference6;
							object obj;
							StoryComponent storyComponent;
							int num7;
							int num8;
							LogicStartArgs logicStartArgs;
							Action<StoryFinishInfo> action;
							System.Action action2;
							Action<StoryFinishInfo> action3;
							ref <LoadAndStartStoryLogic>d__62 reference;
							int num3;
							ref <LoadAndStartStoryLogic>d__62 reference3;
							List<CharacterTeamSlot> list;
							Func<CharacterTeamSlot, CharacterTeamSlot> func;
							switch (num2)
							{
							case 17:
								((ETTask)(eTTask)).GetResult();
								goto IL_04d1;
							case 12:
								reference8.<firstStoryCfg>5__2 = (CStoryLogicParam)obj2;
								if (<firstStoryCfg>5__2 != null)
								{
									reference2 = ref this;
									num2 = 18;
								}
								else
								{
									reference2 = ref this;
									num2 = 26;
								}
								continue;
							case 24:
								reference6 = ref reference7;
								obj = <>8__1.storyLogicCfgs[0];
								goto IL_08ce;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0596;
							case 3:
								storyComponent = storyComponent2;
								num7 = num10;
								num8 = num9;
								logicStartArgs = logicStartArgs2;
								action = action6;
								action2 = action5;
								action3 = (<>8__2.CS$<>8__locals1.<>9__3 = (StoryFinishInfo finishInfo) =>
								{
									int num11 = 2;
									Action<LogicFinishInfo> action8 = default;
									string branchId = default;
									while (true)
									{
										switch (num11)
										{
										case 0:
											action8(new LogicFinishInfo(<>8__2.CS$<>8__locals1.args.LogicID, <>8__2.CS$<>8__locals1.allStoryLs, branchId));
											goto case 1;
										default:
											<>8__2.CS$<>8__locals1.allStoryLs[finishInfo.StoryId] = finishInfo;
											if (<>8__2.CS$<>8__locals1.allStoryLs.Count != <>8__2.CS$<>8__locals1.storyLogicCfgs.Count)
											{
												return;
											}
											num11 = 4;
											break;
										case 1:
											num11 = 3;
											break;
										case 3:
											Log.Info((string)(ZString.Format((string)("[Cultivation][Story] 养成系统剧情 {0} 带功能的节点完成"), (<>8__2.CS$<>8__locals1.args.LogicID))));
											Log.Info((string)(ZString.Format((string)("[Cultivation][Story] cmdNodeFinishArgs:{0}"), (string)(finishInfo.ToString()))));
											return;
										case 4:
										{
											branchId = ZString.Format((string)("{0}_{1}"), (finishInfo.StoryId), (finishInfo.BranchId));
											Action<LogicFinishInfo> onAllCmdNodesFinish = <>8__2.CS$<>8__locals1.args.OnAllCmdNodesFinish;
											if (onAllCmdNodesFinish == null)
											{
												action8 = onAllCmdNodesFinish;
												num11 = 1;
											}
											else
											{
												action8 = onAllCmdNodesFinish;
												num11 = 0;
											}
											break;
										}
										}
									}
								});
								goto IL_0948;
							case 27:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 20:
								((StoryComponent)(<>8__2.CS$<>8__locals1.self)).PublishStoryLogicGroupEnded((<>8__2.CS$<>8__locals1.args.LogicID), (((byte)(0))) != 0);
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								goto end_IL_0030;
							case 16:
								num2 = ((num5 >= <>8__2.CS$<>8__locals1.storyLogicCfgs.Count) ? 20 : 13);
								continue;
							case 26:
								reference = ref reference2;
								num3 = 0;
								goto IL_08fa;
							case 2:
								Log.Info((string)(ZString.Format((string)("[Cultivation][Story] LoadAndStartStoryLogic 被中断，LogicID {0}，中断于 index {1}（剧情被强制销毁）"), (<>8__2.CS$<>8__locals1.args.LogicID), (<i>5__4))));
								num5 = ExprUtility.Add((<i>5__4), (1));
								goto IL_05c6;
							case 6:
								reference4.<copySlots>5__6 = ((IEnumerable<CharacterTeamSlot>)(((IEnumerable<CharacterTeamSlot>)(list2)).Select((Func<CharacterTeamSlot, CharacterTeamSlot>)(func2)))).ToList();
								if (!<>8__2.CS$<>8__locals1.allStoryLs.ContainsKey(((CStoryLogicParam)(<cfg>5__5)).StoryID))
								{
									num2 = 8;
									continue;
								}
								goto IL_01b0;
							case 8:
								<>8__2.CS$<>8__locals1.allStoryLs.Add(((CStoryLogicParam)(<cfg>5__5)).StoryID, null);
								goto IL_01b0;
							case 5:
								<>8__1.storyLogicCfgs = ((StoryComponent)(<>8__1.self)).GetStoryListFormLogicId((<>8__1.args.LogicID));
								goto IL_060f;
							case 1:
								if (<>8__1.storyLogicCfgs.Count <= ExprUtility.Multiply((-1691519837), (0)))
								{
									reference7 = ref this;
									num2 = 10;
								}
								else
								{
									reference7 = ref this;
									num2 = 24;
								}
								continue;
							case 18:
								reference = ref reference2;
								num3 = ((((CStoryLogicParam)(<firstStoryCfg>5__2)).AfterStoryCommandTriggerType == (afterStoryCommandTriggerType)(0)) ? 1 : 0);
								goto IL_08fa;
							case 25:
								if (!<triggerCommandWhenAllEnd>5__3)
								{
									num2 = 19;
									continue;
								}
								goto IL_04d1;
							case 13:
								((StoryComponent)(<>8__2.CS$<>8__locals1.self)).DisposePrepareStory((((CStoryLogicParam)(<>8__2.CS$<>8__locals1.storyLogicCfgs[num5])).StoryID));
								num5 += 1;
								goto IL_05c6;
							case 22:
								((ETTask<bool>)(StoryComponentSystem.LoadAndStartStory((StoryComponent)(storyComponent2), (num10), (((byte)num9)) != 0, (logicStartArgs2), (Action<StoryFinishInfo>)(action6), (System.Action)(action5), (Action<StoryFinishInfo>)(action4), (((<i>5__4 == <>8__2.CS$<>8__locals1.args.StartIndex) ? ((byte)1) : ((byte)0))) != 0, (List<int>)(null)))).Coroutine();
								eTTask = ((ETTask)(<>8__2.tcs)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 30;
									continue;
								}
								goto IL_0596;
							case 29:
								num2 = ((<i>5__4 < <>8__1.storyLogicCfgs.Count) ? 7 : 28);
								continue;
							case 10:
								reference6 = ref reference7;
								obj = null;
								goto IL_08ce;
							case 30:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								<>8__1 = new <>c__DisplayClass62_0();
								<>8__1.args = args;
								<>8__1.self = self;
								<>8__1.storyLogicCfgs = storyLogicCfgs;
								Log.Info((string)(ZString.Format((string)("[Cultivation][Story] LoadAndStartStoryLogic {0} index {1}"), (<>8__1.args.LogicID), (<>8__1.args.StartIndex))));
								if (<>8__1.storyLogicCfgs == null)
								{
									num2 = 5;
									continue;
								}
								goto IL_060f;
							case 14:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_04f5;
							case 15:
								storyComponent = <>8__2.CS$<>8__locals1.self;
								num7 = ((CStoryLogicParam)(<cfg>5__5)).StoryID;
								num8 = 0;
								logicStartArgs = <>8__2.CS$<>8__locals1.args;
								action = (StoryFinishInfo storyFinishInfo) =>
								{
									int num11 = 2;
									Action<StoryFinishInfo> action8 = default;
									while (true)
									{
										switch (num11)
										{
										case 6:
											<>8__2.signaled = (byte)(1) != 0;
											<>8__2.finishedNaturally = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
											goto IL_008e;
										case 3:
											num11 = 0;
											break;
										case 0:
											if (!<>8__2.signaled)
											{
												num11 = 6;
												break;
											}
											goto IL_008e;
										default:
										{
											Action<StoryFinishInfo> onStoryFinish = <>8__2.CS$<>8__locals1.args.OnStoryFinish;
											if (onStoryFinish == null)
											{
												action8 = onStoryFinish;
												num11 = 3;
											}
											else
											{
												action8 = onStoryFinish;
												num11 = 1;
											}
											break;
										}
										case 1:
											action8(storyFinishInfo);
											goto case 3;
										case 7:
											if (storyFinishInfo.BranchId != 0)
											{
												num11 = 4;
												break;
											}
											goto IL_00a2;
										case 4:
											<>8__2.CS$<>8__locals1.branchId = ZString.Format((string)("{0}_{1}"), (storyFinishInfo.StoryId), (storyFinishInfo.BranchId));
											goto IL_00a2;
										case 5:
											{
												((StoryComponent)(<>8__2.CS$<>8__locals1.self)).DisposeStory((storyFinishInfo.StoryId));
												((ETTask)(<>8__2.tcs)).SetResult();
												return;
											}
											IL_008e:
											num11 = 7;
											break;
											IL_00a2:
											num11 = 5;
											break;
										}
									}
								};
								action2 = () =>
								{
									int num11 = 0;
									while (true)
									{
										switch (num11)
										{
										default:
											if (<>8__2.signaled)
											{
												return;
											}
											break;
										case 1:
											<>8__2.signaled = (byte)(1) != 0;
											<>8__2.finishedNaturally = (byte)(0) != 0;
											((ETTask)(<>8__2.tcs)).SetResult();
											return;
										}
										num11 = 1;
									}
								};
								action3 = <>8__2.CS$<>8__locals1.<>9__3;
								if (action3 == null)
								{
									action4 = action3;
									action5 = action2;
									action6 = action;
									logicStartArgs2 = logicStartArgs;
									num9 = num8;
									num10 = num7;
									storyComponent2 = storyComponent;
									num2 = 3;
									continue;
								}
								goto IL_0948;
							case 21:
								reference3 = ref reference4;
								list = list2;
								func = (<>c.<>9__62_0 = (CharacterTeamSlot item) => (CharacterTeamSlot)((CharacterTeamSlot)(item)).Clone());
								goto IL_091c;
							case 9:
							{
								((StoryComponent)(<>8__2.CS$<>8__locals1.self)).CharacterSlots = (List<CharacterTeamSlot>)(<copySlots>5__6);
								<>8__2 = null;
								<cfg>5__5 = null;
								<copySlots>5__6 = null;
								int num6 = <i>5__4;
								<i>5__4 = num6 + (1);
								goto IL_05ae;
							}
							case 11:
								reference5.<triggerCommandWhenAllEnd>5__3 = (byte)num4 != 0;
								<>8__1.allStoryLs = new Dictionary<int, StoryFinishInfo>();
								<>8__1.branchId = null;
								<i>5__4 = <>8__1.args.StartIndex;
								goto IL_05ae;
							case 23:
								((ETTask)(eTTask)).GetResult();
								num2 = (<>8__2.finishedNaturally ? 25 : 2);
								continue;
							case 19:
								eTTask = ((ETTask)(StoryComponentSystem.TriggerAfterStoryCommand((StoryComponent)(<>8__2.CS$<>8__locals1.self), (CStoryLogicParam)(<cfg>5__5)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 27;
									continue;
								}
								goto IL_04f5;
							case 7:
								<>8__2 = new <>c__DisplayClass62_1();
								<>8__2.CS$<>8__locals1 = <>8__1;
								<cfg>5__5 = <>8__2.CS$<>8__locals1.storyLogicCfgs[<i>5__4];
								<>8__2.tcs = ETTask.Create((((byte)(0))) != 0);
								<>8__2.signaled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								<>8__2.finishedNaturally = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								reference3 = ref this;
								list = ((StoryComponent)(<>8__2.CS$<>8__locals1.self)).CharacterSlots;
								func = <>c.<>9__62_0;
								if (func == null)
								{
									func2 = func;
									list2 = list;
									reference4 = ref reference3;
									num2 = 21;
									continue;
								}
								goto IL_091c;
							case 28:
								{
									List<CStoryLogicParam>.Enumerator enumerator = <>8__1.storyLogicCfgs.GetEnumerator();
									try
									{
										while (true)
										{
											IL_09a2:
											num2 = 0;
											while (true)
											{
												switch (num2)
												{
												case 0:
													if (!enumerator.MoveNext())
													{
														goto end_IL_097d;
													}
													num2 = 1;
													continue;
												}
												CStoryLogicParam current = enumerator.Current;
												((StoryComponent)(<>8__1.self)).DisposePrepareStory((((CStoryLogicParam)(current)).StoryID));
												goto IL_09a2;
												continue;
												end_IL_097d:
												break;
											}
											break;
										}
									}
									finally
									{
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											default:
												if (num < 0)
												{
													goto IL_0a1e;
												}
												break;
											case 1:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											}
											break;
											IL_0a1e:
											num2 = 1;
										}
									}
									num2 = 1;
									break;
								}
								IL_08fa:
								num4 = num3;
								reference5 = ref reference;
								num2 = 11;
								continue;
								IL_04d1:
								num2 = 9;
								continue;
								IL_05ae:
								num2 = 29;
								continue;
								IL_091c:
								func2 = func;
								list2 = list;
								reference4 = ref reference3;
								num2 = 6;
								continue;
								IL_04f5:
								num2 = 17;
								continue;
								IL_0948:
								action4 = action3;
								action5 = action2;
								action6 = action;
								logicStartArgs2 = logicStartArgs;
								num9 = num8;
								num10 = num7;
								storyComponent2 = storyComponent;
								num2 = 22;
								continue;
								IL_0596:
								num2 = 23;
								continue;
								IL_08ce:
								obj2 = obj;
								reference8 = ref reference6;
								num2 = 12;
								continue;
								IL_060f:
								num2 = 1;
								continue;
								IL_01b0:
								num2 = 15;
								continue;
								IL_05c6:
								num2 = 16;
								continue;
							}
							goto end_IL_07d0;
							continue;
							end_IL_0030:
							break;
						}
						goto end_IL_0024;
						end_IL_07d0:
						break;
					}
					Action<LogicFinishInfo> action7 = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							((StoryComponent)(<>8__1.self)).ClearConversationRecord();
							((EventDispatcherComponent)(((Entity)(((Entity)(<>8__1.self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_StoryFinish
							{
								Type = 0,
								Id = <>8__1.args.LogicID
							}));
							if (<triggerCommandWhenAllEnd>5__3)
							{
								num2 = 8;
								continue;
							}
							goto IL_0b61;
						case 0:
							action7(new LogicFinishInfo(<>8__1.args.LogicID, <>8__1.allStoryLs, <>8__1.branchId));
							goto case 6;
						case 6:
							num2 = 3;
							continue;
						case 8:
							eTTask = ((ETTask)(StoryComponentSystem.TriggerAfterStoryCommand((StoryComponent)(<>8__1.self), (CStoryLogicParam)(<firstStoryCfg>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0ae0;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto IL_0b61;
						case 2:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0ae0;
						default:
						{
							Action<LogicFinishInfo> onStoryLogicFinish = <>8__1.args.OnStoryLogicFinish;
							if (onStoryLogicFinish == null)
							{
								action7 = onStoryLogicFinish;
								num2 = 6;
							}
							else
							{
								action7 = onStoryLogicFinish;
								num2 = 0;
							}
							continue;
						}
						case 4:
							{
								((StoryComponent)(<>8__1.self)).PublishStoryLogicGroupEnded((<>8__1.args.LogicID), (((byte)(1))) != 0);
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0b61:
							num2 = 4;
							continue;
							IL_0ae0:
							num2 = 7;
							continue;
						}
						break;
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>8__1 = null;
					<firstStoryCfg>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<firstStoryCfg>5__2 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAndStartStory_TEST>d__58 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LogicStartArgs args;

			public StoryComponent self;

			public int storyId;

			public Func<ETTask> action;

			private <>c__DisplayClass58_0 <>8__1;

			public bool force;

			public List<int> allowDynamicChoices;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 5 : 8);
					ETTask eTTask2 = default;
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((num == (1)) ? 0 : 2);
							continue;
						case 9:
							((ETTask)(eTTask2)).GetResult();
							goto IL_0197;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 3:
							eTTask = ((ETTask<bool>)(StoryComponentSystem.LoadAndStartStory((StoryComponent)(<>8__1.self), (<>8__1.storyId), ((force ? ((byte)1) : ((byte)0))) != 0, (<>8__1.args), (Action<StoryFinishInfo>)((Action<StoryFinishInfo>)((StoryFinishInfo storyFinishInfo) =>
							{
								int num3 = 4;
								Action<LogicFinishInfo> action = default;
								string branchId = default;
								Action<StoryFinishInfo> action2 = default;
								while (true)
								{
									switch (num3)
									{
									case 5:
										action(new LogicFinishInfo(<>8__1.args.LogicID, null, branchId));
										goto case 3;
									default:
									{
										Action<StoryFinishInfo> onStoryFinish = <>8__1.args.OnStoryFinish;
										if (onStoryFinish == null)
										{
											action2 = onStoryFinish;
											num3 = 2;
										}
										else
										{
											action2 = onStoryFinish;
											num3 = 1;
										}
										break;
									}
									case 1:
										action2(storyFinishInfo);
										goto case 2;
									case 3:
										num3 = 0;
										break;
									case 2:
										num3 = 6;
										break;
									case 6:
									{
										branchId = ZString.Format((string)("{0}_{1}"), (storyFinishInfo.StoryId), (storyFinishInfo.BranchId));
										Action<LogicFinishInfo> onStoryLogicFinish = <>8__1.args.OnStoryLogicFinish;
										if (onStoryLogicFinish == null)
										{
											action = onStoryLogicFinish;
											num3 = 3;
										}
										else
										{
											action = onStoryLogicFinish;
											num3 = 5;
										}
										break;
									}
									case 0:
										((StoryComponent)(<>8__1.self)).DisposeStory((<>8__1.storyId));
										return;
									}
								}
							})), (System.Action)(null), (Action<StoryFinishInfo>)(null), (((byte)(1))) != 0, (List<int>)(allowDynamicChoices)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_005e;
						case 8:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a3;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005e;
						case 1:
							eTTask2 = ((ETTask)(action())).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01a3;
						case 6:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							<>8__1 = new <>c__DisplayClass58_0();
							<>8__1.args = args;
							<>8__1.self = self;
							<>8__1.storyId = storyId;
							if (action != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0197;
						case 7:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0197:
							num2 = 3;
							continue;
							IL_01a3:
							num2 = 9;
							continue;
							IL_005e:
							num2 = 7;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadStory>d__57 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Story> <>t__builder;

			public StoryComponent self;

			public int storyId;

			public bool prepare;

			public bool force;

			private Story <story>5__2;

			private Story <>7__wrap2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Story story;
				try
				{
					int num2 = ((num == 0) ? 11 : 15);
					StoryInfo storyInfo = default;
					Story story4 = default;
					ETTask<StoryInfo> eTTask = default;
					Story story3 = default;
					TriggerGroupInfo current = default;
					while (true)
					{
						Story story2;
						switch (num2)
						{
						case 8:
						{
							Story story7 = <story>5__2;
							BlackboardSource localBlackboard2 = storyInfo.localBlackboard;
							TraceRt.ViewEnter((294498261));
							BattleAPI.BindStorySelf((IUniAgent)(story7), (IBlackboard)(localBlackboard2));
							TraceRt.ViewExit();
							goto IL_03a7;
						}
						case 1:
							story2 = ((StoryComponent)(self)).GetPrepareStory((storyId), (((byte)(0))) != 0);
							goto IL_043d;
						case 3:
							story = ((StoryComponent)(self)).GetStory((storyId));
							break;
						case 7:
							Log.LogError((string)(ZString.Format((string)("Story not found! id: {0}"), (storyId))));
							story = null;
							break;
						case 0:
							num2 = (((StoryComponent)(self)).ContainsPrepareStory((storyId)) ? 16 : 6);
							continue;
						case 9:
							((StoryComponent)(self)).AddStory((Story)(story4), (((byte)(0))) != 0);
							goto IL_0417;
						case 5:
						{
							StoryInfo storyInfo2 = ((ETTask<StoryInfo>)(eTTask)).GetResult();
							((Story)(<>7__wrap2)).StoryInfo = (StoryInfo)(storyInfo2);
							<>7__wrap2 = null;
							storyInfo = ((Story)(<story>5__2)).StoryInfo;
							num2 = ((storyInfo == null) ? 7 : 13);
							continue;
						}
						default:
							num2 = (((StoryComponent)(self)).ContainsStory((storyId)) ? 3 : 0);
							continue;
						case 14:
							story2 = ((StoryComponent)(self)).GetPrepareStory((storyId), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_043d;
						case 12:
							story4 = story3;
							if (!prepare)
							{
								num2 = 9;
								continue;
							}
							goto IL_0417;
						case 6:
						{
							Log.Info((string)(ZString.Format((string)("<color=#ff0>LoadAndStartStory</color>:{0}"), (storyId))));
							StoryComponent storyComponent = self;
							int num3 = 0;
							TraceRt.ViewEnter((104685297));
							Story story5 = ((Entity)(storyComponent)).AddChild<Story>((((byte)num3)) != 0);
							TraceRt.ViewExit();
							<story>5__2 = story5;
							((Story)(<story>5__2)).StoryFinishInfo = (StoryFinishInfo)(new StoryFinishInfo(storyId));
							Story story6 = <story>5__2;
							TraceRt.ViewEnter((335190621));
							BattleAPI.AddStoryBlackboard((IUniAgent)(story6));
							TraceRt.ViewExit();
							string text = ((StoryComponent)(self)).GetStoryGraphPath((storyId));
							<>7__wrap2 = <story>5__2;
							eTTask = ((ETTask<StoryInfo>)(StoryComponentSystem.LoadStoryGraphAsync((StoryComponent)(self), (string)(text)))).GetAwaiter();
							if (!((ETTask<StoryInfo>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_013a;
						}
						case 11:
							eTTask = (ETTask<StoryInfo>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013a;
						case 16:
							num2 = (prepare ? 1 : 14);
							continue;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Story>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<StoryInfo>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							story = story4;
							break;
						case 13:
							if (!self.bGlobalMode)
							{
								num2 = 8;
								continue;
							}
							goto IL_03a7;
						case 2:
							{
								List<TriggerGroupInfo>.Enumerator enumerator = ((Story)(<story>5__2)).StoryInfo.triggerGroups.GetEnumerator();
								try
								{
									while (true)
									{
										switch (0)
										{
										default:
											if (!enumerator.MoveNext())
											{
												break;
											}
											num2 = 1;
											while (true)
											{
												switch (num2)
												{
												default:
													current = enumerator.Current;
													if (current.graphs != null)
													{
														goto IL_04a6;
													}
													break;
												case 0:
												{
													List<TriggerGraph>.Enumerator enumerator2 = current.graphs.GetEnumerator();
													try
													{
														while (true)
														{
															IL_0540:
															num2 = 0;
															while (true)
															{
																switch (num2)
																{
																case 0:
																	if (!enumerator2.MoveNext())
																	{
																		goto end_IL_04c6;
																	}
																	num2 = 1;
																	continue;
																}
																TriggerGraph current2 = enumerator2.Current;
																BlackboardSource localBlackboard = ((Story)(<story>5__2)).StoryInfo.localBlackboard;
																TraceRt.ViewEnter((323173853));
																((Graph)(current2)).localBlackboard = (BlackboardSource)(localBlackboard);
																TraceRt.ViewExit();
																current2.storyType = (int)((Story)(<story>5__2)).StoryInfo.storytype;
																goto IL_0540;
																continue;
																end_IL_04c6:
																break;
															}
															break;
														}
													}
													finally
													{
														num2 = 0;
														while (true)
														{
															switch (num2)
															{
															case 1:
																((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																break;
															default:
																if (num < ExprUtility.Multiply((-1691519837), (0)))
																{
																	num2 = 1;
																	continue;
																}
																break;
															}
															break;
														}
													}
													break;
												}
												}
												break;
												IL_04a6:
												num2 = 0;
											}
											continue;
										}
										break;
									}
								}
								finally
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										case 1:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										default:
											if (num < 0)
											{
												num2 = 1;
												continue;
											}
											break;
										}
										break;
									}
								}
								num2 = 2;
								while (true)
								{
									switch (num2)
									{
									case 1:
										if (((StoryComponent)(self)).AddStory((Story)(<story>5__2), ((force ? ((byte)1) : ((byte)0))) != 0))
										{
											num2 = 5;
											continue;
										}
										goto IL_068d;
									case 5:
										story = <story>5__2;
										break;
									default:
										num2 = (prepare ? 0 : 1);
										continue;
									case 0:
										if (((StoryComponent)(self)).AddPrepareStory((Story)(<story>5__2), ((force ? ((byte)1) : ((byte)0))) != 0))
										{
											num2 = 3;
											continue;
										}
										goto IL_068d;
									case 3:
										story = <story>5__2;
										break;
									case 4:
										{
											story = null;
											break;
										}
										IL_068d:
										num2 = 4;
										continue;
									}
									break;
								}
								break;
							}
							IL_043d:
							story3 = story2;
							num2 = 12;
							continue;
							IL_0417:
							num2 = 4;
							continue;
							IL_013a:
							num2 = 5;
							continue;
							IL_03a7:
							num2 = 2;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<story>5__2 = null;
					((ETAsyncTaskMethodBuilder<Story>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<story>5__2 = null;
				((ETAsyncTaskMethodBuilder<Story>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Story)(story));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Story>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadStoryGraphAsync>d__118 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<StoryInfo> <>t__builder;

			public string pPath;

			private LoadStoryGraphJob <job>5__2;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryInfo result;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					TaskAwaiter taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder<StoryInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
							return;
						default:
						{
							<job>5__2 = new LoadStoryGraphJob
							{
								ProfilerTag = "LoadStoryGraphJob",
								path = pPath
							};
							LoadStoryGraphJob loadStoryGraphJob = <job>5__2;
							TraceRt.ViewEnter((33934796));
							((DeserializeJobBase)(loadStoryGraphJob)).ScheduleParallel();
							TraceRt.ViewExit();
							taskAwaiter = ((DeserializeJobBase)(<job>5__2)).WaitForComplete().GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_013e;
						}
						case 1:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_013e;
						case 2:
							{
								taskAwaiter.GetResult();
								result = <job>5__2.Result;
								break;
							}
							IL_013e:
							num2 = 2;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<job>5__2 = null;
					((ETAsyncTaskMethodBuilder<StoryInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<job>5__2 = null;
				((ETAsyncTaskMethodBuilder<StoryInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((StoryInfo)(result));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<StoryInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayStoryList>d__158 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LogicStartArgs args;

			public StoryComponent self;

			public List<PlayStoryData> storyIdList;

			private <>c__DisplayClass158_0 <>8__1;

			private <>c__DisplayClass158_1 <>8__2;

			private int <i>5__2;

			private List<CharacterTeamSlot> <copySlots>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 15 : 8);
					int num4 = default;
					ref <PlayStoryList>d__158 reference2 = default;
					List<CharacterTeamSlot> list2 = default;
					ETTask eTTask = default;
					StoryComponent storyComponent = default;
					PlayStoryData playStoryData = default;
					int num3 = default;
					LogicStartArgs logicStartArgs = default;
					Action<StoryFinishInfo> action2 = default;
					System.Action action3 = default;
					PlayStoryData playStoryData2 = default;
					Func<CharacterTeamSlot, CharacterTeamSlot> func2 = default;
					Action<StoryFinishInfo> action4 = default;
					Action<LogicFinishInfo> action = default;
					while (true)
					{
						ref <PlayStoryList>d__158 reference;
						List<CharacterTeamSlot> list;
						Func<CharacterTeamSlot, CharacterTeamSlot> func;
						StoryComponent storyComponent2;
						PlayStoryData playStoryData3;
						int num6;
						LogicStartArgs logicStartArgs2;
						Action<StoryFinishInfo> action5;
						System.Action action6;
						Action<StoryFinishInfo> action7;
						switch (num2)
						{
						case 3:
							((StoryComponent)(<>8__2.CS$<>8__locals1.self)).PublishStoryLogicGroupEnded((<>8__2.CS$<>8__locals1.args.LogicID), (((byte)(0))) != 0);
							flag = (byte)(0) != 0;
							break;
						case 7:
							Log.Info((string)(ZString.Format((string)("[Cultivation][Story] LoadAndStartStoryLogic 被中断，LogicID {0}，中断于 index {1}（剧情被强制销毁）"), (<>8__2.CS$<>8__locals1.args.LogicID), (<i>5__2))));
							num4 = <i>5__2 + ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_05d1;
						case 9:
							reference = ref reference2;
							list = list2;
							func = (<>c.<>9__158_0 = (CharacterTeamSlot item) => (CharacterTeamSlot)((CharacterTeamSlot)(item)).Clone());
							goto IL_05fb;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05dd;
						case 5:
							num2 = ((<i>5__2 < <>8__1.storyIdList.Count) ? 6 : 1);
							continue;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							<>8__1 = new <>c__DisplayClass158_0();
							<>8__1.args = args;
							<>8__1.self = self;
							<>8__1.storyIdList = storyIdList;
							Log.Info((string)(ZString.Format((string)("[Cultivation][Story] LoadAndStartStoryLogic {0} index {1}"), (<>8__1.args.LogicID), (<>8__1.args.StartIndex))));
							<>8__1.allStoryLs = new Dictionary<int, StoryFinishInfo>();
							<>8__1.branchId = null;
							<i>5__2 = <>8__1.args.StartIndex;
							goto IL_05b9;
						case 2:
							storyComponent2 = storyComponent;
							playStoryData3 = playStoryData;
							num6 = num3;
							logicStartArgs2 = logicStartArgs;
							action5 = action2;
							action6 = action3;
							action7 = (<>8__2.CS$<>8__locals1.<>9__3 = (StoryFinishInfo finishInfo) =>
							{
								int num7 = 0;
								string branchId = default;
								Action<LogicFinishInfo> action8 = default;
								while (true)
								{
									switch (num7)
									{
									case 4:
									{
										branchId = ZString.Format((string)("{0}_{1}"), (finishInfo.StoryId), (finishInfo.BranchId));
										Action<LogicFinishInfo> onAllCmdNodesFinish = <>8__2.CS$<>8__locals1.args.OnAllCmdNodesFinish;
										if (onAllCmdNodesFinish == null)
										{
											action8 = onAllCmdNodesFinish;
											num7 = 3;
										}
										else
										{
											action8 = onAllCmdNodesFinish;
											num7 = 1;
										}
										break;
									}
									case 1:
										action8(new LogicFinishInfo(<>8__2.CS$<>8__locals1.args.LogicID, <>8__2.CS$<>8__locals1.allStoryLs, branchId));
										goto case 3;
									default:
										<>8__2.CS$<>8__locals1.allStoryLs[finishInfo.StoryId] = finishInfo;
										if (<>8__2.CS$<>8__locals1.allStoryLs.Count != <>8__2.CS$<>8__locals1.storyIdList.Count)
										{
											return;
										}
										num7 = 4;
										break;
									case 2:
										Log.Info((string)(ZString.Format((string)("[Cultivation][Story] 养成系统剧情 {0} 带功能的节点完成"), (<>8__2.CS$<>8__locals1.args.LogicID))));
										Log.Info((string)(ZString.Format((string)("[Cultivation][Story] cmdNodeFinishArgs:{0}"), (string)(finishInfo.ToString()))));
										return;
									case 3:
										num7 = 2;
										break;
									}
								}
							});
							goto IL_0627;
						case 6:
							<>8__2 = new <>c__DisplayClass158_1();
							<>8__2.CS$<>8__locals1 = <>8__1;
							playStoryData2 = <>8__2.CS$<>8__locals1.storyIdList[<i>5__2];
							<>8__2.tcs = ETTask.Create((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							<>8__2.signaled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							<>8__2.finishedNaturally = (byte)(0) != 0;
							reference = ref this;
							list = ((StoryComponent)(<>8__2.CS$<>8__locals1.self)).CharacterSlots;
							func = <>c.<>9__158_0;
							if (func == null)
							{
								func2 = func;
								list2 = list;
								reference2 = ref reference;
								num2 = 9;
								continue;
							}
							goto IL_05fb;
						case 10:
							reference2.<copySlots>5__3 = ((IEnumerable<CharacterTeamSlot>)(((IEnumerable<CharacterTeamSlot>)(list2)).Select((Func<CharacterTeamSlot, CharacterTeamSlot>)(func2)))).ToList();
							<>8__2.CS$<>8__locals1.allStoryLs.TryAdd(playStoryData2.StoryID, null);
							storyComponent2 = <>8__2.CS$<>8__locals1.self;
							playStoryData3 = playStoryData2;
							num6 = 0;
							logicStartArgs2 = <>8__2.CS$<>8__locals1.args;
							action5 = (StoryFinishInfo storyFinishInfo) =>
							{
								int num7 = 3;
								Action<StoryFinishInfo> action8 = default;
								while (true)
								{
									switch (num7)
									{
									case 2:
										num7 = 0;
										break;
									case 0:
										if (!<>8__2.signaled)
										{
											num7 = 7;
											break;
										}
										goto IL_003e;
									case 7:
										<>8__2.signaled = (byte)(1) != 0;
										<>8__2.finishedNaturally = (byte)(1) != 0;
										goto IL_003e;
									case 5:
										action8(storyFinishInfo);
										goto case 2;
									default:
									{
										Action<StoryFinishInfo> onStoryFinish = <>8__2.CS$<>8__locals1.args.OnStoryFinish;
										if (onStoryFinish == null)
										{
											action8 = onStoryFinish;
											num7 = 2;
										}
										else
										{
											action8 = onStoryFinish;
											num7 = 5;
										}
										break;
									}
									case 4:
										<>8__2.CS$<>8__locals1.branchId = ZString.Format((string)("{0}_{1}"), (storyFinishInfo.StoryId), (storyFinishInfo.BranchId));
										goto IL_002e;
									case 6:
										if (storyFinishInfo.BranchId != 0)
										{
											num7 = 4;
											break;
										}
										goto IL_002e;
									case 1:
										{
											((StoryComponent)(<>8__2.CS$<>8__locals1.self)).DisposeStory((storyFinishInfo.StoryId));
											((ETTask)(<>8__2.tcs)).SetResult();
											EventSystem eventSystem = Singleton<EventSystem>.Instance;
											Scene scene = ((Entity)(<>8__2.CS$<>8__locals1.self)).ClientScene();
											Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
											{
												Type = (EGuideTriggerType)ExprUtility.Xor((-2097817526), (-2097817525)),
												Args = GuideTriggerArgs.ForStoryFinished((storyFinishInfo.StoryId))
											};
											TraceRt.ViewEnter((520732489));
											((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_NewbieGuideTrigger));
											TraceRt.ViewExit();
											return;
										}
										IL_002e:
										num7 = 1;
										break;
										IL_003e:
										num7 = 6;
										break;
									}
								}
							};
							action6 = () =>
							{
																goto __obf_state_151_default;
								__obf_state_151_0:
									<>8__2.signaled = (byte)(1) != 0;
									<>8__2.finishedNaturally = (byte)(0) != 0;
									((ETTask)(<>8__2.tcs)).SetResult();
									return;
								__obf_state_151_default:
									if (<>8__2.signaled)
									{
										return;
									}
									goto __obf_state_151_0;


							};
							action7 = <>8__2.CS$<>8__locals1.<>9__3;
							if (action7 == null)
							{
								action4 = action7;
								action3 = action6;
								action2 = action5;
								logicStartArgs = logicStartArgs2;
								num3 = num6;
								playStoryData = playStoryData3;
								storyComponent = storyComponent2;
								num2 = 2;
								continue;
							}
							goto IL_0627;
						case 0:
						{
							((StoryComponent)(<>8__2.CS$<>8__locals1.self)).CharacterSlots = (List<CharacterTeamSlot>)(<copySlots>5__3);
							<>8__2 = null;
							<copySlots>5__3 = null;
							int num5 = <i>5__2;
							<i>5__2 = ExprUtility.Add((num5), (1));
							goto IL_05b9;
						}
						case 4:
							((ETTask)(eTTask)).GetResult();
							num2 = ((!<>8__2.finishedNaturally) ? 7 : 0);
							continue;
						case 11:
							num2 = ((num4 < <>8__2.CS$<>8__locals1.storyIdList.Count) ? 14 : 3);
							continue;
						case 14:
							((StoryComponent)(<>8__2.CS$<>8__locals1.self)).DisposePrepareStory((<>8__2.CS$<>8__locals1.storyIdList[num4].StoryID));
							num4 = ExprUtility.Add((num4), (1));
							goto IL_05d1;
						case 12:
							((ETTask<bool>)(StoryComponentSystem.LoadAndStartStory((StoryComponent)(storyComponent), (PlayStoryData)(playStoryData), (((byte)num3)) != 0, (logicStartArgs), (Action<StoryFinishInfo>)(action2), (System.Action)(action3), (Action<StoryFinishInfo>)(action4), (((<i>5__2 == <>8__2.CS$<>8__locals1.args.StartIndex) ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
							eTTask = ((ETTask)(<>8__2.tcs)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_05dd;
						case 1:
							{
								List<PlayStoryData>.Enumerator enumerator = <>8__1.storyIdList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0681:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (!enumerator.MoveNext())
												{
													goto end_IL_065c;
												}
												num2 = 1;
												continue;
											}
											PlayStoryData current = enumerator.Current;
											((StoryComponent)(<>8__1.self)).DisposePrepareStory((current.StoryID));
											goto IL_0681;
											continue;
											end_IL_065c:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num < 0)
											{
												goto IL_06d0;
											}
											break;
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_06d0:
										num2 = 0;
									}
								}
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									case 0:
										num2 = 2;
										continue;
									case 3:
										action(new LogicFinishInfo(<>8__1.args.LogicID, <>8__1.allStoryLs, <>8__1.branchId));
										goto case 0;
									default:
									{
										Action<LogicFinishInfo> onStoryLogicFinish = <>8__1.args.OnStoryLogicFinish;
										if (onStoryLogicFinish == null)
										{
											action = onStoryLogicFinish;
											num2 = 0;
										}
										else
										{
											action = onStoryLogicFinish;
											num2 = 3;
										}
										continue;
									}
									case 2:
										((StoryComponent)(<>8__1.self)).ClearConversationRecord();
										((EventDispatcherComponent)(((Entity)(((Entity)(<>8__1.self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_StoryFinish
										{
											Type = 0,
											Id = <>8__1.args.LogicID
										}));
										((StoryComponent)(<>8__1.self)).PublishStoryLogicGroupEnded((<>8__1.args.LogicID), (((byte)(1))) != 0);
										flag = (byte)(1) != 0;
										break;
									}
									break;
								}
								break;
							}
							IL_05d1:
							num2 = 11;
							continue;
							IL_05dd:
							num2 = 4;
							continue;
							IL_05fb:
							func2 = func;
							list2 = list;
							reference2 = ref reference;
							num2 = 10;
							continue;
							IL_0627:
							action4 = action7;
							action3 = action6;
							action2 = action5;
							logicStartArgs = logicStartArgs2;
							num3 = num6;
							playStoryData = playStoryData3;
							storyComponent = storyComponent2;
							num2 = 12;
							continue;
							IL_05b9:
							num2 = 5;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PrepareLogic>d__124 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public StoryComponent self;

			public int logicId;

			public int startIndex;

			private List<CStoryLogicParam> <storyList>5__2;

			private int <i>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 6 : 9);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 10:
							flag = (byte)(1) != 0;
							break;
						default:
							<storyList>5__2 = ((StoryComponent)(self)).GetStoryListFormLogicId((logicId));
							if (<storyList>5__2 != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0210;
						case 8:
						{
							CStoryLogicParam cStoryLogicParam = <storyList>5__2[<i>5__3];
							eTTask = ((ETTask<bool>)(((StoryComponent)(self)).PrepareStory((((CStoryLogicParam)(cStoryLogicParam)).StoryID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_016a;
						}
						case 11:
							<i>5__3 = startIndex;
							goto IL_0120;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							num2 = ((startIndex >= <storyList>5__2.Count) ? 4 : 11);
							continue;
						case 7:
							if (<storyList>5__2.Count == 0)
							{
								goto IL_0210;
							}
							num2 = 13;
							continue;
						case 6:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016a;
						case 1:
							num2 = ((<i>5__3 < <storyList>5__2.Count) ? 8 : 5);
							continue;
						case 3:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 12:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 10 : 0);
							continue;
						case 0:
						{
							int num3 = <i>5__3;
							<i>5__3 = num3 + (1);
							goto IL_0120;
						}
						case 5:
							{
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_0120:
							num2 = 1;
							continue;
							IL_016a:
							num2 = 12;
							continue;
							IL_0210:
							num2 = 3;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<storyList>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<storyList>5__2 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PrepareStory>d__125 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public StoryComponent self;

			public int storyId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 8 : 0);
					ETTask<bool> eTTask = default;
					ETTask<Story> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (num == (1))
							{
								num2 = 5;
							}
							else
							{
								num2 = (Define.UsePrepareStory ? 2 : 4);
							}
							continue;
						case 7:
							eTTask = ((ETTask<bool>)(((Story)(((ETTask<Story>)(eTTask2)).GetResult())).PrepareStory())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_007e;
						case 1:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask2 = ((ETTask<Story>)(((StoryComponent)(self)).LoadStory((storyId), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask<Story>)(eTTask2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_011e;
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 0:
							eTTask2 = (ETTask<Story>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011e;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Story>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007e;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_007e:
							num2 = 3;
							continue;
							IL_011e:
							num2 = 7;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PublishStoryShowLoading>d__139 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryComponent self;

			public CStoryLoading matchloading;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 4 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 6:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 7:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(self)).ClientScene();
							Evt_ShowLoadingWithOptions evt_ShowLoadingWithOptions = new Evt_ShowLoadingWithOptions
							{
								Options = new LoadingOptions
								{
									UIPath = ((CStoryLoading)(matchloading)).UIPath,
									Param = ((CStoryLoading)(matchloading)).OpenParam
								}
							};
							TraceRt.ViewEnter((470647228));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowLoadingWithOptions));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								break;
							}
							goto IL_02a7;
						}
						case 5:
						{
							EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
							Scene scene3 = ((Entity)(self)).ClientScene();
							Evt_ShowLoading evt_ShowLoading = new Evt_ShowLoading
							{
								UIPath = ((CStoryLoading)(matchloading)).UIPath
							};
							TraceRt.ViewEnter((299520202));
							ETTask eTTask4 = ((EventSystem)(eventSystem3)).PublishAsync((Scene)(scene3), (evt_ShowLoading));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask4)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_029b;
						}
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02a7;
						case 8:
						{
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = ((Entity)(self)).ClientScene();
							Evt_CloseTransitionUIPanels evt_CloseTransitionUIPanels = new Evt_CloseTransitionUIPanels
							{
								OpeningPanelName = ((CStoryLoading)(matchloading)).UIPath
							};
							TraceRt.ViewEnter((411786259));
							ETTask eTTask3 = ((EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (evt_CloseTransitionUIPanels));
							TraceRt.ViewExit();
							((ETTask)(eTTask3)).Coroutine();
							num2 = ((((CStoryLoading)(matchloading)).OpenParam == null) ? 5 : 7);
							break;
						}
						default:
							num2 = ((num != (1)) ? 8 : 2);
							break;
						case 4:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_029b;
							}
							IL_02a7:
							num2 = 9;
							break;
							IL_029b:
							num2 = 6;
							break;
						}
						continue;
						end_IL_0030:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SaveStoryDetailToServer>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Story story;

			public StoryComponent self;

			public StoryFinishInfo finishInfo;

			private long <storyInstanceId>5__2;

			private NetworkComponent <network>5__3;

			private int <logicId>5__4;

			private int <storyId>5__5;

			private ByteString <storyDetail>5__6;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 24 : 10);
					ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>> eTTask2 = default;
					ETTask<NetworkResult<ZoneStoryArchiveSaveStoryDetailResp>> eTTask = default;
					object obj7 = default;
					int num19 = default;
					int num18 = default;
					List<int> list = default;
					PlayerComponent playerComponent = default;
					ref <SaveStoryDetailToServer>d__38 reference5 = default;
					Scene scene3 = default;
					ref <SaveStoryDetailToServer>d__38 reference6 = default;
					object obj11 = default;
					Scene scene = default;
					ref <SaveStoryDetailToServer>d__38 reference2 = default;
					Story story = default;
					NetworkResult<ZoneStoryArchiveLoadStoryDetailResp> networkResult = default;
					ref <SaveStoryDetailToServer>d__38 reference3 = default;
					int num20 = default;
					object obj13 = default;
					int num23 = default;
					int num22 = default;
					int num21 = default;
					object obj12 = default;
					object obj2 = default;
					int num4 = default;
					int num6 = default;
					int num8 = default;
					object obj9 = default;
					NetworkResult<ZoneStoryArchiveSaveStoryDetailResp> networkResult2 = default;
					StoryDetailData storyDetailData = default;
					object obj6 = default;
					object obj4 = default;
					int num11 = default;
					int num13 = default;
					int num15 = default;
					while (true)
					{
						object obj14;
						int num24;
						int num25;
						int num26;
						ref <SaveStoryDetailToServer>d__38 reference4;
						object obj10;
						object obj8;
						object obj5;
						ref <SaveStoryDetailToServer>d__38 reference;
						int num9;
						object obj;
						int num3;
						int num5;
						int num7;
						string text;
						switch (num2)
						{
						case 6:
							Log.LogError((string)("[Story][SaveStoryDetail] finishInfo 为空，跳过上报"));
							break;
						default:
							num2 = ((num == (1)) ? 33 : 34);
							continue;
						case 10:
							eTTask2 = (ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_043e;
						case 33:
							eTTask = (ETTask<NetworkResult<ZoneStoryArchiveSaveStoryDetailResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0826;
						case 28:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneStoryArchiveSaveStoryDetailResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 15:
							obj14 = obj7;
							num24 = num19;
							num25 = num18;
							num26 = 0;
							goto IL_0924;
						case 3:
							obj14 = obj7;
							num24 = num19;
							num25 = num18;
							num26 = list.Count;
							goto IL_0924;
						case 20:
							if (!((PlayerComponent)(playerComponent)).bFromLogin)
							{
								goto IL_07ea;
							}
							num2 = 41;
							continue;
						case 19:
							reference4 = ref reference5;
							obj10 = ((Entity)(scene3)).GetComponent<NetworkComponent>();
							goto IL_0896;
						case 4:
							reference6.<network>5__3 = (NetworkComponent)obj11;
							num2 = ((<network>5__3 != null) ? 14 : 21);
							continue;
						case 26:
						{
							<storyInstanceId>5__2 = ((Entity)(this.story)).InstanceId;
							Scene scene2 = ((Entity)(self)).ClientScene();
							if (scene2 == null)
							{
								scene = scene2;
								num2 = 31;
							}
							else
							{
								scene = scene2;
								num2 = 12;
							}
							continue;
						}
						case 25:
							obj8 = null;
							goto IL_08f2;
						case 12:
							obj5 = ((Entity)(scene)).PlayerComp();
							goto IL_0868;
						case 21:
							Log.LogError((string)("[Story][SaveStoryDetail] NetworkComponent 为空，跳过上报"));
							break;
						case 16:
							reference = ref reference2;
							num9 = ((Story)(story)).LogicID;
							goto IL_08c6;
						case 8:
							networkResult = ((ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>>)(eTTask2)).GetResult();
							num2 = ((!((NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 17 : 35);
							continue;
						case 42:
							if (!((Entity)(this.story)).IsDisposed)
							{
								num2 = 0;
								continue;
							}
							break;
						case 35:
							((VideoManager)(VideoManager.Instance)).RecordVideoSecretKey((VideoSecretKeyInfoMsg)(((ZoneStoryArchiveLoadStoryDetailResp)(((NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>*)((nint)(&networkResult)))->Data)).VideoKeyInfo), (string)("ZoneCsStoryArchiveLoadStoryDetail"));
							if (!((Entity)(this.story)).IsDisposed)
							{
								num2 = 30;
								continue;
							}
							break;
						case 23:
						{
							Scene scene4 = ((Entity)(self)).ClientScene();
							if (scene4 == null)
							{
								scene3 = scene4;
								reference5 = ref this;
								num2 = 32;
							}
							else
							{
								scene3 = scene4;
								reference5 = ref this;
								num2 = 19;
							}
							continue;
						}
						case 27:
							Log.Info((string)("[Story][SaveStoryDetail] 账号未注册（bFromLogin=false），跳过拉取与上报"));
							break;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 18:
							if (((Entity)(this.story)).InstanceId != <storyInstanceId>5__2)
							{
								break;
							}
							num2 = 38;
							continue;
						case 34:
							if (this.story != null)
							{
								num2 = 42;
								continue;
							}
							break;
						case 41:
							num2 = ((finishInfo != null) ? 23 : 6);
							continue;
						case 29:
						{
							reference3.<logicId>5__4 = num20;
							<storyId>5__5 = finishInfo.StoryId;
							ZoneStoryArchiveLoadStoryDetailReq zoneStoryArchiveLoadStoryDetailReq = new ZoneStoryArchiveLoadStoryDetailReq();
							((ZoneStoryArchiveLoadStoryDetailReq)(zoneStoryArchiveLoadStoryDetailReq)).StoryId = (<storyId>5__5);
							ZoneStoryArchiveLoadStoryDetailReq zoneStoryArchiveLoadStoryDetailReq2 = zoneStoryArchiveLoadStoryDetailReq;
							eTTask2 = ((ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>>)(((NetworkComponent)(<network>5__3)).SendAsync<ZoneStoryArchiveLoadStoryDetailResp>(((uint)ExprUtility.Add((-1283459602), (1334917655))), (IMsg)(zoneStoryArchiveLoadStoryDetailReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>>)(eTTask2)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_043e;
						}
						case 13:
						{
							Log.Info((string)(ZString.Format((string)(obj13), (num23), (num22), (num21), (string)(obj12))));
							ZoneStoryArchiveSaveStoryDetailReq zoneStoryArchiveSaveStoryDetailReq = new ZoneStoryArchiveSaveStoryDetailReq();
							((ZoneStoryArchiveSaveStoryDetailReq)(zoneStoryArchiveSaveStoryDetailReq)).StoryId = (<storyId>5__5);
							((ZoneStoryArchiveSaveStoryDetailReq)(zoneStoryArchiveSaveStoryDetailReq)).StoryDetail = (ByteString)(<storyDetail>5__6);
							ZoneStoryArchiveSaveStoryDetailReq zoneStoryArchiveSaveStoryDetailReq2 = zoneStoryArchiveSaveStoryDetailReq;
							eTTask = ((ETTask<NetworkResult<ZoneStoryArchiveSaveStoryDetailResp>>)(((NetworkComponent)(<network>5__3)).SendAsync<ZoneStoryArchiveSaveStoryDetailResp>(((uint)(51458052)), (IMsg)(zoneStoryArchiveSaveStoryDetailReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneStoryArchiveSaveStoryDetailResp>>)(eTTask)).IsCompleted)
							{
								num2 = 28;
								continue;
							}
							goto IL_0826;
						}
						case 40:
							obj = obj2;
							num3 = num4;
							num5 = num6;
							num7 = num8;
							text = ZString.Join((char)(((ushort)ExprUtility.Xor((-1719841873), (-1719841917)))), (List<int>)(list));
							goto IL_0960;
						case 14:
						{
							Log.Info((string)(ZString.Format((string)("[Cultivation][Story] 养成系统剧情 {0} 完成"), (((Story)(this.story)).StoryInfo.id))));
							Log.Info((string)(ZString.Format((string)("[Cultivation][Story] NodeFinishArgs:{0}"), (string)(finishInfo.ToString()))));
							Story story2 = this.story;
							if (story2 == null)
							{
								story = story2;
								reference2 = ref this;
								num2 = 5;
							}
							else
							{
								story = story2;
								reference2 = ref this;
								num2 = 16;
							}
							continue;
						}
						case 32:
							reference4 = ref reference5;
							obj10 = null;
							goto IL_0896;
						case 39:
							playerComponent = (PlayerComponent)obj9;
							if (playerComponent != null)
							{
								num2 = 20;
								continue;
							}
							goto IL_07ea;
						case 0:
							if (((Story)(this.story)).IsDisposing)
							{
								break;
							}
							num2 = 26;
							continue;
						case 11:
							networkResult2 = ((ETTask<NetworkResult<ZoneStoryArchiveSaveStoryDetailResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneStoryArchiveSaveStoryDetailResp>*)((nint)(&networkResult2)))->IsCompleteSuccess) ? 7 : 22);
							continue;
						case 38:
						{
							<storyDetail>5__6 = StoryComponentSystem.MergeStoryDetail((ByteString)(((ZoneStoryArchiveLoadStoryDetailResp)(((NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>*)((nint)(&networkResult)))->Data)).StoryDetail), (StoryFinishInfo)(finishInfo));
							StoryDetailData storyDetailData2 = StoryDetailData.FromByteString((ByteString)(<storyDetail>5__6));
							if (storyDetailData2 == null)
							{
								storyDetailData = storyDetailData2;
								num2 = 25;
							}
							else
							{
								storyDetailData = storyDetailData2;
								num2 = 1;
							}
							continue;
						}
						case 7:
							Log.LogError((string)(ZString.Format((string)("[Story][SaveStoryDetail] 上报失败，终止 LogicId:{0} StoryId:{1} errorcode:{2}"), (<logicId>5__4), (<storyId>5__5), (((NetworkResult<ZoneStoryArchiveSaveStoryDetailResp>*)((nint)(&networkResult2)))->ErrorCode))));
							break;
						case 17:
							Log.LogError((string)(ZString.Format((string)("[Story][SaveStoryDetail] 拉取 detail 失败，终止上报 LogicId:{0} StoryId:{1} errorcode:{2}"), (<logicId>5__4), (<storyId>5__5), (((NetworkResult<ZoneStoryArchiveLoadStoryDetailResp>*)((nint)(&networkResult)))->ErrorCode))));
							break;
						case 1:
							obj8 = storyDetailData.TriggeredNodes;
							goto IL_08f2;
						case 36:
						{
							list = (List<int>)obj6;
							int num16 = <logicId>5__4;
							int num17 = <storyId>5__5;
							if (list == null)
							{
								num18 = num17;
								num19 = num16;
								obj7 = "[Story][SaveStoryDetail] 保存的TriggerNode列表 LogicId:{0} StoryId:{1} Count:{2} Nodes:[{3}]";
								num2 = 15;
							}
							else
							{
								num18 = num17;
								num19 = num16;
								obj7 = "[Story][SaveStoryDetail] 保存的TriggerNode列表 LogicId:{0} StoryId:{1} Count:{2} Nodes:[{3}]";
								num2 = 3;
							}
							continue;
						}
						case 31:
							obj5 = null;
							goto IL_0868;
						case 2:
						{
							object obj3 = obj4;
							int num10 = num11;
							int num12 = num13;
							int num14 = num15;
							if (list == null)
							{
								num8 = num14;
								num6 = num12;
								num4 = num10;
								obj2 = obj3;
								num2 = 37;
							}
							else
							{
								num8 = num14;
								num6 = num12;
								num4 = num10;
								obj2 = obj3;
								num2 = 40;
							}
							continue;
						}
						case 5:
							reference = ref reference2;
							num9 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_08c6;
						case 37:
							obj = obj2;
							num3 = num4;
							num5 = num6;
							num7 = num8;
							text = "";
							goto IL_0960;
						case 30:
							if (!((Story)(this.story)).IsDisposing)
							{
								num2 = 18;
								continue;
							}
							break;
						case 22:
							{
								Log.Info((string)(ZString.Format((string)("[Story][SaveStoryDetail] 上报成功 LogicId:{0} StoryId:{1} StoryDetail:{2}"), (<logicId>5__4), (<storyId>5__5), (ByteString)(<storyDetail>5__6))));
								break;
							}
							IL_08c6:
							num20 = num9;
							reference3 = ref reference;
							num2 = 29;
							continue;
							IL_0868:
							obj9 = obj5;
							num2 = 39;
							continue;
							IL_08f2:
							obj6 = obj8;
							num2 = 36;
							continue;
							IL_0826:
							num2 = 11;
							continue;
							IL_0960:
							obj12 = text;
							num21 = num7;
							num22 = num5;
							num23 = num3;
							obj13 = obj;
							num2 = 13;
							continue;
							IL_043e:
							num2 = 8;
							continue;
							IL_0896:
							obj11 = obj10;
							reference6 = ref reference4;
							num2 = 4;
							continue;
							IL_07ea:
							num2 = 27;
							continue;
							IL_0924:
							num15 = num26;
							num13 = num25;
							num11 = num24;
							obj4 = obj14;
							num2 = 2;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<network>5__3 = null;
					<storyDetail>5__6 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<network>5__3 = null;
				<storyDetail>5__6 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StopPhoneStoryAfterCloseAsync>d__80 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryComponent self;

			public Story story;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0049;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(self)).ClientScene();
							TraceRt.ViewEnter((302326973));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0049;
						}
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								StoryComponentSystem.StopAndFinishReviewStory((StoryComponent)(self), (Story)(story));
								break;
							}
							IL_0049:
							num2 = 1;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TriggerAfterStoryCommand>d__68 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CStoryLogicParam cfg;

			public StoryComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							if (((CStoryLogicParam)(cfg)).AfterStoryCommandParam is CAfterStoryCommandNone)
							{
								break;
							}
							num2 = 2;
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0079;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							if (cfg == null)
							{
								break;
							}
							num2 = 5;
							continue;
						case 2:
						{
							AfterStoryCommandBase afterStoryCommandBase = ((CStoryLogicParam)(cfg)).AfterStoryCommandParam;
							Log.LogInfo((string)("[Story] Trigger after story command: {0}, param: {1}"), (string)("command"), (string)(afterStoryCommandBase.ToString()));
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(self)).ClientScene();
							Evt_AfterStoryLogicCommand evt_AfterStoryLogicCommand = new Evt_AfterStoryLogicCommand
							{
								Command = afterStoryCommandBase
							};
							TraceRt.ViewEnter((253927757));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_AfterStoryLogicCommand));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0079;
						}
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0079:
							num2 = 4;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TriggerSwitchStoryLoading>d__135 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public StoryComponent self;

			public int storyId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 7 : 1);
					ETTask eTTask = default;
					List<CStoryLoading> list2 = default;
					List<CStoryLoading> list = default;
					Func<CStoryLoading, bool> func = default;
					while (true)
					{
						List<CStoryLoading> list3;
						Func<CStoryLoading, bool> func2;
						switch (num2)
						{
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							num2 = ((self.LoadStoryID != self.PreStoryID) ? 2 : 4);
							continue;
						case 8:
							Log.Info((string)("No Match SwitchStory"));
							flag = (byte)(0) != 0;
							break;
						default:
							((StoryComponent)(self)).RecordStoryID((storyId));
							num2 = ((!((SceneComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<SceneComponent>())).GetIsLoading()) ? 3 : 13);
							continue;
						case 14:
							Log.Info((string)("No Match SwitchStory"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 12:
							list3 = list2;
							func2 = (<>c.<>9__135_0 = (CStoryLoading r) =>
							{
								int num3 = 0;
								while (true)
								{
									switch (num3)
									{
									case 1:
										return StoryComponentSystem.CheckLoadLevelInterrupt((CStoryLoading)(r));
									default:
										num3 = (StoryComponentSystem.CheckPreLevelInterrupt((CStoryLoading)(r)) ? 2 : 1);
										break;
									case 2:
										return (byte)(1) != 0;
									}
								}
							});
							goto IL_037f;
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 11:
						{
							CStoryLoading cStoryLoading = StoryComponentSystem.CommonFilter((List<CStoryLoading>)(list), (((byte)(1))) != 0);
							Log.Info((string)(ZString.Format((string)("StoryTrigger Match ID{0}\n preStoryID{1}\n loadStoryID{2}"), (((CStoryLoading)(cStoryLoading)).LoadingID), (self.PreStoryID), (self.LoadStoryID))));
							eTTask = ((ETTask)(StoryComponentSystem.PublishStoryShowLoading((StoryComponent)(self), (CStoryLoading)(cStoryLoading)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_00f0;
						}
						case 5:
							list = StoryComponentSystem.FilterEmpty((List<CStoryLoading>)(list2), (Func<CStoryLoading, bool>)(func));
							num2 = ((list != null) ? 11 : 8);
							continue;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f0;
						case 13:
							((StoryComponent)(self)).SetLastSceneStoryID((storyId));
							flag = (byte)(0) != 0;
							break;
						case 0:
							if (list.Count <= 0)
							{
								goto IL_0316;
							}
							num2 = 6;
							continue;
						case 6:
							list3 = list;
							func2 = <>c.<>9__135_0;
							if (func2 == null)
							{
								func = func2;
								list2 = list3;
								num2 = 12;
								continue;
							}
							goto IL_037f;
						case 2:
							list = StoryComponentSystem.GetStorySceneValidList((StoryComponent)(self));
							if (list != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0316;
						case 10:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_037f:
							func = func2;
							list2 = list3;
							num2 = 5;
							continue;
							IL_0316:
							num2 = 14;
							continue;
							IL_00f0:
							num2 = 10;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TriggerSwitchStorySceneLoading>d__138 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public StoryComponent self;

			public int storysceneID;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 6 : 16);
					ETTask eTTask = default;
					List<CStoryLoading> list3 = default;
					List<CStoryLoading> list = default;
					Func<CStoryLoading, bool> func2 = default;
					while (true)
					{
						List<CStoryLoading> list2;
						Func<CStoryLoading, bool> func;
						switch (num2)
						{
						case 8:
							flag = (byte)(0) != 0;
							break;
						case 3:
							flag = (byte)(0) != 0;
							break;
						case 0:
							((ETTask)(eTTask)).GetResult();
							flag = (byte)(1) != 0;
							break;
						case 1:
							Log.Info((string)("No Match SwitchStory"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 11:
							list2 = list3;
							func = (<>c.<>9__138_0 = (CStoryLoading r) =>
							{
								int num3 = 1;
								while (true)
								{
									switch (num3)
									{
									case 2:
										return StoryComponentSystem.CheckLoadLevelInterrupt((CStoryLoading)(r));
									default:
										num3 = ((!StoryComponentSystem.CheckPreLevelInterrupt((CStoryLoading)(r))) ? 2 : 0);
										break;
									case 0:
										return (byte)(1) != 0;
									}
								}
							});
							goto IL_03c1;
						case 4:
							list2 = list;
							func = <>c.<>9__138_0;
							if (func == null)
							{
								func2 = func;
								list3 = list2;
								num2 = 11;
								continue;
							}
							goto IL_03c1;
						case 5:
							num2 = (self.PreStorySceneID.HasValue ? 2 : 14);
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0092;
						case 15:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							list = StoryComponentSystem.GetStorySceneValidList((StoryComponent)(self));
							if (list != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_009b;
						case 10:
							Log.Info((string)("No Match SwitchStory"));
							flag = (byte)(0) != 0;
							break;
						case 9:
							list = StoryComponentSystem.FilterEmpty((List<CStoryLoading>)(list3), (Func<CStoryLoading, bool>)(func2));
							num2 = ((list == null) ? 1 : 7);
							continue;
						case 12:
							if (list.Count > 0)
							{
								num2 = 4;
								continue;
							}
							goto IL_009b;
						default:
							((StoryComponent)(self)).RecordStorySceneID((storysceneID));
							num2 = ((!((SceneComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<SceneComponent>())).GetIsLoading()) ? 5 : 3);
							continue;
						case 2:
							num2 = ((self.LoadStorySceneID != self.PreStorySceneID) ? 13 : 8);
							continue;
						case 7:
						{
							CStoryLoading cStoryLoading = StoryComponentSystem.CommonFilter((List<CStoryLoading>)(list), (((byte)(1))) != 0);
							Log.Info((string)(ZString.Format((string)("StorySceneTrigger Match ID{0}\n preStorySceneID{1}\n loadStorySceneID{2}"), (((CStoryLoading)(cStoryLoading)).LoadingID), (self.PreStorySceneID), (self.LoadStorySceneID))));
							eTTask = ((ETTask)(StoryComponentSystem.PublishStoryShowLoading((StoryComponent)(self), (CStoryLoading)(cStoryLoading)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_0092;
						}
						case 14:
							{
								flag = (byte)(0) != 0;
								break;
							}
							IL_0092:
							num2 = 0;
							continue;
							IL_03c1:
							func2 = func;
							list3 = list2;
							num2 = 9;
							continue;
							IL_009b:
							num2 = 10;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static IStoryDataProvider StoryDataProvider;

		private static void InitBubbleDialogueSystem(this StoryComponent self)
		{
			self.TriggerBubbleLs = new List<BubbleDialogue>();
			StoryComponentSystem.RegisterBubbleDialogueEvent((StoryComponent)(self));
		}

		private static void UnInitBubbleDialogueSystem(this StoryComponent self)
		{
			StoryComponentSystem.UnRegisterBubbleDialogueEvent((StoryComponent)(self));
			self.TriggerBubbleLs = null;
		}

		private static void RegisterBubbleDialogueEvent(this StoryComponent self)
		{
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_BubbleFinish>)(new Action<Evt_BubbleFinish>(self.OnBubbleFinish)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_GlobalValueChange>)(new Action<Evt_GlobalValueChange>(self.OnGlobalValueChange)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_BattleFinish>)(new Action<Evt_BattleFinish>(self.OnBattleFinishEvt)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnPanelClose>)(new Action<Evt_OnPanelClose>(self.OnPanelClose)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_StoryFinish>)(new Action<Evt_StoryFinish>(self.OnStoryFinishEvt)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnStoryGraphFinished>)(new Action<Evt_OnStoryGraphFinished>(self.OnStoryGraphFinished)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_InvokeDateBubble>)(new Action<Evt_InvokeDateBubble>(self.OnInvokeDateBubbleEvt)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterRelationToPlayerChanged>)(new Action<Evt_CultivationCharacterRelationToPlayerChanged>(self.OnCharacterRelationChange)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterRelationToCharacterChanged>)(new Action<Evt_CultivationCharacterRelationToCharacterChanged>(self.OnCharacterRelationChange)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterPressureChanged>)(new Action<Evt_CultivationCharacterPressureChanged>(self.OnCharacterPressureChange)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterStatusesChanged>)(new Action<Evt_CultivationCharacterStatusesChanged>(self.OnCharacterStateChange)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterScheduleChanged>)(new Action<Evt_CultivationCharacterScheduleChanged>(self.OnOrderScheduleEvt)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_NewbieGuideFinished>)(new Action<Evt_NewbieGuideFinished>(self.OnGuideSuccess)), (((byte)(0))) != 0);
		}

		private static void UnRegisterBubbleDialogueEvent(this StoryComponent self)
		{
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_BubbleFinish>)(new Action<Evt_BubbleFinish>(self.OnBubbleFinish)));
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_GlobalValueChange>)(new Action<Evt_GlobalValueChange>(self.OnGlobalValueChange)));
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_BattleFinish>)(new Action<Evt_BattleFinish>(self.OnBattleFinishEvt)));
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_OnPanelClose>)(new Action<Evt_OnPanelClose>(self.OnPanelClose)));
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_StoryFinish>)(new Action<Evt_StoryFinish>(self.OnStoryFinishEvt)));
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_OnStoryGraphFinished>)(new Action<Evt_OnStoryGraphFinished>(self.OnStoryGraphFinished)));
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_InvokeDateBubble>)(new Action<Evt_InvokeDateBubble>(self.OnInvokeDateBubbleEvt)));
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterRelationToPlayerChanged>)(new Action<Evt_CultivationCharacterRelationToPlayerChanged>(self.OnCharacterRelationChange)));
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterRelationToCharacterChanged>)(new Action<Evt_CultivationCharacterRelationToCharacterChanged>(self.OnCharacterRelationChange)));
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterPressureChanged>)(new Action<Evt_CultivationCharacterPressureChanged>(self.OnCharacterPressureChange)));
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterStatusesChanged>)(new Action<Evt_CultivationCharacterStatusesChanged>(self.OnCharacterStateChange)));
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterScheduleChanged>)(new Action<Evt_CultivationCharacterScheduleChanged>(self.OnOrderScheduleEvt)));
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_NewbieGuideFinished>)(new Action<Evt_NewbieGuideFinished>(self.OnGuideSuccess)));
		}

		public static List<BubbleDialogue> GetScheduleBubbleDialogues(this StoryComponent self, int pScheduleId, cfg.Cultivation.EActionStage pStage)
		{
			return self.TriggerBubbleLs.FindAll((BubbleDialogue x) =>
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((BubbleDialogue)(x)).Stage == pStage;
					default:
						num = ((((BubbleDialogue)(x)).ScheduleID == pScheduleId) ? 0 : 2);
						break;
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				}
			});
		}

		public static List<BubbleDialogue> GetCharacterTriggerBubble(this StoryComponent self, int pScheduleId, cfg.Cultivation.EActionStage pStage, CultivationCharacterData pCharacter)
		{
			switch (0)
			{
			default:
			{
				int storyCharacterID = pCharacter.StoryCharacterID;
				int position = pCharacter.Position;
				List<BubbleDialogue> list = new List<BubbleDialogue>();
				List<BubbleDialogue>.Enumerator enumerator = ((TbBubbleDialogue)(((Tables)(CfgManager.tables)).TbBubbleDialogue)).DataList.GetEnumerator();
				try
				{
					BubbleDialogue current = default;
					while (true)
					{
						IL_00b3:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (((BubbleDialogue)(current)).Condition != Condition.NONE)
								{
									num = 1;
									continue;
								}
								goto IL_00d0;
							default:
								current = enumerator.Current;
								if (StoryComponentSystem.CharacterMatch((pScheduleId), (cfg.Cultivation.EActionStage)((int)pStage), (storyCharacterID), (position), (BubbleDialogue)(current)))
								{
									num = 3;
									continue;
								}
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_005e;
								}
								num = 4;
								continue;
							case 0:
								list.Add(current);
								break;
							case 1:
								{
									if (!StoryComponentSystem.CheckCharacterStateCondition((StoryComponent)(self), (BubbleDialogue)(current), (CultivationCharacterData)(pCharacter)))
									{
										break;
									}
									goto IL_00d0;
								}
								IL_00d0:
								num = 0;
								continue;
							}
							goto IL_00b3;
							continue;
							end_IL_005e:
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
				switch (0)
				{
				default:
				{
					enumerator = self.TriggerBubbleLs.GetEnumerator();
					int num;
					try
					{
						BubbleDialogue current2 = default;
						while (true)
						{
							IL_01a2:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 1:
									list.Add(current2);
									break;
								case 2:
									if (StoryComponentSystem.CharacterMatch((pScheduleId), (cfg.Cultivation.EActionStage)((int)pStage), (storyCharacterID), (position), (BubbleDialogue)(current2)))
									{
										num = 1;
										continue;
									}
									break;
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0160;
									}
									num = 0;
									continue;
								default:
									current2 = enumerator.Current;
									if (!list.Contains(current2))
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_01a2;
								continue;
								end_IL_0160:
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
					List<BubbleDialogue> list2 = default;
					Func<BubbleDialogue, int> func = default;
					while (true)
					{
						List<BubbleDialogue> list3;
						Func<BubbleDialogue, int> func2;
						switch (num)
						{
						case 0:
							list3 = list2;
							func2 = (<>c.<>9__6_0 = (BubbleDialogue x) => ((BubbleDialogue)(x)).Priority);
							goto IL_0264;
						default:
							list3 = list;
							func2 = <>c.<>9__6_0;
							if (func2 == null)
							{
								func = func2;
								list2 = list3;
								num = 0;
								break;
							}
							goto IL_0264;
						case 2:
							{
								return ((IEnumerable<BubbleDialogue>)(((IEnumerable<BubbleDialogue>)(list2)).OrderByDescending((Func<BubbleDialogue, int>)(func)))).ToList();
							}
							IL_0264:
							func = func2;
							list2 = list3;
							num = 2;
							break;
						}
					}
				}
				}
			}
			}
		}

		private static bool CheckCharacterStateCondition(this StoryComponent self, BubbleDialogue pBubble, CultivationCharacterData pCharacter)
		{
			int num;
			if (pCharacter != null)
			{
				num = 8;
				goto IL_000c;
			}
			goto IL_021b;
			IL_021b:
			num = 15;
			goto IL_000c;
			IL_000c:
			int num4 = default;
			int num3 = default;
			string[] array = default;
			int num5 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					return ((pCharacter.Pressure > num4) ? 1 : 0) == 0;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num3 = Convert.ToInt32(array[0]);
					num4 = Convert.ToInt32(array[1]);
					goto IL_0286;
				case 14:
					return (byte)(0) != 0;
				case 4:
					num = ((pCharacter.Statuses == null) ? 11 : 5);
					continue;
				case 20:
					num = ((num3 <= pCharacter.Pressure) ? 7 : 19);
					continue;
				case 1:
					num = ((array.Length != 3) ? 14 : 0);
					continue;
				case 3:
					num = ((num5 <= pCharacter.RelationToPlayer) ? 6 : 9);
					continue;
				case 2:
				{
					array = ((BubbleDialogue)(pBubble)).ConditionParam.Split((char)(44), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
					Condition condition2 = ((BubbleDialogue)(pBubble)).Condition;
					switch (condition2 - 3)
					{
					case Condition.NONE:
						num = 1;
						continue;
					case Condition.BB_BUBBLE_FINISH:
						num = 21;
						continue;
					case Condition.BB_GLOBAL_VALUE:
						num = 4;
						continue;
					}
					num = 1;
					goto IL_04c5;
				}
				case 13:
					return ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(((Entity)(self)).ClientScene())).CultivationComp())).ScriptComp())).IsAnyCharacterRelationBetween((cfg.ip_character.IPCharacterEnum)((int)pCharacter.IP), (num5), (num6));
				case 9:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return ((pCharacter.RelationToPlayer > num6) ? 1 : 0) == 0;
				case 0:
					num5 = Convert.ToInt32(array[0]);
					num6 = Convert.ToInt32(array[1]);
					num = ((RelationTarget)Convert.ToInt32(array[2])) switch
					{
						RelationTarget.All => 12, 
						RelationTarget.Player => 3, 
						RelationTarget.Any => 13, 
						_ => 22, 
					};
					continue;
				case 18:
					num = ((array.Length != 2) ? 16 : 17);
					continue;
				case 12:
					return ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(((Entity)(self)).ClientScene())).CultivationComp())).ScriptComp())).IsAllCharacterRelationBetween((cfg.ip_character.IPCharacterEnum)((int)pCharacter.IP), (num5), (num6));
				case 21:
					num = ((array.Length != (1)) ? 18 : 10);
					continue;
				case 22:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num3 = (num4 = Convert.ToInt32(array[0]));
					goto IL_0286;
				case 5:
					{
						int num2 = Convert.ToInt32(((BubbleDialogue)(pBubble)).ConditionParam);
						List<CultivationCharacterStatusData>.Enumerator enumerator = pCharacter.Statuses.GetEnumerator();
						try
						{
							while (true)
							{
								IL_046b:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										return (byte)(1) != 0;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0430;
									}
									if (enumerator.Current.ID == num2)
									{
										num = 1;
										continue;
									}
									goto IL_046b;
									continue;
									end_IL_0430:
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
						num = 0;
						goto IL_04c5;
					}
					IL_0286:
					num = 20;
					continue;
					IL_04c5:
					return num switch
					{
						1 => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
						_ => (byte)(0) != 0, 
					};
				}
				if (string.IsNullOrEmpty(((BubbleDialogue)(pBubble)).ConditionParam))
				{
					break;
				}
				num = 2;
			}
			goto IL_021b;
		}

		private static bool CharacterMatch(int pScheduleId, cfg.Cultivation.EActionStage pStage, int pCharacterId, int pPosition, BubbleDialogue x)
		{
			int num = 10;
			int num6 = default;
			int num11 = default;
			int num10 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num5;
				int num7;
				int num8;
				int num12;
				switch (num)
				{
				case 12:
					num5 = num6;
					num7 = 1;
					goto IL_0191;
				case 9:
					num8 = 1;
					goto IL_016b;
				case 5:
					num5 = num6;
					num7 = ((((BubbleDialogue)(x)).Charater == pCharacterId) ? 1 : 0);
					goto IL_0191;
				case 4:
					return (byte)(0) != 0;
				case 8:
					num = ((((BubbleDialogue)(x)).Position != (Position)(4)) ? 11 : 9);
					break;
				case 6:
					num12 = 0;
					goto IL_015f;
				case 0:
					num12 = ((((BubbleDialogue)(x)).Stage == pStage) ? 1 : 0);
					goto IL_015f;
				case 7:
					num = ((num11 != 0) ? 8 : 4);
					break;
				case 1:
					if (((BubbleDialogue)(x)).ScheduleID != 0)
					{
						num = 6;
						break;
					}
					goto IL_0138;
				case 3:
				{
					int num9 = num10;
					if (((BubbleDialogue)(x)).Charater != 0)
					{
						num6 = num9;
						num = 5;
					}
					else
					{
						num6 = num9;
						num = 12;
					}
					break;
				}
				case 11:
					num8 = ((((BubbleDialogue)(x)).Position == (Position)pPosition) ? 1 : 0);
					goto IL_016b;
				default:
					if (((BubbleDialogue)(x)).ScheduleID != pScheduleId)
					{
						num = 1;
						break;
					}
					goto IL_0138;
				case 2:
					{
						int num2 = num3;
						bool flag = (byte)num4 != 0;
						return (byte)ExprUtility.And((num2), (flag ? 1 : 0)) != 0;
					}
					IL_0191:
					num4 = num7;
					num3 = num5;
					num = 2;
					break;
					IL_0138:
					num = 0;
					break;
					IL_016b:
					num10 = num8;
					num = 3;
					break;
					IL_015f:
					num11 = num12;
					num = 7;
					break;
				}
			}
		}

		public static void ClearTriggerBubbleDialogue(this StoryComponent self)
		{
			self.TriggerBubbleLs.Clear();
		}

		private static void TriggerBubbleRefresh(this StoryComponent self, List<BubbleDialogue> pNewBubbleLs)
		{
			switch (0)
			{
			default:
			{
				List<BubbleDialogue>.Enumerator enumerator = pNewBubbleLs.GetEnumerator();
				try
				{
					BubbleDialogue current = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							default:
								current = enumerator.Current;
								if (!self.TriggerBubbleLs.Contains(current))
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								self.TriggerBubbleLs.Add(current);
								((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).Dispatch((new Evt_BubbleDialogueRefresh
								{
									BubbleId = ((BubbleDialogue)(current)).ID
								}));
								break;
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

		private static bool IsBubbleStoryMatch(CultivationBubbleLogicStoryData bubbleStory, int logicId, int ownerId)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return num2 == ownerId;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				int num3 = ((CultivationBubbleLogicStoryData)(bubbleStory)).LogicID;
				num2 = (int)((CultivationBubbleLogicStoryData)(bubbleStory)).Owner;
				num = ((num3 != logicId) ? 0 : 1);
			}
		}

		private static void RemoveTriggerBubbleDialogue(this StoryComponent self, int pId)
		{
			self.TriggerBubbleLs.Remove(self.TriggerBubbleLs.Find((BubbleDialogue x) => ((BubbleDialogue)(x)).ID == pId));
		}

		public static bool CheckBubbleDialogueCanPlay(this StoryComponent self, BubbleDialogue pBubble, CultivationCharacterData pCharacter)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					return StoryComponentSystem.CheckBubbleDialoguePlayCondition_GV((StoryComponent)(self), (BubbleDialogue)(pBubble), (CultivationCharacterData)(pCharacter));
				case 2:
					return StoryComponentSystem.CheckBubbleDialoguePlayCondition_Pressure((StoryComponent)(self), (BubbleDialogue)(pBubble), (CultivationCharacterData)(pCharacter));
				case 1:
					return StoryComponentSystem.CheckBubbleDialoguePlayCondition_Relation((StoryComponent)(self), (BubbleDialogue)(pBubble), (CultivationCharacterData)(pCharacter));
				case 0:
					return (byte)(1) != 0;
				}
				Condition condition2 = ((BubbleDialogue)(pBubble)).Condition;
				num = ExprUtility.Subtract(((int)condition2), (2)) switch
				{
					1 => 1, 
					0 => 4, 
					2 => 2, 
					_ => 0, 
				};
			}
		}

		private static bool CheckBubbleDialoguePlayCondition_GV(this StoryComponent self, BubbleDialogue pBubble, CultivationCharacterData pCharacter)
		{
			int num = 4;
			StoryVariableComponent storyVariableComponent = default;
			int num4 = default;
			string[] array = default;
			int num3 = default;
			GlobalStoryFieldType result = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					storyVariableComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<StoryVariableComponent>();
					num = ((storyVariableComponent == null) ? 7 : 6);
					break;
				case 3:
					num4 = Convert.ToInt32(array[1]);
					num3 = Convert.ToInt32(array[ExprUtility.Xor((-2097817526), (-2097817525))]);
					goto IL_01b4;
				default:
					array = ((BubbleDialogue)(pBubble)).ConditionParam.Split(",", (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
					Enum.TryParse<GlobalStoryFieldType>(array[ExprUtility.Multiply((-1691519837), (0))], out result);
					num4 = 0;
					num3 = 0;
					num = ((array.Length != 2) ? 8 : 3);
					break;
				case 2:
					num4 = Convert.ToInt32(array[1]);
					num3 = Convert.ToInt32(array[2]);
					goto IL_01b4;
				case 6:
					num2 = ((StoryVariableComponent)(storyVariableComponent)).GetVariableValue((GlobalStoryFieldType)((int)result));
					num = ((num4 > num2) ? 0 : 5);
					break;
				case 5:
					return ((num2 > num3) ? 1 : 0) == 0;
				case 8:
					if (array.Length == 3)
					{
						num = 2;
						break;
					}
					goto IL_01b4;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_01b4:
					num = 1;
					break;
				}
			}
		}

		private static bool CheckBubbleDialoguePlayCondition_Relation(this StoryComponent self, BubbleDialogue pBubble, CultivationCharacterData pCharacter)
		{
			int num = 5;
			string[] array = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (array.Length == 2)
					{
						num = 2;
						break;
					}
					goto IL_0054;
				case 0:
					num = ((num3 > pCharacter.RelationToPlayer) ? 4 : 3);
					break;
				default:
					array = ((BubbleDialogue)(pBubble)).ConditionParam.Split(",", (StringSplitOptions)(0));
					num3 = 0;
					num2 = 0;
					num = ((array.Length != (1)) ? 6 : 1);
					break;
				case 2:
					num3 = Convert.ToInt32(array[0]);
					num2 = Convert.ToInt32(array[1]);
					goto IL_0054;
				case 1:
					num3 = Convert.ToInt32(array[ExprUtility.Multiply((-1691519837), (0))]);
					num2 = Convert.ToInt32(array[ExprUtility.Multiply((-1691519837), (0))]);
					goto IL_0054;
				case 3:
					return ((pCharacter.RelationToPlayer > num2) ? 1 : 0) == 0;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_0054:
					num = 0;
					break;
				}
			}
		}

		private static bool CheckBubbleDialoguePlayCondition_Pressure(this StoryComponent self, BubbleDialogue pBubble, CultivationCharacterData pCharacter)
		{
			int num = 1;
			string[] array = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					array = ((BubbleDialogue)(pBubble)).ConditionParam.Split(",", (StringSplitOptions)(0));
					num2 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num = ((array.Length != (1)) ? 2 : 6);
					break;
				case 3:
					return ((pCharacter.Pressure > num3) ? 1 : 0) == 0;
				case 0:
					num = ((num2 <= pCharacter.Pressure) ? 3 : 4);
					break;
				case 5:
					num2 = Convert.ToInt32(array[0]);
					num3 = Convert.ToInt32(array[1]);
					goto IL_0110;
				case 2:
					if (array.Length == 2)
					{
						num = 5;
						break;
					}
					goto IL_0110;
				case 6:
					num2 = Convert.ToInt32(array[0]);
					num3 = Convert.ToInt32(array[0]);
					goto IL_0110;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_0110:
					num = 0;
					break;
				}
			}
		}

		private static void OnBubbleFinish(this StoryComponent self, Evt_BubbleFinish obj)
		{
			int num = 0;
			<>c__DisplayClass17_0 obj2 = default;
			Predicate<BubbleDialogue> match = default;
			List<BubbleDialogue> list2 = default;
			while (true)
			{
				List<BubbleDialogue> list3;
				Predicate<BubbleDialogue> predicate;
				switch (num)
				{
				default:
					obj2 = new <>c__DisplayClass17_0();
					obj2.bubbleId = obj.BubbleId;
					StoryComponentSystem.RemoveTriggerBubbleDialogue((StoryComponent)(self), (obj2.bubbleId));
					list3 = ((TbBubbleDialogue)(((Tables)(CfgManager.tables)).TbBubbleDialogue)).DataList;
					predicate = <>c.<>9__17_0;
					if (predicate == null)
					{
						match = predicate;
						list2 = list3;
						num = 2;
						break;
					}
					goto IL_0097;
				case 2:
					list3 = list2;
					predicate = (<>c.<>9__17_0 = (BubbleDialogue x) => ((BubbleDialogue)(x)).Condition == (Condition)(1));
					goto IL_0097;
				case 1:
					{
						List<BubbleDialogue> list = list2.FindAll(match).FindAll(obj2.<OnBubbleFinish>b__1);
						StoryComponentSystem.TriggerBubbleRefresh((StoryComponent)(self), (List<BubbleDialogue>)(list));
						return;
					}
					IL_0097:
					match = predicate;
					list2 = list3;
					num = 1;
					break;
				}
			}
		}

		private static void OnGlobalValueChange(this StoryComponent self, Evt_GlobalValueChange obj)
		{
			int num = 1;
			<>c__DisplayClass18_0 obj2 = default;
			Predicate<BubbleDialogue> match = default;
			List<BubbleDialogue> list2 = default;
			while (true)
			{
				List<BubbleDialogue> list3;
				Predicate<BubbleDialogue> predicate;
				switch (num)
				{
				default:
					obj2 = new <>c__DisplayClass18_0();
					obj2.obj = obj;
					list3 = ((TbBubbleDialogue)(((Tables)(CfgManager.tables)).TbBubbleDialogue)).DataList;
					predicate = <>c.<>9__18_0;
					if (predicate == null)
					{
						match = predicate;
						list2 = list3;
						num = 0;
						break;
					}
					goto IL_007e;
				case 0:
					list3 = list2;
					predicate = (<>c.<>9__18_0 = (BubbleDialogue x) => ((BubbleDialogue)(x)).Condition == (Condition)2);
					goto IL_007e;
				case 2:
					{
						List<BubbleDialogue> list = list2.FindAll(match).FindAll(obj2.<OnGlobalValueChange>b__1);
						StoryComponentSystem.TriggerBubbleRefresh((StoryComponent)(self), (List<BubbleDialogue>)(list));
						return;
					}
					IL_007e:
					match = predicate;
					list2 = list3;
					num = 2;
					break;
				}
			}
		}

		private unsafe static void OnCharacterRelationChange(this StoryComponent self, Evt_CultivationCharacterRelationToPlayerChanged obj)
		{
			int num = 2;
			Predicate<BubbleDialogue> match = default;
			List<BubbleDialogue> list2 = default;
			while (true)
			{
				List<BubbleDialogue> list4;
				Predicate<BubbleDialogue> predicate;
				switch (num)
				{
				default:
					list4 = ((TbBubbleDialogue)(((Tables)(CfgManager.tables)).TbBubbleDialogue)).DataList;
					predicate = <>c.<>9__19_0;
					if (predicate == null)
					{
						match = predicate;
						list2 = list4;
						num = 0;
						break;
					}
					goto IL_0077;
				case 0:
					list4 = list2;
					predicate = (<>c.<>9__19_0 = (BubbleDialogue x) => ((BubbleDialogue)(x)).Condition == (Condition)3);
					goto IL_0077;
				case 1:
					{
						List<BubbleDialogue> list = list2.FindAll(match);
						List<CultivationCharacterRelationToPlayerChangeInfo>.Enumerator enumerator = ((Evt_CultivationCharacterRelationToPlayerChanged*)((nint)(&obj)))->ChangeInfos.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									}
									break;
								}
								CultivationCharacterRelationToPlayerChangeInfo data = enumerator.Current;
								List<BubbleDialogue> list3 = list.FindAll((BubbleDialogue x) =>
								{
									int num2 = 2;
									int num3 = default;
									string[] array = default;
									int num4 = default;
									while (true)
									{
										switch (num2)
										{
										case 6:
											num3 = Convert.ToInt32(array[0]);
											num4 = Convert.ToInt32(array[ExprUtility.Xor((-2097817526), (-2097817525))]);
											num2 = ((Convert.ToInt32(array[2]) != 3) ? 1 : 5);
											break;
										case 5:
											num2 = ((num3 > data.NextRelation) ? 8 : 4);
											break;
										case 3:
											array = ((BubbleDialogue)(x)).ConditionParam.Split((char)(44), (StringSplitOptions)(0));
											num2 = ((array.Length == 3) ? 6 : 0);
											break;
										case 4:
											return ((data.NextRelation > num4) ? 1 : 0) == 0;
										case 1:
											return (byte)(0) != 0;
										default:
											num2 = ((!StoryComponentSystem.CheckDialogueBubbleCharacter((BubbleDialogue)(x), (((CultivationCharacterRelationToPlayerChangeInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data)))->StoryCharacterID), (((CultivationCharacterRelationToPlayerChangeInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data)))->Position))) ? 7 : 3);
											break;
										case 0:
											return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										case 7:
											return (byte)(0) != 0;
										case 8:
											return (byte)(0) != 0;
										}
									}
								});
								StoryComponentSystem.TriggerBubbleRefresh((StoryComponent)(self), (List<BubbleDialogue>)(list3));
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
					IL_0077:
					match = predicate;
					list2 = list4;
					num = 1;
					break;
				}
			}
		}

		private unsafe static void OnCharacterRelationChange(this StoryComponent self, Evt_CultivationCharacterRelationToCharacterChanged obj)
		{
			int num = 2;
			<>c__DisplayClass20_0 obj3 = default;
			Predicate<BubbleDialogue> match = default;
			List<BubbleDialogue> list2 = default;
			while (true)
			{
				List<BubbleDialogue> list4;
				Predicate<BubbleDialogue> predicate;
				switch (num)
				{
				default:
					obj3 = new <>c__DisplayClass20_0();
					obj3.scriptComp = ((CultivationComponent)(((Entity)(((Entity)(self)).ClientScene())).CultivationComp())).ScriptComp();
					list4 = ((TbBubbleDialogue)(((Tables)(CfgManager.tables)).TbBubbleDialogue)).DataList;
					predicate = <>c.<>9__20_0;
					if (predicate == null)
					{
						match = predicate;
						list2 = list4;
						num = 1;
						break;
					}
					goto IL_00a5;
				case 1:
					list4 = list2;
					predicate = (<>c.<>9__20_0 = (BubbleDialogue x) => ((BubbleDialogue)(x)).Condition == (Condition)3);
					goto IL_00a5;
				case 0:
					{
						List<BubbleDialogue> list = list2.FindAll(match);
						List<CultivationCharacterRelationToCharacterChangeInfo>.Enumerator enumerator = ((Evt_CultivationCharacterRelationToCharacterChanged*)((nint)(&obj)))->ChangeInfos.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									}
									break;
								}
								<>c__DisplayClass20_0 obj2 = obj3;
								CultivationCharacterRelationToCharacterChangeInfo data = enumerator.Current;
								List<BubbleDialogue> list3 = list.FindAll((BubbleDialogue x) =>
								{
									int num2 = 2;
									string[] array = default;
									int num3 = default;
									int num4 = default;
									RelationTarget relationTarget = default;
									while (true)
									{
										switch (num2)
										{
										case 8:
											array = ((BubbleDialogue)(x)).ConditionParam.Split((char)ExprUtility.Xor((-1719841873), (-1719841917)), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
											num2 = ((array.Length != 3) ? 5 : 7);
											break;
										case 1:
											return ((CultivationScriptComponent)(obj2.scriptComp)).IsAnyCharacterRelationBetween((cfg.ip_character.IPCharacterEnum)((int)((CultivationCharacterRelationToCharacterChangeInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data)))->CharacterIP), (num3), (num4));
										case 6:
											num2 = ((relationTarget != (RelationTarget)2) ? 3 : 4);
											break;
										case 7:
											num3 = Convert.ToInt32(array[ExprUtility.Multiply((-1691519837), (0))]);
											num4 = Convert.ToInt32(array[1]);
											relationTarget = (RelationTarget)Convert.ToInt32(array[2]);
											num2 = ((relationTarget != RelationTarget.Any) ? 6 : 1);
											break;
										case 0:
											return (byte)(0) != 0;
										case 5:
											return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										default:
											num2 = (StoryComponentSystem.CheckDialogueBubbleCharacter((BubbleDialogue)(x), (((CultivationCharacterRelationToCharacterChangeInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data)))->StoryCharacterID), (((CultivationCharacterRelationToCharacterChangeInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data)))->Position)) ? 8 : 0);
											break;
										case 4:
											return ((CultivationScriptComponent)(obj2.scriptComp)).IsAllCharacterRelationBetween((cfg.ip_character.IPCharacterEnum)((int)((CultivationCharacterRelationToCharacterChangeInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data)))->CharacterIP), (num3), (num4));
										case 3:
											return (byte)(0) != 0;
										}
									}
								});
								StoryComponentSystem.TriggerBubbleRefresh((StoryComponent)(self), (List<BubbleDialogue>)(list3));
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
					IL_00a5:
					match = predicate;
					list2 = list4;
					num = 0;
					break;
				}
			}
		}

		private unsafe static void OnCharacterPressureChange(this StoryComponent self, Evt_CultivationCharacterPressureChanged obj)
		{
			int num = 1;
			Predicate<BubbleDialogue> match = default;
			List<BubbleDialogue> list2 = default;
			while (true)
			{
				List<BubbleDialogue> list4;
				Predicate<BubbleDialogue> predicate;
				switch (num)
				{
				default:
					list4 = ((TbBubbleDialogue)(((Tables)(CfgManager.tables)).TbBubbleDialogue)).DataList;
					predicate = <>c.<>9__21_0;
					if (predicate == null)
					{
						match = predicate;
						list2 = list4;
						num = 2;
						break;
					}
					goto IL_0077;
				case 2:
					list4 = list2;
					predicate = (<>c.<>9__21_0 = (BubbleDialogue x) => ((BubbleDialogue)(x)).Condition == (Condition)ExprUtility.Add((2018297415), (-2018297411)));
					goto IL_0077;
				case 0:
					{
						List<BubbleDialogue> list = list2.FindAll(match);
						List<CultivationCharacterPressureChangeInfo>.Enumerator enumerator = ((Evt_CultivationCharacterPressureChanged*)((nint)(&obj)))->ChangeInfos.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									}
									break;
								}
								CultivationCharacterPressureChangeInfo data = enumerator.Current;
								List<BubbleDialogue> list3 = list.FindAll((BubbleDialogue x) =>
								{
									int num2 = 4;
									int num3 = default;
									int num4 = default;
									string[] array = default;
									while (true)
									{
										switch (num2)
										{
										case 1:
											return (byte)(0) != 0;
										case 3:
											num2 = ((num3 > data.NextPressure) ? 6 : 2);
											break;
										case 2:
											return ((data.NextPressure > num4) ? 1 : 0) == 0;
										case 5:
											if (array.Length == 2)
											{
												num2 = 8;
												break;
											}
											goto IL_0045;
										case 8:
											num3 = Convert.ToInt32(array[0]);
											num4 = Convert.ToInt32(array[1]);
											goto IL_0045;
										case 7:
											num3 = Convert.ToInt32(array[0]);
											num4 = Convert.ToInt32(array[ExprUtility.Multiply((-1691519837), (0))]);
											goto IL_0045;
										default:
											num2 = (StoryComponentSystem.CheckDialogueBubbleCharacter((BubbleDialogue)(x), (((CultivationCharacterPressureChangeInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data)))->StoryCharacterID), (((CultivationCharacterPressureChangeInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data)))->Position)) ? 0 : 1);
											break;
										case 0:
											array = ((BubbleDialogue)(x)).ConditionParam.Split((char)(44), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
											num3 = 0;
											num4 = 0;
											num2 = ((array.Length != (1)) ? 5 : 7);
											break;
										case 6:
											{
												return (byte)(0) != 0;
											}
											IL_0045:
											num2 = 3;
											break;
										}
									}
								});
								StoryComponentSystem.TriggerBubbleRefresh((StoryComponent)(self), (List<BubbleDialogue>)(list3));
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
					IL_0077:
					match = predicate;
					list2 = list4;
					num = 0;
					break;
				}
			}
		}

		private unsafe static void OnCharacterStateChange(this StoryComponent self, Evt_CultivationCharacterStatusesChanged obj)
		{
			int num = 1;
			List<BubbleDialogue> list2 = default;
			Predicate<BubbleDialogue> match = default;
			while (true)
			{
				List<BubbleDialogue> list4;
				Predicate<BubbleDialogue> predicate;
				switch (num)
				{
				case 0:
					list4 = list2;
					predicate = (<>c.<>9__22_0 = (BubbleDialogue x) => ((BubbleDialogue)(x)).Condition == (Condition)5);
					goto IL_0077;
				default:
					list4 = ((TbBubbleDialogue)(((Tables)(CfgManager.tables)).TbBubbleDialogue)).DataList;
					predicate = <>c.<>9__22_0;
					if (predicate == null)
					{
						match = predicate;
						list2 = list4;
						num = 0;
						break;
					}
					goto IL_0077;
				case 2:
					{
						List<BubbleDialogue> list = list2.FindAll(match);
						List<CultivationCharacterStatusChangeInfo>.Enumerator enumerator = ((Evt_CultivationCharacterStatusesChanged*)((nint)(&obj)))->ChangeInfos.GetEnumerator();
						try
						{
							while (true)
							{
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
										return;
									}
									break;
								}
								CultivationCharacterStatusChangeInfo data = enumerator.Current;
								List<BubbleDialogue> list3 = list.FindAll((BubbleDialogue x) =>
								{
									int num2 = 2;
									while (true)
									{
										switch (num2)
										{
										default:
											num2 = ((!StoryComponentSystem.CheckDialogueBubbleCharacter((BubbleDialogue)(x), (((CultivationCharacterStatusChangeInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data)))->StoryCharacterID), (((CultivationCharacterStatusChangeInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data)))->Position))) ? 1 : 0);
											break;
										case 1:
											return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										case 0:
										{
											int num3 = Convert.ToInt32(((BubbleDialogue)(x)).ConditionParam);
											List<CultivationCharacterStatusData>.Enumerator enumerator2 = data.AddedStatuses.GetEnumerator();
											try
											{
												while (true)
												{
													IL_00b4:
													num2 = 2;
													while (true)
													{
														switch (num2)
														{
														case 1:
															return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
														case 2:
															if (enumerator2.MoveNext())
															{
																num2 = 0;
																continue;
															}
															goto end_IL_00a0;
														}
														if (enumerator2.Current.ID == num3)
														{
															num2 = 1;
															continue;
														}
														goto IL_00b4;
														continue;
														end_IL_00a0:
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
													((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
											return 0 switch
											{
												_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
											};
										}
										}
									}
								});
								StoryComponentSystem.TriggerBubbleRefresh((StoryComponent)(self), (List<BubbleDialogue>)(list3));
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
					IL_0077:
					match = predicate;
					list2 = list4;
					num = 2;
					break;
				}
			}
		}

		private static void OnPanelClose(this StoryComponent self, Evt_OnPanelClose obj)
		{
			int num = 0;
			List<BubbleDialogue> list2 = default;
			<>c__DisplayClass23_0 obj2 = default;
			Predicate<BubbleDialogue> match = default;
			while (true)
			{
				List<BubbleDialogue> list3;
				Predicate<BubbleDialogue> predicate;
				switch (num)
				{
				case 2:
					list3 = list2;
					predicate = (<>c.<>9__23_0 = (BubbleDialogue x) => ((BubbleDialogue)(x)).Condition == (Condition)7);
					goto IL_0083;
				default:
					obj2 = new <>c__DisplayClass23_0();
					obj2.panelName = obj.PanelName;
					list3 = ((TbBubbleDialogue)(((Tables)(CfgManager.tables)).TbBubbleDialogue)).DataList;
					predicate = <>c.<>9__23_0;
					if (predicate == null)
					{
						match = predicate;
						list2 = list3;
						num = 2;
						break;
					}
					goto IL_0083;
				case 1:
					{
						List<BubbleDialogue> list = list2.FindAll(match).FindAll(obj2.<OnPanelClose>b__1);
						StoryComponentSystem.TriggerBubbleRefresh((StoryComponent)(self), (List<BubbleDialogue>)(list));
						return;
					}
					IL_0083:
					match = predicate;
					list2 = list3;
					num = 1;
					break;
				}
			}
		}

		private static void OnBattleFinishEvt(this StoryComponent self, Evt_BattleFinish obj)
		{
			int num = 0;
			<>c__DisplayClass24_0 obj2 = default;
			Predicate<BubbleDialogue> match = default;
			List<BubbleDialogue> list2 = default;
			while (true)
			{
				List<BubbleDialogue> list3;
				Predicate<BubbleDialogue> predicate;
				switch (num)
				{
				default:
					obj2 = new <>c__DisplayClass24_0();
					obj2.obj = obj;
					list3 = ((TbBubbleDialogue)(((Tables)(CfgManager.tables)).TbBubbleDialogue)).DataList;
					predicate = <>c.<>9__24_0;
					if (predicate == null)
					{
						match = predicate;
						list2 = list3;
						num = 2;
						break;
					}
					goto IL_007e;
				case 2:
					list3 = list2;
					predicate = (<>c.<>9__24_0 = (BubbleDialogue x) => ((BubbleDialogue)(x)).Condition == (Condition)6);
					goto IL_007e;
				case 1:
					{
						List<BubbleDialogue> list = list2.FindAll(match).FindAll(obj2.<OnBattleFinishEvt>b__1);
						StoryComponentSystem.TriggerBubbleRefresh((StoryComponent)(self), (List<BubbleDialogue>)(list));
						return;
					}
					IL_007e:
					match = predicate;
					list2 = list3;
					num = 1;
					break;
				}
			}
		}

		private unsafe static void OnOrderScheduleEvt(this StoryComponent self, Evt_CultivationCharacterScheduleChanged obj)
		{
			int num = 1;
			Predicate<BubbleDialogue> match = default;
			List<BubbleDialogue> list2 = default;
			while (true)
			{
				List<BubbleDialogue> list4;
				Predicate<BubbleDialogue> predicate;
				switch (num)
				{
				default:
					list4 = ((TbBubbleDialogue)(((Tables)(CfgManager.tables)).TbBubbleDialogue)).DataList;
					predicate = <>c.<>9__25_0;
					if (predicate == null)
					{
						match = predicate;
						list2 = list4;
						num = 0;
						break;
					}
					goto IL_0077;
				case 0:
					list4 = list2;
					predicate = (<>c.<>9__25_0 = (BubbleDialogue x) => ((BubbleDialogue)(x)).Condition == (Condition)8);
					goto IL_0077;
				case 2:
					{
						List<BubbleDialogue> list = list2.FindAll(match);
						List<CultivationCharacterScheduleChangeInfo>.Enumerator enumerator = ((Evt_CultivationCharacterScheduleChanged*)((nint)(&obj)))->ChangeInfos.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									}
									break;
								}
								CultivationCharacterScheduleChangeInfo data = enumerator.Current;
								List<BubbleDialogue> list3 = list.FindAll((BubbleDialogue x) =>
								{
									int num2 = 15;
									cfg.Cultivation.ECharacterScheduleType result = default;
									cfg.Cultivation.ELiveType result3 = default;
									cfg.Cultivation.ETrainingType result2 = default;
									string[] array = default;
									cfg.Cultivation.ERestType result5 = default;
									cfg.Cultivation.ELiveType result4 = default;
									cfg.Cultivation.ETrainingType result7 = default;
									cfg.Cultivation.ERestType result6 = default;
									while (true)
									{
										switch (num2)
										{
										case 5:
											num2 = ((result != (cfg.Cultivation.ECharacterScheduleType)2) ? 41 : 27);
											break;
										case 33:
											num2 = ((result != (cfg.Cultivation.ECharacterScheduleType)8) ? 35 : 22);
											break;
										case 28:
											return (byte)(0) != 0;
										case 51:
											return result3 == (cfg.Cultivation.ELiveType)data.NextScheduleSubType;
										case 26:
											return ((result == data.ScheduleType) ? 1 : 0) == 0;
										case 20:
											return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										case 42:
											return (byte)(0) != 0;
										case 39:
											return (byte)(0) != 0;
										case 49:
											if (result2 == (cfg.Cultivation.ETrainingType)data.PrevScheduleSubType)
											{
												num2 = 24;
												break;
											}
											goto IL_046f;
										case 43:
											array = ((BubbleDialogue)(x)).ConditionParam.Split((char)ExprUtility.Xor((-1719841873), (-1719841917)), (StringSplitOptions)(0));
											num2 = ((array.Length != 3) ? 34 : 45);
											break;
										case 31:
											return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										case 32:
											num2 = ((result5 == (cfg.Cultivation.ERestType)data.NextScheduleSubType) ? 11 : 18);
											break;
										case 50:
											return (byte)(0) != 0;
										case 13:
											num2 = ((result == data.ScheduleType) ? 14 : 31);
											break;
										case 27:
											num2 = (Enum.TryParse<cfg.Cultivation.ELiveType>(array[1], out result4) ? 36 : 17);
											break;
										case 23:
											num2 = ((result != (cfg.Cultivation.ECharacterScheduleType)8) ? 48 : 9);
											break;
										case 6:
											num2 = (Enum.TryParse<cfg.Cultivation.ETrainingType>(array[1], out result7) ? 8 : 47);
											break;
										case 40:
											if (data.ScheduleType == (cfg.Cultivation.ECharacterScheduleType)2)
											{
												num2 = 29;
												break;
											}
											goto IL_0692;
										case 45:
											num2 = (Enum.TryParse<cfg.Cultivation.ECharacterScheduleType>(array[0], out result) ? 10 : 7);
											break;
										case 0:
											return (byte)(1) != 0;
										case 46:
											num2 = ((result == (cfg.Cultivation.ECharacterScheduleType)2) ? 1 : 21);
											break;
										case 1:
											num2 = ((!Enum.TryParse<cfg.Cultivation.ELiveType>(array[1], out result3)) ? 44 : 2);
											break;
										case 37:
											return (byte)(0) != 0;
										case 30:
											return (byte)(0) != 0;
										case 2:
											num2 = ((result == data.ScheduleType) ? 51 : 20);
											break;
										case 10:
											num2 = ((!(array[2] != "0")) ? 5 : 46);
											break;
										case 22:
											num2 = ((!Enum.TryParse<cfg.Cultivation.ERestType>(array[1], out result6)) ? 39 : 13);
											break;
										case 34:
											return (byte)(0) != 0;
										case 8:
											num2 = ((result != data.ScheduleType) ? 28 : 38);
											break;
										case 3:
											return ((result == data.ScheduleType) ? 1 : 0) == 0;
										case 21:
											num2 = ((result != (cfg.Cultivation.ECharacterScheduleType)ExprUtility.Add((2018297415), (-2018297411))) ? 33 : 6);
											break;
										case 12:
											return (byte)(0) != 0;
										case 19:
											return (byte)(1) != 0;
										case 11:
											return ((result == data.ScheduleType) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
										case 38:
											return result7 == (cfg.Cultivation.ETrainingType)data.NextScheduleSubType;
										case 25:
											return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										default:
											num2 = (StoryComponentSystem.CheckDialogueBubbleCharacter((BubbleDialogue)(x), (((CultivationCharacterScheduleChangeInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data)))->StoryCharacterID), (((CultivationCharacterScheduleChangeInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data)))->Position)) ? 43 : 25);
											break;
										case 16:
											if (data.ScheduleType == (cfg.Cultivation.ECharacterScheduleType)8)
											{
												num2 = 32;
												break;
											}
											goto IL_01fc;
										case 29:
											num2 = ((result4 != (cfg.Cultivation.ELiveType)data.NextScheduleSubType) ? 19 : 3);
											break;
										case 44:
											return (byte)(0) != 0;
										case 35:
											return result == data.ScheduleType;
										case 24:
											if (data.ScheduleType == (cfg.Cultivation.ECharacterScheduleType)(4))
											{
												num2 = 52;
												break;
											}
											goto IL_046f;
										case 4:
											if (result5 == (cfg.Cultivation.ERestType)data.PrevScheduleSubType)
											{
												num2 = 16;
												break;
											}
											goto IL_01fc;
										case 18:
											return (byte)(1) != 0;
										case 47:
											return (byte)(0) != 0;
										case 17:
											return (byte)(0) != 0;
										case 14:
											return result6 == (cfg.Cultivation.ERestType)data.NextScheduleSubType;
										case 41:
											num2 = ((result != (cfg.Cultivation.ECharacterScheduleType)(4)) ? 23 : 53);
											break;
										case 7:
											return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										case 9:
											num2 = ((!Enum.TryParse<cfg.Cultivation.ERestType>(array[1], out result5)) ? 42 : 4);
											break;
										case 36:
											if (result4 == (cfg.Cultivation.ELiveType)data.PrevScheduleSubType)
											{
												num2 = 40;
												break;
											}
											goto IL_0692;
										case 53:
											num2 = ((!Enum.TryParse<cfg.Cultivation.ETrainingType>(array[1], out result2)) ? 30 : 49);
											break;
										case 52:
											num2 = ((result2 == (cfg.Cultivation.ETrainingType)data.NextScheduleSubType) ? 26 : 0);
											break;
										case 48:
											{
												return result == data.ScheduleType;
											}
											IL_01fc:
											num2 = 37;
											break;
											IL_0692:
											num2 = 50;
											break;
											IL_046f:
											num2 = 12;
											break;
										}
									}
								});
								StoryComponentSystem.TriggerBubbleRefresh((StoryComponent)(self), (List<BubbleDialogue>)(list3));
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
					IL_0077:
					match = predicate;
					list2 = list4;
					num = 2;
					break;
				}
			}
		}

		private static bool CheckDialogueBubbleCharacter(BubbleDialogue bubbleDialogue, int storyCharacterID, int position)
		{
			int num = 11;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 10:
					return (byte)(0) != 0;
				case 14:
					num = ((((BubbleDialogue)(bubbleDialogue)).Charater == storyCharacterID) ? 13 : 12);
					break;
				case 1:
					if (((BubbleDialogue)(bubbleDialogue)).Position != (Position)position)
					{
						num = 0;
						break;
					}
					goto IL_01ff;
				case 2:
					if (((BubbleDialogue)(bubbleDialogue)).Position != (Position)(4))
					{
						num = 14;
						break;
					}
					goto IL_020a;
				case 7:
					if (((BubbleDialogue)(bubbleDialogue)).Charater != storyCharacterID)
					{
						num = 10;
						break;
					}
					goto IL_01ff;
				case 0:
					return (byte)(0) != 0;
				default:
					if (((BubbleDialogue)(bubbleDialogue)).Charater != 0)
					{
						num = 2;
						break;
					}
					goto IL_020a;
				case 12:
					num2 = 0;
					goto IL_0215;
				case 9:
					if (((BubbleDialogue)(bubbleDialogue)).Charater != 0)
					{
						num = 7;
						break;
					}
					goto IL_01ff;
				case 4:
					if (num3 == 0)
					{
						num = 5;
						break;
					}
					goto IL_01ff;
				case 5:
					return (byte)(0) != 0;
				case 3:
					if (((BubbleDialogue)(bubbleDialogue)).Position == (Position)(4))
					{
						num = 9;
						break;
					}
					goto IL_01ff;
				case 15:
					if (((BubbleDialogue)(bubbleDialogue)).Position != (Position)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 1;
						break;
					}
					goto IL_015d;
				case 6:
					if (((BubbleDialogue)(bubbleDialogue)).Charater == 0)
					{
						num = 15;
						break;
					}
					goto IL_015d;
				case 13:
					num2 = ((((BubbleDialogue)(bubbleDialogue)).Position == (Position)position) ? 1 : 0);
					goto IL_0215;
				case 8:
					{
						return (byte)(1) != 0;
					}
					IL_01ff:
					num = 8;
					break;
					IL_015d:
					num = 3;
					break;
					IL_020a:
					num = 6;
					break;
					IL_0215:
					num3 = num2;
					num = 4;
					break;
				}
			}
		}

		private static bool CheckStoryBubbleCharacter(cfg.Cultivation.BubbleStory StoryBubble, cfg.ip_character.IPCharacterEnum ipCharacter, int position)
		{
			int num = 13;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 0:
					if (num2 == 0)
					{
						num = 4;
						break;
					}
					goto IL_01f6;
				case 3:
					num3 = ((((cfg.Cultivation.BubbleStory)(StoryBubble)).PositionID == position + ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
					goto IL_021b;
				case 15:
					if (((cfg.Cultivation.BubbleStory)(StoryBubble)).CharacterID == cfg.ip_character.IPCharacterEnum.None)
					{
						num = 6;
						break;
					}
					goto IL_0201;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((cfg.Cultivation.BubbleStory)(StoryBubble)).CharacterID != ipCharacter) ? 14 : 3);
					break;
				case 6:
					if (((cfg.Cultivation.BubbleStory)(StoryBubble)).PositionID != 0)
					{
						num = 10;
						break;
					}
					goto IL_0201;
				default:
					if (((cfg.Cultivation.BubbleStory)(StoryBubble)).CharacterID != cfg.ip_character.IPCharacterEnum.None)
					{
						num = 9;
						break;
					}
					goto IL_01c0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					if (((cfg.Cultivation.BubbleStory)(StoryBubble)).CharacterID != cfg.ip_character.IPCharacterEnum.None)
					{
						num = 5;
						break;
					}
					goto IL_01f6;
				case 10:
					if (((cfg.Cultivation.BubbleStory)(StoryBubble)).PositionID != position + (1))
					{
						num = 2;
						break;
					}
					goto IL_01f6;
				case 9:
					if (((cfg.Cultivation.BubbleStory)(StoryBubble)).PositionID != 0)
					{
						num = 1;
						break;
					}
					goto IL_01c0;
				case 14:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_021b;
				case 5:
					if (((cfg.Cultivation.BubbleStory)(StoryBubble)).CharacterID != ipCharacter)
					{
						num = 7;
						break;
					}
					goto IL_01f6;
				case 12:
					if (((cfg.Cultivation.BubbleStory)(StoryBubble)).PositionID == 0)
					{
						num = 8;
						break;
					}
					goto IL_01f6;
				case 11:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_01f6:
					num = 11;
					break;
					IL_0201:
					num = 12;
					break;
					IL_01c0:
					num = 15;
					break;
					IL_021b:
					num2 = num3;
					num = 0;
					break;
				}
			}
		}

		private static void OnStoryFinishEvt(this StoryComponent self, Evt_StoryFinish obj)
		{
			StoryComponentSystem.CheckStoryEndBubble((StoryComponent)(self), (obj.Type), (obj.Id));
		}

		private static void OnStoryGraphFinished(this StoryComponent self, Evt_OnStoryGraphFinished obj)
		{
			StoryComponentSystem.CheckStoryEndBubble((StoryComponent)(self), (1), (obj.StoryID));
		}

		private static void CheckStoryEndBubble(this StoryComponent self, int pIdType, int pIdVal)
		{
			int num = 2;
			<>c__DisplayClass30_0 obj = default;
			Predicate<BubbleDialogue> match = default;
			List<BubbleDialogue> list2 = default;
			while (true)
			{
				List<BubbleDialogue> list3;
				Predicate<BubbleDialogue> predicate;
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass30_0();
					obj.pIdType = pIdType;
					obj.pIdVal = pIdVal;
					list3 = ((TbBubbleDialogue)(((Tables)(CfgManager.tables)).TbBubbleDialogue)).DataList;
					predicate = <>c.<>9__30_0;
					if (predicate == null)
					{
						match = predicate;
						list2 = list3;
						num = 0;
						break;
					}
					goto IL_0085;
				case 0:
					list3 = list2;
					predicate = (<>c.<>9__30_0 = (BubbleDialogue x) => ((BubbleDialogue)(x)).Condition == (Condition)9);
					goto IL_0085;
				case 1:
					{
						List<BubbleDialogue> list = list2.FindAll(match).FindAll(obj.<CheckStoryEndBubble>b__1);
						StoryComponentSystem.TriggerBubbleRefresh((StoryComponent)(self), (List<BubbleDialogue>)(list));
						return;
					}
					IL_0085:
					match = predicate;
					list2 = list3;
					num = 1;
					break;
				}
			}
		}

		private static void OnInvokeDateBubbleEvt(this StoryComponent self, Evt_InvokeDateBubble obj)
		{
			int num = 1;
			<>c__DisplayClass31_0 obj2 = default;
			Predicate<BubbleDialogue> match = default;
			List<BubbleDialogue> list2 = default;
			while (true)
			{
				List<BubbleDialogue> list3;
				Predicate<BubbleDialogue> predicate;
				switch (num)
				{
				default:
					obj2 = new <>c__DisplayClass31_0();
					obj2.obj = obj;
					list3 = ((TbBubbleDialogue)(((Tables)(CfgManager.tables)).TbBubbleDialogue)).DataList;
					predicate = <>c.<>9__31_0;
					if (predicate == null)
					{
						match = predicate;
						list2 = list3;
						num = 0;
						break;
					}
					goto IL_007e;
				case 0:
					list3 = list2;
					predicate = (<>c.<>9__31_0 = (BubbleDialogue x) => ((BubbleDialogue)(x)).Condition == (Condition)(10));
					goto IL_007e;
				case 2:
					{
						List<BubbleDialogue> list = list2.FindAll(match).FindAll(obj2.<OnInvokeDateBubbleEvt>b__1);
						StoryComponentSystem.TriggerBubbleRefresh((StoryComponent)(self), (List<BubbleDialogue>)(list));
						return;
					}
					IL_007e:
					match = predicate;
					list2 = list3;
					num = 2;
					break;
				}
			}
		}

		private static void OnGuideSuccess(this StoryComponent self, Evt_NewbieGuideFinished obj)
		{
			StoryComponentSystem.CheckGuideSuccessBubble((StoryComponent)(self), (obj.GuideId));
		}

		private static void CheckGuideSuccessBubble(this StoryComponent self, int pIdVal)
		{
			int num = 1;
			<>c__DisplayClass33_0 obj = default;
			Predicate<BubbleDialogue> match = default;
			List<BubbleDialogue> list2 = default;
			while (true)
			{
				List<BubbleDialogue> list3;
				Predicate<BubbleDialogue> predicate;
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass33_0();
					obj.pIdVal = pIdVal;
					list3 = ((TbBubbleDialogue)(((Tables)(CfgManager.tables)).TbBubbleDialogue)).DataList;
					predicate = <>c.<>9__33_0;
					if (predicate == null)
					{
						match = predicate;
						list2 = list3;
						num = 2;
						break;
					}
					goto IL_007e;
				case 2:
					list3 = list2;
					predicate = (<>c.<>9__33_0 = (BubbleDialogue x) => ((BubbleDialogue)(x)).Condition == (Condition)ExprUtility.Multiply((-1698596379), (-1555418321)));
					goto IL_007e;
				case 0:
					{
						List<BubbleDialogue> list = list2.FindAll(match).FindAll(obj.<CheckGuideSuccessBubble>b__1);
						StoryComponentSystem.TriggerBubbleRefresh((StoryComponent)(self), (List<BubbleDialogue>)(list));
						return;
					}
					IL_007e:
					match = predicate;
					list2 = list3;
					num = 0;
					break;
				}
			}
		}

		[EntitySystem]
		private static void Awake(this StoryComponent self, bool a)
		{
			self.bGlobalMode = a;
			StoryComponentSystem.InitBubbleDialogueSystem((StoryComponent)(self));
			StoryComponentSystem.InitOssReportSystem((StoryComponent)(self));
		}

		[EntitySystem]
		private static void Destroy(this StoryComponent self)
		{
			self.ReviewScopeDepth = 0;
			((StoryComponent)(self)).ReleaseAll();
			StoryComponentSystem.UnInitBubbleDialogueSystem((StoryComponent)(self));
			StoryComponentSystem.UnInitOssReportSystem((StoryComponent)(self));
		}

		public static void ReleaseAll(this StoryComponent self)
		{
			Log.LogInfo((string)("StoryComponentSystem ReleaseAll"));
			((StoryComponent)(self)).DisposeAllStory();
			((StoryComponent)(self)).DisposeAllPrepareStory((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((StoryComponent)(self)).ClearAllCharacter((((byte)(1))) != 0, (((byte)(0))) != 0);
		}

		[AsyncStateMachine(typeof(<SaveStoryDetailToServer>d__38))]
		private unsafe static ETTask SaveStoryDetailToServer(this StoryComponent self, Story story, StoryFinishInfo finishInfo)
		{
			<SaveStoryDetailToServer>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.story = story;
			obj.finishInfo = finishInfo;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<SaveStoryDetailToServer>d__38*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static ByteString MergeStoryDetail(ByteString serverDetail, StoryFinishInfo finishInfo)
		{
			int num = 7;
			StoryDetailData storyDetailData2 = default;
			HashSet<int> hashSet = default;
			StoryDetailData storyDetailData7 = default;
			object obj = default;
			StoryDetailData storyDetailData4 = default;
			StoryDetailData storyDetailData5 = default;
			while (true)
			{
				StoryDetailData storyDetailData6;
				StoryDetailData storyDetailData9;
				StoryDetailData storyDetailData8;
				object obj2;
				switch (num)
				{
				case 5:
					storyDetailData6 = storyDetailData2;
					((HashSet<int>)(hashSet)).UnionWith((IEnumerable<int>)(finishInfo.TriggeredNodes));
					goto IL_00dd;
				case 3:
					storyDetailData6 = storyDetailData7;
					if (obj != null)
					{
						storyDetailData2 = storyDetailData6;
						num = 5;
						break;
					}
					goto IL_00dd;
				default:
					storyDetailData9 = StoryDetailData.FromByteString((ByteString)(serverDetail));
					if (storyDetailData9 == null)
					{
						storyDetailData4 = storyDetailData9;
						num = 4;
						break;
					}
					goto IL_009d;
				case 0:
					storyDetailData8 = storyDetailData5;
					obj2 = null;
					goto IL_00c1;
				case 4:
					storyDetailData9 = new StoryDetailData();
					goto IL_009d;
				case 6:
					storyDetailData8 = storyDetailData5;
					obj2 = finishInfo.TriggeredNodes;
					goto IL_00c1;
				case 1:
				{
					StoryDetailData storyDetailData3 = storyDetailData4;
					hashSet = new HashSet<int>(storyDetailData3.TriggeredNodes);
					if (finishInfo == null)
					{
						storyDetailData5 = storyDetailData3;
						num = 0;
					}
					else
					{
						storyDetailData5 = storyDetailData3;
						num = 6;
					}
					break;
				}
				case 2:
					{
						StoryDetailData storyDetailData = storyDetailData2;
						storyDetailData.TriggeredNodes = new List<int>(hashSet);
						return ((StoryDetailData)(storyDetailData)).ToByteString();
					}
					IL_00dd:
					storyDetailData2 = storyDetailData6;
					num = 2;
					break;
					IL_00c1:
					obj = obj2;
					storyDetailData7 = storyDetailData8;
					num = 3;
					break;
					IL_009d:
					storyDetailData4 = storyDetailData9;
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<GMSetStoryArchiveUnlock>d__40))]
		public unsafe static ETTask<bool> GMSetStoryArchiveUnlock(this StoryComponent self, List<int> storyIds, bool unlock)
		{
			<GMSetStoryArchiveUnlock>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.storyIds = storyIds;
			obj.unlock = unlock;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<GMSetStoryArchiveUnlock>d__40*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GMSetStoryNodeArchiveUnlock>d__41))]
		public unsafe static ETTask<bool> GMSetStoryNodeArchiveUnlock(this StoryComponent self, int storyId, List<int> nodeIds, bool unlock)
		{
			<GMSetStoryNodeArchiveUnlock>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.storyId = storyId;
			obj.nodeIds = nodeIds;
			obj.unlock = unlock;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<GMSetStoryNodeArchiveUnlock>d__41*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void GMRefreshPlotRecapReadNodes(this StoryComponent self, int storyId, List<int> triggeredNodes)
		{
			int num = 7;
			object obj4 = default;
			int num5 = default;
			PlotRecapComponent plotRecapComponent = default;
			object obj5 = default;
			Scene scene = default;
			object obj = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				object obj3;
				int num4;
				int num6;
				object obj2;
				switch (num)
				{
				case 5:
					obj3 = obj4;
					num4 = num5;
					num6 = triggeredNodes.Count;
					goto IL_00e2;
				case 3:
					((PlotRecapComponent)(plotRecapComponent)).UpdateReadNodesCache((storyId), (IEnumerable<int>)(triggeredNodes));
					if (triggeredNodes == null)
					{
						num5 = storyId;
						obj4 = "[GM][StoryArchive] 已刷新 PlotRecap 本地已读节点缓存 storyId:{0} 节点数:{1}";
						num = 6;
					}
					else
					{
						num5 = storyId;
						obj4 = "[GM][StoryArchive] 已刷新 PlotRecap 本地已读节点缓存 storyId:{0} 节点数:{1}";
						num = 5;
					}
					break;
				case 1:
					plotRecapComponent = (PlotRecapComponent)obj5;
					if (plotRecapComponent == null)
					{
						return;
					}
					num = 3;
					break;
				case 2:
					obj2 = null;
					goto IL_00b8;
				default:
				{
					Scene scene2 = ((Entity)(self)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 2;
					}
					else
					{
						scene = scene2;
						num = 0;
					}
					break;
				}
				case 6:
					obj3 = obj4;
					num4 = num5;
					num6 = 0;
					goto IL_00e2;
				case 0:
					obj2 = ((Entity)(scene)).PlotRecapComp();
					goto IL_00b8;
				case 4:
					{
						Log.Info((string)(ZString.Format((string)(obj), (num2), (num3))));
						return;
					}
					IL_00b8:
					obj5 = obj2;
					num = 1;
					break;
					IL_00e2:
					num3 = num6;
					num2 = num4;
					obj = obj3;
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<GMCollectStoryNodeIndices>d__43))]
		private unsafe static ETTask<List<int>> GMCollectStoryNodeIndices(this StoryComponent self, int storyId)
		{
			<GMCollectStoryNodeIndices>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<List<int>>.Create();
			obj.self = self;
			obj.storyId = storyId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<List<int>>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<GMCollectStoryNodeIndices>d__43*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<List<int>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GMLoadStoryArchive>d__44))]
		private unsafe static ETTask<StoryDetailData> GMLoadStoryArchive(NetworkComponent network, int storyId)
		{
			<GMLoadStoryArchive>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<StoryDetailData>.Create();
			obj.network = network;
			obj.storyId = storyId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<StoryDetailData>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<GMLoadStoryArchive>d__44*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<StoryDetailData>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GMSaveStoryArchive>d__45))]
		private unsafe static ETTask<bool> GMSaveStoryArchive(NetworkComponent network, int storyId, List<int> triggeredNodes)
		{
			<GMSaveStoryArchive>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.network = network;
			obj.storyId = storyId;
			obj.triggeredNodes = triggeredNodes;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<GMSaveStoryArchive>d__45*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void SetStoryDataProvider(IStoryDataProvider dataProvider)
		{
			StoryDataProvider = dataProvider;
		}

		public static IStoryDataProvider GetStoryDataProvider()
		{
			return StoryDataProvider;
		}

		public static bool ContainsStory(this StoryComponent self, int id)
		{
			int num;
			if (self != null)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_00cb;
			IL_00cb:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					if (self.StoryList != null)
					{
						num = 4;
						continue;
					}
					break;
				case 7:
					num = ((num2 < self.StoryList.Count) ? 8 : 3);
					continue;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0048;
				case 8:
					num = ((((Story)(self.StoryList[num2])).StoryId == id) ? 2 : 5);
					continue;
				case 4:
					if (self.StoryList.Count != 0)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num2 += 1;
					goto IL_0048;
				case 0:
					return (byte)(0) != 0;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_0048:
					num = 7;
					continue;
				}
				break;
			}
			goto IL_00cb;
		}

		public static bool RegisterCrossStagePreload(this StoryComponent self, int storyId)
		{
						goto __obf_state_152_default;
			__obf_state_152_3:
				return ((HashSet<int>)(self.CrossStagePreloadStoryIds)).Add((storyId));
			__obf_state_152_1:
				if (!((HashSet<int>)(self.HandedOffPreloadStoryIds)).Contains((storyId)))
				{
					goto __obf_state_152_3;
				}
				goto IL_0030;
			__obf_state_152_default:
				if (storyId > 0)
				{
					goto __obf_state_152_1;
				}
				goto IL_0030;
			__obf_state_152_0:
				{
					return (byte)(0) != 0;
				}
			IL_0030:
				goto __obf_state_152_0;


		}

		public static bool IsCrossStagePreloadRegistered(this StoryComponent self, int storyId)
		{
			return ((HashSet<int>)(self.CrossStagePreloadStoryIds)).Contains((storyId));
		}

		public static bool UnregisterCrossStagePreload(this StoryComponent self, int storyId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((HashSet<int>)(self.HandedOffPreloadStoryIds)).Remove((storyId));
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((!((HashSet<int>)(self.CrossStagePreloadStoryIds)).Remove((storyId))) ? 2 : 1);
			}
		}

		private static void WarnUnusedCrossStagePreload(int storyId, string reason)
		{
			Log.LogWarning((string)("[Story][CrossStagePreload][Unused] story={0} 已跨阶段但未被目标阶段消费，原因：{1}"), (storyId), (string)(reason));
		}

		public static bool ContainsPrepareStory(this StoryComponent self, int id)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_007e;
				case 2:
					return (byte)(1) != 0;
				case 4:
					num = ((num2 < self.PrepareStoryList.Count) ? 3 : 5);
					break;
				case 3:
					num = ((((Story)(self.PrepareStoryList[num2])).StoryId != id) ? 1 : 2);
					break;
				default:
					num2 = 0;
					goto IL_007e;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_007e:
					num = 4;
					break;
				}
			}
		}

		public static Story GetStory(this StoryComponent self, int id)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 < self.StoryList.Count)
					{
						num = 4;
						break;
					}
					return null;
				default:
					num2 = 0;
					goto IL_0050;
				case 3:
					return self.StoryList[num2];
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0050;
				case 4:
					{
						num = ((((Story)(self.StoryList[num2])).StoryId == id) ? 3 : 0);
						break;
					}
					IL_0050:
					num = 2;
					break;
				}
			}
		}

		public static Story GetPrepareStory(this StoryComponent self, int id, bool remove = false)
		{
			int num = 0;
			int num2 = default;
			Story story2 = default;
			while (true)
			{
				Story story;
				switch (num)
				{
				case 2:
					num = ((((Story)(self.PrepareStoryList[num2])).StoryId != id) ? 4 : 1);
					break;
				case 5:
					story = story2;
					self.PrepareStoryList.RemoveAt(num2);
					((StoryComponent)(self)).UnregisterCrossStagePreload((id));
					goto IL_00f4;
				case 3:
					return story2;
				default:
					num2 = 0;
					goto IL_0058;
				case 1:
					story = self.PrepareStoryList[num2];
					if (remove)
					{
						story2 = story;
						num = 5;
						break;
					}
					goto IL_00f4;
				case 6:
					if (num2 < self.PrepareStoryList.Count)
					{
						num = 2;
						break;
					}
					return null;
				case 4:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_0058;
					}
					IL_00f4:
					story2 = story;
					num = 3;
					break;
					IL_0058:
					num = 6;
					break;
				}
			}
		}

		public static string GetStoryGraphPath(this StoryComponent self, int storyId)
		{
			return PathUtil.GetStoryPath((storyId), ((self.bGlobalMode ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<LoadStory>d__57))]
		public unsafe static ETTask<Story> LoadStory(this StoryComponent self, int storyId, bool force = false, bool prepare = false)
		{
			<LoadStory>d__57 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Story>.Create();
			obj.self = self;
			obj.storyId = storyId;
			obj.force = force;
			obj.prepare = prepare;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Story>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<LoadStory>d__57*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<Story>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadAndStartStory_TEST>d__58))]
		public unsafe static ETTask<bool> LoadAndStartStory_TEST(this StoryComponent self, int storyId, bool force = false, LogicStartArgs args = default(LogicStartArgs), Func<ETTask> action = null, List<int> allowDynamicChoices = null)
		{
			<LoadAndStartStory_TEST>d__58 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.storyId = storyId;
			obj.force = force;
			obj.args = args;
			obj.action = action;
			obj.allowDynamicChoices = allowDynamicChoices;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<LoadAndStartStory_TEST>d__58*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadAndStartStory>d__59))]
		private unsafe static ETTask<bool> LoadAndStartStory(this StoryComponent self, int storyId, bool force = false, LogicStartArgs args = default(LogicStartArgs), Action<StoryFinishInfo> onStoryFinish = null, System.Action onStoryDispose = null, Action<StoryFinishInfo> onStoryCmdNodesFinish = null, bool isFirstStory = true, List<int> allowDynamicChoices = null)
		{
			<LoadAndStartStory>d__59 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.storyId = storyId;
			obj.force = force;
			obj.args = args;
			obj.onStoryFinish = onStoryFinish;
			obj.onStoryDispose = onStoryDispose;
			obj.onStoryCmdNodesFinish = onStoryCmdNodesFinish;
			obj.isFirstStory = isFirstStory;
			obj.allowDynamicChoices = allowDynamicChoices;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<LoadAndStartStory>d__59*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadAndStartStory>d__60))]
		private unsafe static ETTask<bool> LoadAndStartStory(this StoryComponent self, PlayStoryData storyData, bool force = false, LogicStartArgs args = default(LogicStartArgs), Action<StoryFinishInfo> onStoryFinish = null, System.Action onStoryDispose = null, Action<StoryFinishInfo> onStoryCmdNodesFinish = null, bool isFirstStory = true)
		{
			<LoadAndStartStory>d__60 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.storyData = storyData;
			obj.force = force;
			obj.args = args;
			obj.onStoryFinish = onStoryFinish;
			obj.onStoryDispose = onStoryDispose;
			obj.onStoryCmdNodesFinish = onStoryCmdNodesFinish;
			obj.isFirstStory = isFirstStory;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<LoadAndStartStory>d__60*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void InitializeStoryPlayback(this StoryComponent self, Story story, int storyId, LogicStartArgs args)
		{
			int num = 5;
			Story story3 = default;
			<>c__DisplayClass61_0 obj = default;
			bool flag = default;
			int num3 = default;
			Story story4 = default;
			object obj3 = default;
			while (true)
			{
				Story story2;
				object obj2;
				int num2;
				switch (num)
				{
				case 7:
					story2 = story3;
					obj2 = new Func<StoryFinishInfo, ETTask>(obj.<InitializeStoryPlayback>b__0);
					goto IL_021f;
				case 1:
					((Story)(obj.story)).RecordSpecialNodeCounts((Node)(null), (HashSet<Node>)(null));
					((Story)(obj.story)).CheckDelayShowScheduleWatchPanel();
					if (((Story)(obj.story)).isPhoneStory)
					{
						num = 4;
						break;
					}
					goto IL_01bb;
				case 2:
					num2 = (((((Story)(obj.story)).IsReviewing ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_01f9;
				case 10:
				{
					flag = (byte)num3 != 0;
					Story story5 = obj.story;
					if (!flag)
					{
						story3 = story5;
						num = 9;
					}
					else
					{
						story3 = story5;
						num = 7;
					}
					break;
				}
				case 4:
					((StoryComponent)(obj.self)).SetPhoneStoryStatus((storyId), (EPhoneStoryStatus)(0));
					goto IL_01bb;
				default:
					obj = new <>c__DisplayClass61_0();
					obj.self = self;
					obj.story = story;
					((Story)(obj.story)).IsGMPlayback = ((args.IsGMPlayback ? ((byte)1) : ((byte)0))) != 0;
					((Story)(obj.story)).ReviewSession = (StoryReviewSession)(args.ReviewSession);
					num = ((!((Story)(obj.story)).IsGMPlayback) ? 2 : 8);
					break;
				case 6:
					((Story)(obj.story)).OssReportData.StoryId = storyId;
					((Story)(obj.story)).StartTime = (Time.realtimeSinceStartup);
					if (!flag)
					{
						return;
					}
					num = 0;
					break;
				case 3:
					((Story)(story4)).OnStoryFinishReport = (Func<StoryFinishInfo, ETTask>)(obj3);
					if (!((Story)(obj.story)).IsReviewing)
					{
						num = 1;
						break;
					}
					goto IL_01bb;
				case 8:
					num2 = 0;
					goto IL_01f9;
				case 9:
					story2 = story3;
					obj2 = null;
					goto IL_021f;
				case 0:
					{
						Log.Info((string)(ZString.Format((string)("[Story][OssReport]埋点数据记录 剧情开始.剧情ID:{0},开始时间:{1}"), (storyId), (((Story)(obj.story)).StartTime))));
						((StoryComponent)(obj.self)).ReportStoryOss((StoryOssReportData)(new StoryOssReportData
						{
							StoryId = storyId,
							Status = ExprUtility.Xor((-2097817526), (-2097817525))
						}));
						return;
					}
					IL_01f9:
					num3 = num2;
					num = 10;
					break;
					IL_021f:
					obj3 = obj2;
					story4 = story2;
					num = 3;
					break;
					IL_01bb:
					num = 6;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadAndStartStoryLogic>d__62))]
		public unsafe static ETTask<bool> LoadAndStartStoryLogic(this StoryComponent self, LogicStartArgs args, List<CStoryLogicParam> storyLogicCfgs = null)
		{
			<LoadAndStartStoryLogic>d__62 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.args = args;
			obj.storyLogicCfgs = storyLogicCfgs;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<LoadAndStartStoryLogic>d__62*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void PublishStoryLogicGroupEnded(this StoryComponent self, int logicId, bool completed)
		{
			if (self == null)
			{
				return;
			}
			Scene scene2 = default;
						goto __obf_state_153_default;
			__obf_state_153_default:
				if (((Entity)(self)).IsDisposed)
				{
					return;
				}
				goto __obf_state_153_0;
			__obf_state_153_0:
				scene2 = ((Entity)(self)).ClientScene();
				if (scene2 != null)
				{
					goto __obf_state_153_1;
				}
				return;
			__obf_state_153_1:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = scene2;
					Evt_StoryLogicGroupEnded evt_StoryLogicGroupEnded = new Evt_StoryLogicGroupEnded
					{
						LogicID = logicId,
						Completed = completed
					};
					TraceRt.ViewEnter((ExprUtility.Multiply((1345438633), (443080215))));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_StoryLogicGroupEnded));
					TraceRt.ViewExit();
					return;
				}


		}

		public static List<CStoryLogicParam> GetStoryListFormLogicId(this StoryComponent self, int logicID)
		{
			int num = 2;
			List<CStoryLogicParam> list = default;
			CTbStoryLogic value = default;
			CStoryLogicParam current = default;
			ConditionBase current2 = default;
			bool flag3 = default;
			ConditionBase current3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogError((string)("GetStoryListFormLogicId 表格数据为空，logicID={0}"), (logicID));
					return list;
				default:
					list = new List<CStoryLogicParam>();
					if (((TbStoryLogic)(((Tables)(CfgManager.tables)).TbStoryLogic)).DataMap.TryGetValue(logicID, out value))
					{
						if (value != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					num = 0;
					continue;
				case 1:
				{
					List<CStoryLogicParam>.Enumerator enumerator = ((CTbStoryLogic)(value)).SubStoryLogicParamList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_043d:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_042c;
									}
									num = 1;
									while (true)
									{
										switch (num)
										{
										default:
											current = enumerator.Current;
											Log.Info((string)(ZString.Concat((string)("[Story][Condition]Story condition evaluate, storyId:"), (((CStoryLogicParam)(current)).StoryID))));
											if (((CStoryLogicParam)(current)).RequireAllConditions)
											{
												goto IL_00b5;
											}
											num = 4;
											break;
										case 0:
										{
											bool flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
											List<ConditionBase>.Enumerator enumerator2 = ((CStoryLogicParam)(current)).StoryConditionList.GetEnumerator();
											try
											{
												while (true)
												{
													IL_01ab:
													num = 0;
													while (true)
													{
														bool flag2;
														switch (num)
														{
														case 0:
															if (!enumerator2.MoveNext())
															{
																goto end_IL_0135;
															}
															num = 3;
															continue;
														default:
															current2 = enumerator2.Current;
															flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
															if (((CStoryLogicParam)(current)).StoryID != 0)
															{
																num = 1;
																continue;
															}
															break;
														case 2:
															flag = (byte)(0) != 0;
															goto end_IL_0135;
														case 1:
															flag2 = StoryLogicCondition.Evaluate((StoryComponent)(self), (ConditionBase)(current2));
															break;
														}
														if (!flag2)
														{
															num = 2;
															continue;
														}
														goto IL_01ab;
														continue;
														end_IL_0135:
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
													((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
											num = ((!flag) ? 2 : 1);
											break;
										}
										}
										break;
										IL_00b5:
										num = 0;
									}
									while (true)
									{
										switch (num)
										{
										case 2:
											Log.Info((string)(ZString.Format((string)("[Story]剧情不符合播放条件，剧情Id:{0}"), (((CStoryLogicParam)(current)).StoryID))));
											break;
										case 0:
											flag3 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
											goto IL_02df;
										case 4:
											flag3 = (byte)(0) != 0;
											if (((CStoryLogicParam)(current)).StoryConditionList.Count == 0)
											{
												num = 0;
												continue;
											}
											goto IL_02df;
										default:
											list.Add(current);
											Log.Info((string)(ZString.Format((string)("[Story]剧情符合播放条件，剧情Id:{0}"), (((CStoryLogicParam)(current)).StoryID))));
											break;
										case 3:
											{
												List<ConditionBase>.Enumerator enumerator2 = ((CStoryLogicParam)(current)).StoryConditionList.GetEnumerator();
												try
												{
													while (true)
													{
														IL_033a:
														num = 3;
														while (true)
														{
															bool flag4;
															switch (num)
															{
															case 2:
																flag3 = (byte)(1) != 0;
																list.Add(current);
																Log.Info((string)(ZString.Format((string)("[Story]剧情符合播放条件，剧情Id:{0}"), (((CStoryLogicParam)(current)).StoryID))));
																break;
															default:
																current3 = enumerator2.Current;
																flag4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
																if (((CStoryLogicParam)(current)).StoryID != 0)
																{
																	num = 0;
																	continue;
																}
																goto IL_0389;
															case 0:
																flag4 = StoryLogicCondition.Evaluate((StoryComponent)(self), (ConditionBase)(current3));
																goto IL_0389;
															case 3:
																if (enumerator2.MoveNext())
																{
																	num = 1;
																	continue;
																}
																break;
															}
															break;
															IL_0389:
															if (flag4)
															{
																num = 2;
																continue;
															}
															goto IL_033a;
														}
														break;
													}
												}
												finally
												{
													switch (0)
													{
													default:
														((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
														break;
													}
												}
												if (flag3)
												{
													break;
												}
												goto end_IL_0215;
											}
											IL_02df:
											num = 3;
											continue;
										}
										goto end_IL_042e;
										continue;
										end_IL_0215:
										break;
									}
									goto IL_045a;
								default:
									{
										Log.Info((string)(ZString.Format((string)("[Story]剧情不符合播放条件，剧情Id:{0}"), (((CStoryLogicParam)(current)).StoryID))));
										break;
									}
									end_IL_042e:
									break;
								}
								goto IL_043d;
								IL_045a:
								num = 1;
								continue;
								end_IL_042c:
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
					break;
				}
				}
				break;
			}
			num = 1;
			Comparison<CStoryLogicParam> comparison = default;
			List<CStoryLogicParam> list2 = default;
			while (true)
			{
				List<CStoryLogicParam> list3;
				Comparison<CStoryLogicParam> comparison2;
				switch (num)
				{
				default:
					list3 = list;
					comparison2 = <>c.<>9__64_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						list2 = list3;
						num = 2;
						break;
					}
					goto IL_0510;
				case 2:
					list3 = list2;
					comparison2 = (<>c.<>9__64_0 = (CStoryLogicParam a, CStoryLogicParam b) => ((CStoryLogicParam)(b)).Priority.CompareTo(((CStoryLogicParam)(a)).Priority));
					goto IL_0510;
				case 0:
					{
						list2.Sort(comparison);
						return list;
					}
					IL_0510:
					comparison = comparison2;
					list2 = list3;
					num = 0;
					break;
				}
			}
		}

		public static CStoryLogicParam GetStoryFromLogicAndStoryId(this StoryComponent self, int logicID, int storyId)
		{
			int num = 2;
			CTbStoryLogic value = default;
			CStoryLogicParam current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((TbStoryLogic)(((Tables)(CfgManager.tables)).TbStoryLogic)).DataMap.TryGetValue(logicID, out value))
					{
						num = 0;
						continue;
					}
					if (value != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					Log.LogError((string)("GetStoryListFormLogicId 表格数据为空，logicID={0}"), (logicID));
					return null;
				case 1:
				{
					List<CStoryLogicParam>.Enumerator enumerator = ((CTbStoryLogic)(value)).SubStoryLogicParamList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00cb:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									return current;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0095;
								}
								current = enumerator.Current;
								if (((CStoryLogicParam)(current)).StoryID == storyId)
								{
									num = 2;
									continue;
								}
								goto IL_00cb;
								continue;
								end_IL_0095:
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
					break;
				}
				}
				break;
			}
			return null;
		}

		public static void ShowSkipTwoStoryTip(this StoryComponent self, int logicID, int storyID)
		{
			int num = 1;
			CStoryLogicParam cStoryLogicParam = default;
			cfg.common.Text text2 = default;
			cfg.common.Text text3 = default;
			string text = default;
			object obj8 = default;
			object obj7 = default;
			object obj4 = default;
			object obj = default;
			while (true)
			{
				object obj6;
				object obj5;
				object obj2;
				object obj3;
				switch (num)
				{
				case 2:
					obj6 = string.Empty;
					goto IL_0162;
				case 11:
				{
					cfg.common.Text text5 = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((((CStoryLogicParam)(cStoryLogicParam)).StoryNameID));
					if (text5 == null)
					{
						text2 = text5;
						num = 0;
					}
					else
					{
						text2 = text5;
						num = 9;
					}
					break;
				}
				case 8:
					obj5 = null;
					goto IL_0189;
				case 4:
					obj5 = ((cfg.common.Text)(text3)).Zh;
					goto IL_0189;
				default:
					cStoryLogicParam = ((StoryComponent)(self)).GetStoryFromLogicAndStoryId((logicID), (storyID));
					if (cStoryLogicParam == null)
					{
						obj6 = string.Empty;
						goto IL_0162;
					}
					num = 11;
					break;
				case 6:
				{
					text = (string)obj8;
					cfg.common.Text text4 = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((301010));
					if (text4 == null)
					{
						text3 = text4;
						num = 8;
					}
					else
					{
						text3 = text4;
						num = 4;
					}
					break;
				}
				case 0:
					obj2 = null;
					goto IL_0148;
				case 10:
					obj6 = obj7;
					if (obj6 == null)
					{
						obj8 = obj6;
						num = 2;
						break;
					}
					goto IL_0162;
				case 3:
					obj3 = obj4;
					if (obj3 == null)
					{
						obj = obj3;
						num = 7;
						break;
					}
					goto IL_01a3;
				case 7:
					obj3 = string.Empty;
					goto IL_01a3;
				case 9:
					obj2 = ((cfg.common.Text)(text2)).Zh;
					goto IL_0148;
				case 5:
					{
						UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(ZString.Format((string)(obj), (string)(text)), (ELeftTopTips)2, (ELeftTopTipsIcon)(0), null, (ELeftTopTipsStatus)ExprUtility.Multiply((-1691519837), (0)), 3000, 0, 0, ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((654786763), (-1431824712)), (ELeftTopTipsRightTopIcon)ExprUtility.Multiply((-1691519837), (0)), (ETextStyle)-1, (byte)(0) != 0)));
						return;
					}
					IL_01a3:
					obj = obj3;
					num = 5;
					break;
					IL_0148:
					obj7 = obj2;
					num = 10;
					break;
					IL_0189:
					obj4 = obj5;
					num = 3;
					break;
					IL_0162:
					obj8 = obj6;
					num = 6;
					break;
				}
			}
		}

		public static void HandleAutoSkipTwoStoryList(this StoryComponent self, ZoneCultivateChangeLogicMsg changeLogic, int excludeLogicID = 0, int excludeStoryID = 0)
		{
			object obj;
			if (changeLogic == null)
			{
				obj = null;
				goto IL_018d;
			}
			int num = 2;
			goto IL_000b;
			IL_000b:
			ZoneCultivateAutoSkipTwoStoryMsg zoneCultivateAutoSkipTwoStoryMsg = default;
			RepeatedField<ZoneCultivateAutoSkipTwoStoryMsg> repeatedField = default;
			int num2 = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					zoneCultivateAutoSkipTwoStoryMsg = ((RepeatedField<ZoneCultivateAutoSkipTwoStoryMsg>)(repeatedField))[(num2)];
					if (zoneCultivateAutoSkipTwoStoryMsg != null)
					{
						num = 3;
						continue;
					}
					goto IL_0131;
				case 10:
					if (num2 >= ((RepeatedField<ZoneCultivateAutoSkipTwoStoryMsg>)(repeatedField)).Count)
					{
						return;
					}
					num = 1;
					continue;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0057;
				case 8:
					((StoryComponent)(self)).ShowSkipTwoStoryTip((((ZoneCultivateAutoSkipTwoStoryMsg)(zoneCultivateAutoSkipTwoStoryMsg)).LogicId), (((ZoneCultivateAutoSkipTwoStoryMsg)(zoneCultivateAutoSkipTwoStoryMsg)).StoryId));
					goto IL_0131;
				case 7:
					repeatedField = (RepeatedField<ZoneCultivateAutoSkipTwoStoryMsg>)obj2;
					if (repeatedField != null)
					{
						num = 5;
						continue;
					}
					return;
				case 4:
					if (((ZoneCultivateAutoSkipTwoStoryMsg)(zoneCultivateAutoSkipTwoStoryMsg)).StoryId == excludeStoryID)
					{
						num = 6;
						continue;
					}
					goto IL_0181;
				case 6:
					if (((ZoneCultivateAutoSkipTwoStoryMsg)(zoneCultivateAutoSkipTwoStoryMsg)).LogicId == excludeLogicID)
					{
						goto IL_0131;
					}
					goto IL_0181;
				case 9:
					num2 = 0;
					goto IL_0057;
				case 5:
					if (((RepeatedField<ZoneCultivateAutoSkipTwoStoryMsg>)(repeatedField)).Count != 0)
					{
						num = 9;
						continue;
					}
					return;
				case 3:
					{
						if (((ZoneCultivateAutoSkipTwoStoryMsg)(zoneCultivateAutoSkipTwoStoryMsg)).StoryId != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0131;
					}
					IL_0057:
					num = 10;
					continue;
					IL_0131:
					num = 0;
					continue;
					IL_0181:
					num = 8;
					continue;
				}
				break;
			}
			obj = ((ZoneCultivateChangeLogicMsg)(changeLogic)).AutoSkipTwoStoryList;
			goto IL_018d;
			IL_018d:
			obj2 = obj;
			num = 7;
			goto IL_000b;
		}

		[AsyncStateMachine(typeof(<TriggerAfterStoryCommand>d__68))]
		private unsafe static ETTask TriggerAfterStoryCommand(this StoryComponent self, CStoryLogicParam cfg)
		{
			<TriggerAfterStoryCommand>d__68 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.cfg = cfg;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<TriggerAfterStoryCommand>d__68*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadAndStartStoryList_TEST>d__69))]
		public unsafe static ETTask LoadAndStartStoryList_TEST(this StoryComponent self, List<int> storyIDs)
		{
			<LoadAndStartStoryList_TEST>d__69 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.storyIDs = storyIDs;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<LoadAndStartStoryList_TEST>d__69*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool AddStory(this StoryComponent self, Story story, bool force = false)
		{
			int num;
			if (!force)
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
				case 2:
					Log.LogError((string)(ZString.Format((string)("Duplicated story id: {0}"), (((Story)(story)).StoryId))));
					return (byte)(0) != 0;
				case 1:
					self.StoryList.Add(story);
					return (byte)(1) != 0;
				}
				if (!((StoryComponent)(self)).ContainsStory((((Story)(story)).StoryId)))
				{
					break;
				}
				num = 2;
			}
			goto IL_001c;
		}

		public static bool AddPrepareStory(this StoryComponent self, Story story, bool force = false)
		{
			int num;
			if (!force)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0073;
			IL_0073:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogError((string)(ZString.Format((string)("Duplicated story id: {0}"), (((Story)(story)).StoryId))));
					return (byte)(0) != 0;
				case 2:
					self.PrepareStoryList.Add(story);
					return (byte)(1) != 0;
				}
				if (!((StoryComponent)(self)).ContainsPrepareStory((((Story)(story)).StoryId)))
				{
					break;
				}
				num = 0;
			}
			goto IL_0073;
		}

		public static void DisposeLogicStorys(this StoryComponent self, int logicId)
		{
			switch (0)
			{
			default:
			{
				List<CStoryLogicParam>.Enumerator enumerator = ((StoryComponent)(self)).GetStoryListFormLogicId((logicId)).GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						CStoryLogicParam current = enumerator.Current;
						((StoryComponent)(self)).DisposeStory((((CStoryLogicParam)(current)).StoryID));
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

		public static void DisposeStory(this StoryComponent self, int id)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					long num3 = ((Entity)(self.StoryList[num2])).Id;
					TraceRt.ViewEnter((67994668));
					((Entity)(self)).RemoveChild((num3));
					TraceRt.ViewExit();
					self.StoryList.RemoveAt(num2);
					goto IL_011b;
				}
				case 2:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_009e;
				default:
					num2 = ExprUtility.Subtract((self.StoryList.Count), (1));
					goto IL_009e;
				case 0:
					num = ((num2 < 0) ? 1 : 4);
					break;
				case 4:
					if (((Story)(self.StoryList[num2])).StoryId == id)
					{
						num = 5;
						break;
					}
					goto IL_011b;
				case 1:
					{
						EventSystem eventSystem = Singleton<EventSystem>.Instance;
						Scene scene = ((Entity)(self)).ClientScene();
						Evt_StoryDisposed evt_StoryDisposed = new Evt_StoryDisposed
						{
							StoryId = id
						};
						TraceRt.ViewEnter((ExprUtility.Add((-1620852449), (1627829469))));
						((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_StoryDisposed));
						TraceRt.ViewExit();
						return;
					}
					IL_009e:
					num = 0;
					break;
					IL_011b:
					num = 2;
					break;
				}
			}
		}

		public unsafe static void DisposeAllStoryExceptMsg(this StoryComponent self)
		{
			switch (0)
			{
			default:
			{
				List<CTbStoryLogic> list = ((TbStoryLogic)(((Tables)(CfgManager.tables)).TbStoryLogic)).DataList;
				List<int> list2 = default;
				PooledObject<List<int>> pooledObject = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list2)));
				try
				{
					switch (0)
					{
					default:
					{
						List<CTbStoryLogic>.Enumerator enumerator = list.GetEnumerator();
						int num;
						try
						{
							CStoryLogicParam current = default;
							while (true)
							{
								switch (0)
								{
								default:
								{
									if (!enumerator.MoveNext())
									{
										break;
									}
									switch (0)
									{
									}
									List<CStoryLogicParam>.Enumerator enumerator2 = ((CTbStoryLogic)(enumerator.Current)).SubStoryLogicParamList.GetEnumerator();
									try
									{
										while (true)
										{
											IL_00c7:
											num = 1;
											while (true)
											{
												switch (num)
												{
												default:
													current = enumerator2.Current;
													if (((CStoryLogicParam)(current)).StoryType == (type)2)
													{
														num = 0;
														continue;
													}
													break;
												case 1:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_00b2;
													}
													num = 2;
													continue;
												case 0:
													list2.Add(((CStoryLogicParam)(current)).StoryID);
													break;
												}
												goto IL_00c7;
												continue;
												end_IL_00b2:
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
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									continue;
								}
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
						int num2 = default;
						while (true)
						{
							switch (num)
							{
							case 0:
							{
								long num3 = ((Entity)(self.StoryList[num2])).Id;
								TraceRt.ViewEnter((126910301));
								((Entity)(self)).RemoveChild((num3));
								TraceRt.ViewExit();
								goto IL_021c;
							}
							case 4:
								num2 = ExprUtility.Subtract((num2), (1));
								break;
							case 3:
								if (num2 >= 0)
								{
									num = 2;
									continue;
								}
								return;
							default:
								num2 = self.StoryList.Count - ExprUtility.Xor((-2097817526), (-2097817525));
								break;
							case 2:
								{
									if (!list2.Contains(((Story)(self.StoryList[num2])).StoryId))
									{
										num = 0;
										continue;
									}
									goto IL_021c;
								}
								IL_021c:
								num = 4;
								continue;
							}
							num = 3;
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static void DisposeAllStory(this StoryComponent self)
		{
			switch (0)
			{
			}
			List<Story>.Enumerator enumerator = new List<Story>(self.StoryList).GetEnumerator();
			try
			{
				Story current = default;
				while (true)
				{
					IL_0083:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0033;
							}
							num = 0;
							continue;
						case 2:
						{
							long num2 = ((Entity)(current)).Id;
							TraceRt.ViewEnter((331386306));
							((Entity)(self)).RemoveChild((num2));
							TraceRt.ViewExit();
							break;
						}
						default:
							current = enumerator.Current;
							if (current != null)
							{
								num = 2;
								continue;
							}
							break;
						}
						goto IL_0083;
						continue;
						end_IL_0033:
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
			switch (0)
			{
			}
			self.StoryList.Clear();
		}

		public static void DisposePrepareStory(this StoryComponent self, int id)
		{
			int num2 = default;
			Story story = default;
						goto __obf_state_154_default;
			__obf_state_154_3:
				if (num2 < 0)
				{
					return;
				}
				goto __obf_state_154_7;
			__obf_state_154_1:
				((HashSet<int>)(self.CrossStagePreloadStoryIds)).Remove((id));
				num2 = ExprUtility.Subtract((self.PrepareStoryList.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0167;
			__obf_state_154_7:
				if (((Story)(self.PrepareStoryList[num2])).StoryId == id)
				{
					goto __obf_state_154_6;
				}
				goto IL_00ea;
			__obf_state_154_6:
				story = self.PrepareStoryList[num2];
				self.PrepareStoryList.RemoveAt(num2);
				if (story != null)
				{
					goto __obf_state_154_4;
				}
				goto IL_00ea;
			__obf_state_154_0:
				num2 -= 1;
				goto IL_0167;
			__obf_state_154_4:
				{
					long num3 = ((Entity)(story)).Id;
					TraceRt.ViewEnter((178375930));
					((Entity)(self)).RemoveChild((num3));
					TraceRt.ViewExit();
					goto IL_00ea;
				}
			__obf_state_154_2:
				StoryComponentSystem.WarnUnusedCrossStagePreload((id), (string)("预备剧情被显式释放"));
				goto IL_0047;
			__obf_state_154_default:
				{
					if (((HashSet<int>)(self.HandedOffPreloadStoryIds)).Remove((id)))
					{
						goto __obf_state_154_2;
					}
					goto IL_0047;
				}
			IL_0047:
				goto __obf_state_154_1;
			IL_0167:
				goto __obf_state_154_3;
			IL_00ea:
				goto __obf_state_154_0;


		}

		public unsafe static void DisposeAllPrepareStory(this StoryComponent self, bool keepCrossStagePreloads = false)
		{
			switch (0)
			{
			default:
			{
				HashSet<int> handedOff = self.HandedOffPreloadStoryIds;
				HashSet<int>.Enumerator enumerator = handedOff.GetEnumerator();
				int num;
				try
				{
					int num3 = default;
					object obj = default;
					int num5 = default;
					while (true)
					{
						IL_00af:
						num = 4;
						while (true)
						{
							int num2;
							string text;
							switch (num)
							{
							case 4:
								if (!((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									goto end_IL_0044;
								}
								num = 3;
								continue;
							case 0:
								goto IL_007a;
							case 2:
								num2 = num3;
								text = "退出或完整清理";
								break;
							default:
							{
								int num4 = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
								if (!keepCrossStagePreloads)
								{
									num3 = num4;
									num = 2;
								}
								else
								{
									num3 = num4;
									num = 1;
								}
								continue;
							}
							case 1:
								num2 = num3;
								text = "目标阶段结束";
								break;
							}
							obj = text;
							num5 = num2;
							num = 0;
							continue;
							IL_007a:
							StoryComponentSystem.WarnUnusedCrossStagePreload((num5), (string)(obj));
							goto IL_00af;
							continue;
							end_IL_0044:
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
				num = 0;
				List<long> toDispose = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						((HashSet<int>)(handedOff)).UnionWith((IEnumerable<int>)(self.CrossStagePreloadStoryIds));
						goto IL_0133;
					default:
						((HashSet<int>)(handedOff)).Clear();
						if (keepCrossStagePreloads)
						{
							num = 2;
							break;
						}
						goto IL_0133;
					case 1:
						{
							((HashSet<int>)(self.CrossStagePreloadStoryIds)).Clear();
							List<Story> prepareStoryList = self.PrepareStoryList;
							PooledObject<List<long>> pooledObject = ListPool<long>.Get(out toDispose);
							try
							{
								switch (0)
								{
								default:
								{
									prepareStoryList.RemoveAll((Story story) =>
									{
										int num6 = ((story != null) ? 0 : 1);
										while (true)
										{
											switch (num6)
											{
											default:
												return (byte)(1) != 0;
											case 0:
												num6 = (((HashSet<int>)(handedOff)).Contains((((Story)(story)).StoryId)) ? 3 : 2);
												break;
											case 3:
												return (byte)(0) != 0;
											case 2:
												toDispose.Add(((Entity)(story)).Id);
												return (byte)(1) != 0;
											}
										}
									});
									List<long>.Enumerator enumerator2 = toDispose.GetEnumerator();
									try
									{
										while (true)
										{
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (!enumerator2.MoveNext())
													{
														return;
													}
													num = 0;
													continue;
												}
												break;
											}
											long current = enumerator2.Current;
											TraceRt.ViewEnter((ExprUtility.Add((-1425398213), (1735879549))));
											((Entity)(self)).RemoveChild((current));
											TraceRt.ViewExit();
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
								}
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						IL_0133:
						num = 1;
						break;
					}
				}
			}
			}
		}

		public static bool StopStory(this StoryComponent self, int storyId)
		{
			int num = 0;
			Story story = default;
			TriggerGraph current = default;
			TriggerGroupInfo triggerGroupInfo = default;
			int num4 = default;
			TriggerGraph current2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.LogWarning((string)(ZString.Format((string)("StopStory: Story not found. id: {0}"), (storyId))));
					return (byte)(0) != 0;
				default:
					story = ((StoryComponent)(self)).GetStory((storyId));
					num = ((story == null) ? 1 : 2);
					break;
				case 2:
				{
					List<TriggerGroup>.Enumerator enumerator = ((Story)(story)).TriggerGroups.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							default:
							{
								if (!enumerator.MoveNext())
								{
									break;
								}
								switch (0)
								{
								}
								List<TriggerGraph>.Enumerator enumerator2 = ((TriggerGroup)(enumerator.Current)).TriggerGraphs.GetEnumerator();
								try
								{
									while (true)
									{
										IL_00f1:
										num = 3;
										while (true)
										{
											switch (num)
											{
											case 3:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_00c4;
												}
												num = 1;
												continue;
											case 2:
												if (((Graph)(current)).isRunning)
												{
													num = 0;
													continue;
												}
												break;
											case 0:
											{
												TriggerGraph triggerGraph = current;
												int num2 = 1;
												TraceRt.ViewEnter((408921475));
												((Graph)(triggerGraph)).Stop((((byte)num2)) != 0);
												TraceRt.ViewExit();
												break;
											}
											default:
												current = enumerator2.Current;
												if (current != null)
												{
													num = 2;
													continue;
												}
												break;
											}
											goto IL_00f1;
											continue;
											end_IL_00c4:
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								continue;
							}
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
					while (true)
					{
						switch (num)
						{
						case 1:
							triggerGroupInfo = ((Story)(story)).StoryInfo.triggerGroups[num4];
							if (triggerGroupInfo.enabled)
							{
								num = 0;
								break;
							}
							goto IL_0396;
						default:
							if (((Story)(story)).StoryInfo != null)
							{
								num = 2;
								break;
							}
							goto IL_039f;
						case 2:
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_03a8;
						case 0:
							{
								List<TriggerGraph>.Enumerator enumerator2 = triggerGroupInfo.graphs.GetEnumerator();
								try
								{
									while (true)
									{
										IL_032a:
										num = 2;
										while (true)
										{
											switch (num)
											{
											default:
												current2 = enumerator2.Current;
												if (current2 != null)
												{
													num = 0;
													continue;
												}
												break;
											case 3:
											{
												TriggerGraph triggerGraph2 = current2;
												int num3 = 0;
												TraceRt.ViewEnter((ExprUtility.Xor((485977422), (406535211))));
												((Graph)(triggerGraph2)).Stop((((byte)num3)) != 0);
												TraceRt.ViewExit();
												break;
											}
											case 0:
												if (((Graph)(current2)).isRunning)
												{
													num = 3;
													continue;
												}
												break;
											case 2:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_029d;
												}
												num = 1;
												continue;
											}
											goto IL_032a;
											continue;
											end_IL_029d:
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								goto IL_0396;
							}
							IL_039f:
							num = 1;
							goto IL_0381;
							IL_03a8:
							num = 0;
							goto IL_0381;
							IL_0396:
							num = 2;
							goto IL_0381;
							IL_0381:
							switch (num)
							{
							case 0:
								goto IL_03c3;
							case 1:
								Log.Info((string)(ZString.Format((string)("[Story] Story stopped: {0}"), (storyId))));
								return (byte)(1) != 0;
							}
							num4 += 1;
							goto IL_03a8;
							IL_03c3:
							if (num4 < ((Story)(story)).StoryInfo.triggerGroups.Count)
							{
								num = 1;
								break;
							}
							goto IL_039f;
						}
					}
				}
				}
			}
		}

		public static void StopStoryForReviewAbort(this StoryComponent self, Story story)
		{
			if (story == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					StoryComponentSystem.StopAndFinishReviewStory((StoryComponent)(self), (Story)(story));
					return;
				default:
					num = (((Story)(story)).isPhoneStory ? 2 : 0);
					break;
				case 2:
					((ETTask)(StoryComponentSystem.StopPhoneStoryAfterCloseAsync((StoryComponent)(self), (Story)(story)))).Coroutine();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<StopPhoneStoryAfterCloseAsync>d__80))]
		private unsafe static ETTask StopPhoneStoryAfterCloseAsync(StoryComponent self, Story story)
		{
			<StopPhoneStoryAfterCloseAsync>d__80 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.story = story;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<StopPhoneStoryAfterCloseAsync>d__80*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void StopAndFinishReviewStory(this StoryComponent self, Story story)
		{
			if (story == null)
			{
				return;
			}
			int num = 2;
			Action<StoryFinishInfo> action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					Action<StoryFinishInfo> action2 = ((Story)(story)).OnStoryFinish;
					((Story)(story)).OnStoryFinish = (Action<StoryFinishInfo>)(null);
					((StoryComponent)(self)).StopStory((((Story)(story)).StoryId));
					if (action2 == null)
					{
						action = action2;
						num = 1;
					}
					else
					{
						action = action2;
						num = 0;
					}
					break;
				}
				default:
					if (!((Entity)(story)).IsDisposed)
					{
						num = 3;
						break;
					}
					return;
				case 1:
					return;
				case 0:
					action(((Story)(story)).StoryFinishInfo);
					return;
				}
			}
		}

		public static void PauseAllStories(this StoryComponent self, List<int> exceptStoryIds = null)
		{
			Story story = default;
			int num2 = default;
						goto __obf_state_155_default;
			__obf_state_155_1:
				((Story)(story)).PauseStory();
				Log.Info((string)(ZString.Format((string)("[Story] 暂停正在播放的剧情，StoryID：{0}"), (((Story)(story)).StoryId))));
				goto IL_0101;
			__obf_state_155_0:
				if (exceptStoryIds.Contains(((Story)(story)).StoryId))
				{
					goto IL_0101;
				}
				goto IL_014b;
			__obf_state_155_2:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00e6;
			__obf_state_155_default:
				num2 = self.StoryList.Count - ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00e6;
			__obf_state_155_5:
				story = self.StoryList[num2];
				if (story != null)
				{
					goto __obf_state_155_4;
				}
				goto IL_0101;
			__obf_state_155_3:
				if (num2 < 0)
				{
					return;
				}
				goto __obf_state_155_5;
			__obf_state_155_7:
				if (((StoryComponent)(self)).IsRunning((((Story)(story)).StoryId)))
				{
					goto __obf_state_155_1;
				}
				goto IL_0101;
			__obf_state_155_4:
				{
					if (((Entity)(story)).IsDisposed)
					{
						goto IL_0101;
					}
					if (exceptStoryIds != null)
					{
						goto __obf_state_155_0;
					}
					goto IL_014b;
				}
			IL_00e6:
				goto __obf_state_155_3;
			IL_014b:
				goto __obf_state_155_7;
			IL_0101:
				goto __obf_state_155_2;


		}

		public static void StopAllStories(this StoryComponent self)
		{
			int num = 0;
			int num2 = default;
			Story story = default;
			TriggerGraph current = default;
			int num4 = default;
			TriggerGroupInfo triggerGroupInfo = default;
			TriggerGraph current2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_03a9;
				case 1:
					{
						story = self.StoryList[num2];
						List<TriggerGroup>.Enumerator enumerator = ((Story)(story)).TriggerGroups.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								default:
								{
									if (!enumerator.MoveNext())
									{
										break;
									}
									switch (0)
									{
									}
									List<TriggerGraph>.Enumerator enumerator2 = ((TriggerGroup)(enumerator.Current)).TriggerGraphs.GetEnumerator();
									try
									{
										while (true)
										{
											IL_010b:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 3:
												{
													TriggerGraph triggerGraph = current;
													int num3 = 1;
													TraceRt.ViewEnter((423634651));
													((Graph)(triggerGraph)).Stop((((byte)num3)) != 0);
													TraceRt.ViewExit();
													break;
												}
												case 0:
													if (((Graph)(current)).isRunning)
													{
														num = 3;
														continue;
													}
													break;
												default:
													current = enumerator2.Current;
													if (current != null)
													{
														num = 0;
														continue;
													}
													break;
												case 1:
													if (enumerator2.MoveNext())
													{
														num = 2;
														continue;
													}
													goto end_IL_009d;
												}
												goto IL_010b;
												continue;
												end_IL_009d:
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
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									continue;
								}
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
						num = 0;
						goto IL_01ca;
					}
					IL_03a0:
					num = 1;
					goto IL_0343;
					IL_03a9:
					num = 4;
					goto IL_0343;
					IL_0343:
					while (true)
					{
						switch (num)
						{
						case 1:
							break;
						case 0:
							goto IL_0370;
						case 4:
							goto IL_03b2;
						default:
							goto IL_03c5;
						case 3:
							Log.Info((string)("[Story] All stories stopped"));
							return;
						}
						break;
						IL_03b2:
						if (num2 >= self.StoryList.Count)
						{
							num = 3;
							continue;
						}
						goto IL_0032;
					}
					num2 += 1;
					goto IL_03a9;
					IL_03c5:
					num4 += 1;
					goto IL_03d7;
					IL_0032:
					num = 1;
					break;
					IL_0370:
					if (num4 < ((Story)(story)).StoryInfo.triggerGroups.Count)
					{
						num = 2;
						goto IL_01ca;
					}
					goto IL_03a0;
					IL_03d7:
					num = 0;
					goto IL_0343;
					IL_01ca:
					while (true)
					{
						switch (num)
						{
						case 3:
							break;
						default:
							goto IL_0210;
						case 2:
							goto IL_022b;
						case 1:
							goto IL_0252;
						}
						break;
						IL_0252:
						List<TriggerGraph>.Enumerator enumerator2 = triggerGroupInfo.graphs.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02f7:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_0268;
										}
										num = 1;
										continue;
									case 3:
									{
										TriggerGraph triggerGraph2 = current2;
										int num5 = 0;
										TraceRt.ViewEnter((516169189));
										((Graph)(triggerGraph2)).Stop((((byte)num5)) != 0);
										TraceRt.ViewExit();
										break;
									}
									case 0:
										if (((Graph)(current2)).isRunning)
										{
											num = 3;
											continue;
										}
										break;
									default:
										current2 = enumerator2.Current;
										if (current2 != null)
										{
											num = 0;
											continue;
										}
										break;
									}
									goto IL_02f7;
									continue;
									end_IL_0268:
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						goto IL_038e;
						IL_022b:
						triggerGroupInfo = ((Story)(story)).StoryInfo.triggerGroups[num4];
						if (triggerGroupInfo.enabled)
						{
							num = 1;
							continue;
						}
						goto IL_038e;
						IL_0210:
						if (((Story)(story)).StoryInfo != null)
						{
							num = 3;
							continue;
						}
						goto IL_03a0;
						IL_038e:
						num = 2;
						goto IL_0343;
					}
					num4 = 0;
					goto IL_03d7;
				}
			}
		}

		public static bool IsRunning(this StoryComponent self, int storyId = -1)
		{
			int num = 2;
			Story story = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					story = self.StoryList[num2];
					if (storyId != -1)
					{
						num = 1;
						break;
					}
					goto IL_005d;
				default:
					num2 = self.StoryList.Count - (1);
					goto IL_0203;
				case 1:
					if (((Story)(story)).StoryId == storyId)
					{
						goto IL_005d;
					}
					goto IL_021f;
				case 3:
					{
						List<TriggerGroup>.Enumerator enumerator = ((Story)(story)).TriggerGroups.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								default:
								{
									if (!enumerator.MoveNext())
									{
										break;
									}
									switch (0)
									{
									}
									List<TriggerGraph>.Enumerator enumerator2 = ((TriggerGroup)(enumerator.Current)).GroupInfo.graphs.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0123:
											num = 2;
											while (true)
											{
												switch (num)
												{
												case 0:
													return (byte)(1) != 0;
												case 2:
													if (enumerator2.MoveNext())
													{
														num = 1;
														continue;
													}
													goto end_IL_00e5;
												}
												if (((Graph)(enumerator2.Current)).isRunning)
												{
													num = 0;
													continue;
												}
												goto IL_0123;
												continue;
												end_IL_00e5:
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
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									continue;
								}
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
						goto IL_021f;
					}
					IL_021f:
					num = 1;
					goto IL_01d5;
					IL_0203:
					num = 0;
					goto IL_01d5;
					IL_01d5:
					while (true)
					{
						switch (num)
						{
						case 0:
							goto IL_020c;
						case 2:
							return (byte)(0) != 0;
						}
						break;
						IL_020c:
						if (num2 < 0)
						{
							num = 2;
							continue;
						}
						goto IL_0054;
					}
					num2 -= 1;
					goto IL_0203;
					IL_0054:
					num = 0;
					break;
					IL_005d:
					num = 3;
					break;
				}
			}
		}

		public static bool IsPhoneStoryReviewing(this StoryComponent self)
		{
			int num;
			if (self != null)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0064;
			IL_0064:
			num = 1;
			goto IL_000b;
			IL_000b:
			Story story = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((Story)(story)).IsReviewing;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					if (!((Entity)(story)).IsDisposed)
					{
						num = 0;
						continue;
					}
					goto IL_004c;
				case 5:
					story = ((StoryComponent)(self)).GetStory((self.PhoneStoryInfo.StoryID));
					if (story != null)
					{
						num = 3;
						continue;
					}
					goto IL_004c;
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_004c:
					num = 2;
					continue;
				}
				if (!((Entity)(self)).IsDisposed)
				{
					num = 5;
					continue;
				}
				break;
			}
			goto IL_0064;
		}

		public static void EnterStoryReviewScope(this StoryComponent self)
		{
			if (self == null)
			{
				return;
			}
			Scene scene = default;
						goto __obf_state_156_default;
			__obf_state_156_2:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene2 = scene;
					TraceRt.ViewEnter((399437212));
					((EventSystem)(eventSystem)).Publish((Scene)(scene2), (default));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_156_3:
				self.ReviewScopeDepth = ExprUtility.Add((self.ReviewScopeDepth), (1));
				if (self.ReviewScopeDepth == (1))
				{
					goto __obf_state_156_0;
				}
				return;
			__obf_state_156_default:
				if (((Entity)(self)).IsDisposed)
				{
					return;
				}
				goto __obf_state_156_3;
			__obf_state_156_0:
				scene = ((Entity)(self)).DomainScene();
				if (scene != null)
				{
					goto __obf_state_156_2;
				}
				return;


		}

		public static void ExitStoryReviewScope(this StoryComponent self)
		{
			if (self == null)
			{
				return;
			}
			Scene scene2 = default;
						goto __obf_state_157_default;
			__obf_state_157_4:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = scene2;
					TraceRt.ViewEnter((390321394));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_157_2:
				scene2 = ((Entity)(self)).DomainScene();
				if (scene2 != null)
				{
					goto __obf_state_157_4;
				}
				return;
			__obf_state_157_1:
				self.ReviewScopeDepth -= 1;
				if (self.ReviewScopeDepth == 0)
				{
					goto __obf_state_157_2;
				}
				return;
			__obf_state_157_default:
				if (!((Entity)(self)).IsDisposed)
				{
					goto __obf_state_157_3;
				}
				return;
			__obf_state_157_3:
				if (self.ReviewScopeDepth > 0)
				{
					goto __obf_state_157_1;
				}
				return;


		}

		public static bool IsInStoryReviewScope(this StoryComponent self)
		{
			int num;
			if (self != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_004c;
			IL_004c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					return self.ReviewScopeDepth > 0;
				case 1:
					return (byte)(0) != 0;
				}
				if (((Entity)(self)).IsDisposed)
				{
					break;
				}
				num = 0;
			}
			goto IL_004c;
		}

		public static bool TryConsumeSkipNextCharacterAnimStateClear(this StoryComponent self)
		{
			int num;
			if (self != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					if (!self.SkipNextCharacterAnimStateClear)
					{
						break;
					}
					num = 3;
					continue;
				default:
					if (!((Entity)(self)).IsDisposed)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					self.SkipNextCharacterAnimStateClear = (byte)(0) != 0;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				break;
			}
			goto IL_0031;
		}

		public static bool IsLogicRunning(this StoryComponent self, int logicId)
		{
			int num;
			if (self != null)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_0051;
			IL_0051:
			num = 4;
			goto IL_000c;
			IL_000c:
			Story story = default;
			int num2 = default;
			TriggerGroup current = default;
			TriggerGroupInfo triggerGroupInfo = default;
			object obj2 = default;
			TriggerGraph current2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Story)(story)).LogicID == logicId)
					{
						num = 7;
						continue;
					}
					goto IL_0362;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					if (!((Entity)(self)).IsDisposed)
					{
						num = 6;
						continue;
					}
					break;
				case 0:
					if (!((Entity)(story)).IsDisposed)
					{
						num = 2;
						continue;
					}
					goto IL_0362;
				case 3:
					num2 = self.StoryList.Count - (1);
					goto IL_0359;
				case 1:
					story = self.StoryList[num2];
					if (story != null)
					{
						num = 0;
						continue;
					}
					goto IL_0362;
				case 6:
					if (logicId > 0)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					{
						List<TriggerGroup>.Enumerator enumerator = ((Story)(story)).TriggerGroups.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								default:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 0;
									while (true)
									{
										object obj;
										switch (num)
										{
										default:
											current = enumerator.Current;
											if (current == null)
											{
												obj = null;
												goto IL_01cb;
											}
											num = 3;
											continue;
										case 3:
										{
											TriggerGroupInfo triggerGroupInfo2 = ((TriggerGroup)(current)).GroupInfo;
											if (triggerGroupInfo2 == null)
											{
												triggerGroupInfo = triggerGroupInfo2;
												num = 5;
											}
											else
											{
												triggerGroupInfo = triggerGroupInfo2;
												num = 2;
											}
											continue;
										}
										case 2:
											obj = triggerGroupInfo.graphs;
											goto IL_01cb;
										case 4:
											if (obj2 != null)
											{
												num = 1;
												continue;
											}
											break;
										case 5:
											obj = null;
											goto IL_01cb;
										case 1:
											{
												List<TriggerGraph>.Enumerator enumerator2 = ((TriggerGroup)(current)).GroupInfo.graphs.GetEnumerator();
												try
												{
													while (true)
													{
														IL_0238:
														num = 0;
														while (true)
														{
															switch (num)
															{
															case 0:
																if (!enumerator2.MoveNext())
																{
																	goto end_IL_01f9;
																}
																num = 2;
																continue;
															default:
																current2 = enumerator2.Current;
																if (current2 != null)
																{
																	num = 1;
																	continue;
																}
																break;
															case 3:
																return (byte)(1) != 0;
															case 1:
																if (((Graph)(current2)).isRunning)
																{
																	num = 3;
																	continue;
																}
																break;
															}
															goto IL_0238;
															continue;
															end_IL_01f9:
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
														((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
														break;
													}
												}
												break;
											}
											IL_01cb:
											obj2 = obj;
											num = 4;
											continue;
										}
										break;
									}
									continue;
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
						goto IL_0362;
					}
					IL_0359:
					num = 1;
					goto IL_0303;
					IL_0362:
					num = 2;
					goto IL_0303;
					IL_0303:
					while (true)
					{
						switch (num)
						{
						case 1:
							break;
						case 0:
							return (byte)(0) != 0;
						default:
							goto end_IL_0303;
						}
						if (num2 < 0)
						{
							num = 0;
							continue;
						}
						goto IL_00bc;
						continue;
						end_IL_0303:
						break;
					}
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0359;
					IL_00bc:
					num = 1;
					continue;
				}
				break;
			}
			goto IL_0051;
		}

		public static int GetCharacterSlotsCount(this StoryComponent self)
		{
			return ((StoryComponent)(self)).CharacterSlots.Count;
		}

		public static void CollectSlotCharacterIds(this StoryComponent self, HashSet<int> output)
		{
			int num;
			if (self != null)
			{
				num = 2;
				goto IL_0008;
			}
			object obj = null;
			goto IL_004c;
			IL_0008:
			object obj2 = default;
			CharacterTeamSlot characterTeamSlot = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (obj2 != null && output != null)
					{
						goto IL_003c;
					}
					return;
				case 0:
				{
					List<CharacterTeamSlot>.Enumerator enumerator = ((StoryComponent)(self)).CharacterSlots.GetEnumerator();
					try
					{
						while (true)
						{
							num = 5;
							while (true)
							{
								int num3;
								switch (num)
								{
								case 4:
									num3 = -1;
									goto IL_0116;
								case 1:
									num3 = ((CharacterTeamSlot)(characterTeamSlot)).GetCurrentCharacterID();
									goto IL_0116;
								case 5:
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									return;
								case 0:
									num4 = num2;
									if (num4 > 0)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									((HashSet<int>)(output)).Add((num4));
									break;
								default:
									{
										CharacterTeamSlot current = enumerator.Current;
										if (current == null)
										{
											characterTeamSlot = current;
											num = 4;
										}
										else
										{
											characterTeamSlot = current;
											num = 1;
										}
										continue;
									}
									IL_0116:
									num2 = num3;
									num = 0;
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
				break;
				IL_003c:
				num = 0;
			}
			obj = ((StoryComponent)(self)).CharacterSlots;
			goto IL_004c;
			IL_004c:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		public static int GetCharacterSlotIndexByPosition(this StoryComponent self, int position)
		{
			int num2 = default;
						goto __obf_state_158_default;
			__obf_state_158_2:
				if (((CharacterTeamSlot)(((StoryComponent)(self)).CharacterSlots[num2])).GetPosition() != position)
				{
					goto __obf_state_158_3;
				}
				return num2;
			__obf_state_158_1:
				if (num2 < ((StoryComponent)(self)).CharacterSlots.Count)
				{
					goto __obf_state_158_2;
				}
				return -1;
			__obf_state_158_3:
				num2 += 1;
				goto IL_0046;
			__obf_state_158_default:
				{
					num2 = 0;
					goto IL_0046;
				}
			IL_0046:
				goto __obf_state_158_1;


		}

		public static int GetCharacterID(this StoryComponent self, int slotIndex)
		{
						goto __obf_state_159_default;
			__obf_state_159_0:
				if (slotIndex >= ((StoryComponent)(self)).CharacterSlots.Count)
				{
					goto IL_003f;
				}
				goto __obf_state_159_1;
			__obf_state_159_default:
				if (slotIndex >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_159_0;
				}
				goto IL_003f;
			__obf_state_159_1:
				{
					return ((CharacterTeamSlot)(((StoryComponent)(self)).CharacterSlots[slotIndex])).GetCurrentCharacterID();
				}
			IL_003f:
				return -1;


		}

		public static int GetCharacterIDByPosition(this StoryComponent self, int pPosition)
		{
			switch (0)
			{
			default:
			{
				List<CharacterTeamSlot>.Enumerator enumerator = ((StoryComponent)(self)).CharacterSlots.GetEnumerator();
				try
				{
					CharacterTeamSlot current = default;
					while (true)
					{
						IL_0047:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								return ((CharacterTeamSlot)(current)).GetCurrentCharacterID();
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 1;
								continue;
							}
							current = enumerator.Current;
							if (((CharacterTeamSlot)(current)).GetPosition() == pPosition)
							{
								num = 2;
								continue;
							}
							goto IL_0047;
							continue;
							end_IL_0033:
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
				return -1;
			}
			}
		}

		public static CharacterTeamSlot GetCharacterByPosition(this StoryComponent self, int pPosition)
		{
			switch (0)
			{
			default:
			{
				List<CharacterTeamSlot>.Enumerator enumerator = ((StoryComponent)(self)).CharacterSlots.GetEnumerator();
				try
				{
					CharacterTeamSlot current = default;
					while (true)
					{
						IL_0047:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0033;
							case 1:
								return current;
							}
							current = enumerator.Current;
							if (((CharacterTeamSlot)(current)).GetSpeakerPosition() == pPosition)
							{
								num = 1;
								continue;
							}
							goto IL_0047;
							continue;
							end_IL_0033:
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
				return null;
			}
			}
		}

		public static int GetInBattleCharacterID(this StoryComponent self, int position)
		{
			int num = 1;
			CharacterTeamSlot characterTeamSlot = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return -1;
				case 2:
					return ((CharacterTeamSlot)(characterTeamSlot)).GetCurrentCharacterID();
				}
				CharacterTeamSlot valueOrDefault = self.InBattleCharacterSlots.GetValueOrDefault(position, null);
				if (valueOrDefault == null)
				{
					characterTeamSlot = valueOrDefault;
					num = 0;
				}
				else
				{
					characterTeamSlot = valueOrDefault;
					num = 2;
				}
			}
		}

		public static GameObject GetCharacterGameObject(this StoryComponent self, int position)
		{
			int num = 1;
			CharacterTeamSlot current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (position < 0)
					{
						return null;
					}
					break;
				case 0:
				{
					List<CharacterTeamSlot>.Enumerator enumerator = ((StoryComponent)(self)).CharacterSlots.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0073:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									return ((CharacterTeamSlot)(current)).GetCharacterGameObject();
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0051;
								}
								current = enumerator.Current;
								if (((CharacterTeamSlot)(current)).GetPosition() == position)
								{
									num = 0;
									continue;
								}
								goto IL_0073;
								continue;
								end_IL_0051:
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
					return null;
				}
				}
				num = 0;
			}
		}

		public static GameObject GetInBattleCharacterGameObject(this StoryComponent self, int position)
		{
			int num = 2;
			CharacterTeamSlot characterTeamSlot = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 0:
					return ((CharacterTeamSlot)(characterTeamSlot)).GetCharacterGameObject();
				}
				CharacterTeamSlot valueOrDefault = self.InBattleCharacterSlots.GetValueOrDefault(position, null);
				if (valueOrDefault == null)
				{
					characterTeamSlot = valueOrDefault;
					num = 1;
				}
				else
				{
					characterTeamSlot = valueOrDefault;
					num = 0;
				}
			}
		}

		public static bool SetOverrideCharacterID(this StoryComponent self, int slotIndex, int overrideCharacterID)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					((StoryComponent)(self)).CharacterSlots.Add(new CharacterTeamSlot(overrideCharacterID));
					return (byte)(1) != 0;
				case 0:
					num = ((slotIndex < ((StoryComponent)(self)).CharacterSlots.Count) ? 2 : 3);
					break;
				default:
					num = ((slotIndex < ExprUtility.Multiply((-1691519837), (0))) ? 4 : 0);
					break;
				case 2:
					((CharacterTeamSlot)(((StoryComponent)(self)).CharacterSlots[slotIndex])).SetOverrideCharacterID((overrideCharacterID));
					return (byte)(1) != 0;
				}
			}
		}

		public static bool SetInBattleOverrideCharacterID(this StoryComponent self, int position, int overrideCharacterID)
		{
			int num = 2;
			CharacterTeamSlot valueOrDefault = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					valueOrDefault = self.InBattleCharacterSlots.GetValueOrDefault(position, null);
					num = ((valueOrDefault != null) ? 1 : 0);
					break;
				case 1:
					((CharacterTeamSlot)(valueOrDefault)).SetOverrideCharacterID((overrideCharacterID));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public static bool SetCharacterGameObject(this StoryComponent self, int slotIndex, GameObject go)
		{
						goto __obf_state_160_default;
			__obf_state_160_3:
				if (slotIndex >= ((StoryComponent)(self)).CharacterSlots.Count)
				{
					goto IL_0054;
				}
				goto __obf_state_160_0;
			__obf_state_160_default:
				if (slotIndex >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_160_3;
				}
				goto IL_0054;
			__obf_state_160_1:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_160_0:
				{
					((CharacterTeamSlot)(((StoryComponent)(self)).CharacterSlots[slotIndex])).SetGameObject((GameObject)(go));
					StoryComponentSystem.FakeActive((GameObject)(go), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return (byte)(1) != 0;
				}
			IL_0054:
				goto __obf_state_160_1;


		}

		public static void FakeActive(GameObject go, bool active)
		{
			int num = 0;
			ref Vector3 reference2 = default;
			int num2 = default;
			Vector3 vector = default;
			ref Vector3 reference = default;
			while (true)
			{
				ref Vector3 reference3;
				int num3;
				switch (num)
				{
				case 2:
					reference2.z = num2;
					((Transform)(((GameObject)(go)).transform)).position = (vector);
					return;
				case 1:
					reference3 = ref reference;
					num3 = -10000;
					goto IL_0101;
				case 3:
					vector = ((Transform)(((GameObject)(go)).transform)).position;
					if ((Mathf.Approximately((vector.z), (520639460)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)) != active)
					{
						num = 5;
						break;
					}
					return;
				case 4:
					reference3 = ref reference;
					num3 = 0;
					goto IL_0101;
				default:
					if ((UnityEngine.Object)(go))
					{
						num = 3;
						break;
					}
					return;
				case 5:
					{
						if (!active)
						{
							reference = ref vector;
							num = 1;
						}
						else
						{
							reference = ref vector;
							num = 4;
						}
						break;
					}
					IL_0101:
					num2 = num3;
					reference2 = ref reference3;
					num = 2;
					break;
				}
			}
		}

		public static bool SetInBattleCharacterGameObject(this StoryComponent self, int position, GameObject go)
		{
			int num = 2;
			CharacterTeamSlot valueOrDefault = default;
			while (true)
			{
				switch (num)
				{
				default:
					valueOrDefault = self.InBattleCharacterSlots.GetValueOrDefault(position, null);
					num = ((valueOrDefault != null) ? 1 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					((CharacterTeamSlot)(valueOrDefault)).SetGameObject((GameObject)(go));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public static void ClearAllCharacter(this StoryComponent self, bool clearCharacter = false, bool clearTemplate = false)
		{
			int num;
			if (clearCharacter)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((StoryComponent)(self)).CharacterSlots.Clear();
				self.InBattleCharacterSlots.Clear();
				return;
			}
			EventSystem eventSystem = Singleton<EventSystem>.Instance;
			Scene scene = ((Entity)(self)).ClientScene();
			Evt_ClearStoryCharacterCache evt_ClearStoryCharacterCache = new Evt_ClearStoryCharacterCache
			{
				bClearTemplate = clearTemplate
			};
			TraceRt.ViewEnter((253021195));
			((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ClearStoryCharacterCache));
			TraceRt.ViewExit();
			goto IL_0018;
		}

		public static void SetStoryCharacterSlots(this StoryComponent self, List<VGame.Model.StoryCharacterData> pStoryCharacterDatas)
		{
			switch (0)
			{
			}
			((StoryComponent)(self)).CharacterSlots.Clear();
			int num = ExprUtility.Multiply((-1691519837), (0));
			string text = "";
			List<VGame.Model.StoryCharacterData>.Enumerator enumerator = pStoryCharacterDatas.GetEnumerator();
			try
			{
				while (true)
				{
					IL_007d:
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0058;
						}
						VGame.Model.StoryCharacterData current = enumerator.Current;
						List<CharacterTeamSlot> list = ((StoryComponent)(self)).CharacterSlots;
						int characterID = current.CharacterID;
						int num3 = num;
						num = num3 + (1);
						list.Add(new CharacterTeamSlot(characterID, pStoryCharacterDatas[num3]));
						text = ZString.Concat((string)(text), (string)(current.CharacterID.ToString()), (string)(" "));
						goto IL_007d;
						continue;
						end_IL_0058:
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
			switch (0)
			{
			}
			Log.LogInfo((string)("SetCharacterSlots team: {0}"), (string)(text));
		}

		public static void SetCharacterSlots(this StoryComponent self, int[] teamCharacterIDs)
		{
			int num = 2;
			<>c__DisplayClass107_0 obj = default;
			int num3 = default;
			CCharacter cCharacter = default;
			VGame.Model.StoryCharacterData storyCharacterData4 = default;
			VGame.Model.StoryCharacterData storyCharacterData2 = default;
			VGame.Model.StoryCharacterData storyCharacterData7 = default;
			VGame.Model.StoryCharacterData storyCharacterData6 = default;
			int characterEnum = default;
			while (true)
			{
				VGame.Model.StoryCharacterData storyCharacterData;
				VGame.Model.StoryCharacterData storyCharacterData3;
				int num2;
				switch (num)
				{
				case 4:
				{
					obj = new <>c__DisplayClass107_0();
					obj.teamCharacterID = teamCharacterIDs[num3];
					cCharacter = ((IEnumerable<CCharacter>)(((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCCharacters())).FirstOrDefault((Func<CCharacter, bool>)(new Func<CCharacter, bool>(obj.<SetCharacterSlots>b__0)));
					VGame.Model.StoryCharacterData storyCharacterData5 = new VGame.Model.StoryCharacterData
					{
						CharacterID = obj.teamCharacterID,
						Position = num3
					};
					if (cCharacter == null)
					{
						storyCharacterData4 = storyCharacterData5;
						storyCharacterData2 = storyCharacterData5;
						num = 0;
					}
					else
					{
						storyCharacterData4 = storyCharacterData5;
						storyCharacterData2 = storyCharacterData5;
						num = 3;
					}
					break;
				}
				default:
					((StoryComponent)(self)).CharacterSlots.Clear();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0035;
				case 1:
				{
					VGame.Model.StoryCharacterData storyCharacterData8 = storyCharacterData7;
					storyCharacterData6.CharacterEnum = (cfg.ip_character.IPCharacterEnum)characterEnum;
					VGame.Model.StoryCharacterData data = storyCharacterData8;
					((StoryComponent)(self)).CharacterSlots.Add(new CharacterTeamSlot(obj.teamCharacterID, data));
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0035;
				}
				case 3:
					storyCharacterData = storyCharacterData2;
					storyCharacterData3 = storyCharacterData4;
					num2 = (int)((CCharacter)(cCharacter)).IpId;
					goto IL_018b;
				case 5:
					num = ((num3 < teamCharacterIDs.Length) ? 4 : 6);
					break;
				case 0:
					storyCharacterData = storyCharacterData2;
					storyCharacterData3 = storyCharacterData4;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_018b;
				case 6:
					{
						Log.LogInfo((string)("SetCharacterSlots team: {0}"), (string)(ZString.Join((string)(", "), (teamCharacterIDs))));
						return;
					}
					IL_0035:
					num = 5;
					break;
					IL_018b:
					characterEnum = num2;
					storyCharacterData6 = storyCharacterData3;
					storyCharacterData7 = storyCharacterData;
					num = 1;
					break;
				}
			}
		}

		public static void SetInBattleCharacterSlots(this StoryComponent self, Dictionary<int, int> posIdValuePair)
		{
			switch (0)
			{
			default:
			{
				self.InBattleCharacterSlots.Clear();
				Dictionary<int, int>.Enumerator enumerator = posIdValuePair.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						KeyValuePair<int, int> current = enumerator.Current;
						self.InBattleCharacterSlots[current.Key] = new CharacterTeamSlot(current.Value);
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

		public static void ReindexCharacterSlots(this StoryComponent self, List<int> newIndexList)
		{
			int num;
			if (newIndexList != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 2;
			goto IL_0008;
			IL_0008:
			int current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.LogError((string)("ReindexCharacterSlots: newIndexList invalid, count invalid"));
					return;
				case 1:
				{
					List<CharacterTeamSlot> list = new List<CharacterTeamSlot>(((StoryComponent)(self)).CharacterSlots);
					((StoryComponent)(self)).CharacterSlots.Clear();
					List<int>.Enumerator enumerator = newIndexList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (current < list.Count)
									{
										num = 2;
										continue;
									}
									goto IL_00cc;
								case 0:
									Log.LogError((string)("ReindexCharacterSlots: index invalid"));
									return;
								case 2:
									break;
								default:
									current = enumerator.Current;
									if (current >= ExprUtility.Multiply((-1691519837), (0)))
									{
										num = 1;
										continue;
									}
									goto IL_00cc;
								case 3:
									{
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										return;
									}
									IL_00cc:
									num = 0;
									continue;
								}
								break;
							}
							((StoryComponent)(self)).CharacterSlots.Add(list[current]);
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
				if (newIndexList.Count == ((StoryComponent)(self)).CharacterSlots.Count)
				{
					num = 1;
					continue;
				}
				break;
			}
			goto IL_0029;
		}

		public static bool OnStoryFinish(this StoryComponent self, int storyID, bool success)
		{
			int num = 0;
			Story story = default;
			cfg.story.GlobalStoryField globalStoryField = default;
			int num2 = default;
			Variable<int> variable = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Story)(story)).isPhoneStory)
					{
						num = 9;
					}
					else
					{
						num = (success ? 7 : 8);
					}
					break;
				case 8:
					return (byte)(0) != 0;
				case 6:
					globalStoryField = ((TbGlobalStoryField)(((Tables)(CfgManager.tables)).TbGlobalStoryField)).DataList[num2];
					if (globalStoryField != null)
					{
						num = 4;
						break;
					}
					goto IL_010b;
				case 5:
					num2 += 1;
					goto IL_004d;
				default:
					story = ((StoryComponent)(self)).GetStory((storyID));
					num2 = 0;
					goto IL_004d;
				case 3:
					num = ((num2 < ((TbGlobalStoryField)(((Tables)(CfgManager.tables)).TbGlobalStoryField)).DataList.Count) ? 6 : 2);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					PlayerPrefs.SetInt((string)(((cfg.story.GlobalStoryField)(globalStoryField)).GlobalStoryVarName.ToString()), (((Variable<int>)(variable)).value));
					goto IL_010b;
				case 4:
					variable = ((IBlackboard)(((Story)(story)).StoryInfo.localBlackboard)).GetVariable<int>((string)(((cfg.story.GlobalStoryField)(globalStoryField)).GlobalStoryVarName.ToString()));
					if (variable != null)
					{
						num = 1;
						break;
					}
					goto IL_010b;
				case 7:
					{
						((StoryComponent)(self)).ClearAllCharacter((((byte)(0))) != 0, (((byte)(0))) != 0);
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_010b:
					num = 5;
					break;
					IL_004d:
					num = 3;
					break;
				}
			}
		}

		public static void SetPhoneStoryStatus(this StoryComponent self, int storyID, EPhoneStoryStatus storyStatus)
		{
			int num = 9;
			EPhoneStoryStatus status = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					Log.Info((string)(ZString.Format((string)("[Story]SetPhoneStoryStatus error storyID={0} storyStatus={1} preStatus={2}"), (storyID), (EPhoneStoryStatus)((int)storyStatus), (EPhoneStoryStatus)((int)status))));
					return;
				default:
					if (self.PhoneStoryInfo.StoryID == storyID)
					{
						num = ((storyStatus == EPhoneStoryStatus.None) ? 2 : 5);
					}
					else
					{
						num = 1;
					}
					continue;
				case 6:
					self.PhoneStoryInfo.WaitingPanelCloseToFinsihEnterTime = Time.realtimeSinceStartup;
					return;
				case 0:
					self.PhoneStoryInfo.WaitingPanelCloseToFinsihEnterTime = Time.realtimeSinceStartup;
					goto IL_0061;
				case 12:
					if (storyStatus != (EPhoneStoryStatus)(4))
					{
						num = 11;
						continue;
					}
					goto IL_01e9;
				case 4:
					Log.Info((string)(ZString.Format((string)("[Story]SetPhoneStoryStatus storyID={0} storyStatus={1} preStatus={2}"), (storyID), (EPhoneStoryStatus)((int)storyStatus), (EPhoneStoryStatus)((int)status))));
					if (storyStatus == (EPhoneStoryStatus)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 7;
						continue;
					}
					break;
				case 1:
					self.PhoneStoryInfo = new PhoneStoryInfo
					{
						StoryID = storyID,
						Status = storyStatus,
						HasSendText = ((byte)(0) != 0)
					};
					if (storyStatus == (EPhoneStoryStatus)3)
					{
						num = 6;
						continue;
					}
					return;
				case 3:
					if (status == (EPhoneStoryStatus)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 12;
						continue;
					}
					goto IL_01e9;
				case 8:
					self.PhoneStoryInfo.Status = storyStatus;
					if (storyStatus == (EPhoneStoryStatus)3)
					{
						num = 0;
						continue;
					}
					goto IL_0061;
				case 10:
					self.PhoneStoryInfo.HasSendText = (byte)(1) != 0;
					goto IL_01c1;
				case 2:
					self.PhoneStoryInfo.HasSendText = (byte)(0) != 0;
					self.PhoneStoryInfo.Status = storyStatus;
					self.PhoneStoryInfo.WaitingPanelCloseToFinsihEnterTime = 1913848805;
					return;
				case 5:
					status = self.PhoneStoryInfo.Status;
					if (status != EPhoneStoryStatus.None)
					{
						num = 10;
						continue;
					}
					goto IL_01c1;
				case 7:
					{
						Dictionary<int, List<int>>.Enumerator enumerator = self.SenderPhoneStories.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02da:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										Log.LogInfo((string)("[Story]RemoveSenderPhoneStories senderID={0} storyID={1}"), (num2), (storyID));
										break;
									default:
									{
										List<int> list2;
										(num2, list2) = enumerator.Current;
										if (list2.Remove(storyID))
										{
											num = 2;
											continue;
										}
										break;
									}
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0279;
									}
									goto IL_02da;
									continue;
									end_IL_0279:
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
						break;
					}
					IL_01e9:
					num = 8;
					continue;
					IL_01c1:
					num = 3;
					continue;
					IL_0061:
					num = 4;
					continue;
				}
				break;
			}
			switch (0)
			{
			}
			Log.LogInfo((string)("[Story]SetPhoneStoryFinish storyID={0} storyStatus={1}"), (storyID), (EPhoneStoryStatus)((int)storyStatus));
		}

		public static PhoneStoryInfo GetPhoneStoryInfo(this StoryComponent self)
		{
			return self.PhoneStoryInfo;
		}

		public static bool SetSpeakerPosition(this StoryComponent self, int position)
		{
			int num = 1;
			CharacterTeamSlot valueOrDefault = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (position < ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 4;
						break;
					}
					goto IL_006c;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					if (position >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					goto IL_006c;
				case 3:
					return (byte)(0) != 0;
				case 4:
					valueOrDefault = self.InBattleCharacterSlots.GetValueOrDefault(position, null);
					num = ((valueOrDefault == null) ? 5 : 0);
					break;
				case 0:
					{
						((CharacterTeamSlot)(valueOrDefault)).SetSpeakerPosition((position));
						return (byte)(1) != 0;
					}
					IL_006c:
					num = 3;
					break;
				}
			}
		}

		public static void SetInBattleModelOffset(this StoryComponent self, int slotIndex, Vector3 position, Vector3 rotation)
		{
			int num = 0;
			CharacterTeamSlot valueOrDefault = default;
			while (true)
			{
				switch (num)
				{
				default:
					valueOrDefault = self.InBattleCharacterSlots.GetValueOrDefault(slotIndex, null);
					if (valueOrDefault == null)
					{
						return;
					}
					break;
				case 1:
					((CharacterTeamSlot)(valueOrDefault)).SetPositionOffset((position));
					((CharacterTeamSlot)(valueOrDefault)).SetRotation((rotation));
					return;
				}
				num = 1;
			}
		}

		public static void GetInBattleModelOffset(this StoryComponent self, int slotIndex, out Vector3 position, out Vector3 rotation)
		{
			int num = 1;
			CharacterTeamSlot valueOrDefault = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					position = Vector3.zero;
					rotation = Vector3.zero;
					return;
				default:
					valueOrDefault = self.InBattleCharacterSlots.GetValueOrDefault(slotIndex, null);
					num = ((valueOrDefault != null) ? 2 : 0);
					break;
				case 2:
					position = ((CharacterTeamSlot)(valueOrDefault)).GetPositionOffset();
					rotation = ((CharacterTeamSlot)(valueOrDefault)).GetRotation();
					return;
				}
			}
		}

		public static bool TryAddSenderStory(this StoryComponent self, int senderID, int storyID)
		{
			int num = 1;
			List<int> value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((value.Count != 0) ? 0 : 3);
					break;
				case 4:
					value = new List<int> { storyID };
					self.SenderPhoneStories.TryAdd(senderID, value);
					return (byte)(1) != 0;
				default:
					num = (self.SenderPhoneStories.TryGetValue(senderID, out value) ? 2 : 4);
					break;
				case 3:
					value.Add(storyID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public static void PopPhoneSenderStory(this StoryComponent self, int senderID, int storyID)
		{
			int num = 0;
			List<int> value = default;
			int current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!self.SenderPhoneStories.TryGetValue(senderID, out value))
					{
						return;
					}
					break;
				case 1:
				{
					List<int>.Enumerator enumerator = value.GetEnumerator();
					try
					{
						while (true)
						{
							IL_005c:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0048;
									}
									num = 0;
									continue;
								default:
									current = enumerator.Current;
									if (current != storyID)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									((StoryComponent)(self)).DisposeStory((current));
									break;
								}
								goto IL_005c;
								continue;
								end_IL_0048:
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
					switch (0)
					{
					}
					Log.LogInfo((string)("PopPhoneSenderStory senderID={0} storyID={1} oldStories={2}"), (senderID), (storyID), (string)(ZString.Join((string)(", "), (List<int>)(value))));
					value.Clear();
					value.Add(storyID);
					return;
				}
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<LoadStoryGraphAsync>d__118))]
		private unsafe static ETTask<StoryInfo> LoadStoryGraphAsync(this StoryComponent self, string pPath)
		{
			<LoadStoryGraphAsync>d__118 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<StoryInfo>.Create();
			obj.pPath = pPath;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<StoryInfo>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<LoadStoryGraphAsync>d__118*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<StoryInfo>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CheckHasLoadingExecute>d__119))]
		public unsafe static ETTask<bool> CheckHasLoadingExecute(this StoryComponent self, int nodeID)
		{
			<CheckHasLoadingExecute>d__119 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.nodeID = nodeID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<CheckHasLoadingExecute>d__119*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static cfg.Cultivation.SceneSubLevel GetCurSceneSubLevel(this StoryComponent self)
		{
			return self.CurSceneSubLevel;
		}

		public static void SetCurSceneSubLevel(this StoryComponent self, cfg.Cultivation.SceneSubLevel sublevel)
		{
			self.CurSceneSubLevel = sublevel;
		}

		public static int GetCurGlobalStoryVal(this StoryComponent self, string GlobalStoryVarName)
		{
			Story story = default;
			int result = default;
						goto __obf_state_161_default;
			__obf_state_161_0:
				story = ((StoryComponent)(self)).GetStory((self.LoadStoryID.Value));
				if (story != null)
				{
					goto __obf_state_161_2;
				}
				return result;
			__obf_state_161_default:
				result = PlayerPrefs.GetInt((string)(GlobalStoryVarName));
				if (self.LoadStoryID.HasValue)
				{
					goto __obf_state_161_0;
				}
				return result;
			__obf_state_161_2:
				return ((Variable<int>)(((IBlackboard)(((Story)(story)).StoryInfo.localBlackboard)).GetVariable<int>((string)(GlobalStoryVarName)))).value;


		}

		public static List<CharacterTeamSlot> GetCharacterTeamSlots(this StoryComponent self)
		{
			return ((StoryComponent)(self)).CharacterSlots;
		}

		[AsyncStateMachine(typeof(<PrepareLogic>d__124))]
		public unsafe static ETTask<bool> PrepareLogic(this StoryComponent self, int logicId, int startIndex = 0)
		{
			<PrepareLogic>d__124 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.logicId = logicId;
			obj.startIndex = startIndex;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<PrepareLogic>d__124*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PrepareStory>d__125))]
		public unsafe static ETTask<bool> PrepareStory(this StoryComponent self, int storyId)
		{
			<PrepareStory>d__125 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.storyId = storyId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<PrepareStory>d__125*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool GM_CanPlayStory(this StoryComponent self)
		{
			CultivationComponent cultivationComponent = default;
						goto __obf_state_162_default;
			__obf_state_162_default:
				cultivationComponent = ((Entity)(((Entity)(self)).ClientScene())).CultivationComp();
				if (cultivationComponent != null)
				{
					goto __obf_state_162_1;
				}
				goto IL_0063;
			__obf_state_162_1:
				if (((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)(1))) != 0) == 0)
				{
					goto IL_0063;
				}
				goto __obf_state_162_2;
			__obf_state_162_3:
				Log.Error((string)("[GM] GM_StartStory 当前无合法养成剧本，无法执行"));
				return (byte)(0) != 0;
			__obf_state_162_2:
				{
					return (byte)(1) != 0;
				}
			IL_0063:
				goto __obf_state_162_3;


		}

		public static bool GM_PlayStory(this StoryComponent self, int storyId)
		{
			int num = 4;
			<>c__DisplayClass127_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass127_0();
					num = (((StoryComponent)(self)).GM_CanPlayStory() ? 3 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					((StoryComponent)(self)).DisposeStory((storyId));
					goto IL_0022;
				case 3:
					obj.clientScene = ((Entity)(self)).ClientScene();
					if (((StoryComponent)(self)).ContainsStory((storyId)))
					{
						num = 1;
						break;
					}
					goto IL_0022;
				case 0:
					{
						SystemDomainComponent systemDomainComponent = ((Entity)(obj.clientScene)).SystemDomainComp();
						obj.isCultivationEntered = ((SystemDomainComponent)(systemDomainComponent)).IsDomainEntered((ESystemDomainType)(2));
						((ETTask<bool>)(((StoryComponent)(self)).LoadAndStartStory_TEST((storyId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (new LogicStartArgs(0, (ESystemType)(0), 0, ExprUtility.Multiply((-1691519837), (0)), null, obj.<GM_PlayStory>b__1, null, null, null, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
						{
							IsGMPlayback = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
						}), (Func<ETTask>)(new Func<ETTask>(obj.<GM_PlayStory>b__0)), (List<int>)(null)))).Coroutine();
						return (byte)(1) != 0;
					}
					IL_0022:
					num = 0;
					break;
				}
			}
		}

		public static bool GM_StopCurStory(this StoryComponent self)
		{
			int num = 7;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			CultivationComponent cultivationComponent = default;
			Scene scene2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)ExprUtility.Multiply((1411663061), (-10385297)))
					{
						goto IL_0189;
					}
					num = 3;
					break;
				case 0:
					Log.Error((string)("[GM] GM_StartStory 当前无合法养成剧本，无法执行"));
					return (byte)(0) != 0;
				case 1:
					cultivationComponent = ((Entity)(scene2)).CultivationComp();
					if (cultivationComponent != null)
					{
						num = 9;
						break;
					}
					goto IL_01ba;
				case 9:
					if (((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) == 0)
					{
						goto IL_01ba;
					}
					num = 2;
					break;
				case 5:
					Log.Error((string)("[GM] GM_StopCurStory 当前不在养成作用域，无法执行"));
					return (byte)(0) != 0;
				case 2:
					eScheduleStageType = ((CultivationComponent)(cultivationComponent)).GetScheduleStage();
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)ExprUtility.Multiply((-875938825), (1760768908)))
					{
						num = 8;
						break;
					}
					goto IL_0189;
				case 8:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)90)
					{
						num = 4;
						break;
					}
					goto IL_0189;
				default:
					scene2 = ((Entity)(self)).ClientScene();
					num = (((SystemDomainComponent)(((Entity)(scene2)).SystemDomainComp())).IsDomainEntered((ESystemDomainType)(2)) ? 5 : 1);
					break;
				case 6:
					Log.LogError((string)("[GM] GM_StopCurStory 当前处于安排阶段({0})，不允许停止剧情"), (cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					{
						EventSystem eventSystem = Singleton<EventSystem>.Instance;
						Scene scene = scene2;
						Evt_DisposeAllLogicStories evt_DisposeAllLogicStories = new Evt_DisposeAllLogicStories
						{
							DisposeMode = (EStoryDisposeMode)2
						};
						TraceRt.ViewEnter((196977782));
						((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_DisposeAllLogicStories));
						TraceRt.ViewExit();
						EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
						Scene scene3 = scene2;
						TraceRt.ViewEnter((531142031));
						((EventSystem)(eventSystem2)).Publish((Scene)(scene3), (default));
						TraceRt.ViewExit();
						return (byte)(1) != 0;
					}
					IL_0189:
					num = 6;
					break;
					IL_01ba:
					num = 0;
					break;
				}
			}
		}

		public static void ChangeCurCutsceneInfo(this StoryComponent self, string cutsceneInfo, bool isAdd)
		{
			int num = (isAdd ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					self.RunningCutsceneNameList.Add(cutsceneInfo);
					Log.LogInfo((string)("[CutsceneInfo] Add成功, isAdd:{0}, cutsceneInfo:{1}"), ((isAdd ? ((byte)1) : ((byte)0))) != 0, (string)(cutsceneInfo));
					return;
				case 3:
					num = (self.RunningCutsceneNameList.Remove(cutsceneInfo) ? 5 : 2);
					break;
				default:
					num = ((!self.RunningCutsceneNameList.Contains(cutsceneInfo)) ? 1 : 4);
					break;
				case 5:
					Log.LogInfo((string)("[CutsceneInfo] Remove成功, isAdd:{0}, cutsceneInfo:{1}"), ((isAdd ? ((byte)1) : ((byte)0))) != 0, (string)(cutsceneInfo));
					return;
				case 4:
					Log.LogInfo((string)("[CutsceneInfo] Add失败(已存在), isAdd:{0}, cutsceneInfo:{1}"), ((isAdd ? ((byte)1) : ((byte)0))) != 0, (string)(cutsceneInfo));
					return;
				case 2:
					Log.LogInfo((string)("[CutsceneInfo] Remove失败(不存在), isAdd:{0}, cutsceneInfo:{1}"), ((isAdd ? ((byte)1) : ((byte)0))) != 0, (string)(cutsceneInfo));
					return;
				}
			}
		}

		public static int? PreStoryID(this StoryComponent self)
		{
			return self.PreStoryID;
		}

		public static int? LoadStoryID(this StoryComponent self)
		{
			return self.LoadStoryID;
		}

		public static int? PreStorySceneID(this StoryComponent self)
		{
			return self.PreStorySceneID;
		}

		public static int? LoadStorySceneID(this StoryComponent self)
		{
			return self.LoadStorySceneID;
		}

		public static int? GetLastSceneStoryID(this StoryComponent self)
		{
			return self.LastSceneStoryID;
		}

		[AsyncStateMachine(typeof(<TriggerSwitchStoryLoading>d__135))]
		public unsafe static ETTask<bool> TriggerSwitchStoryLoading(this StoryComponent self, int storyId)
		{
			<TriggerSwitchStoryLoading>d__135 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.storyId = storyId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<TriggerSwitchStoryLoading>d__135*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public unsafe static string GetSwitchStoryLoading(this StoryComponent self, int storyId)
		{
			LoadingPanelParamBase loadingPanelParamBase = default;
			return ((StoryComponent)(self)).GetSwitchStoryLoading((storyId), out *(LoadingPanelParamBase*)((UIntPtr)(&loadingPanelParamBase)));
		}

		public static string GetSwitchStoryLoading(this StoryComponent self, int storyId, out LoadingPanelParamBase openParam)
		{
			int num = 0;
			List<CStoryLoading> list = default;
			Func<CStoryLoading, bool> func2 = default;
			List<CStoryLoading> list3 = default;
			while (true)
			{
				List<CStoryLoading> list2;
				Func<CStoryLoading, bool> func;
				switch (num)
				{
				case 8:
					Log.Info((string)("No Match SwitchStory"));
					return string.Empty;
				case 9:
					Log.Info((string)("No Match SwitchStory"));
					return string.Empty;
				default:
					openParam = null;
					((StoryComponent)(self)).RecordStoryID((storyId));
					num = ((!((SceneComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<SceneComponent>())).GetIsLoading()) ? 5 : 10);
					break;
				case 4:
					list2 = list;
					func = <>c.<>9__137_0;
					if (func == null)
					{
						func2 = func;
						list3 = list2;
						num = 6;
						break;
					}
					goto IL_01db;
				case 10:
					((StoryComponent)(self)).SetLastSceneStoryID((storyId));
					return string.Empty;
				case 6:
					list2 = list3;
					func = (<>c.<>9__137_0 = (CStoryLoading r) =>
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = ((!StoryComponentSystem.CheckPreLevelInterrupt((CStoryLoading)(r))) ? 1 : 2);
								break;
							case 1:
								return StoryComponentSystem.CheckLoadLevelInterrupt((CStoryLoading)(r));
							case 2:
								return (byte)(1) != 0;
							}
						}
					});
					goto IL_01db;
				case 3:
					list = StoryComponentSystem.FilterEmpty((List<CStoryLoading>)(list3), (Func<CStoryLoading, bool>)(func2));
					num = ((list != null) ? 1 : 9);
					break;
				case 5:
				{
					int? loadStoryID = self.LoadStoryID;
					int? preStoryID = self.PreStoryID;
					if (ExprUtility.And(((loadStoryID.GetValueOrDefault() == preStoryID.GetValueOrDefault()) ? 1 : 0), ((loadStoryID.HasValue == preStoryID.HasValue) ? 1 : 0)) == 0)
					{
						num = 2;
						break;
					}
					return string.Empty;
				}
				case 2:
					list = StoryComponentSystem.GetStorySceneValidList((StoryComponent)(self));
					if (list != null)
					{
						num = 7;
						break;
					}
					goto IL_0133;
				case 7:
					if (list.Count > 0)
					{
						num = 4;
						break;
					}
					goto IL_0133;
				case 1:
					{
						CStoryLoading cStoryLoading = StoryComponentSystem.CommonFilter((List<CStoryLoading>)(list), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						Log.Info((string)(ZString.Format((string)("StoryTrigger Match ID{0}\n preStoryID{1}\n loadStoryID{2}"), (((CStoryLoading)(cStoryLoading)).LoadingID), (self.PreStoryID), (self.LoadStoryID))));
						openParam = ((CStoryLoading)(cStoryLoading)).OpenParam;
						return ((CStoryLoading)(cStoryLoading)).UIPath;
					}
					IL_0133:
					num = 8;
					break;
					IL_01db:
					func2 = func;
					list3 = list2;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<TriggerSwitchStorySceneLoading>d__138))]
		public unsafe static ETTask<bool> TriggerSwitchStorySceneLoading(this StoryComponent self, int storysceneID)
		{
			<TriggerSwitchStorySceneLoading>d__138 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.storysceneID = storysceneID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<TriggerSwitchStorySceneLoading>d__138*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PublishStoryShowLoading>d__139))]
		private unsafe static ETTask PublishStoryShowLoading(this StoryComponent self, CStoryLoading matchloading)
		{
			<PublishStoryShowLoading>d__139 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.matchloading = matchloading;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<PublishStoryShowLoading>d__139*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void RecordStoryID(this StoryComponent self, int storyID)
		{
						goto __obf_state_163_default;
			__obf_state_163_default:
				if (self.LoadStoryID.HasValue)
				{
					goto __obf_state_163_1;
				}
				goto IL_0047;
			__obf_state_163_1:
				self.PreStoryID = self.LoadStoryID;
				goto IL_0047;
			__obf_state_163_0:
				{
					self.LoadStoryID = storyID;
					return;
				}
			IL_0047:
				goto __obf_state_163_0;


		}

		public static void SetLastSceneStoryID(this StoryComponent self, int? storyID)
		{
			self.LastSceneStoryID = storyID;
		}

		public static void RecordStorySceneID(this StoryComponent self, int storySceneID)
		{
						goto __obf_state_164_default;
			__obf_state_164_default:
				if (self.LoadStorySceneID.HasValue)
				{
					goto __obf_state_164_1;
				}
				goto IL_0047;
			__obf_state_164_1:
				self.PreStorySceneID = self.LoadStorySceneID;
				goto IL_0047;
			__obf_state_164_0:
				{
					self.LoadStorySceneID = storySceneID;
					return;
				}
			IL_0047:
				goto __obf_state_164_0;


		}

		private static CStoryLoading CommonFilter(List<CStoryLoading> candidates, bool isstory = true)
		{
			int num = 12;
			List<CStoryLoading> list6 = default;
			Func<CStoryLoading, bool> func6 = default;
			Func<CStoryLoading, bool> func3 = default;
			List<CStoryLoading> list3 = default;
			List<CStoryLoading> list11 = default;
			Func<CStoryLoading, bool> func11 = default;
			List<CStoryLoading> list2 = default;
			List<CStoryLoading> list9 = default;
			Func<CStoryLoading, bool> func9 = default;
			Func<CStoryLoading, bool> func2 = default;
			List<CStoryLoading> list5 = default;
			Func<CStoryLoading, bool> func5 = default;
			while (true)
			{
				List<CStoryLoading> list7;
				Func<CStoryLoading, bool> func7;
				List<CStoryLoading> list;
				Func<CStoryLoading, bool> func;
				List<CStoryLoading> list10;
				Func<CStoryLoading, bool> func10;
				List<CStoryLoading> list12;
				Func<CStoryLoading, bool> func12;
				List<CStoryLoading> list8;
				Func<CStoryLoading, bool> func8;
				List<CStoryLoading> list4;
				Func<CStoryLoading, bool> func4;
				switch (num)
				{
				case 0:
					candidates = Filter((List<CStoryLoading>)(list6), (Func<CStoryLoading, bool>)(func6));
					list7 = candidates;
					func7 = <>c.<>9__143_2;
					if (func7 == null)
					{
						func3 = func7;
						list3 = list7;
						num = 7;
						break;
					}
					goto IL_0231;
				case 4:
					candidates = Filter((List<CStoryLoading>)(list11), (Func<CStoryLoading, bool>)(func11));
					goto IL_010d;
				case 8:
					candidates = Filter((List<CStoryLoading>)(list3), (Func<CStoryLoading, bool>)(func3));
					num = ((!isstory) ? 3 : 6);
					break;
				case 13:
					list = list2;
					func = (<>c.<>9__143_3 = (CStoryLoading r) => ((CStoryLoading)(r)).PreLevelID != null);
					goto IL_024e;
				case 2:
					list10 = list11;
					func10 = (<>c.<>9__143_4 = (CStoryLoading r) => ((CStoryLoading)(r)).LoadLevelID != null);
					goto IL_026c;
				default:
					list12 = candidates;
					func12 = <>c.<>9__143_1;
					if (func12 == null)
					{
						func6 = func12;
						list6 = list12;
						num = 11;
						break;
					}
					goto IL_0216;
				case 10:
					candidates = Filter((List<CStoryLoading>)(list9), (Func<CStoryLoading, bool>)(func9));
					goto IL_010d;
				case 14:
					list8 = list9;
					func8 = (<>c.<>9__143_6 = (CStoryLoading r) => (uint)((CStoryLoading)(r)).LoadGameSceneID > (uint)(0));
					goto IL_02a8;
				case 11:
					list12 = list6;
					func12 = (<>c.<>9__143_1 = (CStoryLoading r) => ((CStoryLoading)(r)).PreCusceneID != null);
					goto IL_0216;
				case 9:
					candidates = Filter((List<CStoryLoading>)(list2), (Func<CStoryLoading, bool>)(func2));
					list10 = candidates;
					func10 = <>c.<>9__143_4;
					if (func10 == null)
					{
						func11 = func10;
						list11 = list10;
						num = 2;
						break;
					}
					goto IL_026c;
				case 7:
					list7 = list3;
					func7 = (<>c.<>9__143_2 = (CStoryLoading r) => ((CStoryLoading)(r)).LoadCusceneID != null);
					goto IL_0231;
				case 5:
					candidates = Filter((List<CStoryLoading>)(list5), (Func<CStoryLoading, bool>)(func5));
					list8 = candidates;
					func8 = <>c.<>9__143_6;
					if (func8 == null)
					{
						func9 = func8;
						list9 = list8;
						num = 14;
						break;
					}
					goto IL_02a8;
				case 3:
					list4 = candidates;
					func4 = <>c.<>9__143_5;
					if (func4 == null)
					{
						func5 = func4;
						list5 = list4;
						num = 1;
						break;
					}
					goto IL_028a;
				case 1:
					list4 = list5;
					func4 = (<>c.<>9__143_5 = (CStoryLoading r) => (uint)((CStoryLoading)(r)).PreGameSceneID > (uint)ExprUtility.Multiply((-1691519837), (0)));
					goto IL_028a;
				case 6:
					list = candidates;
					func = <>c.<>9__143_3;
					if (func == null)
					{
						func2 = func;
						list2 = list;
						num = 13;
						break;
					}
					goto IL_024e;
				case 15:
					{
						return candidates[0];
					}
					IL_028a:
					func5 = func4;
					list5 = list4;
					num = 5;
					break;
					IL_0231:
					func3 = func7;
					list3 = list7;
					num = 8;
					break;
					IL_02a8:
					func9 = func8;
					list9 = list8;
					num = 10;
					break;
					IL_010d:
					num = 15;
					break;
					IL_0216:
					func6 = func12;
					list6 = list12;
					num = 0;
					break;
					IL_026c:
					func11 = func10;
					list11 = list10;
					num = 4;
					break;
					IL_024e:
					func2 = func;
					list2 = list;
					num = 9;
					break;
				}
			}
		}

		private static List<CStoryLoading> FilterEmpty(List<CStoryLoading> list, Func<CStoryLoading, bool> checker)
		{
			int num = 2;
			int num2 = default;
			List<CStoryLoading> list2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c7;
				case 1:
					if (checker(list[num2]))
					{
						num = 0;
						break;
					}
					goto IL_0042;
				case 3:
					num = ((num2 < list.Count) ? 1 : 5);
					break;
				case 5:
					if (list2.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return null;
					}
					return list2;
				default:
					list2 = new List<CStoryLoading>();
					num2 = 0;
					goto IL_00c7;
				case 0:
					{
						list2.Add(list[num2]);
						goto IL_0042;
					}
					IL_00c7:
					num = 3;
					break;
					IL_0042:
					num = 4;
					break;
				}
			}
		}

		private static List<CStoryLoading> GetStorySceneValidList(this StoryComponent self)
		{
			switch (0)
			{
			default:
			{
				List<CStoryLoading> list = new List<CStoryLoading>();
				List<CStoryLoading>.Enumerator enumerator = ((TBStoryLoading)(((Tables)(CfgManager.tables)).TBStoryLoading)).DataList.GetEnumerator();
				int num;
				try
				{
					int num6 = default;
					CStoryLoading current = default;
					bool flag2 = default;
					int num3 = default;
					int num4 = default;
					while (true)
					{
						IL_00ec:
						num = 1;
						while (true)
						{
							int num5;
							int num7;
							switch (num)
							{
							case 5:
								num5 = num6;
								num7 = ((((CStoryLoading)(current)).LoadGameSceneID == 0) ? 1 : 0);
								goto IL_0146;
							case 4:
								list.Add(current);
								break;
							case 0:
								num5 = num6;
								num7 = 0;
								goto IL_0146;
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0053;
								}
								num = 3;
								continue;
							default:
							{
								current = enumerator.Current;
								bool flag3 = StoryComponentSystem.CheckCusceneID((StoryComponent)(self), (CStoryLoading)(current));
								flag2 = StoryComponentSystem.CheckLevelID((StoryComponent)(self), (CStoryLoading)(current));
								if (((CStoryLoading)(current)).PreGameSceneID == 0)
								{
									num6 = (flag3 ? 1 : 0);
									num = 5;
								}
								else
								{
									num6 = (flag3 ? 1 : 0);
									num = 0;
								}
								continue;
							}
							case 2:
								{
									int num2 = num3;
									bool flag = (byte)num4 != 0;
									if (((uint)ExprUtility.And((num2), (flag2 ? 1 : 0)) & (flag ? 1u : 0u)) != 0)
									{
										num = 4;
										continue;
									}
									break;
								}
								IL_0146:
								num4 = num7;
								num3 = num5;
								num = 2;
								continue;
							}
							goto IL_00ec;
							continue;
							end_IL_0053:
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
				List<CStoryLoading> list2 = default;
				Func<CStoryLoading, bool> func = default;
				while (true)
				{
					List<CStoryLoading> list3;
					Func<CStoryLoading, bool> func2;
					switch (num)
					{
					case 0:
						list3 = list2;
						func2 = (<>c.<>9__145_0 = (CStoryLoading r) =>
						{
							int num8 = 1;
							while (true)
							{
								switch (num8)
								{
								default:
									num8 = ((((CStoryLoading)(r)).PreGameSceneID == 0) ? 0 : 2);
									break;
								case 0:
									return ((CStoryLoading)(r)).LoadGameSceneID == ExprUtility.Multiply((-1691519837), (0));
								case 2:
									return (byte)(0) != 0;
								}
							}
						});
						goto IL_01dd;
					default:
						list3 = list;
						func2 = <>c.<>9__145_0;
						if (func2 == null)
						{
							func = func2;
							list2 = list3;
							num = 0;
							break;
						}
						goto IL_01dd;
					case 2:
						{
							return StoryComponentSystem.FilterEmpty((List<CStoryLoading>)(list2), (Func<CStoryLoading, bool>)(func));
						}
						IL_01dd:
						func = func2;
						list2 = list3;
						num = 2;
						break;
					}
				}
			}
			}
		}

		private static bool CheckCusceneID(this StoryComponent self, CStoryLoading r)
		{
			int num = 3;
			bool flag = default;
			bool flag2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag2 = (byte)(0) != 0;
					if (((CStoryLoading)(r)).PreCusceneID != null)
					{
						num = 0;
						continue;
					}
					goto IL_003a;
				case 5:
					flag = (byte)(0) != 0;
					break;
				case 1:
					flag = (byte)(1) != 0;
					break;
				case 4:
					num = (self.PreStoryID.HasValue ? 2 : 5);
					continue;
				case 0:
					if (((CStoryLoading)(r)).PreCusceneID.Count != 0)
					{
						num = 4;
						continue;
					}
					goto IL_003a;
				case 2:
					{
						List<int>.Enumerator enumerator = ((CStoryLoading)(r)).PreCusceneID.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0111:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										flag = (byte)(1) != 0;
										goto end_IL_00fc;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_00fc;
									}
									int current = enumerator.Current;
									int? preStoryID = self.PreStoryID;
									int num2 = current;
									if (ExprUtility.And(((preStoryID.GetValueOrDefault() == num2) ? 1 : 0), (preStoryID.HasValue ? 1 : 0)) != 0)
									{
										num = 2;
										continue;
									}
									goto IL_0111;
									continue;
									end_IL_00fc:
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
						break;
					}
					IL_003a:
					num = 1;
					continue;
				}
				break;
			}
			num = 5;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((CStoryLoading)(r)).LoadCusceneID.Count == 0)
					{
						goto IL_01d2;
					}
					num = 0;
					continue;
				case 1:
					flag2 = (byte)(1) != 0;
					break;
				default:
					if (((CStoryLoading)(r)).LoadCusceneID != null)
					{
						num = 4;
						continue;
					}
					goto IL_01d2;
				case 0:
					num = ((!self.LoadStoryID.HasValue) ? 2 : 3);
					continue;
				case 2:
					flag2 = (byte)(0) != 0;
					break;
				case 3:
					{
						List<int>.Enumerator enumerator = ((CStoryLoading)(r)).LoadCusceneID.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02e0:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										goto end_IL_0279;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0279;
									}
									int current2 = enumerator.Current;
									if (self.LoadStoryID == current2)
									{
										num = 2;
										continue;
									}
									goto IL_02e0;
									continue;
									end_IL_0279:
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
						break;
					}
					IL_01d2:
					num = 1;
					continue;
				}
				break;
			}
			return 0 switch
			{
				_ => flag & flag2, 
			};
		}

		private static bool CheckLevelID(this StoryComponent self, CStoryLoading r)
		{
			int num = 1;
			bool flag = default;
			bool flag2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((CStoryLoading)(r)).PreLevelID.Count == 0)
					{
						goto IL_0028;
					}
					num = 2;
					continue;
				case 0:
					flag = (byte)(0) != 0;
					break;
				default:
					flag = (byte)(0) != 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (((CStoryLoading)(r)).PreLevelID != null)
					{
						num = 4;
						continue;
					}
					goto IL_0028;
				case 5:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					break;
				case 2:
					num = (self.PreStorySceneID.HasValue ? 3 : 0);
					continue;
				case 3:
					{
						List<int>.Enumerator enumerator = ((CStoryLoading)(r)).PreLevelID.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0122:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										flag = (byte)(1) != 0;
										goto end_IL_00fc;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_00fc;
									}
									int current = enumerator.Current;
									int? preStorySceneID = self.PreStorySceneID;
									int num2 = current;
									if (ExprUtility.And(((preStorySceneID.GetValueOrDefault() == num2) ? 1 : 0), (preStorySceneID.HasValue ? 1 : 0)) != 0)
									{
										num = 2;
										continue;
									}
									goto IL_0122;
									continue;
									end_IL_00fc:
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
						break;
					}
					IL_0028:
					num = 5;
					continue;
				}
				break;
			}
			num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((CStoryLoading)(r)).LoadLevelID != null)
					{
						num = 2;
						continue;
					}
					goto IL_0221;
				case 3:
					flag2 = (byte)(1) != 0;
					break;
				case 2:
					if (((CStoryLoading)(r)).LoadLevelID.Count == 0)
					{
						goto IL_0221;
					}
					num = 4;
					continue;
				case 4:
					num = ((!self.LoadStorySceneID.HasValue) ? 5 : 1);
					continue;
				case 5:
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					break;
				case 1:
					{
						List<int>.Enumerator enumerator = ((CStoryLoading)(r)).LoadLevelID.GetEnumerator();
						try
						{
							while (true)
							{
								IL_029a:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										flag2 = (byte)(1) != 0;
										goto end_IL_0285;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0285;
									}
									int current2 = enumerator.Current;
									int? preStorySceneID = self.LoadStorySceneID;
									int num2 = current2;
									if (ExprUtility.And(((preStorySceneID.GetValueOrDefault() == num2) ? 1 : 0), (preStorySceneID.HasValue ? 1 : 0)) != 0)
									{
										num = 1;
										continue;
									}
									goto IL_029a;
									continue;
									end_IL_0285:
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
						break;
					}
					IL_0221:
					num = 3;
					continue;
				}
				break;
			}
			return 0 switch
			{
				_ => (byte)ExprUtility.And((flag ? 1 : 0), (flag2 ? 1 : 0)) != 0, 
			};
		}

		private static bool CheckPreLevelInterrupt(CStoryLoading r)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((CStoryLoading)(r)).PreLevelID != null) ? 4 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 4:
					num = ((((CStoryLoading)(r)).PreLevelID.Count == 0) ? 2 : 0);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
				{
					List<int>.Enumerator enumerator = ((CStoryLoading)(r)).PreLevelID.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0102:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00aa;
									}
									num = 2;
									continue;
								case 0:
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								}
								if (enumerator.Current == -1)
								{
									num = 0;
									continue;
								}
								goto IL_0102;
								continue;
								end_IL_00aa:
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
						_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
					};
				}
				}
			}
		}

		private static bool CheckLoadLevelInterrupt(CStoryLoading r)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((((CStoryLoading)(r)).LoadLevelID.Count != 0) ? 1 : 3);
					break;
				case 3:
					return (byte)(1) != 0;
				default:
					num = ((((CStoryLoading)(r)).LoadLevelID != null) ? 4 : 0);
					break;
				case 1:
				{
					List<int>.Enumerator enumerator = ((CStoryLoading)(r)).LoadLevelID.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00df:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_009e;
									}
									num = 2;
									continue;
								case 1:
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								}
								if (enumerator.Current == -1)
								{
									num = 1;
									continue;
								}
								goto IL_00df;
								continue;
								end_IL_009e:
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
				}
			}
		}

		private static List<CStoryLoading> GetGameSceneValidList(this StoryComponent self, int PreStoryID, int LoadStoryID, int PreGameSceneID, int LoadGameSceneID)
		{
			switch (0)
			{
			default:
			{
				((Entity)(((Entity)(self)).ClientScene())).GetComponent<SceneComponent>();
				List<CStoryLoading> list = new List<CStoryLoading>();
				List<CStoryLoading>.Enumerator enumerator = ((TBStoryLoading)(((Tables)(CfgManager.tables)).TBStoryLoading)).DataList.GetEnumerator();
				try
				{
					CStoryLoading current = default;
					int num3 = default;
					while (true)
					{
						int num = 9;
						while (true)
						{
							int num2;
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (StoryComponentSystem.CheckCusceneID((StoryComponent)(self), (CStoryLoading)(current)))
								{
									num = 8;
									continue;
								}
								goto IL_0106;
							case 3:
								num2 = 1;
								goto IL_0182;
							case 5:
								num2 = ((((CStoryLoading)(current)).LoadGameSceneID == LoadGameSceneID) ? 1 : 0);
								goto IL_0182;
							case 6:
								num2 = 0;
								goto IL_0182;
							case 1:
								if (num3 != 0)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								list.Add(current);
								break;
							case 9:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return list;
							case 8:
								if (((CStoryLoading)(current)).PreGameSceneID != 0)
								{
									num = 4;
									continue;
								}
								goto IL_0124;
							case 7:
								num = ((((CStoryLoading)(current)).LoadGameSceneID == 0) ? 3 : 5);
								continue;
							case 4:
								{
									if (((CStoryLoading)(current)).PreGameSceneID != PreGameSceneID)
									{
										goto IL_0106;
									}
									goto IL_0124;
								}
								IL_0124:
								num = 7;
								continue;
								IL_0182:
								num3 = num2;
								num = 1;
								continue;
								IL_0106:
								num = 6;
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

		private static void InitOssReportSystem(this StoryComponent self)
		{
			StoryComponentSystem.RegisterOssReportEvent((StoryComponent)(self));
		}

		private static void UnInitOssReportSystem(this StoryComponent self)
		{
			StoryComponentSystem.UnRegisterOssReportEvent((StoryComponent)(self));
		}

		private static void RegisterOssReportEvent(this StoryComponent self)
		{
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnStoryGraphFinished>)(new Action<Evt_OnStoryGraphFinished>(self.OnStoryGraphFinished_OssReport)), (((byte)(0))) != 0);
		}

		private static void UnRegisterOssReportEvent(this StoryComponent self)
		{
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_OnStoryGraphFinished>)(new Action<Evt_OnStoryGraphFinished>(self.OnStoryGraphFinished_OssReport)));
		}

		private static void OnStoryGraphFinished_OssReport(this StoryComponent self, Evt_OnStoryGraphFinished obj)
		{
						goto __obf_state_165_default;
			__obf_state_165_default:
				if (!obj.IsReviewing)
				{
					goto __obf_state_165_0;
				}
				return;
			__obf_state_165_0:
				if (!obj.IsGMPlayback)
				{
					goto __obf_state_165_2;
				}
				return;
			__obf_state_165_2:
				obj.OssReportData.Status = 2;
				((StoryComponent)(self)).ReportStoryOss((StoryOssReportData)(obj.OssReportData));
				return;


		}

		public static void ReportStoryOss(this StoryComponent self, StoryOssReportData data)
		{
			int num = 1;
			string text = default;
			DataAnalysisComponent dataAnalysisComponent = default;
			Scene scene2 = default;
			ZoneSession zoneSession = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
				{
					string text2 = StoryComponentSystem.LimitLength((string)(ZString.Join((char)(((ushort)(44))), (List<int>)(data.SelectOption))), (64));
					text = ZString.Format((string)("{0}|{1}|{2}|{3}|{4}"), (data.StoryId), (data.Status), (data.IsSkip), (data.DelayTime), (string)(text2));
					ZoneCientOssLogReq zoneCientOssLogReq = new ZoneCientOssLogReq();
					((ZoneCientOssLogReq)(zoneCientOssLogReq)).Type = (3);
					((ZoneCientOssLogReq)(zoneCientOssLogReq)).LogArgs = (string)(text);
					ZoneCientOssLogReq zoneCientOssLogReq2 = zoneCientOssLogReq;
					Log.Info((string)(ZString.Format((string)("[Story][OssReport]埋点数据上报.\nLogArgs:\n{0}\n"), (string)(((ZoneCientOssLogReq)(zoneCientOssLogReq2)).LogArgs))));
					dataAnalysisComponent = ((Entity)(self)).DataAnalysisComp();
					num = ((dataAnalysisComponent == null) ? 5 : 4);
					break;
				}
				default:
				{
					Scene scene = ((Entity)(self)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 7;
					}
					else
					{
						scene2 = scene;
						num = 0;
					}
					break;
				}
				case 3:
					if (((ZoneSession)(zoneSession)).isLogin)
					{
						num = 6;
						break;
					}
					return;
				case 0:
					obj = ((Entity)(scene2)).GetComponent<ZoneSession>();
					goto IL_0184;
				case 5:
					Log.LogError((string)("[Story][OssReport]Error: 无法获取 DataAnalysisComponent"));
					return;
				case 2:
					zoneSession = (ZoneSession)obj2;
					if (zoneSession != null)
					{
						num = 3;
						break;
					}
					return;
				case 7:
					obj = null;
					goto IL_0184;
				case 4:
					{
						((DataAnalysisComponent)(dataAnalysisComponent)).SafeSubmitOssLog((3), (string)(text));
						return;
					}
					IL_0184:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}

		private static string LimitLength(string input, int maxLength)
		{
						goto __obf_state_166_default;
			__obf_state_166_default:
				if (!string.IsNullOrEmpty(input))
				{
					goto __obf_state_166_2;
				}
				return input;
			__obf_state_166_2:
				if (input.Length <= maxLength)
				{
					return input;
				}
				goto __obf_state_166_1;
			__obf_state_166_1:
				Log.LogError((string)(ZString.Format((string)("[Story][OssReport]内容超限，截断前 {0} 个字符"), (maxLength))));
				return input.Substring(ExprUtility.Multiply((-1691519837), (0)), maxLength);


		}

		[AsyncStateMachine(typeof(<PlayStoryList>d__158))]
		public unsafe static ETTask<bool> PlayStoryList(this StoryComponent self, LogicStartArgs args, List<PlayStoryData> storyIdList)
		{
			<PlayStoryList>d__158 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.args = args;
			obj.storyIdList = storyIdList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryComponentSystem.<PlayStoryList>d__158*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void AddConversationRecord(this StoryComponent self, int conversationID, ConversationType conversationType, int choiceIndex = -1)
		{
						goto __obf_state_167_default;
			__obf_state_167_0:
				self.ConversationRecordLs.RemoveAt(0);
				goto IL_001a;
			__obf_state_167_default:
				if (self.ConversationRecordLs.Count >= ExprUtility.Add((-2060908889), (2060908989)))
				{
					goto __obf_state_167_0;
				}
				goto IL_001a;
			__obf_state_167_2:
				{
					self.ConversationRecordLs.Add(new ConversationData
					{
						ConversationId = conversationID,
						ConversationType = conversationType,
						ChoiceIndex = choiceIndex
					});
					return;
				}
			IL_001a:
				goto __obf_state_167_2;


		}

		public static void ClearConversationRecord(this StoryComponent self)
		{
			self.ConversationRecordLs.Clear();
		}

		public static List<ConversationData> GetAllConversationRecord(this StoryComponent self)
		{
			return self.ConversationRecordLs;
		}

		[EntitySystem]
		private static void Update(this StoryComponent self)
		{
			TriggerGroup triggerGroup = default;
			int num4 = default;
			Story story = default;
			int num3 = default;
			TriggerGraph triggerGraph2 = default;
			float num2 = default;
			int num5 = default;
						goto __obf_state_168_default;
			__obf_state_168_8:
				if (((TriggerGroup)(triggerGroup)).TriggerGraphs != null)
				{
					goto __obf_state_168_15;
				}
				goto IL_0259;
			__obf_state_168_11:
				if (num4 >= ((TriggerGroup)(triggerGroup)).TriggerGraphs.Count)
				{
					goto IL_0259;
				}
				goto __obf_state_168_10;
			__obf_state_168_14:
				if (((Story)(story)).TriggerGroups != null)
				{
					goto __obf_state_168_12;
				}
				goto IL_0135;
			__obf_state_168_default:
				if (self.StoryList != null)
				{
					goto __obf_state_168_13;
				}
				return;
			__obf_state_168_3:
				triggerGroup = ((Story)(story)).TriggerGroups[num3];
				if (triggerGroup != null)
				{
					goto __obf_state_168_8;
				}
				goto IL_0259;
			__obf_state_168_10:
				triggerGraph2 = ((TriggerGroup)(triggerGroup)).TriggerGraphs[num4];
				if (triggerGraph2 != null)
				{
					goto __obf_state_168_6;
				}
				goto IL_014d;
			__obf_state_168_12:
				num3 = 0;
				goto IL_024d;
			__obf_state_168_9:
				num3 = ExprUtility.Add((num3), (1));
				goto IL_024d;
			__obf_state_168_16:
				num2 = Time.deltaTime;
				num5 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0287;
			__obf_state_168_0:
				num4 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_01f3;
			__obf_state_168_1:
				if (num5 >= self.StoryList.Count)
				{
					return;
				}
				goto __obf_state_168_7;
			__obf_state_168_17:
				num5 = ExprUtility.Add((num5), (1));
				goto IL_0287;
			__obf_state_168_7:
				story = self.StoryList[num5];
				if (story != null)
				{
					goto __obf_state_168_14;
				}
				goto IL_0135;
			__obf_state_168_15:
				num4 = 0;
				goto IL_01f3;
			__obf_state_168_13:
				if (self.StoryList.Count == 0)
				{
					return;
				}
				goto __obf_state_168_16;
			__obf_state_168_6:
				if (((Graph)(triggerGraph2)).isRunning)
				{
					goto __obf_state_168_4;
				}
				goto IL_014d;
			__obf_state_168_2:
				if (num3 < ((Story)(story)).TriggerGroups.Count)
				{
					goto __obf_state_168_3;
				}
				goto IL_0135;
			__obf_state_168_4:
				{
					TriggerGraph triggerGraph = triggerGraph2;
					FP fP = (FP)(num2);
					TraceRt.ViewEnter((304841593));
					((Graph)(triggerGraph)).UpdateGraph((fP));
					TraceRt.ViewExit();
					goto IL_014d;
				}
			IL_0259:
				goto __obf_state_168_9;
			IL_01f3:
				goto __obf_state_168_11;
			IL_0287:
				goto __obf_state_168_1;
			IL_024d:
				goto __obf_state_168_2;
			IL_0135:
				goto __obf_state_168_17;
			IL_014d:
				goto __obf_state_168_0;


		}
	}
}
