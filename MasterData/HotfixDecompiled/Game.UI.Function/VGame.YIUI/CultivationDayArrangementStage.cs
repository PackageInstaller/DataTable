namespace VGame.YIUI
{
	[CultivationStageBinding(cfg.Cultivation.EScheduleStageType.DayArrangement)]
	public class CultivationDayArrangementStage : CultivationScheduleStage
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CultivationCharacterData, bool> <>9__15_0;

			public static Func<CultivationCharacterStatusData, bool> <>9__15_3;

			public static Func<CultivationCharacterStatusData, bool> <>9__15_4;

			internal bool <RegisterCharacterLeaderStatus>b__15_0(CultivationCharacterData character)
			{
				return character.IsLeader;
			}

			internal bool <RegisterCharacterLeaderStatus>b__15_3(CultivationCharacterStatusData x)
			{
				return x.ID == 200027;
			}

			internal bool <RegisterCharacterLeaderStatus>b__15_4(CultivationCharacterStatusData x)
			{
				return x.ID == 210027;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass15_0
		{
			public CultivationCacheComponent cacheComp;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterPostprocess>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDayArrangementStage <>4__this;

			public CultivationStageSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDayArrangementStage cultivationDayArrangementStage = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						default:
							eTTask = ((ETTask)(((CultivationDayArrangementStage)(cultivationDayArrangementStage)).<>n__2((context)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_004d;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((CultivationDayArrangementStage)(cultivationDayArrangementStage)).ClearResidualArrangementBeforeGuide();
								((CultivationDayArrangementStage)(cultivationDayArrangementStage)).RegisterNotifications();
								break;
							}
							IL_004d:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterPreprocess>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDayArrangementStage <>4__this;

			public CultivationStageSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDayArrangementStage cultivationDayArrangementStage = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cf;
						case 5:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num != (1)) ? 2 : 7);
							continue;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0082;
						case 2:
							eTTask = ((ETTask)(((CultivationDayArrangementStage)(cultivationDayArrangementStage)).<>n__1((context)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0082;
						case 0:
							((ETTask)(eTTask)).GetResult();
							CultivationStoryUtil.MarkCutNextGlobalCamera((context));
							eTTask = ((ETTask)(CultivationStoryUtil.PlayScheduleArrangeStandbyStory())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00cf;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00cf:
							num2 = 1;
							continue;
							IL_0082:
							num2 = 0;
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
		private struct <ExitPreprocess>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDayArrangementStage <>4__this;

			public CultivationStageSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDayArrangementStage cultivationDayArrangementStage = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							CultivationDisplayUtility.ClearCutNextGlobalCamera();
							((CultivationArchiveComponent)(((CultivationComponent)(((CultivationScheduleStage)(cultivationDayArrangementStage)).Owner)).ArchiveComp())).RecordCharacterScheduleHistory();
							((CultivationScheduleComponent)(((CultivationComponent)(((CultivationScheduleStage)(cultivationDayArrangementStage)).Owner)).ScheduleComp())).ClearInteractData();
							((CultivationCacheComponent)(((CultivationComponent)(((CultivationScheduleStage)(cultivationDayArrangementStage)).Owner)).CacheComp())).ResetLeaderStatusWithScheduleChangeNotified();
							CultivationStoryUtil.StopPhoneStory();
							eTTask = ((ETTask)(((CultivationDayArrangementStage)(cultivationDayArrangementStage)).<>n__0((context)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_014c;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014c;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_014c:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <NotifyDayArrangementNewbieGuide>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDayArrangementStage <>4__this;

			private IInteractionBlockScope <block>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDayArrangementStage cultivationDayArrangementStage = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<block>5__2 = InteractionBlock.Acquire();
					}
					try
					{
						int num2 = ((num == 0) ? 3 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((ETTask)(eTTask)).GetResult();
								((CultivationDayArrangementStage)(cultivationDayArrangementStage)).RegisterSkipTwoPopup();
								if (!((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).TryStartDayArrangementGuide((System.Action)(new System.Action(CultivationHudUnlockUtil.RefreshHudAfterGuide))))
								{
									CultivationAssistGuideUtil.TryStartDayArrangementProtocolGuides();
								}
								goto end_IL_006b;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0120;
							default:
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CultivationMainPanel>((EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									break;
								}
								goto IL_0120;
							case 2:
								{
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								}
								IL_0120:
								num2 = 1;
								break;
							}
							continue;
							end_IL_006b:
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								break;
							case 1:
								if (<block>5__2 != null)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								<block>5__2.Dispose();
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<block>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<block>5__2 = null;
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
		private struct <PreloadExtraResources>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDayArrangementStage <>4__this;

			private CultivationScriptComponent <scriptComp>5__2;

			private VGame.Core.Pool.PooledObject<List<List<VGame.Model.StoryCharacterData>>> <__storyCharacterDatas>5__3;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDayArrangementStage cultivationDayArrangementStage = <>4__this;
				try
				{
					CultivationStoryComponent cultivationStoryComponent = default;
					int logicID = default;
					List<List<VGame.Model.StoryCharacterData>> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						Log.Info((string)("[Cultivation][DayArrangement] PreloadExtraResources Start"));
						cultivationStoryComponent = ((CultivationComponent)(((CultivationScheduleStage)(cultivationDayArrangementStage)).Owner)).StoryComp();
						<scriptComp>5__2 = ((CultivationComponent)(((CultivationScheduleStage)(cultivationDayArrangementStage)).Owner)).ScriptComp();
						logicID = ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).StandbyStoryID;
						<__storyCharacterDatas>5__3 = VGame.Core.Pool.ListPool<List<VGame.Model.StoryCharacterData>>.Get(out list);
					}
					try
					{
						List<LogicStartArgs> list2 = default;
						List<ETTask> list3 = default;
						if (num != 0)
						{
							switch (0)
							{
							}
							list2 = new List<LogicStartArgs>();
							List<VGame.Model.StoryCharacterData> item = ((CultivationStoryComponent)(cultivationStoryComponent)).GetStoryCharacters((IEnumerable<CultivationCharacterData>)(((CultivationScriptComponent)(<scriptComp>5__2)).GetVisibleCharacters()));
							list2.Add(new LogicStartArgs
							{
								LogicID = logicID
							});
							list.Add(item);
							<_>5__4 = VGame.Core.Pool.ListPool<ETTask>.Get(out list3);
						}
						try
						{
							int num2 = ((num != 0) ? 4 : 3);
							ETTask eTTask = default;
							YIUIAsyncObjectPoolManager yIUIAsyncObjectPoolManager = default;
							int num5 = default;
							while (true)
							{
								switch (num2)
								{
								default:
								{
									List<ETTask> list4 = list3;
									ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
									Scene clientScene = YIUIComponent.ClientScene;
									Evt_PreloadStoryResources evt_PreloadStoryResources = new Evt_PreloadStoryResources
									{
										LogicArgsList = list2,
										StoryCharacterDatas = list
									};
									TraceRt.ViewEnter((132540976));
									ETTask item2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_PreloadStoryResources));
									TraceRt.ViewExit();
									list4.Add(item2);
									list3.Add(CultivationStoryUtil.PrewarmBubbleItems((cfg.Cultivation.EActionStage)(1)));
									eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list3)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_022b;
								}
								case 5:
									((ETTask)(eTTask)).GetResult();
									yIUIAsyncObjectPoolManager = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr;
									num5 = ((CultivationScriptComponent)(<scriptComp>5__2)).GetCharacterCount((Func<CultivationCharacterData, bool>)(null));
									((ETTask)(((YIUIAsyncObjectPoolManager)(yIUIAsyncObjectPoolManager)).SchedulePrewarmAsync<Item_Cultivation_HeadGroup>((num5), (3), (default)))).Coroutine();
									if (!CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((CultivationComponent)(((CultivationScheduleStage)(cultivationDayArrangementStage)).Owner)).GetScheduleType())))
									{
										num2 = 0;
										continue;
									}
									goto IL_02b9;
								case 0:
								{
									CultivationScheduleComponent cultivationScheduleComponent = ((CultivationComponent)(((CultivationScheduleStage)(cultivationDayArrangementStage)).Owner)).ScheduleComp();
									int num3 = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduleCount((cfg.Cultivation.ECharacterScheduleType)(2), (Func<IScheduleDetailData, bool>)(null));
									int num4 = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduleCount((cfg.Cultivation.ECharacterScheduleType)(4), (Func<IScheduleDetailData, bool>)(null));
									((ETTask)(((YIUIAsyncObjectPoolManager)(yIUIAsyncObjectPoolManager)).SchedulePrewarmAsync<Item_ScheduleTopOption>((3), (3), (default)))).Coroutine();
									((ETTask)(((YIUIAsyncObjectPoolManager)(yIUIAsyncObjectPoolManager)).SchedulePrewarmAsync<Item_SubLiveOptionReward>((ExprUtility.Multiply((num3), (4))), (2), (default)))).Coroutine();
									((ETTask)(((YIUIAsyncObjectPoolManager)(yIUIAsyncObjectPoolManager)).SchedulePrewarmAsync<Item_SubTrainingOptionReward>((num4 * 3), (2), (default)))).Coroutine();
									((ETTask)(((YIUIAsyncObjectPoolManager)(yIUIAsyncObjectPoolManager)).SchedulePrewarmAsync<Item_SpecialityValue_2>((num3), (1), (default)))).Coroutine();
									((ETTask)(((YIUIAsyncObjectPoolManager)(yIUIAsyncObjectPoolManager)).SchedulePrewarmAsync<Item_ScheduleList_Head_Small>((num5), (1), (default)))).Coroutine();
									((ETTask)(((YIUIAsyncObjectPoolManager)(yIUIAsyncObjectPoolManager)).SchedulePrewarmAsync<Item_WatchViewList_Cell>((4), (0), (default)))).Coroutine();
									goto IL_02b9;
								}
								case 3:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_022b;
								case 2:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 1:
									{
										Log.Info((string)("[Cultivation][DayArrangement] PreloadExtraResources Finish"));
										break;
									}
									IL_022b:
									num2 = 5;
									continue;
									IL_02b9:
									num2 = 1;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									((IDisposable)<_>5__4/*cast due to constrained. prefix*/).Dispose();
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
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_0550;
								}
								break;
							case 1:
								((IDisposable)<__storyCharacterDatas>5__3/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0550:
							num2 = 1;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<scriptComp>5__2 = null;
					<__storyCharacterDatas>5__3 = default;
					<_>5__4 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<scriptComp>5__2 = null;
				<__storyCharacterDatas>5__3 = default;
				<_>5__4 = default;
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
		private struct <RequestCultivateArrangeAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDayArrangementStage <>4__this;

			public int guideId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDayArrangementStage cultivationDayArrangementStage = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 4;
								break;
							}
							goto end_IL_0037;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0060;
						case 4:
							Log.Error((string)(ZString.Format((string)("[新手引导][DayArrangement] 安排引导前清理安排上报失败 guideId:{0}"), (guideId))));
							goto end_IL_0037;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							{
								eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(((CultivationScheduleStage)(cultivationDayArrangementStage)).Owner)).NetworkComp())).RequestCultivateArrange((((byte)(1))) != 0))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 3;
									break;
								}
								goto IL_0060;
							}
							IL_0060:
							num2 = 0;
							break;
						}
						continue;
						end_IL_0037:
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

		private const string CultivationSkipTwoPopupUnShow = "CultivationSkipTwoPopupUnShow";

		private const int PopSkipTwoContent = 301011;

		private const int PopSkipTwoCheckBoxContent = 311001;

		public override void GatherResources(List<string> lstRes)
		{
			((CultivationScheduleStage)(this)).GatherResources((List<string>)(lstRes));
			lstRes.Add("VGameUI/CultivationMain/Prefabs/CultivationMainPanel.prefab");
			lstRes.Add("VGameUI/CultivationBubble/Prefabs/CultivationBubblePanel.prefab");
			lstRes.Add("VGameUI/DayNightLoading/Prefabs/DayNightLoadingPanel.prefab");
			lstRes.Add("VGameUI/CultivationSchedule/Prefabs/New/Item_Cultivation_HeadGroup.prefab");
			lstRes.Add("VGameUI/CultivationSchedule/Prefabs/New/Item_ScheduleTopOption.prefab");
			lstRes.Add("VGameUI/CultivationBubble/Prefabs/DependentRes/Items/CultivationStoryBubbleItem.prefab");
			lstRes.Add("VGameUI/CultivationBubble/Prefabs/DependentRes/Items/CultivationRPStoryBubbleItem.prefab");
			lstRes.Add("VGameUI/CultivationBubble/Prefabs/DependentRes/Items/CultivationDialogDetailItem.prefab");
			lstRes.Add("VGameUI/CultivationSchedule/Prefabs/New/Item_SubLiveOptionReward.prefab");
			lstRes.Add("VGameUI/CultivationSchedule/Prefabs/New/Item_SubTrainingOptionReward.prefab");
			lstRes.Add("VGameUI/CultivationSchedule/Prefabs/New/Item_SpecialityValue_2.prefab");
			lstRes.Add("VGameUI/CultivationMain/Prefabs/Items/Item_WatchViewList_Cell.prefab");
		}

		public override ETTask<bool> Prepare(CultivationStageSwitchContext context)
		{
			return ((CultivationNetworkComponent)(((CultivationComponent)(((CultivationScheduleStage)(this)).Owner)).NetworkComp())).RequestCultivateCellBoxCalTask();
		}

		[AsyncStateMachine(typeof(<ExitPreprocess>d__5))]
		public unsafe override ETTask ExitPreprocess(CultivationStageSwitchContext context)
		{
			<ExitPreprocess>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override ETTask ExitPostprocess(CultivationStageSwitchContext context)
		{
			CultivationStoryUtil.CloseBubblePanel();
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<CultivationMainPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<CultivationSchedulePanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
			return ((CultivationScheduleStage)(this)).ExitPostprocess((context));
		}

		[AsyncStateMachine(typeof(<EnterPreprocess>d__7))]
		public unsafe override ETTask EnterPreprocess(CultivationStageSwitchContext context)
		{
			<EnterPreprocess>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterPostprocess>d__8))]
		public unsafe override ETTask EnterPostprocess(CultivationStageSwitchContext context)
		{
			<EnterPostprocess>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ClearResidualArrangementBeforeGuide()
		{
			int num = 5;
			int num3 = default;
			int num2 = default;
			NewbieGuideComponent newbieGuideComponent = default;
			CultivationCharacterData current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = ((CultivationComponent)(((CultivationScheduleStage)(this)).Owner)).GetScheduleID();
					num = ((num3 != ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).Day1ArrangeScheduleId) ? 3 : 0);
					break;
				case 4:
					num2 = 2000071;
					goto IL_006c;
				case 0:
					num2 = 2000001;
					goto IL_006c;
				case 3:
					if (num3 != ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).Day2ArrangeScheduleId)
					{
						return;
					}
					num = 4;
					break;
				default:
					newbieGuideComponent = ((Entity)(((Entity)(((CultivationScheduleStage)(this)).Owner)).ClientScene())).NewbieGuideComp();
					if (((NewbieGuideComponent)(newbieGuideComponent)).IsNewbieScript())
					{
						num = 2;
						break;
					}
					return;
				case 1:
					if (((NewbieGuideComponent)(newbieGuideComponent)).IsGuideCompleted((num2)))
					{
						return;
					}
					num = 6;
					break;
				case 6:
					{
						CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(((CultivationScheduleStage)(this)).Owner)).ScriptComp();
						bool flag = (byte)(0) != 0;
						using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator())
						{
							while (true)
							{
								IL_04e0:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 5:
										if (((CultivationCharacterData)(current)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(8)))
										{
											num = 0;
											continue;
										}
										goto IL_04ec;
									case 8:
										if (((CultivationCharacterData)(current)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(4)))
										{
											num = 7;
											continue;
										}
										goto IL_01d6;
									case 7:
									{
										flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
										Scene scene4 = ((Entity)(((CultivationScheduleStage)(this)).Owner)).ClientScene();
										Evt_CultivationSelectTraining evt_CultivationSelectTraining = new Evt_CultivationSelectTraining
										{
											CharacterIP = current.IP,
											TrainingID = ExprUtility.Multiply((-1691519837), (0))
										};
										TraceRt.ViewEnter((358961571));
										((ET.EventSystem)(eventSystem4)).Publish((Scene)(scene4), (evt_CultivationSelectTraining));
										TraceRt.ViewExit();
										goto IL_01d6;
									}
									case 0:
									{
										flag = (byte)(1) != 0;
										ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
										Scene scene3 = ((Entity)(((CultivationScheduleStage)(this)).Owner)).ClientScene();
										Evt_CultivationSelectRest evt_CultivationSelectRest = new Evt_CultivationSelectRest
										{
											CharacterIP = current.IP,
											RestID = ExprUtility.Multiply((-1691519837), (0))
										};
										TraceRt.ViewEnter((84157486));
										((ET.EventSystem)(eventSystem3)).Publish((Scene)(scene3), (evt_CultivationSelectRest));
										TraceRt.ViewExit();
										goto IL_04ec;
									}
									case 1:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_0179;
									case 2:
										if (((CultivationCharacterData)(current)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2)))
										{
											num = 9;
											continue;
										}
										goto IL_0209;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
											continue;
										}
										break;
									case 9:
									{
										flag = (byte)(1) != 0;
										ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
										Scene scene2 = ((Entity)(((CultivationScheduleStage)(this)).Owner)).ClientScene();
										Evt_CultivationSelectLive evt_CultivationSelectLive = new Evt_CultivationSelectLive
										{
											CharacterIP = current.IP,
											LiveID = 0,
											MultiChange = ((byte)(0) != 0),
											TransferAll = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
										};
										TraceRt.ViewEnter((ExprUtility.Add((1952011289), (-1525016243))));
										((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene2), (evt_CultivationSelectLive));
										TraceRt.ViewExit();
										goto IL_0209;
									}
									case 6:
										if (((CultivationCharacterData)(current)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(16)))
										{
											num = 4;
											continue;
										}
										break;
									case 4:
										{
											flag = (byte)(1) != 0;
											ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
											Scene scene = ((Entity)(((CultivationScheduleStage)(this)).Owner)).ClientScene();
											Evt_CultivationSelectDate evt_CultivationSelectDate = new Evt_CultivationSelectDate
											{
												CharacterIP = current.IP,
												DateID = ExprUtility.Multiply((-1691519837), (0))
											};
											TraceRt.ViewEnter((493156081));
											((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CultivationSelectDate));
											TraceRt.ViewExit();
											break;
										}
										IL_04ec:
										num = 6;
										continue;
										IL_01d6:
										num = 5;
										continue;
										IL_0209:
										num = 8;
										continue;
									}
									goto IL_04e0;
									continue;
									end_IL_0179:
									break;
								}
								break;
							}
						}
						if (flag)
						{
							switch (0)
							{
							}
							((ETTask)(((CultivationDayArrangementStage)(this)).RequestCultivateArrangeAsync((num2)))).Coroutine();
						}
						return;
					}
					IL_006c:
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RequestCultivateArrangeAsync>d__10))]
		private unsafe ETTask RequestCultivateArrangeAsync(int guideId)
		{
			<RequestCultivateArrangeAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.guideId = guideId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RegisterNotifications()
		{
			ENotificationScopeType eNotificationScopeType = default;
			DelayedNotificationComponent delayedNotificationComponent = default;
			CultivationCacheComponent cultivationCacheComponent = default;
						goto __obf_state_134_default;
			__obf_state_134_default:
				eNotificationScopeType = (ENotificationScopeType)2;
				delayedNotificationComponent = ((Entity)(((CultivationScheduleStage)(this)).Owner)).DelayedNotificationComp();
				((CultivationDayArrangementStage)(this)).RegisterCharacterLeaderStatus();
				cultivationCacheComponent = ((CultivationComponent)(((CultivationScheduleStage)(this)).Owner)).CacheComp();
				if (!((CultivationCacheComponent)(cultivationCacheComponent)).IsMatchTypeChangeNotified())
				{
					goto __obf_state_134_1;
				}
				goto IL_008c;
			__obf_state_134_1:
				if (((CultivationDayArrangementStage)(this)).IsMatchTypeChangeToKnockOut())
				{
					goto __obf_state_134_3;
				}
				goto IL_008c;
			__obf_state_134_3:
				((CultivationCacheComponent)(cultivationCacheComponent)).MarkMatchTypeChangeNotified();
				((DelayedNotificationComponent)(delayedNotificationComponent)).Register((IDelayedNotificationData)(new CommonPopupNotification(new CommonPopupData
				{
					Style = (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)),
					Content = Lang.GetText((300580), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
					OkLabel = Lang.GetText((300581), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)
				}, eNotificationScopeType, 0)));
				goto IL_008c;
			__obf_state_134_0:
				{
					((DelayedNotificationComponent)(delayedNotificationComponent)).Register((IDelayedNotificationData)(new CommonActionNotification(OnEverythingCompleted, eNotificationScopeType, (ENotificationCategoryType)(0), (ENotificationBlockType)ExprUtility.Xor((-2097817526), (-2097817525)), 0)));
					((DelayedNotificationComponent)(delayedNotificationComponent)).EnterOrResumeScope((ENotificationScopeType)((int)eNotificationScopeType));
					return;
				}
			IL_008c:
				goto __obf_state_134_0;


		}

		private void RegisterSkipTwoPopup()
		{
			IStoryDataProvider storyDataProvider = default;
			CultivationCacheComponent cultivationCacheComponent = default;
			DelayedNotificationComponent delayedNotificationComponent = default;
			ENotificationScopeType eNotificationScopeType = default;
						goto __obf_state_135_default;
			__obf_state_135_7:
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				if (storyDataProvider != null)
				{
					goto __obf_state_135_0;
				}
				return;
			__obf_state_135_6:
				cultivationCacheComponent = ((CultivationComponent)(((CultivationScheduleStage)(this)).Owner)).CacheComp();
				if (cultivationCacheComponent != null)
				{
					goto __obf_state_135_3;
				}
				return;
			__obf_state_135_2:
				if (((LocalStorageComponent)(((Entity)(cultivationCacheComponent)).LocalStorageComp())).GetIntAccountPref((string)("CultivationSkipTwoPopupUnShow"), (0)) != 0)
				{
					return;
				}
				goto __obf_state_135_7;
			__obf_state_135_1:
				{
					((CultivationCacheComponent)(cultivationCacheComponent)).MarkSkipTwoPopupShown();
					string content = ((string)(YIUIL10N.GetText((301011)))).ToStyle((ETextStyle)(1), (((byte)(1))) != 0);
					string contentCheckBox = Lang.GetText((311001), (((byte)(0))) != 0);
					((DelayedNotificationComponent)(delayedNotificationComponent)).Register((IDelayedNotificationData)(new CommonPopupNotification(new CommonPopupData
					{
						Title = "提示",
						Style = (MessageBoxStyle)(11),
						Content = content,
						ContentCheckBox = contentCheckBox,
						OkLabel = "确 认",
						CancelLabel = "取 消",
						CommonPopupState = (CommonPopupState)(1),
						Callback = OnSkipTwoPopCallback,
						OnCheckBoxValueChanged = OnSkipTwoPopCheckBoxCallback
					}, eNotificationScopeType, ExprUtility.Multiply((-1691519837), (0)))));
					if (!delayedNotificationComponent.ScopeLocked)
					{
						goto __obf_state_135_5;
					}
					return;
				}
			__obf_state_135_0:
				if (((IStoryDataProvider)(storyDataProvider)).GetCultivateStartTimes() <= (1))
				{
					return;
				}
				goto __obf_state_135_1;
			__obf_state_135_4:
				((DelayedNotificationComponent)(delayedNotificationComponent)).EnterOrResumeScope((ENotificationScopeType)((int)eNotificationScopeType));
				return;
			__obf_state_135_3:
				if (!((CultivationCacheComponent)(cultivationCacheComponent)).IsSkipTwoPopupShown())
				{
					goto __obf_state_135_2;
				}
				return;
			__obf_state_135_5:
				if (!delayedNotificationComponent.IsNotifying)
				{
					goto __obf_state_135_4;
				}
				return;
			__obf_state_135_default:
				eNotificationScopeType = (ENotificationScopeType)2;
				delayedNotificationComponent = ((Entity)(((CultivationScheduleStage)(this)).Owner)).DelayedNotificationComp();
				if (((CultivationComponent)(((CultivationScheduleStage)(this)).Owner)).GetScriptID((((byte)(1))) != 0) != ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).NewBieScriptID)
				{
					goto __obf_state_135_6;
				}
				return;


		}

		private void OnSkipTwoPopCallback(CommonPopupCallbackData data)
		{
			int num = 1;
			SettingsComponent settingsComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					settingsComponent = ((Entity)(((Entity)(((CultivationScheduleStage)(this)).Owner)).ClientScene())).SettingsComp();
					if (settingsComponent == null)
					{
						return;
					}
					break;
				case 0:
					((SettingsData)(((SettingsComponent)(settingsComponent)).SettingsData)).AutoJumpReadPlot = (((data.style == (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525))) ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
				num = 0;
			}
		}

		private void OnSkipTwoPopCheckBoxCallback(bool toggle)
		{
			int num = 2;
			LocalStorageComponent localStorageComponent3 = default;
			object obj3 = default;
			CultivationCacheComponent cultivationCacheComponent = default;
			LocalStorageComponent localStorageComponent = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				LocalStorageComponent localStorageComponent2;
				object obj2;
				int num3;
				switch (num)
				{
				case 1:
					localStorageComponent2 = localStorageComponent3;
					obj2 = obj3;
					num3 = 1;
					goto IL_009b;
				case 4:
				{
					LocalStorageComponent localStorageComponent4 = ((Entity)(cultivationCacheComponent)).LocalStorageComp();
					if (!toggle)
					{
						obj3 = "CultivationSkipTwoPopupUnShow";
						localStorageComponent3 = localStorageComponent4;
						num = 3;
					}
					else
					{
						obj3 = "CultivationSkipTwoPopupUnShow";
						localStorageComponent3 = localStorageComponent4;
						num = 1;
					}
					break;
				}
				case 3:
					localStorageComponent2 = localStorageComponent3;
					obj2 = obj3;
					num3 = 0;
					goto IL_009b;
				default:
					cultivationCacheComponent = ((CultivationComponent)(((CultivationScheduleStage)(this)).Owner)).CacheComp();
					if (cultivationCacheComponent == null)
					{
						return;
					}
					num = 4;
					break;
				case 0:
					{
						((LocalStorageComponent)(localStorageComponent)).SetIntAccountPref((string)(obj), (num2), (string)("default"));
						return;
					}
					IL_009b:
					num2 = num3;
					obj = obj2;
					localStorageComponent = localStorageComponent2;
					num = 0;
					break;
				}
			}
		}

		private void RegisterCharacterLeaderStatus()
		{
			int num = 4;
			CultivationCharacterData cultivationCharacterData4 = default;
			Func<CultivationCharacterStatusData, bool> func5 = default;
			CultivationCharacterStatusData cultivationCharacterStatusData2 = default;
			CultivationCharacterData cultivationCharacterData = default;
			CultivationCharacterData cultivationCharacterData3 = default;
			CultivationScriptComponent cultivationScriptComponent2 = default;
			Func<CultivationCharacterData, bool> func2 = default;
			DelayedNotificationComponent delayedNotificationComponent = default;
			string content = default;
			ENotificationScopeType scopeType = default;
			int num3 = default;
			cfg.Cultivation.EScheduleType eScheduleType = default;
			bool flag = default;
			bool flag2 = default;
			Func<CultivationCharacterStatusData, bool> func3 = default;
			<>c__DisplayClass15_0 CS$<>8__locals5 = default;
			while (true)
			{
				int num2;
				CultivationCharacterData cultivationCharacterData5;
				Func<CultivationCharacterStatusData, bool> func6;
				CultivationCharacterData cultivationCharacterData2;
				Func<CultivationCharacterStatusData, bool> func4;
				CultivationScriptComponent cultivationScriptComponent;
				Func<CultivationCharacterData, bool> func;
				switch (num)
				{
				case 8:
					num2 = 210027;
					goto IL_03a5;
				case 10:
					num2 = ExprUtility.Add((-1485442092), (1485642119));
					goto IL_03a5;
				case 1:
					cultivationCharacterData5 = cultivationCharacterData4;
					func6 = (<>c.<>9__15_4 = (CultivationCharacterStatusData x) => x.ID == 210027);
					goto IL_0395;
				case 2:
				{
					CultivationCharacterStatusData cultivationCharacterStatusData = ((CultivationCharacterData)(cultivationCharacterData4)).GetStatus((Func<CultivationCharacterStatusData, bool>)(func5));
					if (cultivationCharacterStatusData2 == null && cultivationCharacterStatusData == null)
					{
						return;
					}
					num = ((cultivationCharacterStatusData2 != null) ? 10 : 8);
					break;
				}
				case 6:
					cultivationCharacterData2 = cultivationCharacterData;
					func4 = (<>c.<>9__15_3 = (CultivationCharacterStatusData x) => x.ID == 200027);
					goto IL_0375;
				case 11:
					cultivationCharacterData3 = ((CultivationScriptComponent)(cultivationScriptComponent2)).GetCharacterByCondition((Func<CultivationCharacterData, bool>)(func2));
					if (cultivationCharacterData3 != null)
					{
						num = 0;
						break;
					}
					return;
				case 3:
					((DelayedNotificationComponent)(delayedNotificationComponent)).Register((IDelayedNotificationData)(new CommonPopupNotification(new CommonPopupData
					{
						Title = "提示",
						Style = (MessageBoxStyle)9,
						ContentCheckBox = Lang.GetText((CultivationConstants.CH_DONGAILI_STATUS_CHECKBOX), (((byte)(0))) != 0),
						Content = content,
						OkLabel = Lang.GetText((CultivationConstants.CH_DONGAILI_STATUS_CONFIRM), (((byte)(0))) != 0),
						OnCheckBoxValueChanged = OnCheckBoxValueChanged,
						Callback = OnCallback
					}, scopeType, ExprUtility.Multiply((-1691519837), (0)))));
					return;
				case 9:
				{
					int key = num3;
					content = ((string)(Lang.GetText((CultivationConstants.CH_DONGAILI_STATUS_DIC[key]), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).ToStyle((ETextStyle)(1), (((byte)(1))) != 0);
					if (CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)eScheduleType)) && !flag && !flag2)
					{
						num = 3;
						break;
					}
					return;
				}
				case 5:
					cultivationCharacterStatusData2 = ((CultivationCharacterData)(cultivationCharacterData)).GetStatus((Func<CultivationCharacterStatusData, bool>)(func3));
					cultivationCharacterData5 = cultivationCharacterData3;
					func6 = <>c.<>9__15_4;
					if (func6 == null)
					{
						func5 = func6;
						cultivationCharacterData4 = cultivationCharacterData5;
						num = 1;
						break;
					}
					goto IL_0395;
				case 7:
					cultivationScriptComponent = cultivationScriptComponent2;
					func = (<>c.<>9__15_0 = (CultivationCharacterData character) => character.IsLeader);
					goto IL_0355;
				case 0:
					cultivationCharacterData2 = cultivationCharacterData3;
					func4 = <>c.<>9__15_3;
					if (func4 == null)
					{
						func3 = func4;
						cultivationCharacterData = cultivationCharacterData2;
						num = 6;
						break;
					}
					goto IL_0375;
				default:
					{
						CS$<>8__locals5 = new <>c__DisplayClass15_0();
						CS$<>8__locals5.cacheComp = ((CultivationComponent)(((CultivationScheduleStage)(this)).Owner)).CacheComp();
						eScheduleType = ((CultivationComponent)(((CultivationScheduleStage)(this)).Owner)).GetScheduleType();
						scopeType = (ENotificationScopeType)2;
						delayedNotificationComponent = ((Entity)(((CultivationScheduleStage)(this)).Owner)).DelayedNotificationComp();
						flag = ((CultivationCacheComponent)(CS$<>8__locals5.cacheComp)).IsLeaderStatusWithScriptChangeNotified();
						flag2 = ((CultivationCacheComponent)(CS$<>8__locals5.cacheComp)).IsLeaderStatusWithScheduleChangeNotified();
						cultivationScriptComponent = ((CultivationComponent)(((CultivationScheduleStage)(this)).Owner)).ScriptComp();
						func = <>c.<>9__15_0;
						if (func == null)
						{
							func2 = func;
							cultivationScriptComponent2 = cultivationScriptComponent;
							num = 7;
							break;
						}
						goto IL_0355;
					}
					IL_0375:
					func3 = func4;
					cultivationCharacterData = cultivationCharacterData2;
					num = 5;
					break;
					IL_0355:
					func2 = func;
					cultivationScriptComponent2 = cultivationScriptComponent;
					num = 11;
					break;
					IL_0395:
					func5 = func6;
					cultivationCharacterData4 = cultivationCharacterData5;
					num = 2;
					break;
					IL_03a5:
					num3 = num2;
					num = 9;
					break;
				}
			}
		}

		private bool IsMatchTypeChangeToKnockOut()
		{
			int num = 3;
			CultivationCalendarDateData item = default;
			object obj = default;
			int num2 = default;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!CultivationUtil.IsKnockOutMatchScheduleType((cfg.Cultivation.EScheduleType)((int)item.ScheduleType))) ? 0 : 4);
					break;
				case 7:
					num = ((obj == null) ? 8 : 9);
					break;
				case 0:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return num2 - cultivationCalendarDateData.DayCount == (1);
				default:
					cultivationArchiveComponent = ((CultivationComponent)(((CultivationScheduleStage)(this)).Owner)).ArchiveComp();
					item = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetNextMatchCalendarDate().Item1;
					num = ((item == null) ? 2 : 5);
					break;
				case 4:
					num2 = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetElapsedCalendarDateCount();
					cultivationCalendarDateData = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetLastMatchCalendarDate();
					obj = cultivationCalendarDateData?.ScheduleHistory;
					num = 7;
					break;
				case 8:
					return num2 == (1);
				case 9:
					num = (CultivationUtil.IsKnockOutMatchScheduleType((cfg.Cultivation.EScheduleType)((int)CultivationUtil.GetScheduleType((cultivationCalendarDateData.ScheduleID)))) ? 1 : 6);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private void OnEverythingCompleted()
		{
			((ETTask)(CultivationStoryUtil.EnterArrangementStage((System.Action)((System.Action)(() =>
			{
				((ETTask)(((CultivationDayArrangementStage)(this)).NotifyDayArrangementNewbieGuide())).Coroutine();
			}))))).Coroutine();
		}

		[AsyncStateMachine(typeof(<NotifyDayArrangementNewbieGuide>d__18))]
		private unsafe ETTask NotifyDayArrangementNewbieGuide()
		{
			<NotifyDayArrangementNewbieGuide>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PreloadExtraResources>d__19))]
		public unsafe override ETTask PreloadExtraResources()
		{
			<PreloadExtraResources>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
