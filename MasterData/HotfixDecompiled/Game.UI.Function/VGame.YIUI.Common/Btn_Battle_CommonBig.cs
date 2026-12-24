namespace VGame.YIUI.Common
{
	public sealed class Btn_Battle_CommonBig : Btn_Battle_CommonBigBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventETClickAction>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Btn_Battle_CommonBig <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Btn_Battle_CommonBig btn_Battle_CommonBig = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask2 = default;
					object obj2 = default;
					ETTask eTTask = default;
					Func<ETTask> func = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 6:
							eTTask2 = (ETTask)obj2;
							if (eTTask2 != null)
							{
								num2 = 4;
								continue;
							}
							goto end_IL_0037;
						case 1:
							obj = null;
							break;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							obj = func();
							break;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f4;
						default:
						{
							Func<ETTask> onClickAsync = btn_Battle_CommonBig.onClickAsync;
							if (onClickAsync == null)
							{
								func = onClickAsync;
								num2 = 1;
							}
							else
							{
								func = onClickAsync;
								num2 = 3;
							}
							continue;
						}
						case 4:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00f4;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								goto end_IL_0037;
							}
							IL_00f4:
							num2 = 7;
							continue;
						}
						obj2 = obj;
						num2 = 6;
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

		private System.Action onClick;

		private Func<ETTask> onClickAsync;

		protected int defaultState;

		protected override void Initialize()
		{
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
			onClick = null;
			onClickAsync = null;
		}

		protected override void OnEventClickAction()
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action();
					return;
				}
				System.Action action2 = onClick;
				if (action2 == null)
				{
					action = action2;
					num = 2;
				}
				else
				{
					action = action2;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnEventETClickAction>d__8))]
		protected unsafe override ETTask OnEventETClickAction()
		{
			<OnEventETClickAction>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetOnClick(System.Action action)
		{
			onClick = action;
			onClickAsync = null;
		}

		public void SetOnClickAsync(Func<ETTask> action)
		{
			onClick = null;
			onClickAsync = action;
		}

		public void SetText(string text)
		{
			((TMP_Text)(((Btn_Battle_CommonBigBase)(this)).u_ComTxtTextMeshProUGUI)).SetText((string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void SetShowPT(bool bOn)
		{
			((UIStateBinder)(((Btn_Battle_CommonBigBase)(this)).u_ComBtn_Battle_CommonBigUIStateBinder_1)).ApplyState(((((bOn ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		public void InitState(int state)
		{
			defaultState = state;
			((UIStateBinder)(((Btn_Battle_CommonBigBase)(this)).u_ComBtn_Battle_CommonBigUIStateBinder)).ApplyState((defaultState));
		}

		public void SetGray(bool bGray, bool bChangeEnable = true)
		{
			int num = 1;
			UIButton uIButton2 = default;
			UIButton uIButton3 = default;
			int num3 = default;
			while (true)
			{
				UIButton uIButton;
				int num2;
				switch (num)
				{
				case 4:
					uIButton = uIButton2;
					num2 = (((bChangeEnable ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00b1;
				case 0:
					((Selectable)(uIButton3)).interactable = (((byte)num3)) != 0;
					num = (bGray ? 3 : 5);
					continue;
				case 2:
					uIButton = uIButton2;
					num2 = 1;
					goto IL_00b1;
				case 3:
					((UIStateBinder)(((Btn_Battle_CommonBigBase)(this)).u_ComBtn_Battle_CommonBigUIStateBinder)).ApplyState((2));
					return;
				case 5:
					{
						((UIStateBinder)(((Btn_Battle_CommonBigBase)(this)).u_ComBtn_Battle_CommonBigUIStateBinder)).ApplyState((defaultState));
						return;
					}
					IL_00b1:
					num3 = num2;
					uIButton3 = uIButton;
					num = 0;
					continue;
				}
				UIButton uIButton4 = ((Btn_Battle_CommonBigBase)(this)).u_ComClickUIButton;
				if (bGray)
				{
					uIButton2 = uIButton4;
					num = 4;
				}
				else
				{
					uIButton2 = uIButton4;
					num = 2;
				}
			}
		}

		public void SetPT(int cost, int total)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((TMP_Text)(((Btn_Battle_CommonBigBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(ZString.Format((string)("<color=#ff4ba3ff>{0}</color>/{1}"), (cost), (total))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 0:
					cost *= -1;
					num = ((cost > total) ? 2 : 3);
					break;
				default:
					num = ((cost > ExprUtility.Multiply((-1691519837), (0))) ? 4 : 0);
					break;
				case 4:
					((TMP_Text)(((Btn_Battle_CommonBigBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(ZString.Format((string)("<color=#7ff0a3ff>+{0}</color>/{1}"), (cost), (total))), (((byte)(1))) != 0);
					return;
				case 3:
					((TMP_Text)(((Btn_Battle_CommonBigBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}/{1}"), (cost), (total))), (((byte)(1))) != 0);
					return;
				}
			}
		}
	}
}
