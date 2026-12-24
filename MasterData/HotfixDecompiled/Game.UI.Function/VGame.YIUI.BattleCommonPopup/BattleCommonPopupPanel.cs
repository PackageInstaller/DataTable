namespace VGame.YIUI.BattleCommonPopup
{
	[PanelEvent]
	public sealed class BattleCommonPopupPanel : BattleCommonPopupPanelBase, IYIUIOpen<CommonPopupData>, IYIUIOpen, IYIUIOpen<int, System.Action>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			public BattleCommonPopupPanel <>4__this;

			public System.Action callback;

			internal void <OnOpen>b__0()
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
					((BasePanel)(<>4__this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					System.Action action2 = callback;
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
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleCommonPopupPanel <>4__this;

			public System.Action callback;

			public int textId;

			private <>c__DisplayClass13_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleCommonPopupPanel battleCommonPopupPanel = <>4__this;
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
							goto IL_0074;
						default:
							<>8__1 = new <>c__DisplayClass13_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.callback = callback;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0074;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								battleCommonPopupPanel._data = null;
								((BattleCommonPopupPanelBase)(battleCommonPopupPanel)).ApplyStateIsBtn((BattleCommonPopupPanelBase.EIsBtn)(1));
								((TMP_Text)(((BattleCommonPopupPanelBase)(battleCommonPopupPanel)).u_ComGuideContent)).SetText((string)(Lang.GetText((textId), (((byte)(0))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								battleCommonPopupPanel._closeGuide = () =>
								{
									int num3 = 0;
									System.Action action = default;
									while (true)
									{
										switch (num3)
										{
										case 2:
											return;
										default:
										{
											((BasePanel)(<>8__1.<>4__this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
											System.Action action2 = <>8__1.callback;
											if (action2 == null)
											{
												action = action2;
												num3 = 2;
											}
											else
											{
												action = action2;
												num3 = 1;
											}
											break;
										}
										case 1:
											action();
											return;
										}
									}
								};
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0074:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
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
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleCommonPopupPanel <>4__this;

			public CommonPopupData p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleCommonPopupPanel battleCommonPopupPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 4 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0113;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0113;
						case 2:
							((ETTask)(eTTask)).GetResult();
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((-306137355), (-1519430481))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							battleCommonPopupPanel._data = p1;
							num2 = ((battleCommonPopupPanel._data == null) ? 3 : 5);
							continue;
						case 5:
							{
								battleCommonPopupPanel._closeGuide = null;
								((BattleCommonPopupPanelBase)(battleCommonPopupPanel)).ApplyStateIsBtn((BattleCommonPopupPanelBase.EIsBtn)(0));
								((TMP_Text)(((BattleCommonPopupPanelBase)(battleCommonPopupPanel)).u_ComTxt_ContentTextMeshProUGUI)).SetText((string)(battleCommonPopupPanel._data.Content), (((byte)(1))) != 0);
								((UnityEngine.Events.UnityEvent)(((Button)(((BattleCommonPopupPanelBase)(battleCommonPopupPanel)).u_ComBtn_ConfirmUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(battleCommonPopupPanel.OnClickConfirm)));
								((UnityEngine.Events.UnityEvent)(((Button)(((BattleCommonPopupPanelBase)(battleCommonPopupPanel)).u_ComBtn_CancelUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(battleCommonPopupPanel.OnClickCancel)));
								battleCommonPopupPanel.CheckStr = battleCommonPopupPanel._data.ContentCheckBox;
								battleCommonPopupPanel.bCheckBox = ((uint)battleCommonPopupPanel._data.Style & (uint)8) == (uint)8;
								((GameObject)(((UnityEngine.Component)(((BattleCommonPopupPanelBase)(battleCommonPopupPanel)).u_ComTipsVGameToggleGroup)).gameObject)).SetActive(((battleCommonPopupPanel.bCheckBox ? ((byte)1) : ((byte)0))) != 0);
								((VGameToggleGroup)(((BattleCommonPopupPanelBase)(battleCommonPopupPanel)).u_ComTipsVGameToggleGroup)).SetSelectedIndex((-1));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0113:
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

		private CommonPopupData _data;

		private System.Action _closeGuide;

		private bool bCheckBox;

		private string CheckStr = "";

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnDestroy()
		{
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

		protected void OnClickCancel()
		{
			int num = 0;
			Action<CommonPopupCallbackData> action = default;
			CommonPopupCallbackData obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action(obj);
					return;
				}
				((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
				obj = new CommonPopupCallbackData
				{
					style = (MessageBoxStyle)2,
					args = _data.Args,
					data = _data
				};
				Action<CommonPopupCallbackData> callback = _data.Callback;
				if (callback == null)
				{
					action = callback;
					num = 2;
				}
				else
				{
					action = callback;
					num = 1;
				}
			}
		}

		protected void OnClickConfirm()
		{
			int num = 2;
			Action<CommonPopupCallbackData> action = default;
			CommonPopupCallbackData obj = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((LocalStorageComponent)(((Entity)(YIUIComponent.ClientScene)).LocalStorageComp())).SetIntAccountPref((string)(CheckStr), (ExprUtility.Xor((-2097817526), (-2097817525))), (string)("default"));
					goto IL_007b;
				case 4:
					if (((VGameToggleGroup)(((BattleCommonPopupPanelBase)(this)).u_ComTipsVGameToggleGroup)).SelectedIndex != -1)
					{
						num = 3;
						break;
					}
					goto IL_007b;
				case 5:
				{
					Action<CommonPopupCallbackData> callback = _data.Callback;
					if (callback == null)
					{
						action = callback;
						num = 0;
					}
					else
					{
						action = callback;
						num = 1;
					}
					break;
				}
				default:
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					obj = new CommonPopupCallbackData
					{
						style = (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)),
						args = _data.Args,
						data = _data
					};
					if (bCheckBox)
					{
						num = 4;
						break;
					}
					goto IL_007b;
				case 0:
					return;
				case 1:
					{
						action(obj);
						return;
					}
					IL_007b:
					num = 5;
					break;
				}
			}
		}

		protected override void OnEnable()
		{
			((UIBase)(this)).OnEnable();
		}

		protected override void OnDisable()
		{
			_closeGuide = null;
			((UIBase)(this)).OnDisable();
		}

		protected override void OnCloseTweenEnd()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = _data != null;
					((BasePanel)(this)).OnCloseTweenEnd();
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((default));
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__13))]
		public unsafe ETTask<bool> OnOpen(int textId, System.Action callback)
		{
			<OnOpen>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.textId = textId;
			obj.callback = callback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventGuideCloseAction()
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action();
					return;
				}
				System.Action closeGuide = _closeGuide;
				_closeGuide = null;
				if (closeGuide == null)
				{
					action = closeGuide;
					num = 1;
				}
				else
				{
					action = closeGuide;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		public unsafe ETTask<bool> OnOpen(CommonPopupData p1)
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
