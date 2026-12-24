namespace VGame.YIUI.MyIdol
{
	[PanelEvent]
	public sealed class MyIdolPanel : MyIdolPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BeginCloseAsync>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MyIdolPanel <>4__this;

			public int closeId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolPanel myIdolPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 10 : 8);
					ETTask eTTask2 = default;
					MyIdolPlayerView myIdolPlayerView = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask2 = ((ETTask)(((MyIdolPlayerView)(myIdolPlayerView)).WaitSwitchSettledAsync())).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a8;
						case 1:
							eTTask = ((BaseWindow)(myIdolPanel)).OnCloseTween();
							if ((UnityEngine.Object)(myIdolPanel.OwnerCanvas) != (UnityEngine.Object)(null))
							{
								num2 = 11;
								continue;
							}
							goto IL_00b1;
						default:
							myIdolPlayerView = myIdolPanel._openedView as MyIdolPlayerView;
							if (myIdolPlayerView != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0129;
						case 9:
							myIdolPanel._closing = (byte)(0) != 0;
							break;
						case 10:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a8;
						case 5:
							if (closeId != myIdolPanel._closeId)
							{
								break;
							}
							num2 = 2;
							continue;
						case 0:
							num2 = ((!myIdolPanel._viewHidden) ? 1 : 9);
							continue;
						case 11:
							((Canvas)(myIdolPanel.OwnerCanvas)).sortingOrder = (ExprUtility.Add((1943620627), (-1943618627)));
							myIdolPanel.LastSortingOrder = -1;
							goto IL_00b1;
						case 2:
							if ((UnityEngine.Object)(myIdolPanel.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 0;
							continue;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 4:
							((ETTask)(eTTask2)).GetResult();
							goto IL_0129;
						case 6:
							{
								((ETTask)(((MyIdolPanel)(myIdolPanel)).FinishCloseAsync((ETTask)(eTTask), (closeId)))).Coroutine();
								((ETTask)(((MyIdolPanel)(myIdolPanel)).GotoLobbyDelayedAsync())).Coroutine();
								break;
							}
							IL_0129:
							num2 = 5;
							continue;
							IL_00a8:
							num2 = 4;
							continue;
							IL_00b1:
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
		private struct <FinishCloseAsync>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ETTask panelTween;

			public int closeId;

			public MyIdolPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolPanel myIdolPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (closeId == myIdolPanel._closeId)
							{
								num2 = 0;
								continue;
							}
							break;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							myIdolPanel._closing = (byte)(0) != 0;
							if (!(UnityEngine.Object)(myIdolPanel.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 3;
								continue;
							}
							break;
						default:
							eTTask = ((ETTask)(panelTween)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0144;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0144;
						case 3:
							{
								((MyIdolPanel)(myIdolPanel)).<>n__2();
								break;
							}
							IL_0144:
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
		private struct <GotoLobbyDelayedAsync>d__20 : IAsyncStateMachine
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
						case 7:
						{
							((ETTask)(eTTask)).GetResult();
							Scene clientScene = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((ExprUtility.Multiply((-1826266115), (-555869633))));
							ETTask eTTask2 = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)(""));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_006c;
						}
						default:
							num2 = ((num != (1)) ? 0 : 1);
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0118;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006c;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((400), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0118;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_006c:
							num2 = 4;
							continue;
							IL_0118:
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
		private struct <OnOpen>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MyIdolPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolPanel myIdolPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 5 : 2);
					ETTask eTTask = default;
					object obj = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0195;
						case 6:
							obj = ((!((PlayerComponent)(myIdolPanel._playerComponent)).IsStreamerAccount()) ? "MyIdolPlayerView" : "MyIdolStreamerView");
							num2 = 0;
							continue;
						default:
							if (myIdolPanel._closing)
							{
								num2 = 3;
								continue;
							}
							goto IL_013a;
						case 3:
							myIdolPanel._closing = (byte)(0) != 0;
							myIdolPanel._closeId += ExprUtility.Xor((-2097817526), (-2097817525));
							((MyIdolPanel)(myIdolPanel)).<>n__0((((byte)(0))) != 0);
							((MyIdolPanel)(myIdolPanel)).<>n__0((((byte)(1))) != 0);
							goto IL_013a;
						case 0:
						{
							string text = (string)obj;
							myIdolPanel._viewHidden = (byte)(0) != 0;
							myIdolPanel._viewOpenTask = ((MyIdolPanel)(myIdolPanel)).OpenIdentityViewAsync((string)(text));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0195;
						}
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0195:
							num2 = 1;
							continue;
							IL_013a:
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
		private struct <OnOpenTween>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MyIdolPanel <>4__this;

			private ETTask <panelTween>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolPanel myIdolPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 4, 
						0 => 5, 
						2 => 6, 
						_ => 10, 
					};
					ETTask eTTask = default;
					ETTask viewOpenTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0218;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0248;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							myIdolPanel._viewHidden = (byte)(0) != 0;
							eTTask = ((ETTask)(((UIBase)(myIdolPanel._openedView)).PlayByAnimEventShow())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0218;
						default:
							viewOpenTask = myIdolPanel._viewOpenTask;
							<panelTween>5__2 = ((MyIdolPanel)(myIdolPanel)).<>n__1();
							if (myIdolPanel._viewHidden)
							{
								num2 = 2;
								continue;
							}
							goto IL_01a3;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01be;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto IL_0260;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto IL_0260;
						case 2:
							if (myIdolPanel._openedView != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_01a3;
						case 9:
							eTTask = ((ETTask)(<panelTween>5__2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_01be;
						case 1:
							eTTask = ((ETTask)(viewOpenTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0248;
						case 13:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0218:
							num2 = 0;
							continue;
							IL_01be:
							num2 = 12;
							continue;
							IL_0248:
							num2 = 7;
							continue;
							IL_01a3:
							if (viewOpenTask != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0260;
							IL_0260:
							num2 = 9;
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
					<panelTween>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<panelTween>5__2 = null;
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
		private struct <OpenIdentityViewAsync>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MyIdolPanel <>4__this;

			public string viewName;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolPanel myIdolPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask<BaseView> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							Log.LogError((string)(((UIBase)(myIdolPanel)).UIResName + " 打开子界面失败 viewName = " + viewName));
							break;
						case 3:
							eTTask = (ETTask<BaseView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0126;
						default:
							eTTask = ((ETTask<BaseView>)(((BasePanel)(myIdolPanel)).OpenViewAsync((string)(viewName)))).GetAwaiter();
							if (!((ETTask<BaseView>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0126;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								BaseView openedView = ((ETTask<BaseView>)(eTTask)).GetResult();
								myIdolPanel._openedView = openedView;
								if (myIdolPanel._openedView == null)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							IL_0126:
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

		private PlayerComponent _playerComponent;

		private BaseView _openedView;

		private ETTask _viewOpenTask;

		private bool _viewHidden;

		private bool _closing;

		private int _closeId;

		private const int LobbyShowDelayMs = 400;

		protected override void Initialize()
		{
			_playerComponent = ((Entity)(YIUIComponent.Instance)).PlayerComp();
			((Panel_Back)(((MyIdolPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnClickBackBtn)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__8))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((219742658), (219772027))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((BasePanel)(this)).OnOpenTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(25));
		}

		protected override void OnCloseTweenStart()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30138), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((BasePanel)(this)).OnCloseTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(25));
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

		protected override ETTask OnCloseTween()
		{
			int num = 0;
			ETTask eTTask = default;
			while (true)
			{
				ETTask eTTask2;
				switch (num)
				{
				case 1:
					return ETTask.CompletedTask;
				case 3:
					eTTask2 = eTTask;
					((ETTask)(((UIBase)(_openedView)).PlayByAnimEventHide())).Coroutine();
					goto IL_00ad;
				case 2:
					_viewHidden = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					eTTask2 = ((BasePanel)(this)).OnCloseTween();
					if (_openedView != null)
					{
						eTTask = eTTask2;
						num = 3;
						break;
					}
					goto IL_00ad;
				default:
					num = (_viewHidden ? 1 : 2);
					break;
				case 4:
					{
						return eTTask;
					}
					IL_00ad:
					eTTask = eTTask2;
					num = 4;
					break;
				}
			}
		}

		protected override void OnCloseTweenEnd()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_closing)
					{
						return;
					}
					break;
				case 1:
					((BasePanel)(this)).OnCloseTweenEnd();
					return;
				}
				num = 1;
			}
		}

		public override void SetActive(bool value)
		{
			int num;
			if (!value)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((UIBase)(this)).SetActive(((value ? ((byte)1) : ((byte)0))) != 0);
				return;
			}
			if (_closing)
			{
				return;
			}
			goto IL_0018;
		}

		protected override void OnDestroy()
		{
			_openedView = null;
			_viewOpenTask = null;
			_viewHidden = (byte)(0) != 0;
			_closing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		[AsyncStateMachine(typeof(<OpenIdentityViewAsync>d__16))]
		private unsafe ETTask OpenIdentityViewAsync(string viewName)
		{
			<OpenIdentityViewAsync>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.viewName = viewName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClickBackBtn()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_closing)
					{
						return;
					}
					break;
				case 0:
					_closing = (byte)(1) != 0;
					((ETTask)(((MyIdolPanel)(this)).BeginCloseAsync((_closeId)))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<BeginCloseAsync>d__18))]
		private unsafe ETTask BeginCloseAsync(int closeId)
		{
			<BeginCloseAsync>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.closeId = closeId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<FinishCloseAsync>d__19))]
		private unsafe ETTask FinishCloseAsync(ETTask panelTween, int closeId)
		{
			<FinishCloseAsync>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.panelTween = panelTween;
			obj.closeId = closeId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GotoLobbyDelayedAsync>d__20))]
		private unsafe ETTask GotoLobbyDelayedAsync()
		{
			<GotoLobbyDelayedAsync>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
