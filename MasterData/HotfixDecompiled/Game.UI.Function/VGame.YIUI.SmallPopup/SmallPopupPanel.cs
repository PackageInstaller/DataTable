namespace VGame.YIUI.SmallPopup
{
	[PanelEvent]
	public sealed class SmallPopupPanel : SmallPopupPanelBase, IYIUIOpen<SmallPopupParam>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ConfirmInputWithFilterAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SmallPopupPanel <>4__this;

			private SmallPopupParam <param>5__2;

			private string <text>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SmallPopupPanel smallPopupPanel = <>4__this;
				try
				{
					int num2;
					if (num != 0)
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 0:
								break;
							case 1:
								goto end_IL_0034;
							default:
								if (!smallPopupPanel._confirming)
								{
									num2 = 0;
									continue;
								}
								goto end_IL_002b;
							}
							<param>5__2 = smallPopupPanel._param;
							<text>5__3 = ((Item_TextInput)(((SmallPopupPanelBase)(smallPopupPanel)).u_UIItem_TextInput)).Text;
							if (!string.IsNullOrEmpty(<text>5__3))
							{
								num2 = 1;
								continue;
							}
							goto IL_028a;
							continue;
							end_IL_0034:
							break;
						}
						smallPopupPanel._confirming = (byte)(1) != 0;
					}
					string text = default;
					try
					{
						num2 = ((num != 0) ? 1 : 0);
						ETTask<string> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask<string>)(TextUtils.SensitiveWordFilter((string)(<text>5__3), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask<string>)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0173;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								eTTask = (ETTask<string>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0173;
							case 2:
								{
									text = ((ETTask<string>)(eTTask)).GetResult();
									break;
								}
								IL_0173:
								num2 = 2;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								smallPopupPanel._confirming = (byte)(0) != 0;
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
					num2 = 8;
					goto IL_020e;
					IL_020e:
					Action<string> action = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							Log.LogWarning((string)("[SmallPopup] 输入内容敏感词过滤未完成，保留输入待重试"));
							goto end_IL_020e;
						default:
							if (smallPopupPanel._param != <param>5__2)
							{
								goto end_IL_020e;
							}
							num2 = 5;
							continue;
						case 0:
							if (text != <text>5__3)
							{
								num2 = 3;
								continue;
							}
							break;
						case 7:
							num2 = 1;
							continue;
						case 2:
							action(<text>5__3);
							goto case 7;
						case 5:
							num2 = ((!string.IsNullOrEmpty(text)) ? 0 : 6);
							continue;
						case 3:
						{
							string text2 = YIUIL10N.GetText((ExprUtility.Add((-614027736), (614927751))));
							int num3 = 0;
							int num4 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((316644622));
							UIHelper.ShowTips((string)(text2), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							goto end_IL_020e;
						}
						case 4:
						{
							Action<string> onInputConfirm = <param>5__2.OnInputConfirm;
							if (onInputConfirm == null)
							{
								action = onInputConfirm;
								num2 = 7;
							}
							else
							{
								action = onInputConfirm;
								num2 = 2;
							}
							continue;
						}
						case 1:
							((ETTask)(((BasePanel)(smallPopupPanel)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
							goto end_IL_020e;
						}
						goto IL_028a;
						continue;
						end_IL_020e:
						break;
					}
					goto end_IL_002b;
					IL_028a:
					num2 = 4;
					goto IL_020e;
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<param>5__2 = null;
					<text>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<param>5__2 = null;
				<text>5__3 = null;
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
		private struct <OnOpen>d__5 : IAsyncStateMachine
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
							goto IL_00a1;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a1;
						case 3:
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
							IL_00a1:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public SmallPopupParam param;

			public SmallPopupPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SmallPopupPanel smallPopupPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 9 : 11);
					object obj2 = default;
					Item_TipsWithDontShowAgain item_TipsWithDontShowAgain2 = default;
					object obj = default;
					Item_TextInput item_TextInput = default;
					SmallPopupPanel smallPopupPanel3 = default;
					ETTask eTTask = default;
					SmallPopupPanel smallPopupPanel4 = default;
					int num4 = default;
					while (true)
					{
						Item_TipsWithDontShowAgain item_TipsWithDontShowAgain;
						string text2;
						Item_TextInput item_TextInput2;
						string text;
						SmallPopupPanel smallPopupPanel2;
						int num3;
						switch (num2)
						{
						case 6:
							item_TipsWithDontShowAgain = ((SmallPopupPanelBase)(smallPopupPanel)).u_UIItem_TipsWithDontShowAgain;
							text2 = param.Content;
							if (text2 == null)
							{
								obj2 = text2;
								item_TipsWithDontShowAgain2 = item_TipsWithDontShowAgain;
								num2 = 15;
								continue;
							}
							goto IL_03dd;
						case 0:
							((Item_TextInput)(((SmallPopupPanelBase)(smallPopupPanel)).u_UIItem_TextInput)).SetConfig((string)(param.Title), (param.MaxLength));
							item_TextInput2 = ((SmallPopupPanelBase)(smallPopupPanel)).u_UIItem_TextInput;
							text = param.InitialText;
							if (text == null)
							{
								obj = text;
								item_TextInput = item_TextInput2;
								num2 = 4;
								continue;
							}
							goto IL_03bd;
						case 8:
							smallPopupPanel._param = param;
							if (param.Background != (ESmallPopupBackground)(1))
							{
								smallPopupPanel3 = smallPopupPanel;
								num2 = 5;
							}
							else
							{
								smallPopupPanel3 = smallPopupPanel;
								num2 = 14;
							}
							continue;
						case 3:
							((Item_TipsWithDontShowAgain)(item_TipsWithDontShowAgain2)).SetData((string)(obj2));
							((Item_TipsWithDontShowAgain)(((SmallPopupPanelBase)(smallPopupPanel)).u_UIItem_TipsWithDontShowAgain)).SetChecked((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_01ac;
						case 14:
							smallPopupPanel2 = smallPopupPanel3;
							num3 = 1;
							goto IL_039d;
						case 4:
							item_TextInput2 = item_TextInput;
							text = string.Empty;
							goto IL_03bd;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0080;
						case 15:
							item_TipsWithDontShowAgain = item_TipsWithDontShowAgain2;
							text2 = string.Empty;
							goto IL_03dd;
						case 13:
							((Item_TextInput)(item_TextInput)).SetText((string)(obj));
							goto IL_01ac;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0080;
						case 10:
							((ETTask)(eTTask)).GetResult();
							num2 = ((param != null) ? 8 : 2);
							continue;
						case 2:
							Log.LogError((string)("[SmallPopup] 打开参数为 null"));
							((ETTask)(((BasePanel)(smallPopupPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
							flag = (byte)(0) != 0;
							break;
						case 12:
						{
							((SmallPopupPanelBase)(smallPopupPanel4)).ApplyStateDifferentBg((SmallPopupPanelBase.EDifferentBg)(num4));
							bool flag2 = param.Mode == (ESmallPopupMode)ExprUtility.Xor((-2097817526), (-2097817525));
							((UIBase)(((SmallPopupPanelBase)(smallPopupPanel)).u_UIItem_TipsWithDontShowAgain)).SetActive(((((flag2 ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
							((UIBase)(((SmallPopupPanelBase)(smallPopupPanel)).u_UIItem_TextInput)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
							num2 = ((!flag2) ? 6 : 0);
							continue;
						}
						case 5:
							smallPopupPanel2 = smallPopupPanel3;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_039d;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_03bd:
							obj = text;
							item_TextInput = item_TextInput2;
							num2 = 13;
							continue;
							IL_03dd:
							obj2 = text2;
							item_TipsWithDontShowAgain2 = item_TipsWithDontShowAgain;
							num2 = 3;
							continue;
							IL_0080:
							num2 = 10;
							continue;
							IL_039d:
							num4 = num3;
							smallPopupPanel4 = smallPopupPanel2;
							num2 = 12;
							continue;
							IL_01ac:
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

		private const int TextSensitiveWord = 900015;

		private SmallPopupParam _param;

		private bool _confirming;

		protected override void Initialize()
		{
		}

		protected override void OnDestroy()
		{
			_param = null;
			_confirming = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__5))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__6))]
		public unsafe ETTask<bool> OnOpen(SmallPopupParam param)
		{
			<OnOpen>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.param = param;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickConfirmAction()
		{
			int num = 0;
			Action<bool> action = default;
			Action<string> action2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((_param.Mode != (ESmallPopupMode)(1)) ? 2 : 1);
					break;
				case 2:
				{
					Action<bool> onTipsConfirm = _param.OnTipsConfirm;
					if (onTipsConfirm == null)
					{
						action = onTipsConfirm;
						num = 4;
					}
					else
					{
						action = onTipsConfirm;
						num = 10;
					}
					break;
				}
				case 3:
					action2(((Item_TextInput)(((SmallPopupPanelBase)(this)).u_UIItem_TextInput)).Text);
					goto case 4;
				case 1:
					num = ((!_param.CheckSensitiveWord) ? 7 : 6);
					break;
				case 6:
					((ETTask)(((SmallPopupPanel)(this)).ConfirmInputWithFilterAsync())).Coroutine();
					return;
				case 7:
				{
					Action<string> onInputConfirm = _param.OnInputConfirm;
					if (onInputConfirm == null)
					{
						action2 = onInputConfirm;
						num = 9;
					}
					else
					{
						action2 = onInputConfirm;
						num = 3;
					}
					break;
				}
				case 10:
					action(((Item_TipsWithDontShowAgain)(((SmallPopupPanelBase)(this)).u_UIItem_TipsWithDontShowAgain)).IsChecked);
					goto case 4;
				case 4:
				case 9:
					num = 5;
					break;
				default:
					if (_param == null)
					{
						return;
					}
					num = 8;
					break;
				case 5:
					((ETTask)(((BasePanel)(this)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<ConfirmInputWithFilterAsync>d__8))]
		private unsafe ETTask ConfirmInputWithFilterAsync()
		{
			<ConfirmInputWithFilterAsync>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickCancelAction()
		{
			int num = 1;
			SmallPopupParam smallPopupParam = default;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				case 4:
					num = 2;
					break;
				default:
				{
					SmallPopupParam param = _param;
					if (param == null)
					{
						smallPopupParam = param;
						num = 4;
					}
					else
					{
						smallPopupParam = param;
						num = 0;
					}
					break;
				}
				case 0:
				{
					System.Action onCancel = smallPopupParam.OnCancel;
					if (onCancel == null)
					{
						action = onCancel;
						num = 3;
					}
					else
					{
						action = onCancel;
						num = 5;
					}
					break;
				}
				case 5:
					action();
					goto case 3;
				case 2:
					((ETTask)(((BasePanel)(this)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
					return;
				}
			}
		}
	}
}
