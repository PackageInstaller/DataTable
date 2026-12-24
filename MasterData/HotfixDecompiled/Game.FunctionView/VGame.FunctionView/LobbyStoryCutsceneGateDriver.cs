namespace VGame.FunctionView
{
	internal static class LobbyStoryCutsceneGateDriver
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DeferredRefreshAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int token;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dd;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00dd;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (token != _refreshToken)
							{
								break;
							}
							num2 = 2;
							continue;
						case 2:
							{
								LobbyStoryCutsceneGateDriver.RefreshAllGates();
								break;
							}
							IL_00dd:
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

		private static readonly List<LobbyStoryCutsceneActiveGate> _gates = new List<LobbyStoryCutsceneActiveGate>();

		private static EventDispatcherComponent _subscribedDispatcher;

		private static int _refreshToken;

		public static void Register(LobbyStoryCutsceneActiveGate gate)
		{
						goto __obf_state_219_default;
			__obf_state_219_0:
				if (_gates.Contains(gate))
				{
					return;
				}
				goto __obf_state_219_1;
			__obf_state_219_default:
				if (!(UnityEngine.Object)(gate) == (UnityEngine.Object)(null))
				{
					goto __obf_state_219_0;
				}
				return;
			__obf_state_219_1:
				_gates.Add(gate);
				LobbyStoryCutsceneGateDriver.EnsureSubscribed();
				((LobbyStoryCutsceneActiveGate)(gate)).ApplyByCurrentState();
				return;


		}

		public static void Unregister(LobbyStoryCutsceneActiveGate gate)
		{
			switch (0)
			{
			}
			_gates.Remove(gate);
			if (_gates.Count == 0)
			{
				LobbyStoryCutsceneGateDriver.Unsubscribe();
			}
		}

		private static void EnsureSubscribed()
		{
			EventDispatcherComponent eventDispatcherComponent = default;
						goto __obf_state_220_default;
			__obf_state_220_default:
				eventDispatcherComponent = YIUIComponent.EventDispatcher;
				if (eventDispatcherComponent != null)
				{
					goto __obf_state_220_0;
				}
				return;
			__obf_state_220_0:
				if (_subscribedDispatcher != eventDispatcherComponent)
				{
					if (_subscribedDispatcher != null)
					{
						goto __obf_state_220_2;
					}
					goto IL_0047;
				}
				return;
			__obf_state_220_2:
				((EventDispatcherComponent)(_subscribedDispatcher)).UnRegisterEvent((Action<DisplayCameraPlayingChangeEvent>)(new Action<DisplayCameraPlayingChangeEvent>(OnPlayingCameraChanged)));
				((EventDispatcherComponent)(_subscribedDispatcher)).UnRegisterEvent((Action<DisplayEvent>)(new Action<DisplayEvent>(OnDisplayEvent)));
				goto IL_0047;
			__obf_state_220_3:
				{
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<DisplayCameraPlayingChangeEvent>)(new Action<DisplayCameraPlayingChangeEvent>(OnPlayingCameraChanged)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<DisplayEvent>)(new Action<DisplayEvent>(OnDisplayEvent)), (((byte)(0))) != 0);
					_subscribedDispatcher = eventDispatcherComponent;
					return;
				}
			IL_0047:
				goto __obf_state_220_3;


		}

		private static void Unsubscribe()
		{
			if (_subscribedDispatcher != null)
			{
				switch (0)
				{
				}
				((EventDispatcherComponent)(_subscribedDispatcher)).UnRegisterEvent((Action<DisplayCameraPlayingChangeEvent>)(new Action<DisplayCameraPlayingChangeEvent>(OnPlayingCameraChanged)));
				((EventDispatcherComponent)(_subscribedDispatcher)).UnRegisterEvent((Action<DisplayEvent>)(new Action<DisplayEvent>(OnDisplayEvent)));
				_subscribedDispatcher = null;
			}
		}

		private static void OnPlayingCameraChanged(DisplayCameraPlayingChangeEvent _)
		{
			LobbyStoryCutsceneGateDriver.RequestDeferredRefresh();
		}

		private static void OnDisplayEvent(DisplayEvent evt)
		{
			LobbyStoryCutsceneGateDriver.RequestDeferredRefresh();
		}

		private static void RequestDeferredRefresh()
		{
			_refreshToken += 1;
			((ETTask)(LobbyStoryCutsceneGateDriver.DeferredRefreshAsync((_refreshToken)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<DeferredRefreshAsync>d__10))]
		private unsafe static ETTask DeferredRefreshAsync(int token)
		{
			<DeferredRefreshAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.token = token;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyStoryCutsceneGateDriver.<DeferredRefreshAsync>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void RefreshAllGates()
		{
			int num = 2;
			int num2 = default;
			LobbyStoryCutsceneActiveGate lobbyStoryCutsceneActiveGate2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = _gates.Count - (1);
					goto IL_0070;
				case 3:
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						break;
					}
					return;
				case 1:
					num = 6;
					break;
				case 6:
					num2 -= 1;
					goto IL_0070;
				case 0:
					if (num2 < _gates.Count)
					{
						num = 4;
						break;
					}
					goto case 1;
				case 5:
					((LobbyStoryCutsceneActiveGate)(lobbyStoryCutsceneActiveGate2)).ApplyByCurrentState();
					goto case 1;
				case 4:
					{
						LobbyStoryCutsceneActiveGate lobbyStoryCutsceneActiveGate = _gates[num2];
						if ((object)lobbyStoryCutsceneActiveGate == null)
						{
							lobbyStoryCutsceneActiveGate2 = lobbyStoryCutsceneActiveGate;
							num = 1;
						}
						else
						{
							lobbyStoryCutsceneActiveGate2 = lobbyStoryCutsceneActiveGate;
							num = 5;
						}
						break;
					}
					IL_0070:
					num = 3;
					break;
				}
			}
		}
	}
}
