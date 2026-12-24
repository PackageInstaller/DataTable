namespace VGame.Function
{
	public static class NewbieHelper
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<StoryFinishInfo> <>9__1_2;

			internal void <OnPlayStory>b__1_2(StoryFinishInfo finishInfo)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						((ETTask<bool>)(NewbieHelper.SavePrefaceStage((0x1C662E00 ^ 476456391)))).Coroutine();
						return;
					}
					if (finishInfo.StoryId == 2000103)
					{
						num = 1;
						continue;
					}
					return;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public ETTask backgroundPreloadTask;

			public List<CStoryLogicParam> storyCfgs;

			public List<int> backgroundPreloadIds;

			public int LogicID;

			public Scene scene;

			public System.Action firstStoryLoadFinish;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_1
		{
			public int playingIndex;

			public bool finishedNaturally;

			public <>c__DisplayClass1_0 CS$<>8__locals1;

			internal void <OnPlayStory>b__1()
			{
				int num = 1;
				System.Action action = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						action();
						goto case 0;
					case 0:
						num = 2;
						continue;
					case 2:
						StartBackgroundPreload((playingIndex));
						return;
					}
					System.Action action2 = CS$<>8__locals1.firstStoryLoadFinish;
					if (action2 == null)
					{
						action = action2;
						num = 0;
					}
					else
					{
						action = action2;
						num = 3;
					}
				}
			}

			internal void <OnPlayStory>b__3(LogicFinishInfo _)
			{
				finishedNaturally = (byte)(1) != 0;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterNewbieBattle>d__7 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0049;
						default:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = SceneUtil.FirstClientScene();
							TraceRt.ViewEnter((470447593));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0049;
						}
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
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
		private struct <EnterNewbieCultivation>d__8 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0124;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = SceneUtil.FirstClientScene();
							TraceRt.ViewEnter((472181985));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0124;
						}
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0124:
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
		private struct <NewbieEnterGame>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public System.Action firstStoryLoadFinish;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						2 => 32, 
						0 => 26, 
						3 => 0, 
						4 => 16, 
						1 => 33, 
						5 => 37, 
						_ => 18, 
					};
					ETTask eTTask = default;
					ENewbieStage eNewbieStage = default;
					ENewbieStoryLogic eNewbieStoryLogic = default;
					int num3 = default;
					System.Action action5 = default;
					System.Action action4 = default;
					System.Action action2 = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 32:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_066c;
						default:
							eNewbieStage = NewbieHelper.GetNewPlayerPrefaceStoryStage();
							NewbieHelper.GetNewPlayerPrefaceStoryLogic((ENewbieStage)((int)eNewbieStage), out *(ENewbieStoryLogic*)((UIntPtr)(&eNewbieStoryLogic)), out *(int*)((UIntPtr)(&num3)));
							num2 = ((eNewbieStoryLogic != ENewbieStoryLogic.None) ? 28 : 2);
							break;
						case 20:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 38:
						{
							System.Action action6 = firstStoryLoadFinish;
							if (action6 == null)
							{
								action5 = action6;
								num2 = 3;
							}
							else
							{
								action5 = action6;
								num2 = 15;
							}
							break;
						}
						case 26:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0102;
						case 15:
							action5();
							goto case 3;
						case 36:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 30:
							eTTask = ((ETTask)(NewbieHelper.OnPlayStory(((int)eNewbieStoryLogic), (num3), (System.Action)(firstStoryLoadFinish)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								break;
							}
							goto IL_04da;
						case 23:
							num2 = ((eNewbieStage == (ENewbieStage)3) ? 13 : 5);
							break;
						case 24:
							num2 = ((((SceneComponent)(SceneUtil.SceneComponent())).GetCurrentSceneType() == (ESceneType)3) ? 8 : 22);
							break;
						case 22:
							eTTask = ((ETTask)(SceneChangeHelper.GotoLobbyAsync((Scene)(SceneUtil.FirstClientScene()), (ESystemDomainType)(301), (string)(""), (Func<ETTask>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 20;
								break;
							}
							goto IL_0555;
						case 34:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							action4();
							goto case 9;
						case 12:
							num = (<>1__state = 5);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							eTTask = ((ETTask)(NewbieHelper.EnterNewbieBattle())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 36;
								break;
							}
							goto IL_0102;
						case 21:
							eTTask = ((ETTask)(SceneChangeHelper.GotoLobbyAsync((Scene)(SceneUtil.FirstClientScene()), (ESystemDomainType)(301), (string)(""), (Func<ETTask>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								break;
							}
							goto IL_075a;
						case 14:
						{
							((ETTask)(eTTask)).GetResult();
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = SceneUtil.FirstClientScene();
							Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
							{
								PanelName = "LoginPanel"
							};
							TraceRt.ViewEnter((294705330));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CloseUIPanel));
							TraceRt.ViewExit();
							int num4 = 0;
							TraceRt.ViewEnter((365952163));
							UIHelper.ShowVideoBg((((byte)num4)) != 0);
							TraceRt.ViewExit();
							goto end_IL_0030;
						}
						case 1:
							num2 = ((eNewbieStoryLogic == (ENewbieStoryLogic)ExprUtility.Xor((-1675778562), (-1677515893))) ? 38 : 30);
							break;
						case 11:
						{
							System.Action action3 = firstStoryLoadFinish;
							if (action3 == null)
							{
								action4 = action3;
								num2 = 9;
							}
							else
							{
								action4 = action3;
								num2 = 6;
							}
							break;
						}
						case 17:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0783;
						case 3:
							num2 = 4;
							break;
						case 39:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 4:
							((ETTask<bool>)(NewbieHelper.SavePrefaceStage((3019)))).Coroutine();
							eTTask = ((ETTask)(NewbieHelper.EnterNewbieCultivation())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 17;
								break;
							}
							goto IL_0783;
						case 25:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 33:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0555;
						case 35:
							action2();
							goto case 27;
						case 31:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 8:
							eTTask = ((ETTask)(NewbieHelper.StartUnlockCharacter())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 34;
								break;
							}
							goto IL_066c;
						case 9:
							num2 = 21;
							break;
						case 29:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 27:
							num2 = 23;
							break;
						case 28:
							if (eNewbieStoryLogic == (ENewbieStoryLogic)2000301)
							{
								num2 = 19;
								break;
							}
							goto IL_0684;
						case 5:
							if (eNewbieStage == (ENewbieStage)5)
							{
								num2 = 24;
								break;
							}
							goto end_IL_0030;
						case 2:
						{
							System.Action action = firstStoryLoadFinish;
							if (action == null)
							{
								action2 = action;
								num2 = 27;
							}
							else
							{
								action2 = action;
								num2 = 35;
							}
							break;
						}
						case 19:
							if (((SceneComponent)(SceneUtil.SceneComponent())).GetCurrentSceneType() != (ESceneType)3)
							{
								num2 = 11;
								break;
							}
							goto IL_0684;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_075a;
						case 37:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_04da;
							}
							IL_0684:
							num2 = 1;
							break;
							IL_066c:
							num2 = 14;
							break;
							IL_0783:
							num2 = 29;
							break;
							IL_04da:
							num2 = 25;
							break;
							IL_075a:
							num2 = 39;
							break;
							IL_0102:
							num2 = 31;
							break;
							IL_0555:
							num2 = 10;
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
		private struct <OnPlayStory>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int LogicID;

			public System.Action firstStoryLoadFinish;

			public int prefaceIndex;

			private <>c__DisplayClass1_0 <>8__1;

			private <>c__DisplayClass1_1 <>8__2;

			private StoryComponent <storyComponent>5__2;

			private bool <isFirstStory>5__3;

			private bool <interrupted>5__4;

			private int <i>5__5;

			private CStoryLogicParam <storyCfg>5__6;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					ETTask eTTask = default;
					System.Action action2 = default;
					EventSystem eventSystem2 = default;
					Scene scene2 = default;
					int num11 = default;
					int num10 = default;
					int num9 = default;
					int num8 = default;
					Action<StoryFinishInfo> onStoryFinish = default;
					List<PlayStoryData> storyList = default;
					int num2;
					switch (num)
					{
					case 1:
						num2 = 23;
						goto IL_0030;
					case 0:
						num2 = 17;
						goto IL_0030;
					case 2:
						num2 = 14;
						goto IL_0030;
					default:
						num2 = 21;
						goto IL_0030;
					case 3:
						{
							num2 = 5;
							break;
						}
						IL_0030:
						while (true)
						{
							EventSystem eventSystem;
							Scene scene;
							int num4;
							int num5;
							int num6;
							int num7;
							Action<StoryFinishInfo> action;
							switch (num2)
							{
							case 24:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 3:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 13:
								eTTask = ((ETTask)(<>8__1.backgroundPreloadTask)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 12;
									continue;
								}
								goto IL_011b;
							case 1:
								Log.Info((string)(ZString.Format((string)("[Newbie] 序章剧情未自然播完，中止后续剧情 LogicID:{0} StoryID:{1}"), (<>8__2.CS$<>8__locals1.LogicID), (((CStoryLogicParam)(<storyCfg>5__6)).StoryID))));
								<interrupted>5__4 = (byte)(1) != 0;
								goto IL_0738;
							case 19:
								((ETTask)(eTTask)).GetResult();
								<>8__2.CS$<>8__locals1.backgroundPreloadTask = null;
								goto IL_0673;
							case 27:
								((ETTask)(eTTask)).GetResult();
								num2 = (<>8__2.finishedNaturally ? 5 : 1);
								continue;
							case 2:
								eTTask = ((ETTask)(<>8__2.CS$<>8__locals1.backgroundPreloadTask)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_04e6;
							case 8:
								<>8__2 = new <>c__DisplayClass1_1();
								<>8__2.CS$<>8__locals1 = <>8__1;
								<storyCfg>5__6 = <>8__2.CS$<>8__locals1.storyCfgs[<i>5__5];
								if (<storyCfg>5__6 != null)
								{
									num2 = 25;
									continue;
								}
								goto IL_0498;
							case 22:
								((ETTask)(eTTask)).GetResult();
								<>8__1.backgroundPreloadTask = null;
								goto IL_04da;
							case 6:
								<>8__2.finishedNaturally = (byte)(0) != 0;
								<>8__2.playingIndex = <i>5__5;
								action2 = null;
								if (<isFirstStory>5__3)
								{
									num2 = 15;
									continue;
								}
								goto IL_01ac;
							case 9:
							{
								EventSystem eventSystem3 = eventSystem2;
								Scene scene3 = scene2;
								Evt_PlayStoryList evt_PlayStoryList = new Evt_PlayStoryList(new LogicStartArgs(num11, (ESystemType)num10, num9, num8, onStoryFinish, (LogicFinishInfo _) =>
								{
									<>8__2.finishedNaturally = (byte)(1) != 0;
								}, null, null, null, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, action2), storyList, null)
								{
									PlayMode = (EStoryPlayMode)(0)
								};
								TraceRt.ViewEnter((ExprUtility.Multiply((-997053413), (797607752))));
								ETTask eTTask2 = ((EventSystem)(eventSystem3)).PublishAsync((Scene)(scene3), (evt_PlayStoryList));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 24;
									continue;
								}
								goto IL_04f2;
							}
							case 18:
								if (<i>5__5 >= <>8__1.storyCfgs.Count)
								{
									goto IL_0738;
								}
								num2 = 8;
								continue;
							case 5:
								<>8__2 = null;
								<storyCfg>5__6 = null;
								goto IL_0498;
							case 20:
								eventSystem = eventSystem2;
								scene = scene2;
								num4 = num11;
								num5 = num10;
								num6 = num9;
								num7 = num8;
								action = (<>c.<>9__1_2 = (StoryFinishInfo finishInfo) =>
								{
																		goto __obf_state_124_default;
									__obf_state_124_1:
										((ETTask<bool>)(NewbieHelper.SavePrefaceStage((0x1C662E00 ^ 476456391)))).Coroutine();
										return;
									__obf_state_124_default:
										if (finishInfo.StoryId != 2000103)
										{
											return;
										}
										goto __obf_state_124_1;


								});
								goto IL_0802;
							case 25:
								if (((CStoryLogicParam)(<storyCfg>5__6)).StoryID > ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 11;
									continue;
								}
								goto IL_0498;
							case 14:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_011b;
							case 26:
								if (<interrupted>5__4)
								{
									num2 = 7;
									continue;
								}
								break;
							case 7:
								if (<>8__1.backgroundPreloadIds != null)
								{
									num2 = 4;
									continue;
								}
								break;
							default:
								<>8__1 = new <>c__DisplayClass1_0();
								<>8__1.LogicID = LogicID;
								<>8__1.firstStoryLoadFinish = firstStoryLoadFinish;
								<>8__1.scene = SceneUtil.FirstClientScene();
								<storyComponent>5__2 = ((Entity)(<>8__1.scene)).GetComponent<StoryComponent>();
								<>8__1.storyCfgs = ((StoryComponent)(<storyComponent>5__2)).GetStoryListFormLogicId((<>8__1.LogicID));
								<>8__1.backgroundPreloadTask = null;
								<>8__1.backgroundPreloadIds = null;
								<isFirstStory>5__3 = (byte)(1) != 0;
								<interrupted>5__4 = (byte)(0) != 0;
								<i>5__5 = prefaceIndex;
								goto IL_048c;
							case 23:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_04f2;
							case 12:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 11:
								if (<>8__2.CS$<>8__locals1.backgroundPreloadTask != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_0673;
							case 15:
								action2 = () =>
								{
									int num12 = 1;
									System.Action action4 = default;
									while (true)
									{
										switch (num12)
										{
										case 3:
											action4();
											goto case 0;
										default:
										{
											System.Action action3 = <>8__2.CS$<>8__locals1.firstStoryLoadFinish;
											if (action3 == null)
											{
												action4 = action3;
												num12 = 0;
											}
											else
											{
												action4 = action3;
												num12 = 3;
											}
											break;
										}
										case 0:
											num12 = 2;
											break;
										case 2:
											StartBackgroundPreload((<>8__2.playingIndex));
											return;
										}
									}
								};
								<isFirstStory>5__3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								goto IL_01ac;
							case 16:
								storyList = new List<PlayStoryData>
								{
									new PlayStoryData
									{
										StoryID = ((CStoryLogicParam)(<storyCfg>5__6)).StoryID,
										LogicID = <>8__2.CS$<>8__locals1.LogicID
									}
								};
								eventSystem = Singleton<EventSystem>.Instance;
								scene = <>8__2.CS$<>8__locals1.scene;
								num4 = <>8__2.CS$<>8__locals1.LogicID;
								num5 = 0;
								num6 = 0;
								num7 = 0;
								action = <>c.<>9__1_2;
								if (action == null)
								{
									onStoryFinish = action;
									num8 = num7;
									num9 = num6;
									num10 = num5;
									num11 = num4;
									scene2 = scene;
									eventSystem2 = eventSystem;
									num2 = 20;
									continue;
								}
								goto IL_0802;
							case 10:
								if (<>8__1.backgroundPreloadTask != null)
								{
									num2 = 13;
									continue;
								}
								goto IL_04da;
							case 17:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_04e6;
							case 0:
							{
								int num3 = <i>5__5;
								<i>5__5 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_048c;
							}
							case 4:
								{
									List<int>.Enumerator enumerator = <>8__1.backgroundPreloadIds.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0853:
											num2 = 0;
											while (true)
											{
												switch (num2)
												{
												case 0:
													if (!enumerator.MoveNext())
													{
														goto end_IL_0837;
													}
													num2 = 1;
													continue;
												}
												int current = enumerator.Current;
												((StoryComponent)(<storyComponent>5__2)).DisposePrepareStory((current));
												goto IL_0853;
												continue;
												end_IL_0837:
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
													goto IL_08ba;
												}
												break;
											case 1:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											}
											break;
											IL_08ba:
											num2 = 1;
										}
									}
									break;
								}
								IL_04e6:
								num2 = 19;
								continue;
								IL_048c:
								num2 = 18;
								continue;
								IL_011b:
								num2 = 22;
								continue;
								IL_0802:
								onStoryFinish = action;
								num8 = num7;
								num9 = num6;
								num10 = num5;
								num11 = num4;
								scene2 = scene;
								eventSystem2 = eventSystem;
								num2 = 9;
								continue;
								IL_0673:
								num2 = 6;
								continue;
								IL_04f2:
								num2 = 27;
								continue;
								IL_0738:
								num2 = 10;
								continue;
								IL_01ac:
								num2 = 16;
								continue;
								IL_04da:
								num2 = 26;
								continue;
								IL_0498:
								num2 = 0;
								continue;
							}
							break;
						}
						num2 = 3;
						break;
					}
					ENewbieStoryLogic eNewbieStoryLogic = default;
					ETTask<bool> eTTask3 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (eNewbieStoryLogic == (ENewbieStoryLogic)2000301)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_08da;
						case 0:
							((ETTask<bool>)(NewbieHelper.SavePrefaceStage((3018)))).Coroutine();
							goto end_IL_08da;
						case 1:
							num = (<>1__state = 3);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask3)), ref this);
							return;
						default:
							eNewbieStoryLogic = (ENewbieStoryLogic)<>8__1.LogicID;
							num2 = ((eNewbieStoryLogic == (ENewbieStoryLogic)(2000101)) ? 6 : 4);
							continue;
						case 2:
							((ETTask<bool>)(eTTask3)).GetResult();
							goto end_IL_08da;
						case 5:
							eTTask3 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 6:
							eTTask3 = ((ETTask<bool>)(NewbieHelper.SavePrefaceStage((3016)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask3)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							break;
						}
						num2 = 2;
						continue;
						end_IL_08da:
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
					<>8__1 = null;
					<storyComponent>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
				<storyComponent>5__2 = null;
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
		private struct <SavePrefaceStage>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int flag;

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
					int num2 = ((num == 0) ? 5 : 3);
					Scene scene = default;
					PlayerComponent playerComponent = default;
					ETTask<bool> eTTask = default;
					int num3 = default;
					while (true)
					{
						int num4;
						switch (num2)
						{
						case 4:
							Log.Info((string)(ZString.Format((string)("[Newbie] 账号未注册（bFromLogin=false），跳过序章进度上报 flag:{0}"), (this.flag))));
							flag = (byte)(0) != 0;
							break;
						default:
							scene = SceneUtil.FirstClientScene();
							playerComponent = ((Entity)(scene)).PlayerComp();
							if (playerComponent != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0214;
						case 0:
							eTTask = ((ETTask<bool>)(((NewbieGuideComponent)(((Entity)(scene)).NewbieGuideComp())).SetNewbieGuideStep((this.flag), (ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01f7;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f7;
						case 8:
							num4 = num3;
							((LocalStorageComponent)(((Entity)(SceneUtil.FirstClientScene())).LocalStorageComp())).SetIntGlobalPref((string)("[Newbie]_PrefaceProgress"), (0), (string)("Newbie"));
							goto IL_022e;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							if (((PlayerComponent)(playerComponent)).bFromLogin)
							{
								num2 = 0;
								continue;
							}
							goto IL_0214;
						case 7:
							num4 = (((ETTask<bool>)(eTTask)).GetResult() ? 1 : 0);
							if (num4 != 0)
							{
								num3 = num4;
								num2 = 8;
								continue;
							}
							goto IL_022e;
						case 2:
							{
								flag = (byte)num3 != 0;
								break;
							}
							IL_022e:
							num3 = num4;
							num2 = 2;
							continue;
							IL_0214:
							num2 = 4;
							continue;
							IL_01f7:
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
		private struct <StartUnlockCharacter>d__2 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					Scene scene2 = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d1;
						default:
						{
							scene2 = SceneUtil.FirstClientScene();
							CharacterComponent characterComponent = ((Entity)(scene2)).CharacterComp();
							num3 = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).MAXCHARACTERUNLOCKSFORBEGINNERS - ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacterCount();
							if (num3 > 0)
							{
								num2 = 3;
								continue;
							}
							break;
						}
						case 3:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = scene2;
							Evt_ShowUIPanel<bool, int> evt_ShowUIPanel = new Evt_ShowUIPanel<bool, int>
							{
								PanelName = "CharacterUnlockPanel",
								p1 = ((byte)(1) != 0),
								p2 = num3
							};
							TraceRt.ViewEnter((ExprUtility.Multiply((-1939993323), (872092655))));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00d1;
						}
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d1:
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

		[AsyncStateMachine(typeof(<NewbieEnterGame>d__0))]
		public unsafe static ETTask NewbieEnterGame(System.Action firstStoryLoadFinish = null)
		{
			<NewbieEnterGame>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.firstStoryLoadFinish = firstStoryLoadFinish;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NewbieHelper.<NewbieEnterGame>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnPlayStory>d__1))]
		public unsafe static ETTask OnPlayStory(int LogicID, int prefaceIndex = 0, System.Action firstStoryLoadFinish = null)
		{
			<OnPlayStory>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.LogicID = LogicID;
			obj.prefaceIndex = prefaceIndex;
			obj.firstStoryLoadFinish = firstStoryLoadFinish;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NewbieHelper.<OnPlayStory>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<StartUnlockCharacter>d__2))]
		public unsafe static ETTask StartUnlockCharacter()
		{
			<StartUnlockCharacter>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NewbieHelper.<StartUnlockCharacter>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static ENewbieStage GetNewPlayerPrefaceStoryStage()
		{
			int num = 7;
			NewbieGuideComponent newbieGuideComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((NewbieGuideComponent)(newbieGuideComponent)).GetNewbieGuideComplete((3018)))
					{
						return (ENewbieStage)5;
					}
					num = 3;
					break;
				case 3:
					num = ((!((NewbieGuideComponent)(newbieGuideComponent)).GetNewbieGuideComplete((3017))) ? 6 : 1);
					break;
				case 6:
					if (!((NewbieGuideComponent)(newbieGuideComponent)).GetNewbieGuideComplete((3016)))
					{
						num = 2;
						break;
					}
					return (ENewbieStage)3;
				case 2:
					if (((NewbieGuideComponent)(newbieGuideComponent)).GetNewbieGuideComplete((0x1C662E00 ^ 476456391)))
					{
						return (ENewbieStage)2;
					}
					num = 4;
					break;
				case 5:
					return (ENewbieStage)(10);
				default:
					newbieGuideComponent = ((Entity)(SceneUtil.FirstClientScene())).NewbieGuideComp();
					num = ((!((NewbieGuideComponent)(newbieGuideComponent)).GetNewbieGuideComplete((3019))) ? 0 : 5);
					break;
				case 1:
					return (ENewbieStage)ExprUtility.Add((2018297415), (-2018297411));
				case 4:
					return (ENewbieStage)(1);
				}
			}
		}

		public unsafe static void GetNewPlayerPrefaceStoryLogic(out ENewbieStoryLogic logic, out int startIndex)
		{
			NewbieHelper.GetNewPlayerPrefaceStoryLogic((ENewbieStage)((int)NewbieHelper.GetNewPlayerPrefaceStoryStage()), out logic, out startIndex);
		}

		public static void GetNewPlayerPrefaceStoryLogic(ENewbieStage part, out ENewbieStoryLogic logic, out int startIndex)
		{
			int num = 5;
			ref ENewbieStoryLogic reference3 = default;
			ref ENewbieStoryLogic reference = default;
			int num2 = default;
			while (true)
			{
				ref ENewbieStoryLogic reference2;
				int num3;
				switch (num)
				{
				case 7:
					logic = (ENewbieStoryLogic)(0);
					startIndex = 0;
					return;
				case 2:
				{
					CharacterComponent characterComponent = ((Entity)(SceneUtil.FirstClientScene())).CharacterComp();
					int num4 = ExprUtility.Subtract((((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).MAXCHARACTERUNLOCKSFORBEGINNERS), (((CharacterComponent)(characterComponent)).GetUnlockedIPCharacterCount()));
					if (num4 <= 0)
					{
						reference3 = ref logic;
						num = 6;
					}
					else
					{
						reference3 = ref logic;
						num = 4;
					}
					break;
				}
				case 6:
					reference2 = ref reference3;
					num3 = 2000501;
					goto IL_01c9;
				case 3:
					logic = (ENewbieStoryLogic)(2000101);
					startIndex = 2;
					return;
				case 4:
					reference2 = ref reference3;
					num3 = 0;
					goto IL_01c9;
				case 1:
					logic = (ENewbieStoryLogic)2000301;
					startIndex = ExprUtility.Multiply((-1691519837), (0));
					return;
				case 8:
					reference = (ENewbieStoryLogic)num2;
					startIndex = ExprUtility.Multiply((-1691519837), (0));
					return;
				default:
					num = (part - (1)) switch
					{
						ENewbieStage.BellCompleted => 7, 
						ENewbieStage.Bell => 9, 
						ENewbieStage.BattleCompleted => 2, 
						ENewbieStage.Battle => 1, 
						ENewbieStage.Zero => 3, 
						_ => 0, 
					};
					break;
				case 9:
					logic = (ENewbieStoryLogic)(2000101);
					startIndex = 3;
					return;
				case 0:
					{
						logic = (ENewbieStoryLogic)(0);
						startIndex = 0;
						return;
					}
					IL_01c9:
					num2 = num3;
					reference = ref reference2;
					num = 8;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<SavePrefaceStage>d__6))]
		public unsafe static ETTask<bool> SavePrefaceStage(int flag)
		{
			<SavePrefaceStage>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.flag = flag;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(NewbieHelper.<SavePrefaceStage>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterNewbieBattle>d__7))]
		public unsafe static ETTask EnterNewbieBattle()
		{
			<EnterNewbieBattle>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NewbieHelper.<EnterNewbieBattle>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterNewbieCultivation>d__8))]
		public unsafe static ETTask EnterNewbieCultivation()
		{
			<EnterNewbieCultivation>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NewbieHelper.<EnterNewbieCultivation>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool IsNewPlayer()
		{
			int num = 1;
			PlayerComponent playerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((PlayerComponent)(playerComponent)).IsNewPlayer();
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				playerComponent = ((Entity)(SceneUtil.FirstClientScene())).PlayerComp();
				num = ((playerComponent != null) ? 0 : 2);
			}
		}
	}
}
