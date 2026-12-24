namespace VGame.YIUI.CultivationMain
{
	public sealed class Tips_NotAchieved : Tips_NotAchievedBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHide>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Tips_NotAchieved <>4__this;

			private ETCancellationToken <token>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_NotAchieved tips_NotAchieved = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((UIBase)(tips_NotAchieved)).SetActive((((byte)(0))) != 0);
							break;
						case 7:
							((ETTask)(eTTask)).GetResult();
							if (((ETCancellationToken)(<token>5__2)).IsCancel())
							{
								break;
							}
							num2 = 0;
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0090;
						case 5:
							tips_NotAchieved._isShowing = (byte)(0) != 0;
							<token>5__2 = new ETCancellationToken();
							tips_NotAchieved._hideCancellationToken = <token>5__2;
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Tips_NotAchievedBase)(tips_NotAchieved)).u_ComUIAnimationAdapter)).Play((string)("UI_Tips_NotAchieved_Hide"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(<token>5__2), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0090;
						case 3:
							num2 = (tips_NotAchieved._isShowing ? 5 : 4);
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (tips_NotAchieved._hideCancellationToken == null)
							{
								num2 = 3;
								continue;
							}
							break;
						case 0:
							{
								tips_NotAchieved._hideCancellationToken = null;
								((UIBase)(tips_NotAchieved)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_0090:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<token>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<token>5__2 = null;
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

		private const string ShowAnimation = "UI_Tips_NotAchieved_Show";

		private const string HideAnimation = "UI_Tips_NotAchieved_Hide";

		private bool _isFirst;

		private bool _isShowing;

		private ETCancellationToken _hideCancellationToken;

		private System.Action _clickCallback;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Tips_NotAchievedBase)(this)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClick)));
		}

		protected override void OnDestroy()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Tips_NotAchievedBase)(this)).u_ComClickUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClick)));
		}

		public void SetData(string text, System.Action clickCallback)
		{
			((TMP_Text)(((Tips_NotAchievedBase)(this)).u_ComTextTextMeshProUGUI)).text = (string)(text);
			_clickCallback = clickCallback;
		}

		protected override void OnDisable()
		{
			_isShowing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((Tips_NotAchieved)(this)).CancelHide();
			((UIAnimationAdapter)(((Tips_NotAchievedBase)(this)).u_ComUIAnimationAdapter)).StopAll();
		}

		public void PlayShow()
		{
						goto __obf_state_796_default;
			__obf_state_796_2:
				Canvas.ForceUpdateCanvases();
				_isFirst = (byte)(1) != 0;
				return;
			__obf_state_796_0:
				_isShowing = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				((UIAnimationAdapter)(((Tips_NotAchievedBase)(this)).u_ComUIAnimationAdapter)).StopAll();
				((ETTask)(((UIAnimationAdapter)(((Tips_NotAchievedBase)(this)).u_ComUIAnimationAdapter)).Play((string)("UI_Tips_NotAchieved_Show"), (((byte)(0))) != 0, (0), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
				if (!_isFirst)
				{
					goto __obf_state_796_2;
				}
				return;
			__obf_state_796_1:
				((Tips_NotAchieved)(this)).CancelHide();
				((UIBase)(this)).SetActive((((byte)(1))) != 0);
				if (((GameObject)(OwnerGameObject)).activeInHierarchy)
				{
					goto __obf_state_796_0;
				}
				return;
			__obf_state_796_default:
				if (!_isShowing)
				{
					goto __obf_state_796_1;
				}
				return;


		}

		[AsyncStateMachine(typeof(<PlayHide>d__11))]
		public unsafe ETTask PlayHide()
		{
			<PlayHide>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void CancelHide()
		{
			int num = 1;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					return;
				}
				ETCancellationToken hideCancellationToken = _hideCancellationToken;
				_hideCancellationToken = null;
				if (hideCancellationToken == null)
				{
					eTCancellationToken = hideCancellationToken;
					num = 0;
				}
				else
				{
					eTCancellationToken = hideCancellationToken;
					num = 2;
				}
			}
		}

		private void OnClick()
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					action();
					return;
				}
				System.Action clickCallback = _clickCallback;
				if (clickCallback == null)
				{
					action = clickCallback;
					num = 1;
				}
				else
				{
					action = clickCallback;
					num = 2;
				}
			}
		}
	}
}
