namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class Evt_UI_FunctionUnlockPresentHandler : AEvent<Evt_UI_FunctionUnlockPresent>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public LobbyPanel lobby;

			public System.Action origin;

			internal void <OpenFeatureUnlockPanel>b__0()
			{
				Evt_UI_FunctionUnlockPresentHandler.PlayMatchLockUnlockThen((LobbyPanel)(lobby), (System.Action)(origin));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenFeatureUnlockPanel>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_UI_FunctionUnlockPresent evt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 6 : 2);
					ETTask eTTask = default;
					System.Action action = default;
					<>c__DisplayClass1_0 obj3 = default;
					LobbyPanel lobbyPanel = default;
					<>c__DisplayClass1_0 obj2 = default;
					while (true)
					{
						<>c__DisplayClass1_0 obj;
						switch (num2)
						{
						case 0:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<FeatureUnlockPanel, ESystemType, System.Action>((ESystemType)((int)evt.SystemType), (System.Action)(action), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0128;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
						{
							<>c__DisplayClass1_0 obj5 = obj3;
							obj5.origin = evt.CompleteCallback;
							action = () =>
							{
								Evt_UI_FunctionUnlockPresentHandler.PlayMatchLockUnlockThen((LobbyPanel)(obj5.lobby), (System.Action)(obj5.origin));
							};
							goto IL_00a8;
						}
						case 5:
						{
							<>c__DisplayClass1_0 obj4 = new <>c__DisplayClass1_0();
							obj4.lobby = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<LobbyPanel>();
							LobbyPanel lobbyPanel2 = obj4.lobby;
							if (lobbyPanel2 == null)
							{
								lobbyPanel = lobbyPanel2;
								obj2 = obj4;
								num2 = 7;
							}
							else
							{
								lobbyPanel = lobbyPanel2;
								obj2 = obj4;
								num2 = 1;
							}
							continue;
						}
						case 1:
							obj = obj2;
							((LobbyPanel)(lobbyPanel)).HoldMatchLockForUnlock();
							goto IL_0208;
						case 7:
							obj = obj2;
							goto IL_0208;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0128;
						default:
							action = evt.CompleteCallback;
							if (Evt_UI_FunctionUnlockPresentHandler.IsMatchLockUnlock((ESystemType)((int)evt.SystemType)))
							{
								num2 = 5;
								continue;
							}
							goto IL_00a8;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0208:
							obj3 = obj;
							num2 = 3;
							continue;
							IL_0128:
							num2 = 8;
							continue;
							IL_00a8:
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
		private struct <PlayMatchLockUnlockThenAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyPanel lobby;

			public System.Action complete;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num == 0) ? 3 : 4);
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
								default:
									if (lobby != null)
									{
										num2 = 2;
										continue;
									}
									break;
								case 2:
									eTTask = ((ETTask)(((LobbyPanel)(lobby)).PlayMatchLockUnlockAsync())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_00e8;
								case 3:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_00e8;
								case 1:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_00e8:
									num2 = 1;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num2 = 3;
							System.Action action = default;
							while (true)
							{
								switch (num2)
								{
								case 1:
									break;
								case 0:
								{
									System.Action action2 = complete;
									if (action2 == null)
									{
										action = action2;
										num2 = 1;
									}
									else
									{
										action = action2;
										num2 = 2;
									}
									continue;
								}
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 0;
										continue;
									}
									break;
								case 2:
									action();
									break;
								}
								break;
							}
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

		protected override void Run(Scene scene, Evt_UI_FunctionUnlockPresent evt)
		{
			((ETTask)(((Evt_UI_FunctionUnlockPresentHandler)(this)).OpenFeatureUnlockPanel((evt)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<OpenFeatureUnlockPanel>d__1))]
		private unsafe ETTask OpenFeatureUnlockPanel(Evt_UI_FunctionUnlockPresent evt)
		{
			<OpenFeatureUnlockPanel>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsMatchLockUnlock(ESystemType systemType)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return systemType == (ESystemType)23;
				case 0:
					return (byte)(1) != 0;
				}
				num = ((systemType == (ESystemType)16) ? 0 : 1);
			}
		}

		private static void PlayMatchLockUnlockThen(LobbyPanel lobby, System.Action complete)
		{
			((ETTask)(Evt_UI_FunctionUnlockPresentHandler.PlayMatchLockUnlockThenAsync((LobbyPanel)(lobby), (System.Action)(complete)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<PlayMatchLockUnlockThenAsync>d__4))]
		private unsafe static ETTask PlayMatchLockUnlockThenAsync(LobbyPanel lobby, System.Action complete)
		{
			<PlayMatchLockUnlockThenAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.lobby = lobby;
			obj.complete = complete;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
