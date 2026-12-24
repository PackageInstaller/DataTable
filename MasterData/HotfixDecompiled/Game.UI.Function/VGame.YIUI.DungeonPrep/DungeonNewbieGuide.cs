namespace VGame.YIUI.DungeonPrep
{
	public static class DungeonNewbieGuide
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static System.Action <>9__69_0;

			internal void <TryTriggerOnSummaryShown>b__69_0()
			{
				((ETTask)(DungeonNewbieGuide.TriggerSpaceNextFrame())).Coroutine();
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass76_0
		{
			public Func<bool> isFromDungeonPrep;

			internal void <TryTriggerOnAssistCardEnter>b__0()
			{
				((ETTask)(DungeonNewbieGuide.TriggerProtocolPickNextFrame((Func<bool>)(isFromDungeonPrep)))).Coroutine();
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass77_0
		{
			public Func<bool> isFromDungeonPrep;

			internal void <TryTriggerOnAssistCardOpened>b__0()
			{
				((ETTask)(DungeonNewbieGuide.TriggerProtocolPickNextFrame((Func<bool>)(isFromDungeonPrep)))).Coroutine();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TriggerProtocolPickNextFrame>d__78 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<bool> isFromDungeonPrep;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (isFromDungeonPrep())
							{
								num2 = 3;
								break;
							}
							goto end_IL_0029;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							DungeonNewbieGuide.TryTrigger((3003203), (System.Action)(null), (((byte)(0))) != 0);
							goto end_IL_0029;
						case 1:
							((ETTask)(eTTask)).GetResult();
							if (isFromDungeonPrep != null)
							{
								num2 = 4;
								break;
							}
							goto end_IL_0029;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b0;
						default:
							{
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									break;
								}
								goto IL_00b0;
							}
							IL_00b0:
							num2 = 1;
							break;
						}
						continue;
						end_IL_0029:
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
		private struct <TriggerSpaceNextFrame>d__70 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					ETTask eTTask = default;
					DungeonPrepPanel dungeonPrepPanel = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((ETTask)(eTTask)).GetResult();
							dungeonPrepPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<DungeonPrepPanel>();
							if (dungeonPrepPanel != null)
							{
								num2 = 5;
								continue;
							}
							goto end_IL_0030;
						case 1:
							DungeonNewbieGuide.TryTrigger((3003101), (System.Action)(null), (((byte)(0))) != 0);
							goto end_IL_0030;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							if (((DungeonPrepPanel)(dungeonPrepPanel)).IsShowingPrepareTab((Item_PrgTabBase.ETabSeq)(2)))
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0030;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						}
						num2 = 0;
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

		public const int GuideId_FirstEnter = 3003001;

		public const int GuideId_Space = 3003101;

		public const int GuideId_Grade = 3003102;

		public const int GuideId_ChallengeUnlock = 3003301;

		public const int GuideId_ChallengeLevel = 3003302;

		public const int GuideId_ProtocolSelect = 3003201;

		public const int GuideId_ProtocolFacePop = 3003202;

		public const int GuideId_ProtocolPick = 3003203;

		public const int GuideId_StoryFirst = 3004001;

		public const int GuideId_StoryFacePop = 3004002;

		public const int GuideId_GrandSlamFirst = 3005001;

		public const int GuideId_GrandSlamRecord = 3005002;

		public const int GuideId_ProtocolSkillNum = 3007003;

		public const int GuideId_NoEnergyFacePop = 3008001;

		public const int RequiredRoleCount = 3;

		public const int SwapTeamerSlotA = 1;

		public const int SwapTeamerSlotB = 2;

		public const string Key_SelectInstanceEnter = "SelectInstance_enterBtn_click";

		public const string Key_DungeonIntroStart = "DungeonIntro_startBtn_click";

		public const string Key_CreatTeamTop3 = "CharacterCreatTeam_top3Roles_selected";

		public const string Key_CreatTeamSwap = "CharacterCreatTeam_teamerSwap12";

		public const string Key_CreatTeamComplete = "CharacterCreatTeam_completeBtn_click";

		public const string Key_DungeonPrepConfirm = "DungeonPrep_confirmBtn_click";

		public const string Key_RecordSlotPrefix = "DungeonPrep_recordSlot";

		public const string Key_RecordSlotOpen = "DungeonPrep_recordSlot_open";

		public const string Key_MatchRecordConfirm = "MatchRecord_confirmBtn_click";

		public const string Key_DungeonSummaryGo = "DungeonSummary_goBtn_click";

		public const string Key_RefCardBagOpenSelect = "DungeonPrep_refCardBag_openSelect";

		public const string Key_RefCardBagCardPicked = "u_EventClick_ExpCard";

		public const string Key_SummaryChallengeTab = "DungeonSummary_challengeTab_click";

		public const string Key_PrepTabPrefix = "DungeonPrep_tab";

		public const string Key_MatchRecordPicked = "MatchRecord_item_picked";

		public const string Key_AutoMaxSwitchOn = "RaidChallenge_autoMaxSwitch_on";

		public const string Key_SummaryAssistTab = "DungeonSummary_assistTab_click";

		public const string Key_AssistPrepSlot = "AssistCard_prepSlot_click";

		public const string Key_AssistConfirm = "AssistCard_confirmBtn_click";

		public const string Key_GirlGroupToggle = "SelectInstance_girlGroupToggle_click";

		public const string Key_SelectInstanceGrandSlamEnter = "SelectInstance_grandSlamEnterBtn_click";

		public const int TabLockedTipsTextID = 300736;

		public const string Target_RefCardBag = "RefCardBag";

		public const string Target_ConfirmOnSpace = "ConfirmOnSpace";

		public const string Target_AutoMaxSwitchOff = "AutoMaxSwitchOff";

		public const string Target_RaidItemPrefix = "RaidItem#";

		public const string Target_RaidItemSelected = "RaidItemSelected";

		public const string Target_RecordSlotNext = "RecordSlotNext";

		public const string Target_RecordSlotPrefix = "RecordSlot#";

		public const string Target_PrepTabPrefix = "PrepTab#";

		public static bool IsFirstEnterRunning => GuideTriggerService.RunningGuideId == 3003001;

		public static bool IsSpaceGuideRunning => GuideTriggerService.RunningGuideId == 3003101;

		public static bool IsChallengeLevelRunning => GuideTriggerService.RunningGuideId == (3003302);

		public static bool IsRecordDetailBlocked
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return DungeonNewbieGuide.IsChallengeLevelRunning;
					case 2:
						return (byte)(1) != 0;
					}
					num = ((!DungeonNewbieGuide.IsFirstEnterRunning) ? 1 : 2);
				}
			}
		}

		public static bool IsProtocolPickRunning => GuideTriggerService.RunningGuideId == 3003203;

		private static bool GuideEnabled => Game.Base.Runtime.Config.RuntimeSettings.NewbieGuideEnable;

		public static bool IsProtocolPickGuidePending()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				default:
					num = (DungeonNewbieGuide.IsProtocolPickRunning ? 1 : 0);
					break;
				case 0:
					num = ((!DungeonNewbieGuide.GuideEnabled) ? 3 : 2);
					break;
				case 1:
					return (byte)(1) != 0;
				case 2:
					return (DungeonNewbieGuide.IsCompleted((3003203)) ? 1 : 0) == 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public static void FireComplete(string key)
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
			{
				Key = key
			}));
		}

		public static bool IsCompleted(int guideId)
		{
			return ((GuideTriggerScheduler)(GuideTriggerService.Scheduler)).IsGuideCompleted((guideId));
		}

		public static bool TryTrigger(int guideId, System.Action completeCallback = null, bool callOnFailure = false)
		{
						goto __obf_state_646_default;
			__obf_state_646_default:
				if (!GuideTriggerService.IsAnyGuideExecuting)
				{
					goto __obf_state_646_2;
				}
				goto IL_0034;
			__obf_state_646_3:
				return (byte)(0) != 0;
			__obf_state_646_2:
				if (DungeonNewbieGuide.IsCompleted((guideId)))
				{
					goto IL_0034;
				}
				goto __obf_state_646_1;
			__obf_state_646_1:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
					{
						Type = (EGuideTriggerType)(4),
						Args = GuideTriggerArgs.ForGuideNotify((guideId), (0)),
						CompleteCallback = completeCallback,
						ForceTrigger = callOnFailure
					};
					TraceRt.ViewEnter((ExprUtility.Add((875624936), (-463166329))));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_NewbieGuideTrigger));
					TraceRt.ViewExit();
					return (byte)(1) != 0;
				}
			IL_0034:
				goto __obf_state_646_3;


		}

		private static bool IsProtocolUnlocked()
		{
			int num = 1;
			FunctionUnlockComponent functionUnlockComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					functionUnlockComponent = (FunctionUnlockComponent)obj2;
					num = ((functionUnlockComponent == null) ? 4 : 0);
					continue;
				case 0:
					return ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(6));
				case 2:
					obj = ((Entity)(scene)).FunctionUnlockComp();
					goto IL_0084;
				case 3:
					obj = null;
					goto IL_0084;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_0084:
					obj2 = obj;
					num = 5;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 3;
				}
				else
				{
					scene = clientScene;
					num = 2;
				}
			}
		}

		private static bool IsSpaceUnlocked()
		{
			int num = 4;
			Scene scene = default;
			FunctionUnlockComponent functionUnlockComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					obj2 = ((Entity)(scene)).FunctionUnlockComp();
					goto IL_0084;
				case 1:
					return ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(7));
				case 5:
					obj2 = null;
					goto IL_0084;
				case 3:
					functionUnlockComponent = (FunctionUnlockComponent)obj;
					num = ((functionUnlockComponent != null) ? 1 : 2);
					continue;
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0084:
					obj = obj2;
					num = 3;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 5;
				}
				else
				{
					scene = clientScene;
					num = 0;
				}
			}
		}

		public static bool IsProtocolSkillUnlocked()
		{
			int num = 5;
			FunctionUnlockComponent functionUnlockComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					functionUnlockComponent = (FunctionUnlockComponent)obj2;
					num = ((functionUnlockComponent == null) ? 4 : 0);
					continue;
				case 1:
					obj = null;
					goto IL_0099;
				case 0:
					return ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(ExprUtility.Multiply((-875938825), (1760768908))));
				case 3:
					obj = ((Entity)(scene)).FunctionUnlockComp();
					goto IL_0099;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_0099:
					obj2 = obj;
					num = 2;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 1;
				}
				else
				{
					scene = clientScene;
					num = 3;
				}
			}
		}

		public static bool IsChallengeLevelUnlocked()
		{
			int num = 5;
			FunctionUnlockComponent functionUnlockComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					functionUnlockComponent = (FunctionUnlockComponent)obj2;
					num = ((functionUnlockComponent != null) ? 3 : 2);
					continue;
				case 3:
					return ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(ExprUtility.Add((-883016648), (883016679))));
				case 1:
					obj = null;
					goto IL_0099;
				case 4:
					obj = ((Entity)(scene)).FunctionUnlockComp();
					goto IL_0099;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_0099:
					obj2 = obj;
					num = 0;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 1;
				}
				else
				{
					scene = clientScene;
					num = 4;
				}
			}
		}

		public static bool IsFirstChapterCultivationScript(int scriptID)
		{
			int num = 0;
			cfg.Cultivation.CCultivationChapter current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				default:
					num = ((scriptID <= 0) ? 1 : 2);
					break;
				case 2:
				{
					cfg.Cultivation.CCultivationChapter cCultivationChapter = null;
					List<cfg.Cultivation.CCultivationChapter>.Enumerator enumerator = ((cfg.Cultivation.TbCultivationChapter)(((Tables)(CfgManager.tables)).TbCultivationChapter)).DataList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_009d:
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current == null)
									{
										break;
									}
									if (cCultivationChapter != null)
									{
										num = 1;
										continue;
									}
									goto IL_00aa;
								case 1:
									if (((cfg.Cultivation.CCultivationChapter)(current)).Order >= ((cfg.Cultivation.CCultivationChapter)(cCultivationChapter)).Order)
									{
										break;
									}
									goto IL_00aa;
								case 0:
									{
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_007c;
									}
									IL_00aa:
									cCultivationChapter = current;
									break;
								}
								goto IL_009d;
								continue;
								end_IL_007c:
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
					return ((cCultivationChapter == null) ? 1 : 0) switch
					{
						1 => (byte)(0) != 0, 
						_ => ((cfg.Cultivation.CCultivationChapter)(cCultivationChapter)).CultivationScriptID == scriptID, 
					};
				}
				}
			}
		}

		public static DungeonGuideFlow ResolveEnterGuideFlow(int scriptID, int firstChapterCultivationScriptID)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!DungeonNewbieGuide.IsCompleted((3003203)))
					{
						return new ProtocolGuideFlow();
					}
					break;
				case 4:
					if (scriptID != firstChapterCultivationScriptID)
					{
						goto IL_00de;
					}
					num = 3;
					continue;
				case 1:
					if (scriptID > 0)
					{
						num = 4;
						continue;
					}
					goto IL_00de;
				case 5:
					if (!DungeonNewbieGuide.IsCompleted((ExprUtility.Xor((-812788647), (-811595777)))))
					{
						return new ChallengeLevelGuideFlow();
					}
					goto IL_0069;
				case 3:
					if (DungeonNewbieGuide.IsCompleted((3003301)))
					{
						num = 5;
						continue;
					}
					goto IL_0069;
				case 0:
					if (DungeonNewbieGuide.IsCompleted((ExprUtility.Add((80909446), (-77906345)))))
					{
						num = 2;
						continue;
					}
					break;
				case 7:
					if (DungeonNewbieGuide.IsProtocolUnlocked())
					{
						num = 0;
						continue;
					}
					break;
				default:
					{
						if (DungeonNewbieGuide.GuideEnabled)
						{
							num = 1;
							continue;
						}
						goto IL_00de;
					}
					IL_0069:
					num = 7;
					continue;
					IL_00de:
					return null;
				}
				break;
			}
			return null;
		}

		public static void TryTriggerOnSummaryShown(int scriptID, bool isMatchCommission)
		{
			int num = 0;
			int num2 = default;
			System.Action action = default;
			while (true)
			{
				int num3;
				System.Action action2;
				switch (num)
				{
				case 3:
					if (!DungeonNewbieGuide.IsFirstChapterCultivationScript((scriptID)))
					{
						return;
					}
					num = 5;
					break;
				case 5:
					if (DungeonNewbieGuide.IsCompleted((3003302)))
					{
						return;
					}
					num = 7;
					break;
				case 6:
					if (DungeonNewbieGuide.IsChallengeLevelUnlocked())
					{
						num = 4;
						break;
					}
					return;
				case 1:
					num3 = num2;
					action2 = (<>c.<>9__69_0 = () =>
					{
						((ETTask)(DungeonNewbieGuide.TriggerSpaceNextFrame())).Coroutine();
					});
					goto IL_013c;
				case 7:
					if (!DungeonNewbieGuide.IsCompleted((3003301)))
					{
						return;
					}
					num = 6;
					break;
				case 8:
					num3 = 3003302;
					action2 = <>c.<>9__69_0;
					if (action2 == null)
					{
						action = action2;
						num2 = num3;
						num = 1;
						break;
					}
					goto IL_013c;
				case 4:
					if (!DungeonNewbieGuide.IsSpaceUnlocked())
					{
						return;
					}
					num = 8;
					break;
				default:
					if (!(((DungeonNewbieGuide.GuideEnabled ? 1 : 0) == 0) | isMatchCommission))
					{
						num = 3;
						break;
					}
					return;
				case 2:
					{
						DungeonNewbieGuide.TryTrigger((num2), (System.Action)(action), (((byte)(0))) != 0);
						return;
					}
					IL_013c:
					action = action2;
					num2 = num3;
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<TriggerSpaceNextFrame>d__70))]
		private unsafe static ETTask TriggerSpaceNextFrame()
		{
			<TriggerSpaceNextFrame>d__70 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void TryTriggerOnSpaceTabShown()
		{
						goto __obf_state_647_default;
			__obf_state_647_default:
				if (!DungeonNewbieGuide.IsCompleted((ExprUtility.Xor((-812788647), (-811595777)))))
				{
					return;
				}
				goto __obf_state_647_0;
			__obf_state_647_0:
				if (DungeonNewbieGuide.IsCompleted((ExprUtility.Add((80909446), (-77906345)))))
				{
					return;
				}
				goto __obf_state_647_2;
			__obf_state_647_2:
				DungeonNewbieGuide.TryTrigger((3003101), (System.Action)(null), (((byte)(0))) != 0);
				return;


		}

		public static bool TriggerStoryFirst(System.Action onFinished = null)
		{
			return DungeonNewbieGuide.TryTrigger((3004001), (System.Action)(onFinished), (((onFinished != null) ? ((byte)1) : ((byte)0))) != 0);
		}

		public static bool TriggerNoEnergyFacePop()
		{
			return DungeonNewbieGuide.TryTrigger((3008001), (System.Action)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		public static void TryTriggerOnRecordTabShown(bool isMatchCommission)
		{
						goto __obf_state_648_default;
			__obf_state_648_default:
				if (ExprUtility.Or((((DungeonNewbieGuide.GuideEnabled ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0), (isMatchCommission ? 1 : 0)) == 0)
				{
					goto __obf_state_648_2;
				}
				return;
			__obf_state_648_2:
				if (!DungeonNewbieGuide.IsCompleted((3005001)))
				{
					return;
				}
				goto __obf_state_648_1;
			__obf_state_648_1:
				DungeonNewbieGuide.TryTrigger((ExprUtility.Multiply((-1706393187), (1389678162))), (System.Action)(null), (((byte)(0))) != 0);
				return;


		}

		public static void TryTriggerOnPrepOpened(bool isStoryScript)
		{
			if (isStoryScript)
			{
				switch (0)
				{
				}
				DungeonNewbieGuide.TryTrigger((3004002), (System.Action)(null), (((byte)(0))) != 0);
			}
		}

		public static bool TryTriggerOnAssistCardEnter(Func<bool> isFromDungeonPrep)
		{
			<>c__DisplayClass76_0 obj = default;
						goto __obf_state_649_default;
			__obf_state_649_2:
				return (byte)(0) != 0;
			__obf_state_649_1:
				if (DungeonNewbieGuide.IsProtocolUnlocked())
				{
					goto __obf_state_649_0;
				}
				goto IL_003a;
			__obf_state_649_default:
				obj = new <>c__DisplayClass76_0();
				obj.isFromDungeonPrep = isFromDungeonPrep;
				if (!DungeonNewbieGuide.IsCompleted((3003202)))
				{
					goto __obf_state_649_1;
				}
				goto IL_003a;
			__obf_state_649_0:
				{
					return DungeonNewbieGuide.TryTrigger((3003202), (System.Action)(new System.Action(obj.<TryTriggerOnAssistCardEnter>b__0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				}
			IL_003a:
				goto __obf_state_649_2;


		}

		public static void TryTriggerOnAssistCardOpened(Func<bool> isFromDungeonPrep)
		{
			int num = 2;
			<>c__DisplayClass77_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					DungeonNewbieGuide.TryTrigger((3003202), (System.Action)(new System.Action(obj.<TryTriggerOnAssistCardOpened>b__0)), (((byte)(0))) != 0);
					return;
				case 5:
					if (obj.isFromDungeonPrep != null)
					{
						num = 3;
						break;
					}
					return;
				default:
					obj = new <>c__DisplayClass77_0();
					obj.isFromDungeonPrep = isFromDungeonPrep;
					num = (DungeonNewbieGuide.IsCompleted((3003202)) ? 5 : 4);
					break;
				case 1:
					DungeonNewbieGuide.TryTrigger((ExprUtility.Multiply((-983963139), (-1129343425))), (System.Action)(null), (((byte)(0))) != 0);
					return;
				case 3:
					if (obj.isFromDungeonPrep())
					{
						num = 1;
						break;
					}
					return;
				case 4:
					if (DungeonNewbieGuide.IsProtocolUnlocked())
					{
						num = 0;
						break;
					}
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<TriggerProtocolPickNextFrame>d__78))]
		private unsafe static ETTask TriggerProtocolPickNextFrame(Func<bool> isFromDungeonPrep)
		{
			<TriggerProtocolPickNextFrame>d__78 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.isFromDungeonPrep = isFromDungeonPrep;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
