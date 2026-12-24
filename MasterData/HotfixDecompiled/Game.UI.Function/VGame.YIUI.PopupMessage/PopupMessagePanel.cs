namespace VGame.YIUI.PopupMessage
{
	[PanelEvent]
	public sealed class PopupMessagePanel : PopupMessagePanelBase, IYIUIOpen<MessageBoxData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PopupMessagePanel <>4__this;

			public MessageBoxData p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PopupMessagePanel popupMessagePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a8;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a8;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								popupMessagePanel._data = p1;
								((TMP_Text)(((PopupMessagePanelBase)(popupMessagePanel)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(p1.title);
								((TMP_Text)(((PopupMessagePanelBase)(popupMessagePanel)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(p1.content);
								((TMP_Text)(((PopupMessagePanelBase)(popupMessagePanel)).u_ComTxt_ConfirmTextMeshProUGUI)).text = (string)(p1.okLabel);
								((TMP_Text)(((PopupMessagePanelBase)(popupMessagePanel)).u_ComTxt_CancelTextMeshProUGUI)).text = (string)(p1.cancelLabel);
								((GameObject)(((UnityEngine.Component)(((PopupMessagePanelBase)(popupMessagePanel)).u_ComBtn_ConfirmRectTransform)).gameObject)).Active((((((uint)p1.style & (uint)(1)) == (uint)(1)) ? ((byte)1) : ((byte)0))) != 0);
								((GameObject)(((UnityEngine.Component)(((PopupMessagePanelBase)(popupMessagePanel)).u_ComBtn_CancelRectTransform)).gameObject)).Active((((((uint)p1.style & (uint)2) == (uint)2) ? ((byte)1) : ((byte)0))) != 0);
								((GameObject)(((UnityEngine.Component)(((PopupMessagePanelBase)(popupMessagePanel)).u_ComBtn_CloseRectTransform)).gameObject)).Active((((((uint)p1.style & (uint)(4)) == (uint)ExprUtility.Add((2018297415), (-2018297411))) ? ((byte)1) : ((byte)0))) != 0);
								((GameObject)(((UnityEngine.Component)(((PopupMessagePanelBase)(popupMessagePanel)).u_ComImageBlurImage)).gameObject)).Active(((p1.enableUIBlur ? ((byte)1) : ((byte)0))) != 0);
								flag = (byte)(1) != 0;
								break;
							}
							IL_00a8:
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

		private MessageBoxData _data;

		protected override void Initialize()
		{
		}

		protected override void OnEventCancelAction()
		{
			int num = 1;
			Action<MessageBoxCallbackData> action = default;
			MessageBoxCallbackData obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 0;
					continue;
				case 3:
					action(obj);
					goto case 2;
				case 0:
					((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return;
				}
				obj = new MessageBoxCallbackData
				{
					style = (MessageBoxStyle)2,
					args = _data.args,
					data = _data
				};
				Action<MessageBoxCallbackData> callback = _data.callback;
				if (callback == null)
				{
					action = callback;
					num = 2;
				}
				else
				{
					action = callback;
					num = 3;
				}
			}
		}

		protected override void OnEventConfirmAction()
		{
			int num = 2;
			Action<MessageBoxCallbackData> action = default;
			MessageBoxCallbackData obj = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					action(obj);
					goto case 0;
				case 0:
					num = 1;
					continue;
				case 1:
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
					return;
				}
				obj = new MessageBoxCallbackData
				{
					style = (MessageBoxStyle)(1),
					args = _data.args,
					data = _data
				};
				Action<MessageBoxCallbackData> callback = _data.callback;
				if (callback == null)
				{
					action = callback;
					num = 0;
				}
				else
				{
					action = callback;
					num = 3;
				}
			}
		}

		protected override void OnEventCloseAction()
		{
			int num = 1;
			Action<MessageBoxCallbackData> action = default;
			MessageBoxCallbackData obj = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					action(obj);
					goto case 0;
				case 0:
					num = 2;
					continue;
				case 2:
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
					return;
				}
				obj = new MessageBoxCallbackData
				{
					style = (MessageBoxStyle)ExprUtility.Add((2018297415), (-2018297411)),
					args = _data.args,
					data = _data
				};
				Action<MessageBoxCallbackData> callback = _data.callback;
				if (callback == null)
				{
					action = callback;
					num = 0;
				}
				else
				{
					action = callback;
					num = 3;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__5))]
		public unsafe ETTask<bool> OnOpen(MessageBoxData p1)
		{
			<OnOpen>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
