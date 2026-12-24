namespace VGame.YIUI.CommonPopup
{
	[PanelEvent]
	public sealed class CommonPopupPanel : CommonPopupPanelBase, IYIUIOpen<CommonPopupData>, IYIUIOpen
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			public CommonPopupData p1;

			public CommonPopupPanel <>4__this;

			public Action<string> <>9__1;

			internal void <OnOpen>b__0(int itemId)
			{
				int num = 2;
				Action<int, Action<string>> action = default;
				int num2 = default;
				Action<string> arg = default;
				while (true)
				{
					Action<int, Action<string>> action2;
					int num3;
					Action<string> action3;
					switch (num)
					{
					case 0:
						action2 = action;
						num3 = num2;
						action3 = (<>9__1 = (string text) =>
						{
							((TMP_Text)(((CommonPopupPanelBase)(<>4__this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(text);
						});
						goto IL_0061;
					default:
						action2 = p1.OnItemSelected;
						num3 = itemId;
						action3 = <>9__1;
						if (action3 == null)
						{
							arg = action3;
							num2 = num3;
							action = action2;
							num = 0;
							break;
						}
						goto IL_0061;
					case 1:
						{
							action(num2, arg);
							return;
						}
						IL_0061:
						arg = action3;
						num2 = num3;
						action = action2;
						num = 1;
						break;
					}
				}
			}

			internal void <OnOpen>b__1(string text)
			{
				((TMP_Text)(((CommonPopupPanelBase)(<>4__this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(text);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CommonPopupPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonPopupPanel commonPopupPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((CommonPopupPanelBase)(commonPopupPanel)).u_ComCommonPopupPanelUIAnimationAdapter)).Play((string)("UI_CommonPopup_Hide"), (((byte)(1))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00fc;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fc;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00fc:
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
		private struct <OnOpen>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CommonPopupData p1;

			public CommonPopupPanel <>4__this;

			private <>c__DisplayClass11_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonPopupPanel commonPopupPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 9 : 6);
					ETTask eTTask = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_038e;
						case 5:
							obj = (Action<int>)((int itemId) =>
							{
								int num3 = 2;
								Action<int, Action<string>> action2 = default;
								int num4 = default;
								Action<string> arg = default;
								while (true)
								{
									Action<int, Action<string>> action3;
									int num5;
									Action<string> action4;
									switch (num3)
									{
									case 0:
										action3 = action2;
										num5 = num4;
										action4 = (<>8__1.<>9__1 = (string text) =>
										{
											((TMP_Text)(((CommonPopupPanelBase)(<>8__1.<>4__this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(text);
										});
										goto IL_0061;
									default:
										action3 = <>8__1.p1.OnItemSelected;
										num5 = itemId;
										action4 = <>8__1.<>9__1;
										if (action4 == null)
										{
											arg = action4;
											num4 = num5;
											action2 = action3;
											num3 = 0;
											break;
										}
										goto IL_0061;
									case 1:
										{
											action2(num4, arg);
											return;
										}
										IL_0061:
										arg = action4;
										num4 = num5;
										action2 = action3;
										num3 = 1;
										break;
									}
								}
							});
							goto IL_046e;
						case 7:
							((ETTask)(eTTask)).GetResult();
							commonPopupPanel._data = <>8__1.p1;
							num2 = ((commonPopupPanel._data != null) ? 12 : 8);
							continue;
						case 0:
						{
							Action<int> action = (Action<int>)obj2;
							((ItemGroup)(commonPopupPanel._otherContentGroup)).OnInit((List<CommonItemData>)(<>8__1.p1.ItemCouponDataList), (Action<int>)(action));
							goto IL_039a;
						}
						default:
							<>8__1 = new <>c__DisplayClass11_0();
							<>8__1.p1 = p1;
							<>8__1.<>4__this = <>4__this;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_038e;
						case 11:
							commonPopupPanel._otherContentGroup = ((CommonPopupPanel)(commonPopupPanel)).CreateItem<ItemGroup>((Transform)(((CommonPopupPanelBase)(commonPopupPanel)).u_ComOtherContentRectTransform), (string)(CommonPopupPanelBase.ItemGroup));
							if (<>8__1.p1.OnItemSelected == null)
							{
								obj = null;
								goto IL_046e;
							}
							num2 = 5;
							continue;
						case 10:
							((Selectable)(((Btn_Common_PopupBase)(((CommonPopupPanelBase)(commonPopupPanel)).u_UIBtn_Common_Popup_2)).u_ComClickUIButton)).interactable = ((<>8__1.p1.ConfirmBtnInteractable ? ((byte)1) : ((byte)0))) != 0;
							((TMP_Text)(((CommonPopupPanelBase)(commonPopupPanel)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(<>8__1.p1.Content);
							if (<>8__1.p1.ItemCouponDataList != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_039a;
						case 12:
							((CommonPopupPanel)(commonPopupPanel)).SetTitle((string)(commonPopupPanel._data.Title));
							((CommonPopupPanel)(commonPopupPanel)).SetBtnStyle();
							((CommonPopupPanel)(commonPopupPanel)).SetBtnWithMode();
							((Item_CheckBox)(((CommonPopupPanelBase)(commonPopupPanel)).u_UIItem_CheckBox)).SetData((string)(<>8__1.p1.ContentCheckBox), (Action<bool>)(<>8__1.p1.OnCheckBoxValueChanged));
							((GameObject)(((UnityEngine.Component)(((CommonPopupPanelBase)(commonPopupPanel)).u_ComImageBlurImage)).gameObject)).Active(((<>8__1.p1.EnableUIBlur ? ((byte)1) : ((byte)0))) != 0);
							((UIStateBinder)(((CommonPopupPanelBase)(commonPopupPanel)).u_ComPopupHeight)).ApplyState(((int)<>8__1.p1.CommonPopupState));
							switch (<>8__1.p1.CommonPopupState)
							{
							case CommonPopupState.SmallPopup:
							case CommonPopupState.BigPopup:
								num2 = 3;
								continue;
							case CommonPopupState.MiddlePopup:
								num2 = 10;
								continue;
							}
							goto IL_039a;
						case 1:
							if (<>8__1.p1.ItemCouponDataList.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 11;
								continue;
							}
							goto IL_039a;
						case 3:
							((TMP_Text)(((CommonPopupPanelBase)(commonPopupPanel)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(<>8__1.p1.Content);
							((TMP_Text)(((CommonPopupPanelBase)(commonPopupPanel)).u_ComTxt_ContentSmallTipsTextMeshProUGUI)).text = (string)(<>8__1.p1.ContentSmallTips);
							((GameObject)(((UnityEngine.Component)(((CommonPopupPanelBase)(commonPopupPanel)).u_ComOtherContentRectTransform)).gameObject)).Active((((byte)(0))) != 0);
							goto IL_039a;
						case 8:
							flag = (byte)(0) != 0;
							break;
						case 4:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_038e:
							num2 = 7;
							continue;
							IL_046e:
							obj2 = obj;
							num2 = 0;
							continue;
							IL_039a:
							num2 = 4;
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
		private struct <OnOpen>d__2 : IAsyncStateMachine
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
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e4;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e4;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00e4:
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
		private struct <OnOpenTween>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CommonPopupPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonPopupPanel commonPopupPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 4);
					ETTask eTTask = default;
					string text = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((CommonPopupPanelBase)(commonPopupPanel)).u_ComCommonPopupPanelUIAnimationAdapter)).Play((string)(text), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01b9;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b9;
						case 2:
							if (commonPopupPanel._data.CommonPopupState != (CommonPopupState)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								text = "UI_CommonPopup_MiddlePopup_Show";
								goto IL_012d;
							}
							num2 = 0;
							continue;
						case 0:
							text = "UI_CommonPopup_MiddlePopup_Show";
							goto IL_012d;
						case 3:
							text = "UI_CommonPopup_SmallPopup_Show";
							goto IL_012d;
						default:
							text = string.Empty;
							num2 = ((commonPopupPanel._data.CommonPopupState == CommonPopupState.SmallPopup) ? 3 : 2);
							continue;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01b9:
							num2 = 7;
							continue;
							IL_012d:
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

		private CommonPopupData _data;

		private ItemGroup _otherContentGroup;

		[AsyncStateMachine(typeof(<OnOpen>d__2))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__3))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__4))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((CommonPopupPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_CommonItem_1_Big.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_CheckBox.prefab");
		}

		protected override void OnEventCancelAction()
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
				((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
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

		protected override void OnEventConfirmAction()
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
				((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
				obj = new CommonPopupCallbackData
				{
					style = (MessageBoxStyle)(1),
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

		protected override void OnEventCloseAction()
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
					style = (MessageBoxStyle)(4),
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

		protected override void OnEnable()
		{
			((UIBase)(this)).OnEnable();
		}

		protected override void OnDisable()
		{
			((UIBase)(this)).OnDisable();
			((Btn_Common_Popup)(((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_2)).RemoveAllBtnActions();
			((Btn_Common_Popup)(((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_1)).RemoveAllBtnActions();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		public unsafe ETTask<bool> OnOpen(CommonPopupData p1)
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetBtnWithMode()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Btn_Common_Popup)(((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_2)).SetBtnWithCutDownMode((string)(_data.ConfirmData.BtnText), (_data.ConfirmData.CutDownTime), (UnityAction)(new UnityAction(OnEventConfirmAction)), (Btn_Common_PopupBase.EType)(1));
					return;
				case 6:
					num = ((!_data.CancelData.UseCutDown) ? 1 : 3);
					continue;
				case 3:
					((Btn_Common_Popup)(((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_1)).SetBtnWithCutDownMode((string)(_data.CancelData.BtnText), (_data.CancelData.CutDownTime), (UnityAction)(new UnityAction(OnEventCancelAction)), (Btn_Common_PopupBase.EType)(1));
					goto IL_012f;
				case 1:
					((CommonPopupPanel)(this)).SetCancelBtn();
					goto IL_012f;
				case 2:
					num = ((!_data.ConfirmData.UseCutDown) ? 4 : 0);
					continue;
				case 4:
					{
						((CommonPopupPanel)(this)).SetConfirmBtn();
						return;
					}
					IL_012f:
					num = 2;
					continue;
				}
				if (_data == null)
				{
					return;
				}
				num = 6;
			}
		}

		private void SetCancelBtn()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_data == null)
					{
						return;
					}
					break;
				case 0:
					((Btn_Common_Popup)(((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_1)).SetBtnName((string)(_data.CancelLabel));
					((Btn_Common_Popup)(((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_1)).SetBtnAction((UnityAction)(new UnityAction(OnEventCancelAction)));
					return;
				}
				num = 0;
			}
		}

		private void SetConfirmBtn()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_data == null)
					{
						return;
					}
					break;
				case 0:
					((Btn_Common_Popup)(((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_2)).SetBtnName((string)(_data.OkLabel));
					((Btn_Common_Popup)(((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_2)).SetBtnAction((UnityAction)(new UnityAction(OnEventConfirmAction)));
					return;
				}
				num = 0;
			}
		}

		private void SetBtnStyle()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_data == null)
					{
						return;
					}
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(((CommonPopupPanelBase)(this)).u_ComSlot_ConfirmYIUIPrefabSlot)).gameObject)).Active((((((uint)_data.Style & (uint)(1)) == (uint)(1)) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((CommonPopupPanelBase)(this)).u_ComSlot_CancelYIUIPrefabSlot)).gameObject)).Active((((((uint)_data.Style & (uint)2) == (uint)2) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((CommonPopupPanelBase)(this)).u_ComBtn_CloseRectTransform)).gameObject)).Active((((ExprUtility.And(((int)_data.Style), (4)) == ExprUtility.Add((2018297415), (-2018297411))) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((CommonPopupPanelBase)(this)).u_ComCheckBoxContentYIUIPrefabSlot)).gameObject)).Active((((ExprUtility.And(((int)_data.Style), (8)) == 8) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((CommonPopupPanelBase)(this)).u_ComTxt_ContentSmallTipsTextMeshProUGUI)).gameObject)).Active((((((((uint)_data.Style & (uint)8) == (uint)8) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void SetTitle(string title)
		{
			((TMP_Text)(((CommonPopupPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(title);
		}

		private T CreateItem<T>(Transform parent, string assPath) where T : UIBase
		{
			T val = YIUIFactory.CreateCommon<T>(((YIUILoader)(YIUILoader.Instance)).InstantiateGameObject((string)(assPath)));
			((Transform)(val.OwnerRectTransform)).SetParent((Transform)(parent), (((byte)(0))) != 0);
			return val;
		}
	}
}
