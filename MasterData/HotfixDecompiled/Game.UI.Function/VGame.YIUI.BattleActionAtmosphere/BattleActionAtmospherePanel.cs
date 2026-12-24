namespace VGame.YIUI.BattleActionAtmosphere
{
	[PanelEvent]
	public sealed class BattleActionAtmospherePanel : BattleActionAtmospherePanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnChangeExecutant>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public BattleActionAtmospherePanel <>4__this;

			public Evt_ChangeExecutant evt;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleActionAtmospherePanel battleActionAtmospherePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 11 : 14);
					EActionAtmosphereState eActionAtmosphereState = default;
					ETTask awaiter = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					int num4 = default;
					while (true)
					{
						int num5;
						switch (num2)
						{
						default:
							if (!((BattleActionAtmospherePanel)(battleActionAtmospherePanel)).BattleAgainstEnded)
							{
								break;
							}
							num2 = 0;
							continue;
						case 10:
							eActionAtmosphereState = (EActionAtmosphereState)(1);
							goto IL_02d3;
						case 3:
							((ETTask)(awaiter)).GetResult();
							if ((UnityEngine.Object)(battleActionAtmospherePanel.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 8;
							continue;
						case 5:
							num2 = ((evt.TeamId == 0) ? 9 : 7);
							continue;
						case 1:
						{
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							TraceRt.ViewEnter((20355832));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							if (battleWorldSnapshot == null)
							{
								break;
							}
							num2 = 5;
							continue;
						}
						case 6:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 7:
							num5 = ((evt.TeamId == ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId) ? 1 : 0);
							goto IL_0307;
						case 12:
							eActionAtmosphereState = (EActionAtmosphereState)(0);
							goto IL_02d3;
						case 14:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014d;
						case 9:
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0307;
						case 8:
							if (((GameObject)(battleActionAtmospherePanel.OwnerGameObject)).activeInHierarchy)
							{
								num2 = 13;
								continue;
							}
							break;
						case 0:
						{
							int delayShowTime = ((BattleActionAtmospherePanel)(battleActionAtmospherePanel)).ViewComponent.delayShowTime;
							awaiter = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((delayShowTime), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_014d;
						}
						case 13:
							if (!battleActionAtmospherePanel.m_IsVisible)
							{
								break;
							}
							num2 = 1;
							continue;
						case 2:
						{
							int num3 = num4;
							eActionAtmosphereState = (EActionAtmosphereState)2;
							num2 = ((num3 != 0) ? 12 : 10);
							continue;
						}
						case 4:
							{
								((BattleActionAtmospherePanel)(battleActionAtmospherePanel)).SetActionAtmosphereState((EActionAtmosphereState)((int)eActionAtmosphereState));
								((Animator)(((BattleActionAtmospherePanelBase)(battleActionAtmospherePanel)).u_ComActionAtmosphereAnimator)).Play((HintAnimHash), (1), (1913848805));
								break;
							}
							IL_02d3:
							num2 = 4;
							continue;
							IL_014d:
							num2 = 3;
							continue;
							IL_0307:
							num4 = num5;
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
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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
		private struct <OnCloseTween>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleActionAtmospherePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleActionAtmospherePanel battleActionAtmospherePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						default:
							eTTask = ((ETTask)(((BattleActionAtmospherePanel)(battleActionAtmospherePanel)).PlayHideAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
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
		private struct <OnOpenTween>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleActionAtmospherePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleActionAtmospherePanel battleActionAtmospherePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((BattleScriptComponentViewSystem.GetBattleHudShowState((Scene)(YIUIComponent.ClientScene)) != EHudShowState.Hidden) ? 2 : 4);
							continue;
						case 4:
							battleActionAtmospherePanel.m_IsVisible = (byte)(0) != 0;
							((BasePanel)(battleActionAtmospherePanel)).SetVisiblie((((byte)(0))) != 0);
							break;
						case 2:
							eTTask = ((ETTask)(((BattleActionAtmospherePanel)(battleActionAtmospherePanel)).PlayShowAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00ae;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ae;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ae:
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
		private struct <PlayHideAnim>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleActionAtmospherePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleActionAtmospherePanel battleActionAtmospherePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (!battleActionAtmospherePanel.m_IsVisible)
							{
								num2 = 6;
								break;
							}
							goto end_IL_0037;
						case 7:
							if (((Behaviour)(battleActionAtmospherePanel.OwnerCanvas)).enabled)
							{
								num2 = 3;
								break;
							}
							goto IL_01ee;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_01ee;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((BasePanel)(battleActionAtmospherePanel)).SetVisiblie((((byte)(0))) != 0);
							goto end_IL_0037;
						case 4:
							if ((UnityEngine.Object)(battleActionAtmospherePanel.OwnerCanvas) != (UnityEngine.Object)(null))
							{
								num2 = 7;
								break;
							}
							goto IL_01ee;
						case 3:
							eTTask = ((ETTask)(((Animator)(((BattleActionAtmospherePanelBase)(battleActionAtmospherePanel)).u_ComActionAtmosphereAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_00ac;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ac;
						default:
							{
								battleActionAtmospherePanel.m_IsVisible = (byte)(0) != 0;
								if (((GameObject)(battleActionAtmospherePanel.OwnerGameObject)).activeInHierarchy)
								{
									num2 = 4;
									break;
								}
								goto IL_01ee;
							}
							IL_00ac:
							num2 = 2;
							break;
							IL_01ee:
							num2 = 1;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAnim>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleActionAtmospherePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleActionAtmospherePanel battleActionAtmospherePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0146;
						default:
							battleActionAtmospherePanel.m_IsVisible = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							((BasePanel)(battleActionAtmospherePanel)).SetVisiblie((((byte)(1))) != 0);
							eTTask = ((ETTask)(((Animator)(((BattleActionAtmospherePanelBase)(battleActionAtmospherePanel)).u_ComActionAtmosphereAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0146;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0146:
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

		public static int HintAnimHash = Animator.StringToHash((string)("Hint"));

		private bool m_IsVisible = (byte)(1) != 0;

		private YIUI_BattleTopHudComponent ViewComponent => ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_BattleTopHudComponent>();

		internal bool BattleAgainstEnded => ((BattleActionAtmospherePanel)(this)).ViewComponent.BattleAgainstEnded;

		protected override void Initialize()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_ChangeExecutant>)(new Action<Evt_ChangeExecutant>(OnChangeExecutant)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnRoundStart>)(new Action<Evt_OnRoundStart>(OnRoundStart)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(OnRoundEnd)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnBattleEnd>)(new Action<Evt_OnBattleEnd>(OnEvt_OnBattleEnd)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_BattleAgainstEnd>)(new Action<Evt_BattleAgainstEnd>(OnBattleAgainstEnd)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_SwitchUI>)(new Action<Evt_SwitchUI>(OnSwitchUI)), (((byte)(0))) != 0);
			((BattleActionAtmospherePanel)(this)).InitShowPlayerShowRoleID();
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					m_IsVisible = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((BasePanel)(this)).SetVisiblie((((byte)(0))) != 0);
					return;
				case 2:
					if (!m_IsVisible)
					{
						num = 1;
						break;
					}
					return;
				default:
					num = ((BattleScriptComponentViewSystem.GetBattleHudShowState((Scene)(YIUIComponent.ClientScene)) != EHudShowState.Hidden) ? 2 : 3);
					break;
				case 1:
					if (!tweenClosing)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					((ETTask)(((BattleActionAtmospherePanel)(this)).PlayShowAnim())).Coroutine();
					return;
				}
			}
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			int num = 8;
			EventDispatcherComponent eventDispatcherComponent12 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					((EventDispatcherComponent)(eventDispatcherComponent12)).UnRegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(OnRoundEnd)));
					goto case 3;
				case 13:
				{
					EventDispatcherComponent eventDispatcherComponent9 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent9 == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent9;
						num = 5;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent9;
						num = 9;
					}
					break;
				}
				case 11:
				{
					EventDispatcherComponent eventDispatcherComponent11 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent11 == null)
					{
						eventDispatcherComponent12 = eventDispatcherComponent11;
						num = 3;
					}
					else
					{
						eventDispatcherComponent12 = eventDispatcherComponent11;
						num = 16;
					}
					break;
				}
				case 3:
					num = 13;
					break;
				default:
				{
					EventDispatcherComponent eventDispatcherComponent5 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent5 == null)
					{
						eventDispatcherComponent6 = eventDispatcherComponent5;
						num = 12;
					}
					else
					{
						eventDispatcherComponent6 = eventDispatcherComponent5;
						num = 4;
					}
					break;
				}
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent4)).UnRegisterEvent((Action<Evt_BattleAgainstEnd>)(new Action<Evt_BattleAgainstEnd>(OnBattleAgainstEnd)));
					goto case 15;
				case 2:
					return;
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent10 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent10 == null)
					{
						eventDispatcherComponent7 = eventDispatcherComponent10;
						num = 14;
					}
					else
					{
						eventDispatcherComponent7 = eventDispatcherComponent10;
						num = 10;
					}
					break;
				}
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent6)).UnRegisterEvent((Action<Evt_ChangeExecutant>)(new Action<Evt_ChangeExecutant>(OnChangeExecutant)));
					goto case 12;
				case 6:
				{
					EventDispatcherComponent eventDispatcherComponent8 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent8 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent8;
						num = 2;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent8;
						num = 17;
					}
					break;
				}
				case 5:
					num = 7;
					break;
				case 14:
					num = 11;
					break;
				case 12:
					num = 1;
					break;
				case 10:
					((EventDispatcherComponent)(eventDispatcherComponent7)).UnRegisterEvent((Action<Evt_OnRoundStart>)(new Action<Evt_OnRoundStart>(OnRoundStart)));
					goto case 14;
				case 7:
				{
					EventDispatcherComponent eventDispatcherComponent3 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent3 == null)
					{
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 15;
					}
					else
					{
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 0;
					}
					break;
				}
				case 9:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_OnBattleEnd>)(new Action<Evt_OnBattleEnd>(OnEvt_OnBattleEnd)));
					goto case 5;
				case 15:
					num = 6;
					break;
				case 17:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_SwitchUI>)(new Action<Evt_SwitchUI>(OnSwitchUI)));
					return;
				}
			}
		}

		private void InitShowPlayerShowRoleID()
		{
			((TMP_Text)(((BattleActionAtmospherePanelBase)(this)).u_ComTxt_RoleIDTextMeshProUGUI)).text = (string)(ZString.Format((string)("ID:{0}"), (string)(((PlayerComponent)(((Entity)(YIUIComponent.ClientScene)).PlayerComp())).Name)));
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__11))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__12))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayShowAnim>d__14))]
		private unsafe ETTask PlayShowAnim()
		{
			<PlayShowAnim>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnim>d__15))]
		private unsafe ETTask PlayHideAnim()
		{
			<PlayHideAnim>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnSwitchUI(Evt_SwitchUI argv)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = (argv.bOpen ? 2 : 4);
					break;
				case 2:
					if (!m_IsVisible)
					{
						num = 3;
						break;
					}
					return;
				case 1:
					((ETTask)(((BattleActionAtmospherePanel)(this)).PlayShowAnim())).Coroutine();
					return;
				case 3:
					if (((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						num = 1;
						break;
					}
					return;
				case 4:
					((ETTask)(((BattleActionAtmospherePanel)(this)).PlayHideAnim())).Coroutine();
					return;
				}
			}
		}

		private void OnRoundStart(Evt_OnRoundStart evt_OnRoundStart)
		{
			((BattleActionAtmospherePanel)(this)).SetActionAtmosphereState((EActionAtmosphereState)(2));
		}

		private void OnRoundEnd(Evt_OnRoundEnd evt_OnRoundEnd)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((ETTask)(((Animator)(((BattleActionAtmospherePanelBase)(this)).u_ComActionAtmosphereAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.NormalHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).Coroutine();
					return;
				case 1:
					if (((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						num = 2;
						continue;
					}
					return;
				}
				((BattleActionAtmospherePanel)(this)).SetActionAtmosphereState((EActionAtmosphereState)(2));
				if (m_IsVisible)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnEvt_OnBattleEnd(Evt_OnBattleEnd evt_OnBattleEnd)
		{
			((BattleActionAtmospherePanel)(this)).SetActionAtmosphereState((EActionAtmosphereState)(2));
		}

		private void SetActionAtmosphereState(EActionAtmosphereState state)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((Animator)(((BattleActionAtmospherePanelBase)(this)).u_ComActionAtmosphereAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).Coroutine();
					return;
				case 0:
					if (m_IsVisible)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						num = 1;
						continue;
					}
					return;
				}
				((UIStateBinder)(((BattleActionAtmospherePanelBase)(this)).u_ComActionColor)).ApplyState(((int)state));
				if (state != (EActionAtmosphereState)2)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnBattleAgainstEnd(Evt_BattleAgainstEnd argv)
		{
			int num = 3;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).ExecutantTeamId == 0)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamCount >= 2)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					((BattleActionAtmospherePanel)(this)).OnChangeExecutant((new Evt_ChangeExecutant
					{
						TeamId = ((BattleWorldSnapshot)(battleWorldSnapshot)).ExecutantTeamId
					}));
					return;
				}
				((BattleActionAtmospherePanel)(this)).ViewComponent.BattleAgainstEnded = (byte)(1) != 0;
				Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
				TraceRt.ViewEnter((516280934));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot != null)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnChangeExecutant>d__22))]
		public void OnChangeExecutant(Evt_ChangeExecutant evt)
		{
			<OnChangeExecutant>d__22 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.evt = evt;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}
	}
}
