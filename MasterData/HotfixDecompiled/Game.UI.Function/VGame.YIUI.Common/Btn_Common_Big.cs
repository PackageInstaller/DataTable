namespace VGame.YIUI.Common
{
	public sealed class Btn_Common_Big : Btn_Common_BigBase
	{
		public enum EBtn_Cultivation_BigState
		{
			Yellow,
			White,
			Disable,
			Black
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventOnClickAsyncAction>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Btn_Common_Big <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Btn_Common_Big btn_Common_Big = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 2);
					ETTask eTTask = default;
					ETTask eTTask2 = default;
					Func<ETTask> func = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 0:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00c0;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						default:
						{
							Func<ETTask> clickAsync = btn_Common_Big._clickAsync;
							if (clickAsync == null)
							{
								func = clickAsync;
								num2 = 1;
							}
							else
							{
								func = clickAsync;
								num2 = 3;
							}
							continue;
						}
						case 7:
							eTTask2 = (ETTask)obj2;
							if (eTTask2 != null)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0037;
						case 1:
							obj = null;
							break;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c0;
						case 3:
							{
								obj = func();
								break;
							}
							IL_00c0:
							num2 = 5;
							continue;
						}
						obj2 = obj;
						num2 = 7;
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

		private UnityAction _click;

		private Func<ETTask> _clickAsync;

		public void SetBtnState(EBtn_Cultivation_BigState state)
		{
			((UIStateBinder)(((Btn_Common_BigBase)(this)).u_ComBtn_Cultivation_BigUIStateBinder)).ApplyState(((int)state));
		}

		public void SetBtnInteractable(bool interactable)
		{
			((Selectable)(((Btn_Common_BigBase)(this)).u_ComClickUIButton)).interactable = ((interactable ? ((byte)1) : ((byte)0))) != 0;
		}

		public void SetBtnName(string name)
		{
			((TMP_Text)(((Btn_Common_BigBase)(this)).u_ComTxt_BtnTextMeshProUGUI)).text = (string)(name);
		}

		public void SetBtnNumber(string number)
		{
			((TMP_Text)(((Btn_Common_BigBase)(this)).u_ComTxt_NumberTextMeshProUGUI)).text = (string)(number);
			((Btn_Common_BigBase)(this)).ApplyStateWithNumber((Btn_Common_BigBase.EWithNumber)(1));
		}

		public void ClearBtnNumber()
		{
			((Btn_Common_BigBase)(this)).ApplyStateWithNumber((Btn_Common_BigBase.EWithNumber)(0));
		}

		public void SetBtnAction(UnityAction action)
		{
			_click = action;
			_clickAsync = null;
		}

		public void SetBtnAudio(int soundId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Btn_Common_BigBase)(this)).u_ComClickUIButton) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((Btn_Common_BigBase)(this)).u_ComClickUIButton.btnAudioId = soundId;
					return;
				}
				num = 1;
			}
		}

		public void RemoveBtnAction(UnityAction action)
		{
			_click = (UnityAction)Delegate.Remove(_click, action);
			_clickAsync = null;
		}

		public void SetBtnAsyncAction(Func<ETTask> action)
		{
			_click = null;
			_clickAsync = action;
		}

		public void RemoveAllBtnActions()
		{
			_click = null;
			_clickAsync = null;
		}

		protected override void OnEventOnClickAction()
		{
			int num = 1;
			UnityAction unityAction = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					unityAction();
					return;
				}
				UnityAction click = _click;
				if (click == null)
				{
					unityAction = click;
					num = 2;
				}
				else
				{
					unityAction = click;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnEventOnClickAsyncAction>d__13))]
		protected unsafe override ETTask OnEventOnClickAsyncAction()
		{
			<OnEventOnClickAsyncAction>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
