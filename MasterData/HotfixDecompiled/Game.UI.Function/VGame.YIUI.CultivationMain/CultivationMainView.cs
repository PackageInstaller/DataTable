namespace VGame.YIUI.CultivationMain
{
	public sealed class CultivationMainView : CultivationMainViewBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CultivationCharacterData, bool> <>9__53_0;

			internal bool <ShowGoToLive>b__53_0(CultivationCharacterData x)
			{
				return ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AsyncCellBoxAction>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainView <>4__this;

			private DungeonComponent <dungeon>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainView cultivationMainView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 11 : 1);
					NewbieGuideComponent newbieGuideComponent = default;
					ETTask<bool> eTTask = default;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData3 = default;
					int num6 = default;
					TeamSaveData teamSaveData3 = default;
					PanelMgr panelMgr3 = default;
					PanelMgr panelMgr = default;
					TeamSaveData teamSaveData = default;
					int num3 = default;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
					int num4 = default;
					while (true)
					{
						PanelMgr panelMgr2;
						TeamSaveData teamSaveData2;
						int num5;
						VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2;
						int num7;
						switch (num2)
						{
						case 0:
							if (((NewbieGuideComponent)(newbieGuideComponent)).ShouldForceShowCellboxUnlockTip())
							{
								num2 = 7;
								continue;
							}
							goto IL_0229;
						case 6:
						{
							((ETTask<bool>)(eTTask)).GetResult();
							bool flag = CultivationHudUnlockUtil.CanShowShop();
							PanelMgr panelMgr4 = YIUIFramework.Singleton<PanelMgr>.Inst;
							TeamSaveData teamSaveData4 = ((DungeonComponent)(<dungeon>5__2)).GetTeamSaveData((((byte)(1))) != 0);
							int num10 = 0;
							VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData4 = ((DungeonComponent)(<dungeon>5__2)).GetTeamExtraBuildData((((byte)(1))) != 0);
							if (!flag)
							{
								teamExtraBuildData3 = teamExtraBuildData4;
								num6 = num10;
								teamSaveData3 = teamSaveData4;
								panelMgr3 = panelMgr4;
								num2 = 8;
							}
							else
							{
								teamExtraBuildData3 = teamExtraBuildData4;
								num6 = num10;
								teamSaveData3 = teamSaveData4;
								panelMgr3 = panelMgr4;
								num2 = 3;
							}
							continue;
						}
						case 7:
							((NewbieGuideComponent)(newbieGuideComponent)).DismissCellBoxUnlockTip();
							((CultivationMainView)(cultivationMainView)).UpdateCellboxClickTip();
							goto IL_0229;
						case 10:
							<dungeon>5__2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<DungeonComponent>();
							eTTask = ((ETTask<bool>)(((ReflectionCardShopComponent)(((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp())).RequestReflectionCardShopInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0172;
						case 11:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0172;
						case 9:
						{
							string text = Lang.GetText((1420096), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							int num8 = 0;
							int num9 = 0;
							TraceRt.ViewEnter((ExprUtility.Add((-1491447219), (1664364365))));
							UIHelper.ShowTips((string)(text), (TipsMode)(num8), (num9));
							TraceRt.ViewExit();
							break;
						}
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							if (((NewbieGuideComponent)(newbieGuideComponent)).IsCellBoxEditLocked())
							{
								num2 = 9;
								continue;
							}
							goto IL_021d;
						case 3:
							panelMgr2 = panelMgr3;
							teamSaveData2 = teamSaveData3;
							num5 = num6;
							teamExtraBuildData2 = teamExtraBuildData3;
							num7 = 1;
							goto IL_0327;
						case 8:
							panelMgr2 = panelMgr3;
							teamSaveData2 = teamSaveData3;
							num5 = num6;
							teamExtraBuildData2 = teamExtraBuildData3;
							num7 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0327;
						default:
							newbieGuideComponent = ((Entity)(SceneUtil.FirstClientScene())).NewbieGuideComp();
							if (newbieGuideComponent != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0229;
						case 2:
							{
								((ETTask)(((PanelMgr)(panelMgr)).OpenPanelAsync<BoardEditorPanelPanel, TeamSaveData, int, VGame.Battle.Model.TeamExtraBuildData, eBoardEditorOpenMode, string>((TeamSaveData)(teamSaveData), (num3), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (eBoardEditorOpenMode)(num4), (string)("CultivationMainView"), (EWindowOpenOption)(0)))).Coroutine();
								break;
							}
							IL_021d:
							num2 = 10;
							continue;
							IL_0327:
							num4 = num7;
							teamExtraBuildData = teamExtraBuildData2;
							num3 = num5;
							teamSaveData = teamSaveData2;
							panelMgr = panelMgr2;
							num2 = 2;
							continue;
							IL_0229:
							if (newbieGuideComponent != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_021d;
							IL_0172:
							num2 = 6;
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
					<dungeon>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<dungeon>5__2 = null;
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

		[CompilerGenerated]
		private sealed class <DelayShowPhoneRedPoint>d__13 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public CultivationMainView <>4__this;

			public float delayTime;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <DelayShowPhoneRedPoint>d__13(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 3;
				int num2 = default;
				CultivationMainView cultivationMainView = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((num2 != (1)) ? 5 : 6);
						break;
					case 6:
						<>1__state = -1;
						if ((UnityEngine.Object)(((CultivationMainViewBase)(cultivationMainView)).u_ComImgPhoneRedPointImage))
						{
							num = 0;
							break;
						}
						goto IL_00e2;
					case 0:
						((Transform)(((UnityEngine.Component)(((CultivationMainViewBase)(cultivationMainView)).u_ComImgPhoneRedPointImage)).transform)).localScale = (Vector3.one);
						goto IL_00e2;
					default:
						num2 = <>1__state;
						cultivationMainView = <>4__this;
						num = ((num2 == 0) ? 2 : 1);
						break;
					case 5:
						return (byte)(0) != 0;
					case 2:
						<>1__state = -1;
						((Transform)(((UnityEngine.Component)(((CultivationMainViewBase)(cultivationMainView)).u_ComImgPhoneRedPointImage)).transform)).localScale = (Vector3.zero);
						<>2__current = Timing.WaitForSeconds((delayTime));
						<>1__state = 1;
						return (byte)(1) != 0;
					case 4:
						{
							return (byte)(0) != 0;
						}
						IL_00e2:
						num = 4;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GoToMatchPrepare>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private CultivationComponent <comp>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 7 : 1);
					ETTask<(ECultivationStoryEndType, int)> eTTask2 = default;
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask2 = (ETTask<(ECultivationStoryEndType, int)>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bd;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((ETTask<(ECultivationStoryEndType, int)>)(eTTask2)).GetResult();
							<comp>5__2 = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(<comp>5__2)).NetworkComp())).RequestCultivateCellBoxCalTask())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00b1;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 3);
							continue;
						case 5:
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
							eTTask2 = ((ETTask<(ECultivationStoryEndType, int)>)(CultivationStoryUtil.PlayOptionalStory((EnumZoneCultiavteStoryOriginType)(ExprUtility.Add((-1028947947), (1028948717)))))).GetAwaiter();
							if (!((ETTask<(ECultivationStoryEndType, int)>)(eTTask2)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00bd;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(ECultivationStoryEndType, int)>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b1;
						case 6:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								((CultivationComponent)(<comp>5__2)).TransferToNextStage((cfg.Cultivation.EScheduleStageType)(20));
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_TriggerCultivationSignal evt_TriggerCultivationSignal = new Evt_TriggerCultivationSignal
								{
									signal = (AudioSignal)ExprUtility.Multiply((-958917835), (-373424081))
								};
								TraceRt.ViewEnter((1696388200 ^ 0x61DC9387));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_TriggerCultivationSignal));
								TraceRt.ViewExit();
								break;
							}
							IL_00b1:
							num2 = 6;
							continue;
							IL_00bd:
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
					<comp>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<comp>5__2 = null;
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
		private struct <GoToWatchSelection>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainView cultivationMainView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask<CultivationMainWatchView> eTTask = default;
					CultivationScheduleComponent cultivationScheduleComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<CultivationMainWatchView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007a;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((CultivationScheduleComponent)(cultivationScheduleComponent)).SetSelectingWatchingCharacter((((byte)(1))) != 0);
							eTTask = ((ETTask<CultivationMainWatchView>)(((BaseView)(cultivationMainView)).OpenViewAsync<CultivationMainWatchView>())).GetAwaiter();
							if (!((ETTask<CultivationMainWatchView>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_007a;
						case 2:
							Log.Info((string)("[CultivationMainView][GoToWatchSelection] 已处于观看角色选择状态，跳过重复打开 CultivationMainWatchView"));
							break;
						default:
							cultivationScheduleComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
							num2 = ((!((CultivationScheduleComponent)(cultivationScheduleComponent)).IsSelectingWatchingCharacter()) ? 4 : 2);
							continue;
						case 1:
							{
								((ETTask<CultivationMainWatchView>)(eTTask)).GetResult();
								break;
							}
							IL_007a:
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
		private struct <OnAllCharactersMatchPrepared>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainView cultivationMainView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((CultivationMainView)(cultivationMainView)).ValidateMatchCondition())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ab;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ab;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ab:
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
		private struct <OnAllCharactersScheduleConfirmed>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainView cultivationMainView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d7;
						default:
							eTTask = ((ETTask)(((CultivationMainView)(cultivationMainView)).ValidateOverPressure())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d7;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d7:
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
		private struct <OnCloseTween>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainView cultivationMainView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((CultivationMainView)(cultivationMainView)).<>n__1())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ec;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ec;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ec:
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
		private struct <OnEventCoreShopAction>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private DungeonComponent <dungeon>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 6 : 10);
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					NewbieGuideComponent newbieGuideComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0065;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 3);
							continue;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
						{
							string text = Lang.GetText((1420096), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = 0;
							TraceRt.ViewEnter((349672451));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 5:
							<dungeon>5__2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<DungeonComponent>();
							eTTask2 = ((ETTask<bool>)(((ReflectionCardShopComponent)(((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp())).RequestReflectionCardShopInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0174;
						case 10:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0174;
						case 3:
							newbieGuideComponent = ((Entity)(SceneUtil.FirstClientScene())).NewbieGuideComp();
							if (newbieGuideComponent != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_0225;
						case 9:
							if (((NewbieGuideComponent)(newbieGuideComponent)).IsDay3MatchDayEntryLocked())
							{
								num2 = 1;
								continue;
							}
							goto IL_0225;
						case 8:
							((ETTask<bool>)(eTTask2)).GetResult();
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<BoardEditorPanelPanel, TeamSaveData, int, VGame.Battle.Model.TeamExtraBuildData, eBoardEditorOpenMode, string>((TeamSaveData)(((DungeonComponent)(<dungeon>5__2)).GetTeamSaveData((((byte)(1))) != 0)), (ExprUtility.Multiply((-1691519837), (0))), (VGame.Battle.Model.TeamExtraBuildData)(((DungeonComponent)(<dungeon>5__2)).GetTeamExtraBuildData((((byte)(1))) != 0)), (eBoardEditorOpenMode)(2), (string)("CultivationMainView"), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0065;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0225:
							num2 = 5;
							continue;
							IL_0065:
							num2 = 7;
							continue;
							IL_0174:
							num2 = 8;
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
					<dungeon>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<dungeon>5__2 = null;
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
		private struct <OnEventScheduleAction>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainView cultivationMainView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 4);
					CultivationScheduleComponent cultivationScheduleComponent = default;
					ETTask eTTask = default;
					CultivationComponent cultivationComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((CultivationMainView)(cultivationMainView)).ShowLiveNoRequirePop();
							break;
						case 5:
							num2 = ((!((CultivationScheduleComponent)(cultivationScheduleComponent)).HasLiveCharacterNoRequired()) ? 3 : 1);
							continue;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0293;
						case 9:
							cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
							cultivationMainView.isScheduleConfirmed = ((CultivationScheduleComponent)(cultivationScheduleComponent)).IsAllCharacterScheduleConfirmed();
							num2 = (cultivationMainView.isScheduleConfirmed ? 5 : 8);
							continue;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							((ETTask)(eTTask)).GetResult();
							break;
						case 7:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = ((ETTask)(((CultivationMainView)(cultivationMainView)).OnAllCharactersScheduleConfirmed())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0293;
						default:
							num2 = ((num != (1)) ? 0 : 10);
							continue;
						case 12:
							((ETTask)(eTTask)).GetResult();
							break;
						case 0:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30014), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							num2 = ((!CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((CultivationComponent)(cultivationComponent)).GetScheduleType()))) ? 9 : 2);
							continue;
						case 2:
							((YIUI_CultivationMainComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationMainComponent>())).SetCharactersInteractTriggerEnable((((byte)(0))) != 0);
							eTTask = ((ETTask)(((CultivationMainView)(cultivationMainView)).OnAllCharactersMatchPrepared())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0176;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0176;
						case 8:
							{
								((CultivationScheduleComponent)(cultivationScheduleComponent)).SetEditingCharacterPosition((((CultivationScheduleComponent)(cultivationScheduleComponent)).GetDefaultEditingCharacterPosition()), (((byte)(1))) != 0, (((byte)(0))) != 0, (ExprUtility.Xor((-2097817526), (-2097817525))));
								break;
							}
							IL_0176:
							num2 = 13;
							continue;
							IL_0293:
							num2 = 12;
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationMainView <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				CultivationMainView cultivationMainView = <>4__this;
				bool flag;
				try
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 1:
							Timing.KillCoroutines((cultivationMainView.coroutineHandle));
							cultivationMainView.coroutineHandle = default;
							goto IL_008e;
						default:
							if ((cultivationMainView.coroutineHandle) != (default))
							{
								num = 1;
								continue;
							}
							goto IL_008e;
						case 2:
							{
								cultivationMainView.coroutineHandle = Timing.RunCoroutine((IEnumerator<float>)(((CultivationMainView)(cultivationMainView)).DelayShowPhoneRedPoint((-1492999995))), (GameObject)(cultivationMainView.OwnerGameObject));
								((CultivationMainView)(cultivationMainView)).Update();
								((CultivationMainView)(cultivationMainView)).UpdateCellboxClickTip();
								flag = (byte)(1) != 0;
								break;
							}
							IL_008e:
							num = 2;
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
		private struct <OnOpenTween>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainView cultivationMainView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((CultivationMainView)(cultivationMainView)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0092;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0092;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0092:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <ShowPreBattle>d__64 : IAsyncStateMachine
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
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((PreBattleViewComponent)(((Entity)(((Scene)(YIUIComponent.ClientScene)).CurrentScene())).GetComponent<PreBattleViewComponent>())).OpenCultivation())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0091;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0091;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0091:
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
		private struct <ValidateMatchCondition>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainView CS$<>8__locals4 = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 2:
							if (!((CultivationMainView)(CS$<>8__locals4)).WinningPointsPop())
							{
								num2 = 5;
								continue;
							}
							goto end_IL_0037;
						case 1:
						{
							string text = Lang.GetText((ExprUtility.Add((-1539613742), (1539914327))), (((byte)(0))) != 0);
							Action<CommonPopupCallbackData> action = (CommonPopupCallbackData data) =>
							{
																goto __obf_state_788_default;
								__obf_state_788_0:
									((ETTask)(((CultivationMainView)(CS$<>8__locals4)).GoToMatchPrepare())).Coroutine();
									return;
								__obf_state_788_1:
									if (((CultivationMainView)(CS$<>8__locals4)).WinningPointsPop())
									{
										return;
									}
									goto __obf_state_788_0;
								__obf_state_788_default:
									if (data.style != (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)))
									{
										return;
									}
									goto __obf_state_788_1;


							};
							int num3 = 7;
							string text2 = Lang.GetText((ExprUtility.Xor((1392721789), (1393011031))), (((byte)(0))) != 0);
							string text3 = Lang.GetText((0x7ACBE204 ^ 2060416047), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							int num4 = 1;
							int num5 = 0;
							TraceRt.ViewEnter((129635447));
							UIHelper.ShowMessagePopup((string)(text), (Action<CommonPopupCallbackData>)(action), (MessageBoxStyle)(num3), (string)("提示"), (string)(text2), (string)(text3), (((byte)num4)) != 0, (null), (CommonPopupState)(num5));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						default:
							num2 = (((CultivationArchiveComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ArchiveComp())).IsAnyMatchConditionAchieved() ? 2 : 1);
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = ((ETTask)(((CultivationMainView)(CS$<>8__locals4)).GoToMatchPrepare())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							break;
						}
						num2 = 0;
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
		private struct <ValidateOverPressure>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainView <>4__this;

			private VGame.Core.Pool.PooledObject<List<string>> <__maxPressureCharacters>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainView CS$<>8__locals2 = <>4__this;
				try
				{
					List<string> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__maxPressureCharacters>5__2 = VGame.Core.Pool.ListPool<string>.Get(out list);
					}
					try
					{
						NewbieGuideComponent newbieGuideComponent = default;
						int num2;
						if (num != 0)
						{
							switch (0)
							{
							}
							CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							IEnumerable<CultivationCharacterData> enumerable = ((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetMaxPressureCharacters((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							newbieGuideComponent = ((Entity)(((Entity)(cultivationComponent)).ClientScene())).NewbieGuideComp();
							IEnumerator<CultivationCharacterData> enumerator = enumerable.GetEnumerator();
							try
							{
								CultivationCharacterData current = default;
								while (true)
								{
									IL_0123:
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_00eb;
											}
											num2 = 2;
											continue;
										case 0:
											list.Add(current.Name);
											break;
										default:
											current = enumerator.Current;
											if (((CultivationCharacterData)(current)).IsDayAvailable())
											{
												num2 = 0;
												continue;
											}
											break;
										}
										goto IL_0123;
										continue;
										end_IL_00eb:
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
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										enumerator?.Dispose();
									}
									break;
								}
							}
							num2 = 3;
						}
						else
						{
							num2 = 0;
						}
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0299;
							default:
								if (list.Count != 0)
								{
									num2 = 1;
									continue;
								}
								goto IL_028d;
							case 1:
								if (!((NewbieGuideComponent)(newbieGuideComponent)).IsMaxPressureNotShow())
								{
									num2 = 6;
									continue;
								}
								goto IL_028d;
							case 4:
								((ETTask)(eTTask)).GetResult();
								break;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 5:
								eTTask = ((ETTask)(((CultivationMainView)(CS$<>8__locals2)).GoToWatchSelection())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0299;
							case 6:
								{
									string format = YIUIL10N.GetText((((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).PressureMaxAttentionTextID));
									string arg = string.Join(Lang.GetText((300671), (((byte)(0))) != 0), list);
									string text = ((string)(string.Format(format, arg))).ToStyle((ETextStyle)(1), (((byte)(1))) != 0);
									Action<CommonPopupCallbackData> action = (CommonPopupCallbackData data) =>
									{
										int num6 = 0;
										while (true)
										{
											switch (num6)
											{
											default:
												if (data.style != (MessageBoxStyle)(1))
												{
													return;
												}
												break;
											case 1:
												((ETTask)(((CultivationMainView)(CS$<>8__locals2)).GoToWatchSelection())).Coroutine();
												return;
											}
											num6 = 1;
										}
									};
									int num3 = 7;
									string text2 = Lang.GetText((300672), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									string text3 = Lang.GetText((300673), (((byte)(0))) != 0);
									string text4 = Lang.GetText((300674), (((byte)(0))) != 0);
									int num4 = 1;
									int num5 = 0;
									TraceRt.ViewEnter((321374483));
									UIHelper.ShowMessagePopup((string)(text), (Action<CommonPopupCallbackData>)(action), (MessageBoxStyle)(num3), (string)(text2), (string)(text3), (string)(text4), (((byte)num4)) != 0, (null), (CommonPopupState)(num5));
									TraceRt.ViewExit();
									break;
								}
								IL_028d:
								num2 = 5;
								continue;
								IL_0299:
								num2 = 4;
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
								((IDisposable)<__maxPressureCharacters>5__2/*cast due to constrained. prefix*/).Dispose();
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
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<__maxPressureCharacters>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__maxPressureCharacters>5__2 = default;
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

		private YIUI_PhoneComponent phoneComp;

		private CoroutineHandle coroutineHandle;

		private const string Btn_Arrange = "安排日程";

		private const string Btn_Ready = "准备出发";

		private const string Btn_Match = "前往比赛";

		private const int TextStoreUpLockID = 300730;

		private const int Btn_ScheduleAudio = 30014;

		private bool isScheduleConfirmed;

		private const int LiveNoRequirePopContent = 300158;

		private const int LiveNoRequirePopCancel = 300159;

		private const int LiveNoRequirePopConfirm = 300160;

		private List<Item_Cultivation_Head> _avatarComponents = new List<Item_Cultivation_Head>();

		protected override void Initialize()
		{
			((CultivationMainView)(this)).InitAvatarComponents();
			((CultivationMainView)(this)).InitShowPlayerRoleID();
			((CultivationMainView)(this)).InitLiveNoRequiredTip();
			((CultivationMainView)(this)).InitGoToLiveTip();
			((Btn_Common_Big)(((CultivationMainViewBase)(this)).u_UIBtn_Common_Big)).SetBtnAsyncAction((Func<ETTask>)(new Func<ETTask>(OnEventScheduleAction)));
			((CultivationMainViewBase)(this)).u_ComBtn_ShopUIButton.btnAudioId = 30014;
			((CultivationMainViewBase)(this)).u_ComBtn_Shop_UpgradeUIButton.btnAudioId = 30014;
			phoneComp = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>();
			((BindableProperty<bool>)(phoneComp.HasRedPoint)).RegisterWithInitValue((Action<bool>)(new Action<bool>(OnPhoneRedPointChange)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_AfterCloseBoardEditor>)(new Action<Evt_AfterCloseBoardEditor>(OnAfterCloseBoardEditor)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_AfterCloseStoreUpgrade>)(new Action<Evt_AfterCloseStoreUpgrade>(OnAfterCloseStoreUpgrade)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_ReflectionShopCardUpgraded>)(new Action<Evt_ReflectionShopCardUpgraded>(OnReflectionShopCardUpgraded)), (((byte)(0))) != 0);
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterPositionChanged>)(new Action<Evt_CultivationCharacterPositionChanged>(OnCharacterPositionChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterFormChanged>)(new Action<Evt_CultivationCharacterFormChanged>(OnCharacterFormChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationRatingChanged>)(new Action<Evt_CultivationRatingChanged>(OnRatingChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationUpdateScheduleConfirmState>)(new Action<Evt_UI_CultivationUpdateScheduleConfirmState>(OnRefreshScheduleConfirmState)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationInquiryChanged>)(new Action<Evt_CultivationInquiryChanged>(OnRefreshInquiryRedDot)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterAttributesChanged>)(new Action<Evt_CultivationCharacterAttributesChanged>(OnCharacterAttributesChangedRefreshCellboxTip)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CellboxCellUnlocked>)(new Action<Evt_CellboxCellUnlocked>(OnCellboxCellUnlocked)), (((byte)(0))) != 0);
			((CultivationMainView)(this)).UpdateCellboxClickTip();
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterPositionChanged>)(new Action<Evt_CultivationCharacterPositionChanged>(OnCharacterPositionChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterFormChanged>)(new Action<Evt_CultivationCharacterFormChanged>(OnCharacterFormChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationRatingChanged>)(new Action<Evt_CultivationRatingChanged>(OnRatingChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationUpdateScheduleConfirmState>)(new Action<Evt_UI_CultivationUpdateScheduleConfirmState>(OnRefreshScheduleConfirmState)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationInquiryChanged>)(new Action<Evt_CultivationInquiryChanged>(OnRefreshInquiryRedDot)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterAttributesChanged>)(new Action<Evt_CultivationCharacterAttributesChanged>(OnCharacterAttributesChangedRefreshCellboxTip)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CellboxCellUnlocked>)(new Action<Evt_CellboxCellUnlocked>(OnCellboxCellUnlocked)));
		}

		protected override void OnDestroy()
		{
						goto __obf_state_789_default;
			__obf_state_789_0:
				Timing.KillCoroutines((coroutineHandle));
				coroutineHandle = default;
				goto IL_0051;
			__obf_state_789_3:
				((BindableProperty<bool>)(phoneComp.HasRedPoint)).UnRegister((Action<bool>)(new Action<bool>(OnPhoneRedPointChange)));
				goto IL_007c;
			__obf_state_789_default:
				if (phoneComp != null)
				{
					goto __obf_state_789_3;
				}
				goto IL_007c;
			__obf_state_789_2:
				if ((coroutineHandle) != (default))
				{
					goto __obf_state_789_0;
				}
				goto IL_0051;
			__obf_state_789_1:
				{
					((Btn_Common_Big)(((CultivationMainViewBase)(this)).u_UIBtn_Common_Big)).RemoveAllBtnActions();
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_AfterCloseBoardEditor>)(new Action<Evt_AfterCloseBoardEditor>(OnAfterCloseBoardEditor)));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_AfterCloseStoreUpgrade>)(new Action<Evt_AfterCloseStoreUpgrade>(OnAfterCloseStoreUpgrade)));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_ReflectionShopCardUpgraded>)(new Action<Evt_ReflectionShopCardUpgraded>(OnReflectionShopCardUpgraded)));
					return;
				}
			IL_0051:
				goto __obf_state_789_1;
			IL_007c:
				goto __obf_state_789_2;


		}

		private void OnPhoneRedPointChange(bool isOn)
		{
			int num;
			if (isOn)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0071;
			IL_0071:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				default:
					if (!phoneComp.IsOpen)
					{
						goto IL_0030;
					}
					break;
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((PhoneConst.Play_ui_system_phone_message_receive_outside), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					break;
				case 2:
					((GameObject)(((UnityEngine.Component)(((CultivationMainViewBase)(this)).u_ComImgPhoneRedPointImage)).gameObject)).SetActive(((isOn ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				break;
				IL_0030:
				num = 0;
			}
			goto IL_0071;
		}

		[IteratorStateMachine(typeof(<DelayShowPhoneRedPoint>d__13))]
		private IEnumerator<float> DelayShowPhoneRedPoint(float delayTime)
		{
			return new <DelayShowPhoneRedPoint>d__13(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this,
				delayTime = delayTime
			};
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__15))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__16))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventInvestigateAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CultivationSurveyPanel, CultivationSurveyPanelData>((CultivationSurveyPanelData)(new CultivationSurveyPanelData
			{
				Info = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetInquiryInfo()
			}), (EWindowOpenOption)(0)))).Coroutine();
		}

		protected override void OnEventPhoneAction()
		{
			PhoneOpenHelper.OpenPhone();
		}

		protected override void OnEventPrepareAction()
		{
			((ETTask)(((CultivationMainView)(this)).ShowPreBattle())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnEventScheduleAction>d__20))]
		private unsafe ETTask OnEventScheduleAction()
		{
			<OnEventScheduleAction>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClickLiveNoRequiredTip()
		{
			switch (0)
			{
			default:
			{
				CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
				CultivationScheduleComponent cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
				using IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetScheduledCharacters((cfg.Cultivation.ECharacterScheduleType)(2)).GetEnumerator();
								goto __obf_state_790_0;
				__obf_state_790_default:
					{
						CultivationCharacterData current = enumerator.Current;
						((CultivationScheduleComponent)(cultivationScheduleComponent)).SetEditingCharacterPosition((current.Position), (((byte)(1))) != 0, (((byte)(0))) != 0, (2));
						return;
					}
				__obf_state_790_0:
					if (enumerator.MoveNext())
					{
						goto __obf_state_790_default;
					}
					return;


			}
			}
		}

		private void OnClickGoToLive()
		{
			CultivationScheduleComponent cultivationScheduleComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
			((CultivationScheduleComponent)(cultivationScheduleComponent)).SetEditingCharacterPosition((((CultivationScheduleComponent)(cultivationScheduleComponent)).GetDefaultEditingCharacterPosition()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (2));
		}

		[AsyncStateMachine(typeof(<OnAllCharactersMatchPrepared>d__23))]
		private unsafe ETTask OnAllCharactersMatchPrepared()
		{
			<OnAllCharactersMatchPrepared>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ValidateMatchCondition>d__24))]
		private unsafe ETTask ValidateMatchCondition()
		{
			<ValidateMatchCondition>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool WinningPointsPop()
		{
			int num = 4;
			int num2 = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 0:
				{
					num3 = num2;
					int points = ((CultivationScriptComponent)(cultivationScriptComponent)).GetWinningPoints();
					int threshold = ((CultivationScriptComponent)(cultivationScriptComponent)).GetWinningPointsThreshold();
					int remaining = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetRemainFriendMatchDayCount();
					PopupData popupData = new PopupData
					{
						PopupState = (CommonPopupState)(1),
						Title = Lang.GetText((300234), (((byte)(0))) != 0),
						OkLabel = "前往比赛",
						CancelLabel = Lang.GetText((ExprUtility.Multiply((21245143), (661261612))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
						ContentPrefabPath = "VGameUI/CultivationMain/Prefabs/Items/Item_WinningPointsContent.prefab",
						UIType = typeof(Item_WinningPointsContent),
						SetupUIAction = (object ui) =>
						{
							((Item_WinningPointsContent)((Item_WinningPointsContent)ui)).SetData((points), (threshold), (remaining));
						},
						Callback = (MessageBoxStyle style, Func<ETTask> close) =>
						{
														goto __obf_state_791_default;
							__obf_state_791_0:
								((ETTask)(((CultivationMainView)(this)).GoToMatchPrepare())).Coroutine();
								goto IL_0061;
							__obf_state_791_default:
								((ETTask)(close())).Coroutine();
								if (style == (MessageBoxStyle)(1))
								{
									goto __obf_state_791_0;
								}
								goto IL_0061;
							__obf_state_791_1:
								{
									return ETTask.CompletedTask;
								}
							IL_0061:
								goto __obf_state_791_1;


						}
					};
					TraceRt.ViewEnter((67531349));
					UIHelper.ShowPopup((PopupData)(popupData));
					TraceRt.ViewExit();
					goto IL_01d2;
				}
				default:
					num = (((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).IsNewbieScript() ? 2 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cultivationArchiveComponent = ((CultivationComponent)(cultivationComponent)).ArchiveComp();
					cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					num3 = (int)((CultivationComponent)(cultivationComponent)).GetScheduleType();
					if (num3 == 3)
					{
						num2 = num3;
						num = 0;
						break;
					}
					goto IL_01d2;
				}
				case 1:
					{
						return num2 == 3;
					}
					IL_01d2:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<GoToMatchPrepare>d__26))]
		private unsafe ETTask GoToMatchPrepare()
		{
			<GoToMatchPrepare>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnAllCharactersScheduleConfirmed>d__27))]
		private unsafe ETTask OnAllCharactersScheduleConfirmed()
		{
			<OnAllCharactersScheduleConfirmed>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ValidateOverPressure>d__28))]
		private unsafe ETTask ValidateOverPressure()
		{
			<ValidateOverPressure>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GoToWatchSelection>d__29))]
		private unsafe ETTask GoToWatchSelection()
		{
			<GoToWatchSelection>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnEventSelectCharacterAction(int p1)
		{
			((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).SetEditingCharacterPosition((p1), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (1));
		}

		protected override void OnEventCellBoxAction()
		{
			((ETTask)(((CultivationMainView)(this)).AsyncCellBoxAction())).Coroutine();
		}

		[AsyncStateMachine(typeof(<AsyncCellBoxAction>d__32))]
		protected unsafe ETTask AsyncCellBoxAction()
		{
			<AsyncCellBoxAction>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventCoreShopAction>d__33))]
		protected unsafe override ETTask OnEventCoreShopAction()
		{
			<OnEventCoreShopAction>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ShowLiveNoRequirePop()
		{
			string content = ((string)(YIUIL10N.GetText((300158)))).ToStyle((ETextStyle)(1), (((byte)(1))) != 0);
			CommonPopupData commonPopupData = new CommonPopupData
			{
				Title = "提示",
				Style = (MessageBoxStyle)3,
				Content = content,
				Callback = OnLiveNoRequirePopCallback,
				CommonPopupState = (CommonPopupState)(0),
				CancelData = new BtnUseModeData
				{
					UseCutDown = ((byte)(1) != 0),
					BtnText = YIUIL10N.GetText((300159)),
					CutDownTime = 3
				},
				OkLabel = YIUIL10N.GetText((300160))
			};
			TraceRt.ViewEnter((41055549));
			UIHelper.ShowCommonPopup((CommonPopupData)(commonPopupData));
			TraceRt.ViewExit();
		}

		private void OnLiveNoRequirePopCallback(CommonPopupCallbackData data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((data.style == (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 1);
					break;
				case 3:
					((ETTask)(((CultivationMainView)(this)).OnAllCharactersScheduleConfirmed())).Coroutine();
					return;
				case 1:
					if (data.style == (MessageBoxStyle)2)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					((CultivationMainView)(this)).OnClickLiveNoRequiredTip();
					return;
				}
			}
		}

		protected override void OnEventExperienceUpAction()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = (ReflectionCardShopComponentSystem.IsUpgradeUnlocked((ReflectionCardShopComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ReflectionCardShopComp())) ? 0 : 1);
					break;
				case 0:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<StoreUpgradePanel>((EWindowOpenOption)(0)))).Coroutine();
					return;
				case 1:
				{
					int num2 = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).UnlockChessCardUpgradeShopLevel;
					string text = ZString.Format((string)(Lang.GetText((300730), (((byte)(0))) != 0)), (num2));
					int num3 = 0;
					int num4 = 0;
					TraceRt.ViewEnter((339691390));
					UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}

		private void InitShowPlayerRoleID()
		{
			((TMP_Text)(((CultivationMainViewBase)(this)).u_ComTxt_RoleIDTextMeshProUGUI)).text = (string)(ZString.Format((string)("ID:{0}"), (string)(((PlayerComponent)(((Entity)(YIUIComponent.ClientScene)).PlayerComp())).Name)));
		}

		private void InitGoToLiveTip()
		{
			((Item_GoLive)(((CultivationMainViewBase)(this)).u_UIItem_GoLive)).SetData((System.Action)(new System.Action(OnClickGoToLive)));
		}

		private void InitLiveNoRequiredTip()
		{
			((Tips_NotAchieved)(((CultivationMainViewBase)(this)).u_UITips_NotAchieved)).SetData((string)(Lang.GetText((300162), (((byte)(0))) != 0)), (System.Action)(new System.Action(OnClickLiveNoRequiredTip)));
		}

		private void InitAvatarComponents()
		{
			_avatarComponents = new List<Item_Cultivation_Head>
			{
				((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_1,
				((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_2,
				((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_3,
				((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_4
			};
			((CultivationMainView)(this)).SetAvatarComponentActive((((byte)(0))) != 0);
		}

		private void SetAvatarComponentActive(bool active)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
					if (num2 < _avatarComponents.Count)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((CultivationMainView)(this)).SetAvatarComponentActive((num2), ((active ? ((byte)1) : ((byte)0))) != 0);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				num = 1;
			}
		}

		private void SetAvatarComponentActive(int position, bool active)
		{
			Transform transform = default;
						goto __obf_state_792_default;
			__obf_state_792_0:
				transform = ((Transform)(_avatarComponents[position].OwnerRectTransform)).parent;
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_792_2;
				}
				return;
			__obf_state_792_default:
				if (position < 0)
				{
					return;
				}
				goto __obf_state_792_1;
			__obf_state_792_2:
				((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_792_1:
				if (position >= _avatarComponents.Count)
				{
					return;
				}
				goto __obf_state_792_0;


		}

		public void Update()
		{
			((CultivationMainView)(this)).UpdateShopButton();
			((CultivationMainView)(this)).UpdateScheduleButton();
			((CultivationMainView)(this)).UpdateRatingItem();
			((CultivationMainView)(this)).UpdateInvestigateButton();
			((CultivationMainView)(this)).UpdateSupportButton();
			((CultivationMainView)(this)).UpdateInquiryRedDotCount();
			((CultivationMainView)(this)).UpdateCharactersScheduleState();
			((CultivationMainView)(this)).RefreshHudUnlock();
			((CultivationMainView)(this)).UpdateLiveTip();
		}

		private void RefreshHudUnlock()
		{
			bool flag = CultivationHudUnlockUtil.IsNewbieFirstScript();
			((GameObject)(((UnityEngine.Component)(((CultivationMainViewBase)(this)).u_ComBtn_CellboxRectTransform)).gameObject)).SetActive(((CultivationHudUnlockUtil.IsCellBoxUnlocked() ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationMainViewBase)(this)).u_ComBtn_PrepareUIButton)).gameObject)).SetActive(((CultivationHudUnlockUtil.IsPrepareUnlocked() ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationMainViewBase)(this)).u_ComBtn_PhoneUIButton)).gameObject)).SetActive(((CultivationHudUnlockUtil.IsPhoneUnlocked() ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_TeamInfoBoardBase)(((CultivationMainViewBase)(this)).u_UIItem_TeamInfoBoard)).u_ComLeagueRatingUIButton)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_TeamInfoBoardBase)(((CultivationMainViewBase)(this)).u_UIItem_TeamInfoBoard)).u_ComTeamBoardUIButton)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
			((CultivationMainView)(this)).UpdateCellboxClickTip();
		}

		private void UpdateInquiryRedDotCount()
		{
			(int, bool) tuple = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetInvestigateRedDotCount();
			((GameObject)(((UnityEngine.Component)(((CultivationMainViewBase)(this)).u_ComRedDotRectTransform)).gameObject)).SetActive((((tuple.Item1 > 0) ? ((byte)1) : ((byte)0))) != 0);
			((TMP_Text)(((CultivationMainViewBase)(this)).u_ComRedDotCountText)).text = (string)(tuple.Item1.ToString());
			((GameObject)(((UnityEngine.Component)(((CultivationMainViewBase)(this)).u_ComGreyRectTransform)).gameObject)).SetActive(((tuple.Item2 ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationMainViewBase)(this)).u_ComRedRectTransform)).gameObject)).SetActive(((((tuple.Item2 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void UpdateShopButton()
		{
			int num = 2;
			CultivationMainView cultivationMainView = default;
			CultivationMainView cultivationMainView3 = default;
			CultivationMainView cultivationMainView6 = default;
			int num5 = default;
			ReflectionCardShopComponent reflectionCardShopComponent = default;
			CultivationMainView cultivationMainView4 = default;
			int num3 = default;
			bool flag = default;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				CultivationMainView cultivationMainView5;
				int num4;
				CultivationMainView cultivationMainView2;
				int num2;
				switch (num)
				{
				case 7:
					cultivationMainView5 = cultivationMainView;
					num4 = 1;
					goto IL_01bb;
				case 3:
					cultivationMainView5 = cultivationMainView;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01bb;
				case 5:
					cultivationMainView2 = cultivationMainView3;
					num2 = 1;
					goto IL_018f;
				case 0:
					((CultivationMainViewBase)(cultivationMainView6)).ApplyStateUnlock((CultivationMainViewBase.EUnlock)(num5));
					((TMP_Text)(((CultivationMainViewBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetUpgradedCount()), (((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetMaxUpgradeCount())));
					((TMP_Text)(((CultivationMainViewBase)(this)).u_ComTextShopLevelTextMeshProUGUI)).SetText((reflectionCardShopComponent.Level));
					return;
				case 4:
					cultivationMainView2 = cultivationMainView3;
					num2 = 0;
					goto IL_018f;
				case 1:
					((CultivationMainViewBase)(cultivationMainView4)).ApplyStateBtn((CultivationMainViewBase.EBtn)(num3));
					if (flag)
					{
						num = 6;
						continue;
					}
					return;
				case 6:
					{
						reflectionCardShopComponent = ((CultivationComponent)(cultivationComponent)).ReflectionCardShopComp();
						if (!ReflectionCardShopComponentSystem.IsUpgradeUnlocked((ReflectionCardShopComponent)(reflectionCardShopComponent)))
						{
							cultivationMainView = this;
							num = 7;
						}
						else
						{
							cultivationMainView = this;
							num = 3;
						}
						continue;
					}
					IL_018f:
					num3 = num2;
					cultivationMainView4 = cultivationMainView2;
					num = 1;
					continue;
					IL_01bb:
					num5 = num4;
					cultivationMainView6 = cultivationMainView5;
					num = 0;
					continue;
				}
				cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
				flag = CultivationHudUnlockUtil.CanShowShop();
				((GameObject)(((UnityEngine.Component)(((CultivationMainViewBase)(this)).u_ComCultivationShopRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				if (!flag)
				{
					cultivationMainView3 = this;
					num = 4;
				}
				else
				{
					cultivationMainView3 = this;
					num = 5;
				}
			}
		}

		private void UpdateScheduleButton()
		{
			int num = 11;
			Btn_Common_Big btn_Common_Big3 = default;
			int num5 = default;
			Btn_Common_Big btn_Common_Big5 = default;
			CultivationComponent cultivationComponent = default;
			Btn_Common_Big btn_Common_Big6 = default;
			object obj = default;
			Btn_Common_Big btn_Common_Big = default;
			int num2 = default;
			while (true)
			{
				Btn_Common_Big btn_Common_Big2;
				string text;
				int num3;
				Btn_Common_Big btn_Common_Big4;
				int num4;
				switch (num)
				{
				case 9:
					btn_Common_Big2 = btn_Common_Big3;
					text = "准备出发";
					goto IL_0231;
				case 1:
				{
					int num6 = num5;
					((Btn_Common_Big)(((CultivationMainViewBase)(this)).u_UIBtn_Common_Big)).SetBtnAudio((num6));
					Btn_Common_Big btn_Common_Big8 = ((CultivationMainViewBase)(this)).u_UIBtn_Common_Big;
					if (!isScheduleConfirmed)
					{
						btn_Common_Big3 = btn_Common_Big8;
						num = 8;
					}
					else
					{
						btn_Common_Big3 = btn_Common_Big8;
						num = 9;
					}
					break;
				}
				case 7:
					num3 = ExprUtility.Multiply((-1048512837), (-636274648));
					goto IL_020a;
				case 8:
					btn_Common_Big2 = btn_Common_Big3;
					text = "安排日程";
					goto IL_0231;
				case 5:
					btn_Common_Big4 = btn_Common_Big5;
					num4 = 1;
					goto IL_025a;
				case 3:
					((Btn_Common_Big)(((CultivationMainViewBase)(this)).u_UIBtn_Common_Big)).SetBtnAudio((30014));
					((Btn_Common_Big)(((CultivationMainViewBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)("前往比赛"));
					((Btn_Common_Big)(((CultivationMainViewBase)(this)).u_UIBtn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(0));
					((CultivationMainView)(this)).SetAvatarComponentActive((((byte)(0))) != 0);
					return;
				default:
					cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					num = ((!CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((CultivationComponent)(cultivationComponent)).GetScheduleType()))) ? 2 : 3);
					break;
				case 6:
				{
					((Btn_Common_Big)(btn_Common_Big6)).SetBtnName((string)(obj));
					Btn_Common_Big btn_Common_Big7 = ((CultivationMainViewBase)(this)).u_UIBtn_Common_Big;
					if (!isScheduleConfirmed)
					{
						btn_Common_Big5 = btn_Common_Big7;
						num = 5;
					}
					else
					{
						btn_Common_Big5 = btn_Common_Big7;
						num = 0;
					}
					break;
				}
				case 4:
					num3 = ExprUtility.Multiply((1966246577), (1069259934));
					goto IL_020a;
				case 0:
					btn_Common_Big4 = btn_Common_Big5;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_025a;
				case 2:
				{
					CultivationScheduleComponent cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					isScheduleConfirmed = ((CultivationScheduleComponent)(cultivationScheduleComponent)).IsAllCharacterScheduleConfirmed();
					num = (isScheduleConfirmed ? 7 : 4);
					break;
				}
				case 10:
					{
						((Btn_Common_Big)(btn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(num2));
						((CultivationMainView)(this)).UpdateCharacters();
						return;
					}
					IL_020a:
					num5 = num3;
					num = 1;
					break;
					IL_0231:
					obj = text;
					btn_Common_Big6 = btn_Common_Big2;
					num = 6;
					break;
					IL_025a:
					num2 = num4;
					btn_Common_Big = btn_Common_Big4;
					num = 10;
					break;
				}
			}
		}

		private void UpdateLiveTip()
		{
			int num = 1;
			Tips_NotAchieved tips_NotAchieved3 = default;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			Tips_NotAchieved tips_NotAchieved = default;
			int num2 = default;
			while (true)
			{
				Tips_NotAchieved tips_NotAchieved2;
				int num3;
				switch (num)
				{
				case 3:
					tips_NotAchieved2 = tips_NotAchieved3;
					num3 = (((CultivationScheduleComponent)(cultivationScheduleComponent)).HasLiveCharacterNoRequired() ? 1 : 0);
					goto IL_0083;
				case 2:
					tips_NotAchieved2 = tips_NotAchieved3;
					num3 = 0;
					goto IL_0083;
				case 0:
					{
						((UIBase)(tips_NotAchieved)).SetActive((((byte)num2)) != 0);
						((UIBase)(((CultivationMainViewBase)(this)).u_UIItem_GoLive)).SetActive(((((CultivationMainView)(this)).ShowGoToLive() ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0083:
					num2 = num3;
					tips_NotAchieved = tips_NotAchieved2;
					num = 0;
					continue;
				}
				cultivationScheduleComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
				Tips_NotAchieved tips_NotAchieved4 = ((CultivationMainViewBase)(this)).u_UITips_NotAchieved;
				if (isScheduleConfirmed)
				{
					tips_NotAchieved3 = tips_NotAchieved4;
					num = 3;
				}
				else
				{
					tips_NotAchieved3 = tips_NotAchieved4;
					num = 2;
				}
			}
		}

		private bool ShowGoToLive()
		{
			int num = 1;
			CultivationScriptComponent cultivationScriptComponent2 = default;
			Func<CultivationCharacterData, bool> func = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			while (true)
			{
				CultivationScriptComponent cultivationScriptComponent3;
				Func<CultivationCharacterData, bool> func2;
				switch (num)
				{
				case 0:
					cultivationScriptComponent3 = cultivationScriptComponent2;
					func2 = (<>c.<>9__53_0 = (CultivationCharacterData x) => ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2)));
					goto IL_0105;
				case 3:
					if (((CultivationScriptComponent)(cultivationScriptComponent2)).GetCharacterCount((Func<CultivationCharacterData, bool>)(func)) <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					goto IL_0064;
				case 5:
					return CultivationHudUnlockUtil.IsLiveUnlocked();
				case 6:
					cultivationScriptComponent3 = cultivationScriptComponent;
					func2 = <>c.<>9__53_0;
					if (func2 == null)
					{
						func = func2;
						cultivationScriptComponent2 = cultivationScriptComponent3;
						num = 0;
						break;
					}
					goto IL_0105;
				case 2:
					if (isScheduleConfirmed)
					{
						num = 6;
						break;
					}
					goto IL_0064;
				default:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cfg.Cultivation.EScheduleType eScheduleType = ((CultivationComponent)(cultivationComponent)).GetScheduleType();
					cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					if (!CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)eScheduleType)))
					{
						num = 2;
						break;
					}
					goto IL_0064;
				}
				case 4:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0105:
					func = func2;
					cultivationScriptComponent2 = cultivationScriptComponent3;
					num = 3;
					break;
					IL_0064:
					num = 4;
					break;
				}
			}
		}

		private void UpdateCharacters()
		{
			switch (0)
			{
			default:
			{
				((CultivationMainView)(this)).SetAvatarComponentActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				using IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetDayCharacters().GetEnumerator();
				CultivationCharacterData current = default;
				int position = default;
				while (true)
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							current = enumerator.Current;
							position = current.Position;
							if (position < _avatarComponents.Count)
							{
								num = 2;
								continue;
							}
							break;
						case 1:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							return;
						case 2:
							((CultivationMainView)(this)).SetAvatarComponentActive((position), (((byte)(1))) != 0);
							((Item_Cultivation_Head)(_avatarComponents[position])).Init((Action<int>)(new Action<int>(OnEventSelectCharacterAction)), (position), (current.StoryCharacterID), (cfg.ip_character.IPCharacterEnum)((int)current.IP));
							break;
						}
						break;
					}
				}
			}
			}
		}

		private void UpdateCharactersScheduleState()
		{
			switch (0)
			{
			default:
			{
				using IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetDayCharacters().GetEnumerator();
				CultivationCharacterData current = default;
				int position = default;
				while (true)
				{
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
							return;
						default:
							current = enumerator.Current;
							position = current.Position;
							if (position < _avatarComponents.Count)
							{
								num = 1;
								continue;
							}
							break;
						case 1:
							((Item_Cultivation_Head)(_avatarComponents[position])).Update((current.StoryCharacterID), ((current.IsScheduleConfirmed ? ((byte)1) : ((byte)0))) != 0, (cfg.ip_character.IPCharacterEnum)((int)current.IP));
							break;
						}
						break;
					}
				}
			}
			}
		}

		private void UpdateRatingItem()
		{
			CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
			var (text, text2) = CultivationUtil.GetTeamNameConfig((((CultivationComponent)(cultivationComponent)).GetTeamID()));
			((Item_TeamInfoBoard)(((CultivationMainViewBase)(this)).u_UIItem_TeamInfoBoard)).UpdateTeamNameAndIcon((string)(text), (string)(text2));
			CultivationRatingData cultivationRatingData = ((CultivationComponent)(cultivationComponent)).GetRating();
			((Item_TeamInfoBoard)(((CultivationMainViewBase)(this)).u_UIItem_TeamInfoBoard)).UpdateRatingGradeName((cultivationRatingData.NameTextID), (cultivationRatingData.Level));
			((Item_TeamInfoBoard)(((CultivationMainViewBase)(this)).u_UIItem_TeamInfoBoard)).UpdateRatingScore((cultivationRatingData.Score));
		}

		private void UpdateInvestigateButton()
		{
			((GameObject)(((UnityEngine.Component)(((CultivationMainViewBase)(this)).u_ComCultivationInquiryRectTransform)).gameObject)).SetActive(((CultivationHudUnlockUtil.IsInvestigateUnlocked() ? ((byte)1) : ((byte)0))) != 0);
		}

		private void UpdateSupportButton()
		{
		}

		private void OnRefreshInquiryRedDot(Evt_CultivationInquiryChanged evt)
		{
			((CultivationMainView)(this)).UpdateInquiryRedDotCount();
		}

		private void OnRefreshScheduleConfirmState(Evt_UI_CultivationUpdateScheduleConfirmState evt)
		{
			((CultivationMainView)(this)).UpdateCharactersScheduleState();
		}

		private void OnCharacterPositionChanged(Evt_CultivationCharacterPositionChanged evt)
		{
			((CultivationMainView)(this)).UpdateScheduleButton();
		}

		private void OnCharacterFormChanged(Evt_CultivationCharacterFormChanged evt)
		{
			((CultivationMainView)(this)).UpdateScheduleButton();
		}

		private unsafe void OnRatingChanged(Evt_CultivationRatingChanged evt)
		{
			((Item_TeamInfoBoard)(((CultivationMainViewBase)(this)).u_UIItem_TeamInfoBoard)).UpdateRatingGradeName((((Evt_CultivationRatingChanged*)((nint)(&evt)))->ChangeInfo.NextRatingGradeName), (((Evt_CultivationRatingChanged*)((nint)(&evt)))->ChangeInfo.NextRatingGradeLevel));
			((Item_TeamInfoBoard)(((CultivationMainViewBase)(this)).u_UIItem_TeamInfoBoard)).UpdateRatingScore((((Evt_CultivationRatingChanged*)((nint)(&evt)))->ChangeInfo.NextRatingScore));
		}

		[AsyncStateMachine(typeof(<ShowPreBattle>d__64))]
		private unsafe ETTask ShowPreBattle()
		{
			<ShowPreBattle>d__64 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateCellboxClickTip()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(((CultivationMainViewBase)(this)).u_ComImgCellboxRedPointRectTransform) == (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 1:
					Log.Warning((string)("[CultivationMainView] u_ComImgCellboxRedPointRectTransform is null, skip UpdateCellboxClickTip"));
					return;
				case 2:
					CultivationViewUtil.UpdateCellboxClickTip((GameObject)(((UnityEngine.Component)(((CultivationMainViewBase)(this)).u_ComImgCellboxRedPointRectTransform)).gameObject));
					return;
				}
			}
		}

		private void OnCharacterAttributesChangedRefreshCellboxTip(Evt_CultivationCharacterAttributesChanged evt)
		{
			((CultivationMainView)(this)).UpdateCellboxClickTip();
		}

		private void OnCellboxCellUnlocked(Evt_CellboxCellUnlocked evt)
		{
			((CultivationMainView)(this)).UpdateCellboxClickTip();
		}

		private void OnAfterCloseBoardEditor(Evt_AfterCloseBoardEditor evt)
		{
			((CultivationMainView)(this)).UpdateCellboxClickTip();
			((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).NetworkComp())).RequestCultivateCellBoxCalTask())).Coroutine();
		}

		private void OnAfterCloseStoreUpgrade(Evt_AfterCloseStoreUpgrade evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!evt.UpgradedAny)
					{
						return;
					}
					break;
				case 0:
					((CultivationMainView)(this)).UpdateCellboxClickTip();
					((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).NetworkComp())).RequestCultivateCellBoxCalTask())).Coroutine();
					return;
				}
				num = 0;
			}
		}

		private void OnReflectionShopCardUpgraded(Evt_ReflectionShopCardUpgraded evt)
		{
			((CultivationMainView)(this)).UpdateShopButton();
		}
	}
}
