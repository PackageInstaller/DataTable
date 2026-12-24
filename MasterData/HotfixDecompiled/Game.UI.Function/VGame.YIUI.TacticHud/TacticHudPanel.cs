namespace VGame.YIUI.TacticHud
{
	[PanelEvent]
	public sealed class TacticHudPanel : TacticHudPanelBase, IYIUIUpdate
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HoldWaitingBgAfterAllEnd>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TacticHudPanel <>4__this;

			public int token;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TacticHudPanel tacticHudPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (tacticHudPanel.bOpenWaitBG)
							{
								num2 = 2;
								continue;
							}
							goto IL_0138;
						default:
						{
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							tacticHudPanel.waitBgHold = BattleAPI.HoldPresentation((Scene)(scene), (3000));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((1500), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_006a;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006a;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((GameObject)(((UnityEngine.Component)(((TacticHudPanelBase)(tacticHudPanel)).u_ComWaitingBGRectTransform)).gameObject)).Active((((byte)(0))) != 0);
							tacticHudPanel.bOpenWaitBG = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto IL_0138;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (token == tacticHudPanel.waitBgToken)
							{
								num2 = 0;
								continue;
							}
							break;
						case 3:
							{
								((TacticHudPanel)(tacticHudPanel)).ReleaseWaitingBg();
								break;
							}
							IL_0138:
							num2 = 3;
							continue;
							IL_006a:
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
		private struct <OnCloseTween>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TacticHudPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TacticHudPanel tacticHudPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (tacticHudPanel.tweenClosing)
							{
								num2 = 3;
								continue;
							}
							break;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Animator)(((TacticHudPanelBase)(tacticHudPanel)).u_ComTacticHudPanelAnimator)).PlayAndWaitAnimation((tacticHudPanel.endHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00cb;
						case 3:
							((BasePanel)(tacticHudPanel)).SetVisiblie((((byte)(0))) != 0);
							break;
						case 2:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00cb;
							}
							IL_00cb:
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
		private struct <OnOpen>d__17 : IAsyncStateMachine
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
							goto IL_00e4;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00e4;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00e4:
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
		private struct <OnOpenTween>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TacticHudPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TacticHudPanel tacticHudPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((BasePanel)(tacticHudPanel)).SetVisiblie((((byte)(1))) != 0);
							eTTask = ((ETTask)(((Animator)(((TacticHudPanelBase)(tacticHudPanel)).u_ComTacticHudPanelAnimator)).PlayAndWaitAnimation((tacticHudPanel.showHash), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0154;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0154;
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
							IL_0154:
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
		private struct <OpenUI>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			private void MoveNext()
			{
				try
				{
					switch (0)
					{
					default:
					{
						YIUI_TacticHudComponent yIUI_TacticHudComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>();
						yIUI_TacticHudComponent.ForceShow = (byte)(0) != 0;
						((YIUI_TacticHudComponent)(yIUI_TacticHudComponent)).ChangeTactic();
						break;
					}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StartRoundStartCountDown>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TacticHudPanel <>4__this;

			public bool bDelay;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TacticHudPanel tacticHudPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 0);
					BattleWorldSnapshot battleWorldSnapshot = default;
					ETTask eTTask = default;
					double num3 = default;
					YIUI_TacticHudComponent yIUI_TacticHudComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							if (((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle)
							{
								num2 = 2;
								break;
							}
							goto end_IL_0037;
						case 2:
							((GameObject)(((UnityEngine.Component)(((TacticHudPanelBase)(tacticHudPanel)).u_ComWaitingBGRectTransform)).gameObject)).Active((((byte)(1))) != 0);
							goto end_IL_0037;
						case 5:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((400), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								break;
							}
							goto IL_0138;
						case 10:
						{
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							TraceRt.ViewEnter((60100459));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							if (tacticHudPanel.bOpenWaitBG && battleWorldSnapshot != null)
							{
								num2 = 3;
								break;
							}
							goto end_IL_0037;
						}
						case 9:
							((ETTask)(eTTask)).GetResult();
							goto IL_02d2;
						case 1:
						{
							((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref tacticHudPanel._roundStartCountDownId, (num3), (-690150853), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(tacticHudPanel.RoundStartCountDownCallback)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							string text = Mathf.Ceil(((float)num3)).ToString("F0");
							((TMP_Text)(((TacticHudPanelBase)(tacticHudPanel)).u_ComWaitingCountDownTextMeshProUGUI)).SetText((string)(text), (((byte)(1))) != 0);
							tacticHudPanel.bOpenWaitBG = (byte)(1) != 0;
							if (bDelay)
							{
								num2 = 5;
								break;
							}
							goto IL_02d2;
						}
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0138;
						case 6:
							num3 = yIUI_TacticHudComponent.WaitCountDownResidue;
							yIUI_TacticHudComponent.WaitCountDownResidue = 1124146265;
							goto IL_006f;
						default:
							((TacticHudPanel)(tacticHudPanel)).ReleaseWaitingBg();
							((TacticHudPanel)(tacticHudPanel)).StopRoundStartCountDown();
							num3 = -652000555;
							yIUI_TacticHudComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>();
							if (yIUI_TacticHudComponent != null)
							{
								num2 = 8;
								break;
							}
							goto IL_006f;
						case 8:
							{
								if (yIUI_TacticHudComponent.WaitCountDownResidue > 1124146265)
								{
									num2 = 6;
									break;
								}
								goto IL_006f;
							}
							IL_006f:
							num2 = 1;
							break;
							IL_02d2:
							num2 = 10;
							break;
							IL_0138:
							num2 = 9;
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

		public float cdTime;

		public float restTime;

		public bool bCountDown;

		public int postStoryID;

		public int preStoryID;

		public int waitStory;

		public bool bPreStroy;

		public int showHash = Animator.StringToHash((string)("TacticHudPanel_Start"));

		public int endHash = Animator.StringToHash((string)("TacticHudPanel_End"));

		public string showButtonHash = "UI_RoundEndVP_Show";

		public string normalButtonHash = "UI_RoundEndVP_Normal";

		public string endButtonHash = "UI_RoundEndVP_Hide";

		private int _roundStartCountDownId = -1;

		private bool bOpenWaitBG;

		private bool holdingWaitBg;

		private IDisposable waitBgHold;

		private int waitBgToken;

		protected override void Initialize()
		{
			int num = 5;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent6)).RegisterEvent((Action<Evt_TacticChangeStatusChanged>)(new Action<Evt_TacticChangeStatusChanged>(OnTacticChangeStatusChanged)), (((byte)(0))) != 0);
					goto case 10;
				case 9:
					num = 6;
					continue;
				case 6:
				{
					EventDispatcherComponent eventDispatcherComponent7 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent7 == null)
					{
						eventDispatcherComponent3 = eventDispatcherComponent7;
						num = 8;
					}
					else
					{
						eventDispatcherComponent3 = eventDispatcherComponent7;
						num = 3;
					}
					continue;
				}
				case 8:
					num = 2;
					continue;
				case 7:
				{
					EventDispatcherComponent eventDispatcherComponent5 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent5 == null)
					{
						eventDispatcherComponent4 = eventDispatcherComponent5;
						num = 11;
					}
					else
					{
						eventDispatcherComponent4 = eventDispatcherComponent5;
						num = 0;
					}
					continue;
				}
				case 10:
					num = 7;
					continue;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent4)).RegisterEvent<Evt_OnBattleEnd>((System.Action)(new System.Action(OnBattleEnd)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 11;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent2)).RegisterEvent((Action<Evt_CloseTeamEditor>)(new Action<Evt_CloseTeamEditor>(OnTeamEditorClose)), (((byte)(0))) != 0);
					goto case 9;
				case 11:
					num = 12;
					continue;
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent3)).RegisterEvent((Action<Evt_OnStoryGraphFinished>)(new Action<Evt_OnStoryGraphFinished>(OnStoryEnd)), (((byte)(0))) != 0);
					goto case 8;
				case 12:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 9;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 1;
					}
					continue;
				}
				case 2:
					((UnityEngine.Events.UnityEvent)(((Button)(((TacticHudPanelBase)(this)).u_ComW_EditeTeamButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickEditeTeam)));
					((GameObject)(((UnityEngine.Component)(((TacticHudPanelBase)(this)).u_ComWaitingBGRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					bOpenWaitBG = (byte)(0) != 0;
					return;
				}
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_ShowTeamEditorBtn>)(new Action<Evt_ShowTeamEditorBtn>(OnShowEditeBtn)), (((byte)(0))) != 0);
				EventDispatcherComponent eventDispatcherComponent8 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent8 == null)
				{
					eventDispatcherComponent6 = eventDispatcherComponent8;
					num = 10;
				}
				else
				{
					eventDispatcherComponent6 = eventDispatcherComponent8;
					num = 4;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			int num = 13;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent8 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent4 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent5 = eventDispatcherComponent4;
						num = 12;
					}
					else
					{
						eventDispatcherComponent5 = eventDispatcherComponent4;
						num = 1;
					}
					continue;
				}
				case 5:
					num = 0;
					continue;
				case 4:
					return;
				case 10:
					num = 3;
					continue;
				case 11:
					((EventDispatcherComponent)(eventDispatcherComponent7)).UnRegisterEvent((Action<Evt_ShowTeamEditorBtn>)(new Action<Evt_ShowTeamEditorBtn>(OnShowEditeBtn)));
					goto case 8;
				case 12:
					num = 7;
					continue;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent3)).UnRegisterEvent((Action<Evt_TacticChangeStatusChanged>)(new Action<Evt_TacticChangeStatusChanged>(OnTacticChangeStatusChanged)));
					goto case 10;
				case 8:
					num = 9;
					continue;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent5)).UnRegisterEvent<Evt_OnBattleEnd>((System.Action)(new System.Action(OnBattleEnd)));
					goto case 12;
				case 7:
				{
					EventDispatcherComponent eventDispatcherComponent9 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent9 == null)
					{
						eventDispatcherComponent8 = eventDispatcherComponent9;
						num = 5;
					}
					else
					{
						eventDispatcherComponent8 = eventDispatcherComponent9;
						num = 14;
					}
					continue;
				}
				case 14:
					((EventDispatcherComponent)(eventDispatcherComponent8)).UnRegisterEvent((Action<Evt_CloseTeamEditor>)(new Action<Evt_CloseTeamEditor>(OnTeamEditorClose)));
					goto case 5;
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent6 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent6 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent6;
						num = 4;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent6;
						num = 6;
					}
					continue;
				}
				case 9:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent3 = eventDispatcherComponent2;
						num = 10;
					}
					else
					{
						eventDispatcherComponent3 = eventDispatcherComponent2;
						num = 2;
					}
					continue;
				}
				case 6:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnStoryGraphFinished>)(new Action<Evt_OnStoryGraphFinished>(OnStoryEnd)));
					return;
				}
				((TacticHudPanel)(this)).ReleaseWaitingBg();
				((UnityEventBase)(((Button)(((TacticHudPanelBase)(this)).u_ComW_EditeTeamButton)).onClick)).RemoveAllListeners();
				EventDispatcherComponent eventDispatcherComponent10 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent10 == null)
				{
					eventDispatcherComponent7 = eventDispatcherComponent10;
					num = 8;
				}
				else
				{
					eventDispatcherComponent7 = eventDispatcherComponent10;
					num = 11;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__17))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__18))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__19))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenUI>d__20))]
		public void OpenUI()
		{
			<OpenUI>d__20 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		public void OnStoryEnd(Evt_OnStoryGraphFinished argv)
		{
			int num = 4;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					waitStory = ExprUtility.Multiply((-1691519837), (0));
					num = (bPreStroy ? 0 : 6);
					break;
				case 5:
					if (argv.StoryID == waitStory)
					{
						num = 3;
						break;
					}
					return;
				case 1:
				{
					YIUI_TacticHudComponent yIUI_TacticHudComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>();
					yIUI_TacticHudComponent.TacticChangeType = 0;
					yIUI_TacticHudComponent.TacticChangeTimeoutMs = 15000;
					((TacticHudPanel)(this)).OpenUI();
					return;
				}
				default:
					if (argv.Success)
					{
						num = 5;
						break;
					}
					return;
				case 6:
				{
					Scene scene2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((ExprUtility.Multiply((-1054314689), (5916132))));
					BattleAPI.Resume((Scene)(scene2));
					TraceRt.ViewExit();
					return;
				}
				case 2:
					if (((BattleWorldSnapshot)(battleWorldSnapshot2)).TeamCount >= 2)
					{
						num = 1;
						break;
					}
					return;
				case 0:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((ExprUtility.Xor((1070729119), (667431139))));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					if (battleWorldSnapshot2 != null)
					{
						num = 2;
						break;
					}
					return;
				}
				}
			}
		}

		public void OnTeamEditorClose(Evt_CloseTeamEditor argv)
		{
						goto __obf_state_193_default;
			__obf_state_193_1:
				{
					waitStory = postStoryID;
					bPreStroy = (byte)(0) != 0;
					StoryComponent storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					((StoryComponent)(storyComponent)).DisposeLogicStorys((postStoryID));
					((ETTask<bool>)(((StoryComponent)(storyComponent)).LoadAndStartStoryLogic((new LogicStartArgs(postStoryID, (ESystemType)(0), 0, 0, null, null, null, null, null, (byte)(0) != 0)), (List<CStoryLogicParam>)(null)))).Coroutine();
					return;
				}
			__obf_state_193_default:
				if (postStoryID != 0)
				{
					goto __obf_state_193_1;
				}
				return;


		}

		public void OnClickEditeTeam()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!bCountDown)
					{
						return;
					}
					break;
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlayBtnClick();
					((TacticHudPanel)(this)).EnterTeamEditor();
					return;
				}
				num = 1;
			}
		}

		private void OnCountDownTimeout()
		{
						goto __obf_state_194_default;
			__obf_state_194_0:
				if (((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).TeamAutoOpen == (1))
				{
					goto __obf_state_194_1;
				}
				return;
			__obf_state_194_1:
				((TacticHudPanel)(this)).EnterTeamEditor();
				return;
			__obf_state_194_default:
				if (!bCountDown)
				{
					return;
				}
				goto __obf_state_194_0;


		}

		private void EnterTeamEditor()
		{
			BattleWorldSnapshot battleWorldSnapshot2 = default;
						goto __obf_state_195_default;
			__obf_state_195_2:
				if (((BattleWorldSnapshot)(battleWorldSnapshot2)).TeamCount < 2)
				{
					goto IL_00b5;
				}
				goto __obf_state_195_3;
			__obf_state_195_0:
				Log.Warning((string)(ZString.Format((string)("[Tactic][Hud] 快照不可用，未进入编队 hasSnap={0}"), (((battleWorldSnapshot2 != null) ? ((byte)1) : ((byte)0))) != 0)));
				return;
			__obf_state_195_default:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((ExprUtility.Add((684827203), (-494337187))));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					if (battleWorldSnapshot2 != null)
					{
						goto __obf_state_195_2;
					}
					goto IL_00b5;
				}
			__obf_state_195_3:
				{
					bCountDown = (byte)(0) != 0;
					YIUI_TacticHudComponent yIUI_TacticHudComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>();
					yIUI_TacticHudComponent.TacticChangeType = ExprUtility.Multiply((-1691519837), (0));
					yIUI_TacticHudComponent.TacticChangeTimeoutMs = 15000;
					((TacticHudPanel)(this)).OpenUI();
					((Animator)(((TacticHudPanelBase)(this)).u_ComRT_RoundEndVPAnimator)).PlayAnimation((string)(endButtonHash));
					return;
				}
			IL_00b5:
				goto __obf_state_195_0;


		}

		public void OnShowEditeBtn(Evt_ShowTeamEditorBtn argv)
		{
			int num = 0;
			BattleWorldSnapshot battleWorldSnapshot = default;
			Scene scene = default;
			int num7 = default;
			int num5 = default;
			float num3 = default;
			object obj2 = default;
			CInBattleStory cInBattleStory = default;
			object obj3 = default;
			float num9 = default;
			int num10 = default;
			int num11 = default;
			int num12 = default;
			while (true)
			{
				object obj;
				float num2;
				int num4;
				int num6;
				int num8;
				switch (num)
				{
				case 18:
					num = ((preStoryID != 0) ? 10 : 12);
					break;
				case 8:
					((GameObject)(((UnityEngine.Component)(((TacticHudPanelBase)(this)).u_ComWaitingBGRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					bOpenWaitBG = (byte)(0) != 0;
					((TacticHudPanel)(this)).OpenUI();
					return;
				case 2:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).WaitPauseTeamId != -1)
					{
						num = 5;
						break;
					}
					goto IL_0145;
				case 11:
					preStoryID = argv.preStoryID;
					goto IL_042d;
				case 7:
				{
					Scene scene2 = scene;
					TraceRt.ViewEnter((358537798));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					float time = argv.time;
					bool bForceOpen = argv.bForceOpen;
					bool flag = battleWorldSnapshot != null;
					if (battleWorldSnapshot == null)
					{
						num7 = (flag ? 1 : 0);
						num5 = (bForceOpen ? 1 : 0);
						num3 = time;
						obj2 = "[Tactic][Hud] 收到编队按钮事件 time={0} forceOpen={1} hasSnap={2} waitPause={3}";
						num = 13;
					}
					else
					{
						num7 = (flag ? 1 : 0);
						num5 = (bForceOpen ? 1 : 0);
						num3 = time;
						obj2 = "[Tactic][Hud] 收到编队按钮事件 time={0} forceOpen={1} hasSnap={2} waitPause={3}";
						num = 4;
					}
					break;
				}
				case 16:
					preStoryID = ((CInBattleStory)(cInBattleStory)).PreStoryID;
					postStoryID = ((CInBattleStory)(cInBattleStory)).PostStoryID;
					goto IL_0556;
				case 5:
				{
					postStoryID = ExprUtility.Multiply((-1691519837), (0));
					preStoryID = ExprUtility.Multiply((-1691519837), (0));
					YIUI_TacticHudComponent yIUI_TacticHudComponent2 = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>();
					yIUI_TacticHudComponent2.TacticChangeType = 1;
					yIUI_TacticHudComponent2.TacticChangeTimeoutMs = 15000;
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).WaitPauseTeamId == ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId)
					{
						num = 8;
						break;
					}
					return;
				}
				case 15:
					postStoryID = argv.postStoryID;
					goto IL_0495;
				case 14:
					if (argv.preStoryID != 0)
					{
						num = 11;
						break;
					}
					goto IL_042d;
				case 13:
					obj = obj2;
					num2 = num3;
					num4 = num5;
					num6 = num7;
					num8 = -1;
					goto IL_060b;
				case 12:
					((GameObject)(((UnityEngine.Component)(((TacticHudPanelBase)(this)).u_ComWaitingBGRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					bOpenWaitBG = (byte)(0) != 0;
					num = ((!argv.bForceOpen) ? 17 : 1);
					break;
				case 19:
				{
					postStoryID = 0;
					preStoryID = ExprUtility.Multiply((-1691519837), (0));
					int num15 = (int)((Entity)(scene)).Id;
					int num16 = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRound + ExprUtility.Xor((-2097817526), (-2097817525));
					cInBattleStory = ((TbInBattleStory)(((Tables)(CfgManager.tables)).TbInBattleStory)).Get((num15), (num16));
					if (cInBattleStory != null)
					{
						num = 16;
						break;
					}
					goto IL_0556;
				}
				case 10:
				{
					Scene scene3 = scene;
					int num13 = ExprUtility.Multiply((-1691519837), (0));
					int num14 = 0;
					TraceRt.ViewEnter((179425917));
					BattleAPI.Pause((Scene)(scene3), (((byte)num13)) != 0, (((byte)num14)) != 0);
					TraceRt.ViewExit();
					waitStory = preStoryID;
					bPreStroy = (byte)(1) != 0;
					StoryComponent storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					((StoryComponent)(storyComponent)).DisposeLogicStorys((preStoryID));
					((ETTask<bool>)(((StoryComponent)(storyComponent)).LoadAndStartStoryLogic((new LogicStartArgs(preStoryID, (ESystemType)(0), 0, 0, null, null, null, null, null, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0)), (List<CStoryLogicParam>)(null)))).Coroutine();
					return;
				}
				case 3:
					Log.Info((string)(ZString.Format((string)(obj3), (num9), (((byte)num10)) != 0, (((byte)num11)) != 0, (num12))));
					if (battleWorldSnapshot != null)
					{
						num = 2;
						break;
					}
					goto IL_0145;
				default:
					scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					if (scene != null)
					{
						num = 7;
						break;
					}
					return;
				case 1:
				{
					YIUI_TacticHudComponent yIUI_TacticHudComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>();
					yIUI_TacticHudComponent.TacticChangeType = 0;
					yIUI_TacticHudComponent.TacticChangeTimeoutMs = 15000;
					((TacticHudPanel)(this)).OpenUI();
					return;
				}
				case 17:
					((Animator)(((TacticHudPanelBase)(this)).u_ComRT_RoundEndVPAnimator)).PlayAnimation((string)(showButtonHash));
					((Image)(((TacticHudPanelBase)(this)).u_ComW_ImgCountdownImage)).fillAmount = (1908845755);
					cdTime = argv.time;
					restTime = argv.time;
					bCountDown = (byte)(1) != 0;
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).ShowTeamEditorGuide)
					{
						num = 6;
						break;
					}
					return;
				case 6:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					TraceRt.ViewEnter((185218298));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (default));
					TraceRt.ViewExit();
					return;
				}
				case 9:
					if (argv.postStoryID != 0)
					{
						num = 15;
						break;
					}
					goto IL_0495;
				case 4:
					{
						obj = obj2;
						num2 = num3;
						num4 = num5;
						num6 = num7;
						num8 = ((BattleWorldSnapshot)(battleWorldSnapshot)).WaitPauseTeamId;
						goto IL_060b;
					}
					IL_0556:
					num = 14;
					break;
					IL_0145:
					if (battleWorldSnapshot != null)
					{
						num = 19;
						break;
					}
					return;
					IL_042d:
					num = 9;
					break;
					IL_060b:
					num12 = num8;
					num11 = num6;
					num10 = num4;
					num9 = num2;
					obj3 = obj;
					num = 3;
					break;
					IL_0495:
					num = 18;
					break;
				}
			}
		}

		public void OnBattleEnd()
		{
			YIUIComponent instance = YIUIComponent.Instance;
			TraceRt.ViewEnter((58381233));
			((Entity)(instance)).RemoveComponent<YIUI_TacticHudComponent>();
			TraceRt.ViewExit();
		}

		private bool IsMyTeamPaused(BattleWorldSnapshot snapshot)
		{
			int num = ((snapshot != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					return ((BattleWorldSnapshot)(snapshot)).WaitPauseTeamId == ((BattleWorldSnapshot)(snapshot)).MyTeamId;
				case 3:
					num = ((((BattleWorldSnapshot)(snapshot)).WaitPauseTeamId != -1) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		private void OnTacticChangeStatusChanged(Evt_TacticChangeStatusChanged evt)
		{
			int num = 7;
			BattleStateComponent battleStateComponent2 = default;
			YIUI_TacticHudComponent yIUI_TacticHudComponent = default;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 9:
					if (!holdingWaitBg)
					{
						num = 19;
						break;
					}
					goto IL_015b;
				case 3:
					num3 = (((((BattleStateComponent)(battleStateComponent2)).IsPvpAndNotRecord() ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0590;
				case 13:
					if (yIUI_TacticHudComponent.LocalTacticChangeStatus == ELocalTacticChangeStatus.None)
					{
						num = 14;
						break;
					}
					goto IL_00d7;
				case 18:
					((ETTask)(((TacticHudPanel)(this)).HoldWaitingBgAfterAllEnd((waitBgToken = ExprUtility.Add((waitBgToken), (1)))))).Coroutine();
					goto IL_015b;
				case 4:
				{
					((YIUI_TacticHudComponent)(yIUI_TacticHudComponent)).SetLocalTacticChangeStatus((ELocalTacticChangeStatus)(2));
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene3 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					Evt_ChangeTacticEnd evt_ChangeTacticEnd = new Evt_ChangeTacticEnd
					{
						ChangeType = yIUI_TacticHudComponent.TacticChangeType,
						sendMsg = ((byte)(1) != 0)
					};
					TraceRt.ViewEnter((124398155));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene3), (evt_ChangeTacticEnd));
					TraceRt.ViewExit();
					goto IL_00d7;
				}
				case 21:
					if (BattleAPI.IsPresentationLeading((Scene)(((Scene)(YIUIComponent.ClientScene)).CurrentScene())))
					{
						num = 24;
						break;
					}
					goto IL_02b5;
				case 10:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0590;
				case 0:
					if (postStoryID == 0)
					{
						num = 17;
						break;
					}
					return;
				default:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((94368460));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					yIUI_TacticHudComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>();
					if (yIUI_TacticHudComponent.TacticChangeType == (1))
					{
						num = 15;
						break;
					}
					goto IL_00d7;
				}
				case 20:
				{
					BattleStateComponent battleStateComponent = BattleAPI.GetCurrentBattleState((Scene)(YIUIComponent.ClientScene));
					if (battleStateComponent == null)
					{
						battleStateComponent2 = battleStateComponent;
						num = 10;
					}
					else
					{
						battleStateComponent2 = battleStateComponent;
						num = 3;
					}
					break;
				}
				case 25:
					if (yIUI_TacticHudComponent.TacticChangeType == (1))
					{
						num = 23;
						break;
					}
					goto IL_01e0;
				case 22:
					if (BattleEntryRequest.Current.EnablePvpWorker)
					{
						num = 12;
						break;
					}
					goto IL_02b5;
				case 6:
					if (!((YIUI_TacticHudComponent)(yIUI_TacticHudComponent)).IsGlobalTacticChangeStatusRegistered((EGlobalTacticChangeStatus)(ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
						return;
					}
					num = 25;
					break;
				case 1:
					if (((YIUI_TacticHudComponent)(yIUI_TacticHudComponent)).IsLocalTacticChangeStatusRegistered((ELocalTacticChangeStatus)(2)))
					{
						num = 5;
						break;
					}
					return;
				case 23:
					if (((TacticHudPanel)(this)).IsMyTeamPaused((BattleWorldSnapshot)(battleWorldSnapshot2)))
					{
						return;
					}
					goto IL_01e0;
				case 27:
					if (_roundStartCountDownId == -1)
					{
						num = 16;
						break;
					}
					return;
				case 11:
					((ETTask)(((TacticHudPanel)(this)).StartRoundStartCountDown((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					return;
				case 17:
				{
					Scene scene2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((ExprUtility.Multiply((8031199), (687184203))));
					BattleAPI.Resume((Scene)(scene2));
					TraceRt.ViewExit();
					return;
				}
				case 14:
					if (((YIUI_TacticHudComponent)(yIUI_TacticHudComponent)).IsGlobalTacticChangeStatusRegistered((EGlobalTacticChangeStatus)(1)))
					{
						num = 4;
						break;
					}
					goto IL_00d7;
				case 8:
					if (!holdingWaitBg)
					{
						num = 21;
						break;
					}
					goto IL_02b5;
				case 19:
					((TacticHudPanel)(this)).StopRoundStartCountDown();
					goto IL_015b;
				case 15:
					if (!((TacticHudPanel)(this)).IsMyTeamPaused((BattleWorldSnapshot)(battleWorldSnapshot2)))
					{
						num = 13;
						break;
					}
					goto IL_00d7;
				case 16:
					if (((YIUI_TacticHudComponent)(yIUI_TacticHudComponent)).IsGlobalTacticChangeStatusRegistered((EGlobalTacticChangeStatus)(ExprUtility.Add((2018297415), (-2018297411)))))
					{
						num = 11;
						break;
					}
					return;
				case 5:
					num = (((YIUI_TacticHudComponent)(yIUI_TacticHudComponent)).IsGlobalTacticChangeStatusRegistered((EGlobalTacticChangeStatus)(8)) ? 22 : 6);
					break;
				case 2:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_roundStartCountDownId));
					_roundStartCountDownId = -1;
					goto IL_04f0;
				case 26:
					if (num2 == 0)
					{
						return;
					}
					num = 0;
					break;
				case 24:
					holdingWaitBg = (byte)(1) != 0;
					if (_roundStartCountDownId != -1)
					{
						num = 2;
						break;
					}
					goto IL_04f0;
				case 12:
					{
						if (bOpenWaitBG)
						{
							num = 8;
							break;
						}
						goto IL_02b5;
					}
					IL_015b:
					num = 20;
					break;
					IL_00d7:
					num = 1;
					break;
					IL_04f0:
					num = 18;
					break;
					IL_0590:
					num2 = num3;
					num = 26;
					break;
					IL_02b5:
					num = 9;
					break;
					IL_01e0:
					num = 27;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<HoldWaitingBgAfterAllEnd>d__35))]
		private unsafe ETTask HoldWaitingBgAfterAllEnd(int token)
		{
			<HoldWaitingBgAfterAllEnd>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.token = token;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ReleaseWaitingBg()
		{
			int num = 1;
			IDisposable disposable2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					holdingWaitBg = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					waitBgToken += 1;
					IDisposable disposable = waitBgHold;
					if (disposable == null)
					{
						disposable2 = disposable;
						num = 0;
					}
					else
					{
						disposable2 = disposable;
						num = 3;
					}
					break;
				}
				case 0:
					num = 4;
					break;
				case 3:
					disposable2.Dispose();
					goto case 0;
				default:
					if (holdingWaitBg)
					{
						num = 2;
						break;
					}
					return;
				case 4:
					waitBgHold = null;
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<StartRoundStartCountDown>d__37))]
		private unsafe ETTask StartRoundStartCountDown(bool bDelay)
		{
			<StartRoundStartCountDown>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.bDelay = bDelay;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void StopRoundStartCountDown()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_roundStartCountDownId == -1)
					{
						return;
					}
					break;
				case 1:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_roundStartCountDownId));
					((GameObject)(((UnityEngine.Component)(((TacticHudPanelBase)(this)).u_ComWaitingBGRectTransform)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					bOpenWaitBG = (byte)(0) != 0;
					_roundStartCountDownId = -1;
					return;
				}
				num = 1;
			}
		}

		private void RoundStartCountDownCallback(double residueTime, double elapseTime, double totalTime)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					string text = Mathf.Ceil(((float)residueTime)).ToString("F0");
					((TMP_Text)(((TacticHudPanelBase)(this)).u_ComWaitingCountDownTextMeshProUGUI)).SetText((string)(text), (((byte)(1))) != 0);
					return;
				}
				default:
					num = ((elapseTime < totalTime) ? 1 : 0);
					break;
				case 0:
					((TacticHudPanel)(this)).StopRoundStartCountDown();
					return;
				}
			}
		}

		public void OnUpdate()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					((YIUI_TacticHudComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>())).SetLocalTacticChangeStatus((ELocalTacticChangeStatus)(2));
					((Animator)(((TacticHudPanelBase)(this)).u_ComRT_RoundEndVPAnimator)).PlayAnimation((string)(endButtonHash));
					((GameObject)(((UnityEngine.Component)(((TacticHudPanelBase)(this)).u_ComWaitingBGRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					bOpenWaitBG = (byte)(0) != 0;
					bCountDown = (byte)(0) != 0;
					Log.Info((string)("[Tactic][Hud] 倒计时归零未进入编队，补发仅超时的调整开始和结束"));
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					Evt_ChangeTactic evt_ChangeTactic = new Evt_ChangeTactic
					{
						ChangeType = 0,
						TimeoutMS = 10000,
						TimeoutOnly = ((byte)(1) != 0)
					};
					TraceRt.ViewEnter((114319656));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ChangeTactic));
					TraceRt.ViewExit();
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					Evt_ChangeTacticEnd evt_ChangeTacticEnd = new Evt_ChangeTacticEnd
					{
						ChangeType = 0,
						sendMsg = ((byte)(1) != 0)
					};
					TraceRt.ViewEnter((ExprUtility.Xor((1590631413), (1513147159))));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene2), (evt_ChangeTacticEnd));
					TraceRt.ViewExit();
					((ETTask)(((TacticHudPanel)(this)).StartRoundStartCountDown((((byte)(1))) != 0))).Coroutine();
					goto IL_02e1;
				}
				case 5:
					num = ((!(restTime > 1913848805)) ? 4 : 2);
					break;
				case 2:
					((Image)(((TacticHudPanelBase)(this)).u_ComW_ImgCountdownImage)).fillAmount = (restTime / cdTime);
					((TMP_Text)(((TacticHudPanelBase)(this)).u_ComWaitingCountDownTextMeshProUGUI)).SetText((string)(Mathf.Floor((restTime)).ToString()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					restTime = ExprUtility.Subtract((restTime), (Time.deltaTime));
					if ((double)restTime <= 148753800)
					{
						num = 3;
						break;
					}
					goto IL_02e1;
				default:
					if (bCountDown)
					{
						num = 5;
						break;
					}
					goto IL_02e1;
				case 3:
					((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>();
					((TacticHudPanel)(this)).OnCountDownTimeout();
					goto IL_02e1;
				case 1:
					{
						((Transform)(((TacticHudPanelBase)(this)).u_ComRT_EffectRectTransform)).localRotation = (Quaternion.Euler((1913848805), (1913848805), (1151386240 * ((Image)(((TacticHudPanelBase)(this)).u_ComW_ImgCountdownImage)).fillAmount)));
						return;
					}
					IL_02e1:
					num = 1;
					break;
				}
			}
		}
	}
}
