namespace VGame.FunctionView.Biz.Story
{
	[Event(SceneType.Client)]
	public class PlayStoryReviewEvent : EventWithRes<Evt_PlayStoryReview>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public Evt_PlayStoryReview a;

			public IStoryDataProvider prevProvider;

			public bool providerInstalled;

			public bool slotsInstalled;

			public List<CharacterTeamSlot> prevSlots;

			internal bool <Run>b__0(BranchItem i)
			{
				return ((BranchItem)(i)).BranchID == a.StoryBranchId;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_1
		{
			public Action<StoryFinishInfo> userOnStoryFinish;

			public StoryComponent storyComp;

			public <>c__DisplayClass0_0 CS$<>8__locals1;

			internal void <Run>b__1(StoryFinishInfo finishInfo)
			{
				try
				{
					int num = 2;
					Action<StoryFinishInfo> action = default;
					while (true)
					{
						switch (num)
						{
						case 1:
							return;
						case 0:
							action(finishInfo);
							return;
						}
						Action<StoryFinishInfo> action2 = userOnStoryFinish;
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
					}
				}
				finally
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (storyComp != null)
							{
								num = 2;
								continue;
							}
							break;
						case 2:
							((StoryComponent)(storyComp)).CharacterSlots = (List<CharacterTeamSlot>)(CS$<>8__locals1.prevSlots);
							CS$<>8__locals1.slotsInstalled = (byte)(0) != 0;
							break;
						default:
							StoryComponentSystem.SetStoryDataProvider((IStoryDataProvider)(CS$<>8__locals1.prevProvider));
							CS$<>8__locals1.providerInstalled = (byte)(0) != 0;
							if (CS$<>8__locals1.slotsInstalled)
							{
								num = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_PlayStoryReview a;

			public Scene scene;

			private <>c__DisplayClass0_1 <>8__1;

			private <>c__DisplayClass0_0 <>8__2;

			private bool <reviewScopeEntered>5__2;

			private Scene <clientScene>5__3;

			private BranchItem <branchItem>5__4;

			private int <additionStoryId>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							<>8__2 = new <>c__DisplayClass0_0();
							<>8__2.a = a;
							<>8__2.prevProvider = null;
							<>8__2.providerInstalled = (byte)(0) != 0;
							<>8__2.prevSlots = null;
							<>8__2.slotsInstalled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							<reviewScopeEntered>5__2 = (byte)(0) != 0;
							break;
						default:
							if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_0048;
							}
							break;
						}
						break;
						IL_0048:
						num2 = 1;
					}
					try
					{
						num2 = ((num != 0) ? 2 : 42);
						List<int> list6 = default;
						List<int> list5 = default;
						List<int> list2 = default;
						ref <Run>d__0 reference9 = default;
						int? num5 = default;
						ETTask eTTask = default;
						ref <Run>d__0 reference2 = default;
						CBasic cBasic2 = default;
						<>c__DisplayClass0_1 obj19 = default;
						object storyComp3 = default;
						<>c__DisplayClass0_1 obj5 = default;
						Scene scene7 = default;
						bool? flag2 = default;
						bool valueOrDefault = default;
						TBBasic tBBasic3 = default;
						ref <Run>d__0 reference6 = default;
						<>c__DisplayClass0_1 obj2 = default;
						TBBranch tBBranch2 = default;
						ref <Run>d__0 reference7 = default;
						CBranch cBranch = default;
						List<BranchItem> list3 = default;
						ref <Run>d__0 reference4 = default;
						CBasic cBasic4 = default;
						<>c__DisplayClass0_1 obj15 = default;
						Scene scene5 = default;
						ref <Run>d__0 reference10 = default;
						object obj20 = default;
						TBBasic tBBasic = default;
						Scene scene2 = default;
						List<int> readNodeList = default;
						object mustPassList = default;
						<>c__DisplayClass0_1 obj13 = default;
						object storyComp2 = default;
						object obj10 = default;
						<>c__DisplayClass0_1 obj7 = default;
						object storyComp = default;
						while (true)
						{
							bool? flag;
							List<int> list;
							object obj3;
							ref <Run>d__0 reference;
							int? num3;
							<>c__DisplayClass0_1 obj4;
							object obj6;
							List<int> list4;
							<>c__DisplayClass0_1 obj11;
							object obj12;
							object obj9;
							ref <Run>d__0 reference3;
							object obj8;
							<>c__DisplayClass0_1 obj16;
							object obj17;
							switch (num2)
							{
							case 11:
							{
								list6 = list5;
								List<int> list7 = list6;
								if (<branchItem>5__4 == null)
								{
									list2 = list7;
									num2 = 46;
								}
								else
								{
									list2 = list7;
									num2 = 25;
								}
								continue;
							}
							case 27:
							{
								ref <Run>d__0 reference8 = ref reference9;
								int? num4 = num5;
								reference8.<additionStoryId>5__5 = num4.GetValueOrDefault();
								if (<additionStoryId>5__5 > 0)
								{
									num2 = 48;
									continue;
								}
								goto IL_053a;
							}
							case 38:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 21:
								flag = null;
								goto IL_0ebb;
							case 25:
								list = list2;
								obj3 = ((BranchItem)(<branchItem>5__4)).NodeID;
								goto IL_0f01;
							case 36:
								reference = ref reference2;
								num3 = ((CBasic)(cBasic2)).AdditionStoryId;
								goto IL_0e43;
							case 26:
								obj19.storyComp = (StoryComponent)storyComp3;
								if (<>8__1.storyComp != null)
								{
									num2 = 17;
									continue;
								}
								goto IL_0a06;
							case 0:
								obj4 = obj5;
								obj6 = ((Entity)(scene7)).GetComponent<StoryComponent>();
								goto IL_0f31;
							case 45:
							{
								bool? flag3 = flag2;
								valueOrDefault = flag3 == true;
								list4 = <>8__1.CS$<>8__locals1.a.ReadNodeList;
								if (list4 == null)
								{
									list5 = list4;
									num2 = 18;
									continue;
								}
								goto IL_0ed7;
							}
							case 32:
							{
								TBBasic tBBasic2 = ((Tables)(CfgManager.tables)).TBBasic;
								if (tBBasic2 == null)
								{
									tBBasic3 = tBBasic2;
									num2 = 34;
								}
								else
								{
									tBBasic3 = tBBasic2;
									num2 = 19;
								}
								continue;
							}
							case 20:
								reference = ref reference6;
								num3 = null;
								goto IL_0e43;
							case 7:
								obj11 = obj2;
								obj12 = null;
								goto IL_0d7d;
							case 12:
								obj9 = null;
								goto IL_0da9;
							case 28:
							{
								((StoryComponent)(<>8__1.storyComp)).EnterStoryReviewScope();
								<reviewScopeEntered>5__2 = (byte)(1) != 0;
								TBBranch tBBranch = ((Tables)(CfgManager.tables)).TBBranch;
								if (tBBranch == null)
								{
									tBBranch2 = tBBranch;
									num2 = 12;
								}
								else
								{
									tBBranch2 = tBBranch;
									num2 = 40;
								}
								continue;
							}
							default:
								num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 49 : 41);
								continue;
							case 39:
								Log.Info((string)(ZString.Format((string)("[StoryReview] 未找到回顾分支配置，按无必经节点限制回顾 storyId:{0} branchId:{1}"), (<>8__1.CS$<>8__locals1.a.StoryId), (<>8__1.CS$<>8__locals1.a.StoryBranchId))));
								goto IL_0c65;
							case 42:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0cbf;
							case 9:
							{
								ref <Run>d__0 reference11 = ref reference7;
								List<BranchItem> list8 = ((CBranch)(cBranch)).BranchItemList;
								if (list8 == null)
								{
									list3 = list8;
									reference4 = ref reference11;
									num2 = 13;
								}
								else
								{
									list3 = list8;
									reference4 = ref reference11;
									num2 = 22;
								}
								continue;
							}
							case 17:
								((StoryComponent)(<>8__1.storyComp)).StopStory((<additionStoryId>5__5));
								Log.Info((string)(ZString.Format((string)("[StoryReview] 主剧情播完，主动结束背景剧情 additionStoryId:{0}"), (<additionStoryId>5__5))));
								goto IL_0a06;
							case 8:
								Log.Error((string)("[StoryReview] 背景剧情播放后 StoryComponent 已失效，中止回顾正片"));
								StoryComponentSystem.SetStoryDataProvider((IStoryDataProvider)(<>8__1.CS$<>8__locals1.prevProvider));
								<>8__1.CS$<>8__locals1.providerInstalled = (byte)(0) != 0;
								<>8__1.CS$<>8__locals1.slotsInstalled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							case 31:
								reference3 = ref reference7;
								obj8 = null;
								goto IL_0df3;
							case 49:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0c1c;
							case 33:
								flag = ((CBasic)(cBasic4)).UnCheckNodeReaded;
								goto IL_0ebb;
							case 13:
								reference3 = ref reference4;
								obj8 = null;
								goto IL_0df3;
							case 46:
								list = list2;
								obj3 = null;
								goto IL_0f01;
							case 40:
								obj9 = ((TBBranch)(tBBranch2)).GetOrDefault((<>8__1.CS$<>8__locals1.a.StoryId));
								goto IL_0da9;
							case 37:
								obj16 = obj15;
								obj17 = ((Entity)(scene5)).GetComponent<StoryComponent>();
								goto IL_0e73;
							case 15:
								reference10.<branchItem>5__4 = (BranchItem)obj20;
								if (<branchItem>5__4 == null)
								{
									num2 = 39;
									continue;
								}
								goto IL_0c65;
							case 47:
							{
								<>8__1.CS$<>8__locals1.prevProvider = StoryComponentSystem.GetStoryDataProvider();
								StoryComponentSystem.SetStoryDataProvider((IStoryDataProvider)(new ReviewStoryDataProvider(<>8__1.CS$<>8__locals1.a.StoryId)));
								<>8__1.CS$<>8__locals1.providerInstalled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								<>8__1.CS$<>8__locals1.prevSlots = ((StoryComponent)(<>8__1.storyComp)).CharacterSlots;
								((StoryComponent)(<>8__1.storyComp)).CharacterSlots = (List<CharacterTeamSlot>)(PlayStoryReviewEvent.BuildReviewCharacterSlots((<>8__1.CS$<>8__locals1.a.StoryId)));
								<>8__1.CS$<>8__locals1.slotsInstalled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								TBBasic tBBasic4 = ((Tables)(CfgManager.tables)).TBBasic;
								if (tBBasic4 == null)
								{
									tBBasic = tBBasic4;
									reference6 = ref this;
									num2 = 20;
								}
								else
								{
									tBBasic = tBBasic4;
									reference6 = ref this;
									num2 = 44;
								}
								continue;
							}
							case 23:
								obj11 = obj2;
								obj12 = ((Entity)(scene2)).GetComponent<StoryComponent>();
								goto IL_0d7d;
							case 19:
							{
								CBasic cBasic3 = ((TBBasic)(tBBasic3)).GetOrDefault((<>8__1.CS$<>8__locals1.a.StoryId));
								if (cBasic3 == null)
								{
									cBasic4 = cBasic3;
									num2 = 21;
								}
								else
								{
									cBasic4 = cBasic3;
									num2 = 33;
								}
								continue;
							}
							case 29:
							{
								StoryReviewSession reviewSession = new StoryReviewSession(readNodeList, (IReadOnlyList<int>)mustPassList, (byte)(0) != 0, valueOrDefault);
								Log.Info((string)(ZString.Format((string)("[StoryReview] 开始回顾 storyId:{0} branchId:{1} unCheckNodeReaded:{2} nodeList:{3}"), (<>8__1.CS$<>8__locals1.a.StoryId), (<>8__1.CS$<>8__locals1.a.StoryBranchId), ((valueOrDefault ? ((byte)1) : ((byte)0))) != 0, (string)(ZString.Join((char)(((ushort)ExprUtility.Xor((-1719841873), (-1719841917)))), (List<int>)(list6))))));
								LogicStartArgs logicArgs2 = <>8__1.CS$<>8__locals1.a.LogicArgs;
								logicArgs2.ReviewSession = reviewSession;
								<>8__1.userOnStoryFinish = logicArgs2.OnStoryFinish;
								logicArgs2.OnStoryFinish = (StoryFinishInfo finishInfo) =>
								{
									try
									{
										int num6 = 2;
										Action<StoryFinishInfo> action = default;
										while (true)
										{
											switch (num6)
											{
											case 1:
												return;
											default:
											{
												Action<StoryFinishInfo> action2 = <>8__1.userOnStoryFinish;
												if (action2 == null)
												{
													action = action2;
													num6 = 1;
												}
												else
												{
													action = action2;
													num6 = 0;
												}
												break;
											}
											case 0:
												action(finishInfo);
												return;
											}
										}
									}
									finally
									{
										int num6 = 1;
										while (true)
										{
											switch (num6)
											{
											case 0:
												if (<>8__1.storyComp != null)
												{
													num6 = 2;
													continue;
												}
												break;
											case 2:
												((StoryComponent)(<>8__1.storyComp)).CharacterSlots = (List<CharacterTeamSlot>)(<>8__1.CS$<>8__locals1.prevSlots);
												<>8__1.CS$<>8__locals1.slotsInstalled = (byte)(0) != 0;
												break;
											default:
												StoryComponentSystem.SetStoryDataProvider((IStoryDataProvider)(<>8__1.CS$<>8__locals1.prevProvider));
												<>8__1.CS$<>8__locals1.providerInstalled = (byte)(0) != 0;
												if (<>8__1.CS$<>8__locals1.slotsInstalled)
												{
													num6 = 0;
													continue;
												}
												break;
											}
											break;
										}
									}
								};
								List<PlayStoryData> storyList2 = new List<PlayStoryData>
								{
									new PlayStoryData
									{
										StoryID = <>8__1.CS$<>8__locals1.a.StoryId,
										LogicID = logicArgs2.LogicID,
										SkipTwo = ((byte)(0) != 0)
									}
								};
								ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
								Scene scene8 = <clientScene>5__3;
								Evt_PlayStoryList evt_PlayStoryList2 = new Evt_PlayStoryList(logicArgs2, storyList2, <>8__1.CS$<>8__locals1.a.PreloadCharacterIds)
								{
									PlayMode = (EStoryPlayMode)ExprUtility.Multiply((-1691519837), (0)),
									DisposeMode = (EStoryDisposeMode)2,
									LoadingPanelName = <>8__1.CS$<>8__locals1.a.LoadingPanelName,
									LoadingParams = <>8__1.CS$<>8__locals1.a.LoadingParams,
									LoadingShowedCallback = <>8__1.CS$<>8__locals1.a.LoadingShowedCallback,
									PrepareTask = <>8__1.CS$<>8__locals1.a.PrepareTask
								};
								TraceRt.ViewEnter((141346717));
								ETTask eTTask3 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(scene8), (evt_PlayStoryList2));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask3)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 38;
									continue;
								}
								goto IL_0c1c;
							}
							case 5:
							{
								<>c__DisplayClass0_1 obj18 = <>8__1;
								Scene scene6 = <clientScene>5__3;
								if (scene6 == null)
								{
									scene7 = scene6;
									obj5 = obj18;
									num2 = 43;
								}
								else
								{
									scene7 = scene6;
									obj5 = obj18;
									num2 = 0;
								}
								continue;
							}
							case 6:
								obj13.storyComp = (StoryComponent)storyComp2;
								num2 = ((<>8__1.storyComp == null) ? 35 : 28);
								continue;
							case 16:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 35:
								Log.Error((string)("[StoryReview] 未找到 StoryComponent，无法回顾播放"));
								break;
							case 18:
								list4 = new List<int>();
								goto IL_0ed7;
							case 34:
								flag = null;
								goto IL_0ebb;
							case 3:
								obj16 = obj15;
								obj17 = null;
								goto IL_0e73;
							case 1:
							{
								((ETTask)(eTTask)).GetResult();
								<>c__DisplayClass0_1 obj14 = <>8__1;
								Scene scene4 = <clientScene>5__3;
								if (scene4 == null)
								{
									scene5 = scene4;
									obj15 = obj14;
									num2 = 3;
								}
								else
								{
									scene5 = scene4;
									obj15 = obj14;
									num2 = 37;
								}
								continue;
							}
							case 48:
							{
								LogicStartArgs logicArgs = new LogicStartArgs(<additionStoryId>5__5, (ESystemType)(0), 0, ExprUtility.Multiply((-1691519837), (0)), null, null, null, null, null, (byte)(0) != 0)
								{
									ReviewSession = new StoryReviewSession(null, null, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, (byte)(0) != 0),
									FirstStoryLoadFinish = <>8__1.CS$<>8__locals1.a.LogicArgs.FirstStoryLoadFinish
								};
								List<PlayStoryData> storyList = new List<PlayStoryData>
								{
									new PlayStoryData
									{
										StoryID = <additionStoryId>5__5,
										LogicID = <additionStoryId>5__5,
										SkipTwo = ((byte)(0) != 0)
									}
								};
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene scene3 = <clientScene>5__3;
								Evt_PlayStoryList evt_PlayStoryList = new Evt_PlayStoryList(logicArgs, storyList, <>8__1.CS$<>8__locals1.a.PreloadCharacterIds)
								{
									PlayMode = (EStoryPlayMode)(1),
									DisposeMode = (EStoryDisposeMode)2,
									LoadingPanelName = <>8__1.CS$<>8__locals1.a.LoadingPanelName,
									LoadingParams = <>8__1.CS$<>8__locals1.a.LoadingParams,
									LoadingShowedCallback = <>8__1.CS$<>8__locals1.a.LoadingShowedCallback,
									PrepareTask = <>8__1.CS$<>8__locals1.a.PrepareTask
								};
								TraceRt.ViewEnter((428783923 ^ 0x14F5ACC3));
								ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene3), (evt_PlayStoryList));
								TraceRt.ViewExit();
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 16;
									continue;
								}
								goto IL_0cbf;
							}
							case 10:
								cBranch = (CBranch)obj10;
								if (cBranch == null)
								{
									reference7 = ref this;
									num2 = 31;
								}
								else
								{
									reference7 = ref this;
									num2 = 9;
								}
								continue;
							case 44:
							{
								ref <Run>d__0 reference5 = ref reference6;
								CBasic cBasic = ((TBBasic)(tBBasic)).GetOrDefault((<>8__1.CS$<>8__locals1.a.StoryId));
								if (cBasic == null)
								{
									cBasic2 = cBasic;
									reference2 = ref reference5;
									num2 = 30;
								}
								else
								{
									cBasic2 = cBasic;
									reference2 = ref reference5;
									num2 = 36;
								}
								continue;
							}
							case 22:
								reference3 = ref reference4;
								obj8 = list3.Find((BranchItem i) => ((BranchItem)(i)).BranchID == <>8__1.CS$<>8__locals1.a.StoryBranchId);
								goto IL_0df3;
							case 24:
								obj7.storyComp = (StoryComponent)storyComp;
								if (<>8__1.storyComp == null)
								{
									num2 = 8;
									continue;
								}
								goto IL_053a;
							case 30:
								reference = ref reference2;
								num3 = null;
								goto IL_0e43;
							case 43:
								obj4 = obj5;
								obj6 = null;
								goto IL_0f31;
							case 4:
								((ETTask)(eTTask)).GetResult();
								if (<additionStoryId>5__5 > ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 5;
									continue;
								}
								goto IL_0a06;
							case 41:
							{
								<>8__1 = new <>c__DisplayClass0_1();
								<>8__1.CS$<>8__locals1 = <>8__2;
								<clientScene>5__3 = ((Entity)(this.scene)).ClientScene();
								<>c__DisplayClass0_1 obj = <>8__1;
								Scene scene = <clientScene>5__3;
								if (scene == null)
								{
									scene2 = scene;
									obj2 = obj;
									num2 = 7;
								}
								else
								{
									scene2 = scene;
									obj2 = obj;
									num2 = 23;
								}
								continue;
							}
							case 14:
								{
									<>8__1 = null;
									<clientScene>5__3 = null;
									<branchItem>5__4 = null;
									break;
								}
								IL_0f01:
								mustPassList = obj3;
								readNodeList = list;
								num2 = 29;
								continue;
								IL_0ebb:
								flag2 = flag;
								num2 = 45;
								continue;
								IL_0da9:
								obj10 = obj9;
								num2 = 10;
								continue;
								IL_0d7d:
								storyComp2 = obj12;
								obj13 = obj11;
								num2 = 6;
								continue;
								IL_0ed7:
								list5 = list4;
								num2 = 11;
								continue;
								IL_0f31:
								storyComp3 = obj6;
								obj19 = obj4;
								num2 = 26;
								continue;
								IL_053a:
								num2 = 32;
								continue;
								IL_0a06:
								num2 = 14;
								continue;
								IL_0e73:
								storyComp = obj17;
								obj7 = obj16;
								num2 = 24;
								continue;
								IL_0c1c:
								num2 = 4;
								continue;
								IL_0df3:
								obj20 = obj8;
								reference10 = ref reference3;
								num2 = 15;
								continue;
								IL_0e43:
								num5 = num3;
								reference9 = ref reference;
								num2 = 27;
								continue;
								IL_0cbf:
								num2 = 1;
								continue;
								IL_0c65:
								num2 = 47;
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
							Log.Error((Exception)(ex));
							break;
						}
					}
					finally
					{
						num2 = 6;
						Scene scene10 = default;
						StoryComponent storyComponent = default;
						object obj24 = default;
						Scene scene11 = default;
						object obj21 = default;
						while (true)
						{
							object obj22;
							object obj23;
							switch (num2)
							{
							case 3:
							{
								Scene scene9 = ((Entity)(this.scene)).ClientScene();
								if (scene9 == null)
								{
									scene10 = scene9;
									num2 = 13;
								}
								else
								{
									scene10 = scene9;
									num2 = 5;
								}
								continue;
							}
							case 0:
								StoryComponentSystem.SetStoryDataProvider((IStoryDataProvider)(<>8__2.prevProvider));
								goto IL_10ff;
							case 8:
								((StoryComponent)(storyComponent)).CharacterSlots = (List<CharacterTeamSlot>)(<>8__2.prevSlots);
								goto end_IL_0f93;
							case 2:
								((StoryComponent)(obj24)).ExitStoryReviewScope();
								goto IL_100d;
							case 11:
								if (<>8__2.providerInstalled)
								{
									num2 = 0;
									continue;
								}
								goto IL_10ff;
							case 9:
							{
								Scene scene12 = ((Entity)(this.scene)).ClientScene();
								if (scene12 == null)
								{
									scene11 = scene12;
									num2 = 7;
								}
								else
								{
									scene11 = scene12;
									num2 = 12;
								}
								continue;
							}
							case 12:
								obj22 = ((Entity)(scene11)).GetComponent<StoryComponent>();
								break;
							case 13:
								obj23 = null;
								goto IL_1149;
							case 4:
								if (<>8__2.slotsInstalled)
								{
									num2 = 9;
									continue;
								}
								goto end_IL_0f93;
							default:
								if (num < 0)
								{
									num2 = 10;
									continue;
								}
								goto end_IL_0f93;
							case 10:
								if (<reviewScopeEntered>5__2)
								{
									num2 = 3;
									continue;
								}
								goto IL_100d;
							case 5:
								obj23 = ((Entity)(scene10)).GetComponent<StoryComponent>();
								goto IL_1149;
							case 7:
								obj22 = null;
								break;
							case 1:
								{
									storyComponent = (StoryComponent)obj21;
									if (storyComponent != null)
									{
										num2 = 8;
										continue;
									}
									goto end_IL_0f93;
								}
								IL_100d:
								num2 = 11;
								continue;
								IL_1149:
								obj24 = obj23;
								num2 = 2;
								continue;
								IL_10ff:
								num2 = 4;
								continue;
							}
							obj21 = obj22;
							num2 = 1;
							continue;
							end_IL_0f93:
							break;
						}
					}
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					<>8__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__2 = null;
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, Evt_PlayStoryReview a)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.a = a;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayStoryReviewEvent.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static List<CharacterTeamSlot> BuildReviewCharacterSlots(int storyId)
		{
			int num = 1;
			List<CharacterTeamSlot> list2 = default;
			TBBasic tBBasic = default;
			CBasic cBasic = default;
			List<IPCharacterEnum> list = default;
			object obj2 = default;
			int num2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = null;
					goto IL_01e9;
				case 5:
					Log.Info((string)(ZString.Format((string)("[StoryReview] 回顾演员表为空（TBBasic.IpIds），storyId:{0}"), (storyId))));
					return list2;
				case 8:
				{
					CBasic cBasic2 = ((TBBasic)(tBBasic)).GetOrDefault((storyId));
					if (cBasic2 == null)
					{
						cBasic = cBasic2;
						num = 7;
					}
					else
					{
						cBasic = cBasic2;
						num = 2;
					}
					break;
				}
				case 4:
					list = (List<IPCharacterEnum>)obj2;
					if (list != null)
					{
						num = 3;
						break;
					}
					goto IL_00b1;
				case 7:
					obj = null;
					goto IL_01e9;
				default:
				{
					list2 = new List<CharacterTeamSlot>();
					TBBasic tBBasic2 = ((Tables)(CfgManager.tables)).TBBasic;
					if (tBBasic2 == null)
					{
						tBBasic = tBBasic2;
						num = 0;
					}
					else
					{
						tBBasic = tBBasic2;
						num = 8;
					}
					break;
				}
				case 10:
					if (num2 < list.Count)
					{
						num = 6;
						break;
					}
					return list2;
				case 6:
				{
					IPCharacterEnum iPCharacterEnum = list[num2];
					int num3 = PlayStoryReviewEvent.GetStoryCharacterIdByIp((IPCharacterEnum)((int)iPCharacterEnum));
					VGame.Model.StoryCharacterData data = new VGame.Model.StoryCharacterData
					{
						CharacterID = num3,
						Position = num2,
						CharacterEnum = iPCharacterEnum
					};
					list2.Add(new CharacterTeamSlot(num3, data));
					Log.Info((string)(ZString.Format((string)("[StoryReview] 回顾演员槽位[{0}] ip:{1} characterId:{2}"), (num2), (IPCharacterEnum)((int)iPCharacterEnum), (num3))));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0085;
				}
				case 9:
					num2 = 0;
					goto IL_0085;
				case 3:
					if (list.Count != 0)
					{
						num = 9;
						break;
					}
					goto IL_00b1;
				case 2:
					{
						obj = ((CBasic)(cBasic)).IpIds;
						goto IL_01e9;
					}
					IL_0085:
					num = 10;
					break;
					IL_00b1:
					num = 5;
					break;
					IL_01e9:
					obj2 = obj;
					num = 4;
					break;
				}
			}
		}

		private static int GetStoryCharacterIdByIp(IPCharacterEnum ip)
		{
			if (ip != IPCharacterEnum.None)
			{
				switch (0)
				{
				default:
				{
					List<CCharacter>.Enumerator enumerator = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCCharacters().GetEnumerator();
					try
					{
						CCharacter current = default;
						while (true)
						{
							IL_006b:
							int num = 3;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0053;
									}
									num = 0;
									continue;
								case 2:
									if (((CCharacter)(current)).AvatarType == AvatarType.AVA_STORY)
									{
										num = 1;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (((CCharacter)(current)).IpId == ip)
									{
										num = 2;
										continue;
									}
									break;
								case 1:
									return ((CUnit)(current)).Id;
								}
								goto IL_006b;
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
					return -1;
				}
				}
			}
			return -1;
		}
	}
}
