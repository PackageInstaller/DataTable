namespace VGame.YIUI.BattleBreakingDefense
{
	[PanelEvent]
	public sealed class BattleBreakingDefensePanel : BattleBreakingDefensePanelBase, IYIUIOpen<BreakingDefenseType, int, float>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleBreakingDefensePanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__closeTaskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleBreakingDefensePanel battleBreakingDefensePanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__closeTaskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 2 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00f3;
							default:
								list.Add(((BattleBreakingDefenseAnimHandler)(battleBreakingDefensePanel.AnimHandler)).Close((Animator)(((BattleBreakingDefensePanelBase)(battleBreakingDefensePanel)).u_ComAnimStateAnimator)));
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00f3;
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00f3:
								num2 = 3;
								continue;
							}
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
									goto IL_018f;
								}
								break;
							case 1:
								((IDisposable)<__closeTaskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_018f:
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
					<__closeTaskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__closeTaskList>5__2 = default;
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
		private struct <OnOpen>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BreakingDefenseType p2;

			public int logicId;

			public BattleBreakingDefensePanel <>4__this;

			public float maxDuration;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleBreakingDefensePanel battleBreakingDefensePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 5 : 10);
					BattleWorldSnapshot battleWorldSnapshot = default;
					int num3 = default;
					ETTask eTTask = default;
					bool flag2 = default;
					int num5 = default;
					Vector2 vector2 = default;
					while (true)
					{
						int num4;
						Vector2 vector;
						switch (num2)
						{
						case 17:
							if (((BattleWorldSnapshot)(battleWorldSnapshot)).BattleEnd)
							{
								num2 = 14;
								continue;
							}
							goto IL_0416;
						case 15:
							num4 = ((num3 == ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId) ? 1 : 0);
							goto IL_0446;
						case 0:
							((BattleBreakingDefenseAnimHandler)(battleBreakingDefensePanel.AnimHandler)).Play((Animator)(((BattleBreakingDefensePanelBase)(battleBreakingDefensePanel)).u_ComAnimStateAnimator), (BreakingDefenseType)((int)p2), (maxDuration));
							switch (p2)
							{
							case BreakingDefenseType.BreakToCombo:
								num2 = 7;
								continue;
							case BreakingDefenseType.Break:
								num2 = 20;
								continue;
							}
							goto IL_0375;
						case 7:
							((JumpTextArea)(((BattleBreakingDefensePanelBase)(battleBreakingDefensePanel)).u_ComZdpf_comboJumpTextArea)).SetInScreen();
							goto IL_0375;
						case 6:
							vector = -(battleBreakingDefensePanel.canvasOffset);
							goto IL_0454;
						case 13:
							if (p2 != BreakingDefenseType.Break)
							{
								num2 = 2;
								continue;
							}
							goto IL_0332;
						case 1:
							num4 = 0;
							goto IL_0446;
						case 20:
							((JumpTextArea)(((BattleBreakingDefensePanelBase)(battleBreakingDefensePanel)).u_ComZdpf_breakJumpTextArea)).SetInScreen();
							goto IL_0375;
						case 16:
							vector = battleBreakingDefensePanel.canvasOffset;
							goto IL_0454;
						default:
						{
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							TraceRt.ViewEnter((287468785));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							if (((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle)
							{
								num2 = 17;
								continue;
							}
							goto IL_0416;
						}
						case 14:
							flag = (byte)(1) != 0;
							break;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0146;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							flag2 = (byte)num5 != 0;
							goto IL_022c;
						case 18:
							battleBreakingDefensePanel.canvasOffset = ((battleBreakingDefensePanel.canvasOffset) / (battleBreakingDefensePanel.offsetScreenWidth)) * (((UICameraMgr)(UICameraMgr.Instance)).GetCanvasSize().x);
							num2 = ((!flag2) ? 16 : 6);
							continue;
						case 4:
							if (logicId != 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_022c;
						case 19:
						{
							Vector2 vector3 = vector2;
							((RectTransform)(((BattleBreakingDefensePanelBase)(battleBreakingDefensePanel)).u_ComZdpf_breakRectTransform)).anchoredPosition = (vector3);
							((RectTransform)(((BattleBreakingDefensePanelBase)(battleBreakingDefensePanel)).u_ComZdpf_comboRectTransform)).anchoredPosition = (vector3);
							goto IL_01c6;
						}
						case 21:
							flag2 = (byte)(0) != 0;
							if (battleWorldSnapshot != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_022c;
						case 9:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0146;
						case 2:
							if (p2 != (BreakingDefenseType)3)
							{
								goto IL_01c6;
							}
							goto IL_0332;
						case 8:
							num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamOfUnit((logicId));
							num2 = ((num3 != 0) ? 15 : 1);
							continue;
						case 11:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0454:
							vector2 = vector;
							num2 = 19;
							continue;
							IL_01c6:
							num2 = 0;
							continue;
							IL_0375:
							num2 = 9;
							continue;
							IL_0446:
							num5 = num4;
							num2 = 12;
							continue;
							IL_022c:
							num2 = 18;
							continue;
							IL_0146:
							num2 = 11;
							continue;
							IL_0416:
							num2 = 13;
							continue;
							IL_0332:
							num2 = 21;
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

		private BattleBreakingDefenseAnimHandler AnimHandler;

		private float offsetScreenWidth = -1191158497;

		private float screenOffsetX = -749748931;

		private Vector2 canvasOffset;

		protected override void Initialize()
		{
			AnimHandler = new BattleBreakingDefenseAnimHandler();
			canvasOffset = ((UICameraMgr)(UICameraMgr.Instance)).ScreenPosToCanvasPos((new Vector2(screenOffsetX, 1913848805)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnBattleFinishTurnStart>)(new Action<Evt_OnBattleFinishTurnStart>(OnBattleEnd)), (((byte)(0))) != 0);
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
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_OnBattleFinishTurnStart>)(new Action<Evt_OnBattleFinishTurnStart>(OnBattleEnd)));
		}

		private void OnBattleEnd(Evt_OnBattleFinishTurnStart argv)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((GameObject)(OwnerGameObject)).activeSelf)
					{
						break;
					}
					return;
				case 1:
					((GameObject)(OwnerGameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		public unsafe ETTask<bool> OnOpen(BreakingDefenseType p2, int logicId, float maxDuration)
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p2 = p2;
			obj.logicId = logicId;
			obj.maxDuration = maxDuration;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__11))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
