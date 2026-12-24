namespace VGame.YIUI.PopupDialog
{
	[PanelEvent]
	public sealed class PopupDialogPanel : PopupDialogPanelBase, IYIUIOpen<PopupDialogPanelData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PopupDialogPanel <>4__this;

			public PopupDialogPanelData p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PopupDialogPanel popupDialogPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dc;
						case 4:
							((GameObject)(((UnityEngine.Component)(((PopupDialogPanelBase)(popupDialogPanel)).u_ComButton_LaterButton)).gameObject)).SetActive((((byte)(1))) != 0);
							goto IL_0120;
						case 5:
							((TMP_Text)(((PopupDialogPanelBase)(popupDialogPanel)).u_ComText_InfoTextMeshProUGUI)).text = (string)(p1.content);
							((TMP_Text)(((PopupDialogPanelBase)(popupDialogPanel)).u_ComText_LaterTextMeshProUGUI)).text = (string)(p1.cancelLabel);
							((TMP_Text)(((PopupDialogPanelBase)(popupDialogPanel)).u_ComText_UpdateTextMeshProUGUI)).text = (string)(p1.okLabel);
							((Toggle)(((PopupDialogPanelBase)(popupDialogPanel)).u_ComToggleToggle)).isOn = ((p1.IsReminderAgain ? ((byte)1) : ((byte)0))) != 0;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00dc;
						case 0:
							((GameObject)(((UnityEngine.Component)(((PopupDialogPanelBase)(popupDialogPanel)).u_ComButton_LaterButton)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_0120;
						default:
							((PopupDialogPanel)(popupDialogPanel)).PlayOpenAnim();
							popupDialogPanel._data = p1;
							((GameObject)(((UnityEngine.Component)(((PopupDialogPanelBase)(popupDialogPanel)).u_ComButton_LaterButton)).gameObject)).SetActive((((byte)(0))) != 0);
							((GameObject)(((UnityEngine.Component)(((PopupDialogPanelBase)(popupDialogPanel)).u_ComGouxuanRectTransform)).gameObject)).SetActive(((p1.OpenReminderAgain ? ((byte)1) : ((byte)0))) != 0);
							switch (p1.style)
							{
							case PopupDialogPanelStyle.OK_Cancel:
								num2 = 4;
								continue;
							case PopupDialogPanelStyle.OK_Cancal_ReminderAgain:
								num2 = 0;
								continue;
							}
							goto IL_0120;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0120:
							num2 = 5;
							continue;
							IL_00dc:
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

		private PopupDialogPanelData _data;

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

		public void PlayOpenAnim()
		{
			((Animator)(((PopupDialogPanelBase)(this)).u_ComPopupDialogPanelAnimator)).Play((string)("UI_SkipPlotPopup_show"));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__7))]
		public unsafe ETTask<bool> OnOpen(PopupDialogPanelData p1)
		{
			<OnOpen>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickOkAction()
		{
			((PopupDialogPanel)(this)).ClickCallback((((byte)(1))) != 0);
		}

		protected override void OnEventClickCancelAction()
		{
			((PopupDialogPanel)(this)).ClickCallback((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void ClickCallback(bool isOk)
		{
			int num = 3;
			Action<PopupDialogPanelCallbackData> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
					if (_data != null)
					{
						num = 0;
						break;
					}
					return;
				case 1:
					return;
				case 2:
					action(new PopupDialogPanelCallbackData
					{
						IsOK = isOk,
						IsReminderAgain = ((Toggle)(((PopupDialogPanelBase)(this)).u_ComToggleToggle)).isOn
					});
					return;
				case 0:
				{
					Action<PopupDialogPanelCallbackData> callback = _data.callback;
					if (callback == null)
					{
						action = callback;
						num = 1;
					}
					else
					{
						action = callback;
						num = 2;
					}
					break;
				}
				}
			}
		}
	}
}
