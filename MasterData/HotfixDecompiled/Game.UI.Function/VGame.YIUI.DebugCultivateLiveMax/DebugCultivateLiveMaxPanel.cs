namespace VGame.YIUI.DebugCultivateLiveMax
{
	[PanelEvent]
	public sealed class DebugCultivateLiveMaxPanel : DebugCultivateLiveMaxPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DebugCultivateLiveMaxPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DebugCultivateLiveMaxPanel debugCultivateLiveMaxPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 5 : 0);
					CultivationComponent cultivationComponent = default;
					ETTask eTTask = default;
					Scene clientScene = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
						{
							int num3 = ((CultivationScheduleComponent)(((CultivationComponent)(cultivationComponent)).ScheduleComp())).GetLiveCountLimit();
							((TMP_Text)(((DebugCultivateLiveMaxPanelBase)(debugCultivateLiveMaxPanel)).u_ComText_CurrentMaxNum)).text = (string)(num3.ToString());
							goto IL_0147;
						}
						case 4:
							((TMP_Text)(((DebugCultivateLiveMaxPanelBase)(debugCultivateLiveMaxPanel)).u_ComText_CurrentMaxNum)).text = (string)("-");
							goto IL_0147;
						case 3:
							((ETTask)(eTTask)).GetResult();
							clientScene = YIUIComponent.ClientScene;
							cultivationComponent = null;
							if (clientScene != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_0187;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0153;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0153;
						case 6:
							cultivationComponent = ((Entity)(clientScene)).CultivationComp();
							goto IL_0187;
						case 1:
							{
								((TMP_InputField)(((DebugCultivateLiveMaxPanelBase)(debugCultivateLiveMaxPanel)).u_ComInput_TargetMaxNum)).text = (string)(string.Empty);
								((DebugCultivateLiveMaxPanel)(debugCultivateLiveMaxPanel)).ClearError();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0147:
							num2 = 1;
							continue;
							IL_0153:
							num2 = 3;
							continue;
							IL_0187:
							num2 = ((cultivationComponent == null) ? 4 : 7);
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

		private const int MinLiveMaxNum = 1;

		private const int MaxLiveMaxNum = 4;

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
		}

		[AsyncStateMachine(typeof(<OnOpen>d__7))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ShowError(string msg)
		{
			((TMP_Text)(((DebugCultivateLiveMaxPanelBase)(this)).u_ComU_Text_Error)).text = (string)(msg);
		}

		private void ClearError()
		{
			((TMP_Text)(((DebugCultivateLiveMaxPanelBase)(this)).u_ComU_Text_Error)).text = (string)(string.Empty);
		}

		protected override void OnEventU_ComButton_CancelAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
		}

		protected override void OnEventU_ComButton_CloseAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		protected override void OnEventU_ComButton_ConfirmAction()
		{
			int num = 0;
			int result = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (result >= (1))
					{
						num = 6;
						break;
					}
					goto IL_005d;
				case 7:
					num = ((!string.IsNullOrEmpty(text)) ? 3 : 9);
					break;
				case 4:
					text = text.Trim();
					goto IL_004b;
				case 2:
					((DebugCultivateLiveMaxPanel)(this)).ShowError((string)("请输入有效整数"));
					return;
				case 1:
					((DebugCultivateLiveMaxPanel)(this)).ShowError((string)(ZString.Format((string)("人数范围 {0}~{1}"), (ExprUtility.Xor((-2097817526), (-2097817525))), (4))));
					return;
				default:
					text = ((TMP_InputField)(((DebugCultivateLiveMaxPanelBase)(this)).u_ComInput_TargetMaxNum)).text;
					if (text != null)
					{
						num = 4;
						break;
					}
					goto IL_004b;
				case 6:
					if (result <= 4)
					{
						num = 5;
						break;
					}
					goto IL_005d;
				case 9:
					((DebugCultivateLiveMaxPanel)(this)).ShowError((string)("请输入数字"));
					return;
				case 3:
					num = ((!int.TryParse(text, out result)) ? 2 : 8);
					break;
				case 5:
					{
						string command = ZString.Concat((string)("gm:CultivateSetLiveMemberCntLimit("), (result), (string)(")"));
						((ET.EventSystem)(ET.Singleton<ET.EventSystem>.Instance)).Invoke((new Evt_SR_SendGMCmd
						{
							Command = command
						}));
						((DebugCultivateLiveMaxPanel)(this)).ClearError();
						((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
						return;
					}
					IL_004b:
					num = 7;
					break;
					IL_005d:
					num = 1;
					break;
				}
			}
		}
	}
}
