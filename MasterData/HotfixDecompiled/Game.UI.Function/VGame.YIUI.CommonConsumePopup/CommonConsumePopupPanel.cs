namespace VGame.YIUI.CommonConsumePopup
{
	[PanelEvent]
	public sealed class CommonConsumePopupPanel : CommonConsumePopupPanelBase, IYIUIOpen<CommonConsumeData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CommonConsumePopupPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonConsumePopupPanel commonConsumePopupPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<>7__wrap1 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 0 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0160;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								list.Add(((CommonConsumePopupPanel)(commonConsumePopupPanel)).<>n__1());
								list.Add(((CommonPopup)(((CommonConsumePopupPanelBase)(commonConsumePopupPanel)).u_UICommonPopup)).PlayHideAnimation());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0160;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0160:
								num2 = 1;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_01a1;
								}
								break;
							case 0:
								((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01a1:
							num2 = 0;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap1 = default;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__6 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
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
							goto IL_00e7;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e7;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00e7:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CommonConsumePopupPanel <>4__this;

			public CommonConsumeData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonConsumePopupPanel commonConsumePopupPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 5);
					UIAnimationAdapter uIAnimationAdapter2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							UIAnimationAdapter uIAnimationAdapter = commonConsumePopupPanel.uIAnimationAdapter;
							if ((object)uIAnimationAdapter == null)
							{
								uIAnimationAdapter2 = uIAnimationAdapter;
								num2 = 3;
							}
							else
							{
								uIAnimationAdapter2 = uIAnimationAdapter;
								num2 = 4;
							}
							continue;
						}
						case 4:
							((UIAnimationAdapter)(uIAnimationAdapter2)).SampleInitHide();
							goto case 3;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							num2 = 6;
							continue;
						case 6:
							((CommonConsumePopupPanel)(commonConsumePopupPanel)).SetCommonData((data));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ce;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ce;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00ce:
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
		private struct <OnOpenTween>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CommonConsumePopupPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonConsumePopupPanel commonConsumePopupPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<>7__wrap1 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 1 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								list.Add(((CommonConsumePopupPanel)(commonConsumePopupPanel)).<>n__0());
								list.Add(((CommonPopup)(((CommonConsumePopupPanelBase)(commonConsumePopupPanel)).u_UICommonPopup)).PlayShowAnimation());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_011e;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_011e;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_011e:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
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
					switch (0)
					{
					default:
						<>7__wrap1 = default;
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

		private const string DefaultTitle = "提示";

		private const string DefaultOkLabel = "确认";

		private const string DefaultCancelLabel = "取消";

		private const string DefaultOwnCountFormat = "当前拥有:{0}";

		private CommonConsumeData _data;

		protected override void Initialize()
		{
			((CommonPopup)(((CommonConsumePopupPanelBase)(this)).u_UICommonPopup)).SetOnConfirmAction((System.Action)(new System.Action(OnConfirmClick)));
			((CommonPopup)(((CommonConsumePopupPanelBase)(this)).u_UICommonPopup)).SetOnCancelAction((System.Action)(new System.Action(OnCancelClick)));
			((CommonPopup)(((CommonConsumePopupPanelBase)(this)).u_UICommonPopup)).SetOnCloseAction((System.Action)(new System.Action(OnCloseClick)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__6))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__7))]
		public unsafe ETTask<bool> OnOpen(CommonConsumeData data)
		{
			<OnOpen>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetCommonData(CommonConsumeData data)
		{
			int num = 4;
			TextMeshProUGUI textMeshProUGUI5 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI4;
				string text2;
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 1:
					textMeshProUGUI4 = textMeshProUGUI5;
					text2 = string.Empty;
					goto IL_0150;
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = string.Empty;
					goto IL_0129;
				case 0:
				{
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj2);
					((TMP_Text)(((CommonConsumePopupPanelBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("当前拥有:{0}"), (data.OwnedCount)));
					((Item_CommonItem_1_Big)(((CommonConsumePopupPanelBase)(this)).u_UIItem_CommonItem_1_Big)).UpdateRewardData((data.ItemId), (data.ConsumedCount));
					bool flag = (string.IsNullOrEmpty(data.ExtraContent) ? 1 : 0) == 0;
					((GameObject)(((UnityEngine.Component)(((CommonConsumePopupPanelBase)(this)).u_ComGroup_ExtraContent)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					TextMeshProUGUI textMeshProUGUI6 = ((CommonConsumePopupPanelBase)(this)).u_ComTxt_ExtraContent;
					if (!flag)
					{
						textMeshProUGUI5 = textMeshProUGUI6;
						num = 1;
					}
					else
					{
						textMeshProUGUI5 = textMeshProUGUI6;
						num = 5;
					}
					break;
				}
				case 5:
					textMeshProUGUI4 = textMeshProUGUI5;
					text2 = data.ExtraContent;
					goto IL_0150;
				default:
					_data = data;
					((CommonConsumePopupPanel)(this)).ApplyShell();
					textMeshProUGUI2 = ((CommonConsumePopupPanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI;
					text = data.Content;
					if (text == null)
					{
						obj2 = text;
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 2;
						break;
					}
					goto IL_0129;
				case 3:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_0129:
					obj2 = text;
					textMeshProUGUI3 = textMeshProUGUI2;
					num = 0;
					break;
					IL_0150:
					obj = text2;
					textMeshProUGUI = textMeshProUGUI4;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__9))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__10))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyShell()
		{
			PopupDataBase popupDataBase = new PopupDataBase
			{
				Title = "提示",
				OkLabel = "确认",
				CancelLabel = "取消",
				PopupState = (CommonPopupState)(1),
				Style = (MessageBoxStyle)7
			};
			((CommonPopup)(((CommonConsumePopupPanelBase)(this)).u_UICommonPopup)).SetData((PopupDataBase)(popupDataBase));
			((CommonPopup)(((CommonConsumePopupPanelBase)(this)).u_UICommonPopup)).SetCancelBtnState((BtnPopupStyle)(3));
			((CommonPopup)(((CommonConsumePopupPanelBase)(this)).u_UICommonPopup)).SetConfirmBtnState((BtnPopupStyle)(0));
		}

		private void OnConfirmClick()
		{
						goto __obf_state_819_default;
			__obf_state_819_0:
				_data.OnConfirm?.Invoke();
				return;
			__obf_state_819_default:
				((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
				if (_data.OwnedCount < _data.ConsumedCount)
				{
					goto __obf_state_819_3;
				}
				goto IL_00b0;
			__obf_state_819_2:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Multiply((1044295003), (2073150728))));
					UIHelper.ShowTips((string)("道具数量不足"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_819_3:
				{
					if (string.IsNullOrEmpty(_data.ExtraContent))
					{
						goto __obf_state_819_2;
					}
					goto IL_00b0;
				}
			IL_00b0:
				goto __obf_state_819_0;


		}

		private void OnCancelClick()
		{
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		private void OnCloseClick()
		{
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}
	}
}
