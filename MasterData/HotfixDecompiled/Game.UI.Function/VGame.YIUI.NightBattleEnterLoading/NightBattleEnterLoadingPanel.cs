namespace VGame.YIUI.NightBattleEnterLoading
{
	[PanelEvent]
	public sealed class NightBattleEnterLoadingPanel : NightBattleEnterLoadingPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightBattleEnterLoadingPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightBattleEnterLoadingPanel nightBattleEnterLoadingPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 10, 
						3 => 3, 
						2 => 2, 
						1 => 5, 
						_ => 7, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02af;
						case 11:
						{
							((ETTask)(eTTask)).GetResult();
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<EBeforeLoadingAnimationMode> evt_ShowUIPanel = new Evt_ShowUIPanel<EBeforeLoadingAnimationMode>
							{
								PanelName = "BeforeBattleAnimationPanel",
								p1 = (EBeforeLoadingAnimationMode)ExprUtility.Xor((-2097817526), (-2097817525))
							};
							TraceRt.ViewEnter((421396860));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(clientScene2), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_025f;
						}
						case 6:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0222;
						case 8:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((BeforeBattleAnimationPanel)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<BeforeBattleAnimationPanel>())).PlayAniShow())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_02af;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_040e;
						case 1:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30243), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((-2037962877), (-1165366112))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							eTTask = ((ETTask)(((UIAnimationAdapter)(((NightBattleEnterLoadingPanelBase)(nightBattleEnterLoadingPanel)).u_ComNightBattleEnterLoadingPanelUIAnimationAdapter)).Play((string)("UI_NightBattleEnterLoadingPanel_BgPnl_3_Show"), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_040e;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_025f;
						case 12:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((UIAnimationAdapter)(((NightBattleEnterLoadingPanelBase)(nightBattleEnterLoadingPanel)).u_ComNightBattleEnterLoadingPanelUIAnimationAdapter)).Play((string)("UI_NightBattleEnterLoadingPanel_BgPnl_3_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0222;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
								{
									PanelName = "BeforeBattleAnimationPanel"
								};
								TraceRt.ViewEnter((ExprUtility.Multiply((1474702935), (-17315781))));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseUIPanel));
								TraceRt.ViewExit();
								break;
							}
							IL_02af:
							num2 = 9;
							continue;
							IL_025f:
							num2 = 12;
							continue;
							IL_040e:
							num2 = 11;
							continue;
							IL_0222:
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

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
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0049;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0049;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
		private struct <OnOpenTween>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NightBattleEnterLoadingPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NightBattleEnterLoadingPanel nightBattleEnterLoadingPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 3);
					DungeonComponent dungeonComponent = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Add((-1614855944), (1614886119))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
							dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<DungeonComponent>();
							if (dungeonComponent != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_0193;
						default:
							num2 = ((num != (1)) ? 2 : 6);
							continue;
						case 8:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_BattleAudio evt_BattleAudio = new Evt_BattleAudio
							{
								stageType = (CommonState)3,
								dungeonID = ((DungeonComponent)(dungeonComponent)).GetDungeonID(),
								signalState = (SignalStateType)(0)
							};
							TraceRt.ViewEnter((108487232));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_BattleAudio));
							TraceRt.ViewExit();
							goto IL_0193;
						}
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f1;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_019f;
						case 5:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((UIAnimationAdapter)(((NightBattleEnterLoadingPanelBase)(nightBattleEnterLoadingPanel)).u_ComNightBattleEnterLoadingPanelUIAnimationAdapter)).Play((string)("UI_NightBattleEnterLoadingPanel_BgPnl_2_Show"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_019f;
						case 9:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((NightBattleEnterLoadingPanelBase)(nightBattleEnterLoadingPanel)).u_ComNightBattleEnterLoadingPanelUIAnimationAdapter)).Play((string)("UI_NightBattleEnterLoadingPanel_BgPnl_1_Show"), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00f1;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30241), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
								((ETTask)(((UIAnimationAdapter)(((NightBattleEnterLoadingPanelBase)(nightBattleEnterLoadingPanel)).u_ComNightBattleEnterLoadingPanelUIAnimationAdapter)).Play((string)("UI_NightBattleEnterLoadingPanel_BgPnl_2_Loop"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
								break;
							}
							IL_0193:
							num2 = 7;
							continue;
							IL_019f:
							num2 = 1;
							continue;
							IL_00f1:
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

		private const string ShowAnimStage1 = "UI_NightBattleEnterLoadingPanel_BgPnl_1_Show";

		private const string ShowAnimStage2 = "UI_NightBattleEnterLoadingPanel_BgPnl_2_Show";

		private const string ShowAnimLoop = "UI_NightBattleEnterLoadingPanel_BgPnl_2_Loop";

		private const string CloseAnimStage1 = "UI_NightBattleEnterLoadingPanel_BgPnl_3_Show";

		private const string CloseAnimStage2 = "UI_NightBattleEnterLoadingPanel_BgPnl_3_Hide";

		private const int Stage1SoundId = 30175;

		private const int Stage2SoundId = 30176;

		private const int LoopSoundId = 30241;

		private const int LoopEndId = 30243;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((UnityEngine.UI.Slider)(((NightBattleEnterLoadingPanelBase)(this)).u_ComSliderSlider)).value = (1913848805);
			((TMP_Text)(((NightBattleEnterLoadingPanelBase)(this)).u_ComTxt_ProgressTextMeshProUGUI)).text = (string)("0%");
			((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_LoadingProgress>)(new Action<Evt_LoadingProgress>(OnLoadingProgress)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_LoadingProgress>)(new Action<Evt_LoadingProgress>(OnLoadingProgress)));
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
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

		private void OnLoadingProgress(Evt_LoadingProgress loadingProgress)
		{
			int num = 3;
			float percent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!(percent > 1908845755))
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if (percent <= ((UnityEngine.UI.Slider)(((NightBattleEnterLoadingPanelBase)(this)).u_ComSliderSlider)).value)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((UnityEngine.UI.Slider)(((NightBattleEnterLoadingPanelBase)(this)).u_ComSliderSlider)).value = (percent);
					((TMP_Text)(((NightBattleEnterLoadingPanelBase)(this)).u_ComTxt_ProgressTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0:0}%"), (percent * -1148162845)));
					return;
				}
				percent = loadingProgress.Percent;
				if (!(percent < 1913848805))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
