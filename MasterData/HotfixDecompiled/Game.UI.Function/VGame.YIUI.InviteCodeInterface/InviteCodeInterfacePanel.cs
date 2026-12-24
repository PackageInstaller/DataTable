namespace VGame.YIUI.InviteCodeInterface
{
	[PanelEvent]
	public sealed class InviteCodeInterfacePanel : InviteCodeInterfacePanelBase, IYIUIOpen<int>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__13 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006d;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_006d;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_006d:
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public InviteCodeInterfacePanel <>4__this;

			public int inviteCode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				InviteCodeInterfacePanel inviteCodeInterfacePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((InviteCodeInterfacePanel)(inviteCodeInterfacePanel)).SetInviteCode((inviteCode));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private const string InviteCodeFormat = "D6";

		private const int TextCopy = 302088;

		private const int TextTips = 302052;

		private int _inviteCode;

		private UIButton CloseButton => ((Popup_Inbattle_TipsBase)(((InviteCodeInterfacePanelBase)(this)).u_UIPopup_Inbattle_Tips)).u_ComBtn_CloseUIButton;

		private Btn_Battle_CommonBig CopyButton => ((Popup_Inbattle_TipsBase)(((InviteCodeInterfacePanelBase)(this)).u_UIPopup_Inbattle_Tips)).u_UIBtn_Battle_CommonBig;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((InviteCodeInterfacePanel)(this)).CloseButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickClose)));
			((Btn_Battle_CommonBig)(((InviteCodeInterfacePanel)(this)).CopyButton)).SetOnClick((System.Action)(new System.Action(OnClickCopy)));
			((Btn_Battle_CommonBig)(((InviteCodeInterfacePanel)(this)).CopyButton)).SetText((string)(Lang.GetText((302088), (((byte)(0))) != 0)));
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
			((UnityEngine.Events.UnityEvent)(((Button)(((InviteCodeInterfacePanel)(this)).CloseButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickClose)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__13))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(int inviteCode)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.inviteCode = inviteCode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetInviteCode(int inviteCode)
		{
			int num = 3;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 4:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = inviteCode.ToString("D6");
					goto IL_00aa;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = string.Empty;
					goto IL_00aa;
				case 0:
				{
					TextMeshProUGUI textMeshProUGUI4 = ((InviteCodeInterfacePanelBase)(this)).u_ComTxt_CodeTextMeshProUGUI;
					if (inviteCode <= ExprUtility.Multiply((-1691519837), (0)))
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 1;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 4;
					}
					break;
				}
				default:
					_inviteCode = inviteCode;
					if ((UnityEngine.Object)(((InviteCodeInterfacePanelBase)(this)).u_ComTxt_CodeTextMeshProUGUI) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 2:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_00aa:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 2;
					break;
				}
			}
		}

		private void OnClickClose()
		{
			((ETTask)(((BasePanel)(this)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
		}

		private void OnClickCopy()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_inviteCode <= 0)
					{
						return;
					}
					break;
				case 0:
				{
					GUIUtility.systemCopyBuffer = (string)(_inviteCode.ToString("D6"));
					string text = Lang.GetText((302052), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((236430119));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					((ETTask)(((BasePanel)(this)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
				}
				num = 0;
			}
		}
	}
}
