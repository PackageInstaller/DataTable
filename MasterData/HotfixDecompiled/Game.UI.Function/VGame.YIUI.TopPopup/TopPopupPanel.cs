namespace VGame.YIUI.TopPopup
{
	[PanelEvent]
	public sealed class TopPopupPanel : TopPopupPanelBase, IYIUIOpen<PopupData>, IYIUIOpen, IYIUIBanClose
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClosePanel>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TopPopupPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TopPopupPanel topPopupPanel = <>4__this;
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
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((BasePanel)(topPopupPanel)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_011f;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011f;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_011f:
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnCloseTween>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TopPopupPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TopPopupPanel topPopupPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIBase)(topPopupPanel)).PlayAnimation((string)("UI_CommonPopup_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (1913848805)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0140;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0140;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0140:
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TopPopupPanel <>4__this;

			public PopupData p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TopPopupPanel topPopupPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 16 : 11);
					TopPopupPanel topPopupPanel3 = default;
					TextMeshProUGUI textMeshProUGUI4 = default;
					ETTask eTTask = default;
					object obj2 = default;
					object obj = default;
					TextMeshProUGUI textMeshProUGUI = default;
					bool flag4 = default;
					UIStateBinder uIStateBinder = default;
					TopPopupPanel topPopupPanel2 = default;
					int currentPopupState = default;
					while (true)
					{
						TopPopupPanel topPopupPanel4;
						int num4;
						TextMeshProUGUI textMeshProUGUI3;
						string text2;
						TextMeshProUGUI textMeshProUGUI2;
						string text;
						switch (num2)
						{
						case 8:
							topPopupPanel4 = topPopupPanel3;
							num4 = 1;
							goto IL_05ad;
						case 19:
							flag = (byte)(0) != 0;
							break;
						case 4:
							textMeshProUGUI3 = textMeshProUGUI4;
							text2 = string.Empty;
							goto IL_0561;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							topPopupPanel.m_PopupData = p1;
							num2 = ((p1 != null) ? 13 : 19);
							continue;
						case 17:
							((TMP_Text)(textMeshProUGUI4)).text = (string)(obj2);
							textMeshProUGUI2 = ((TopPopupPanelBase)(topPopupPanel)).u_ComTxt_ContentTextMeshProUGUI;
							text = p1.ContentText;
							if (text == null)
							{
								obj = text;
								textMeshProUGUI = textMeshProUGUI2;
								num2 = 12;
								continue;
							}
							goto IL_0581;
						case 13:
							textMeshProUGUI3 = ((TopPopupPanelBase)(topPopupPanel)).u_ComTxt_TitleTextMeshProUGUI;
							text2 = p1.Title;
							if (text2 == null)
							{
								obj2 = text2;
								textMeshProUGUI4 = textMeshProUGUI3;
								num2 = 4;
								continue;
							}
							goto IL_0561;
						case 6:
							((GameObject)(topPopupPanel.m_BtnClose)).SetActive(((flag4 ? ((byte)1) : ((byte)0))) != 0);
							goto IL_0405;
						case 7:
							((Btn_Common_Popup)(((TopPopupPanelBase)(topPopupPanel)).u_UIBtn_Common_Popup_2)).SetBtnWithCutDownMode((string)(p1.OkLabel), (p1.ConfirmCutDownTime), (UnityAction)(new UnityAction(topPopupPanel.OnConfirmButtonClick)), (Btn_Common_PopupBase.EType)((int)p1.ConfirmBtnStyle));
							goto IL_0126;
						case 2:
							topPopupPanel4 = topPopupPanel3;
							num4 = 2;
							goto IL_05ad;
						case 0:
						{
							((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
							bool flag2 = ExprUtility.And(((int)p1.Style), (ExprUtility.Xor((-2097817526), (-2097817525)))) == (1);
							bool flag3 = ((uint)p1.Style & (uint)2) == (uint)2;
							flag4 = ((uint)p1.Style & (uint)(4)) == (uint)(4);
							((GameObject)(((UnityEngine.Component)(((TopPopupPanelBase)(topPopupPanel)).u_ComSlot_ConfirmYIUIPrefabSlot)).gameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
							((GameObject)(((TopPopupPanelBase)(topPopupPanel)).u_UIBtn_Common_Popup_2.OwnerGameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
							((GameObject)(((UnityEngine.Component)(((TopPopupPanelBase)(topPopupPanel)).u_ComSlot_CancelYIUIPrefabSlot)).gameObject)).SetActive(((flag3 ? ((byte)1) : ((byte)0))) != 0);
							((GameObject)(((TopPopupPanelBase)(topPopupPanel)).u_UIBtn_Common_Popup_1.OwnerGameObject)).SetActive(((flag3 ? ((byte)1) : ((byte)0))) != 0);
							if ((UnityEngine.Object)(topPopupPanel.m_BtnClose) != (UnityEngine.Object)(null))
							{
								num2 = 6;
								continue;
							}
							goto IL_0405;
						}
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0161;
						case 14:
							((UIStateBinder)(uIStateBinder)).ApplyState(((int)topPopupPanel.m_CurrentPopupState));
							goto case 18;
						case 12:
							textMeshProUGUI2 = textMeshProUGUI;
							text = string.Empty;
							goto IL_0581;
						case 15:
							((TopPopupPanel)(topPopupPanel)).RefreshContentLayout();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0161;
						case 3:
						{
							Canvas.ForceUpdateCanvases();
							LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(topPopupPanel.OwnerRectTransform));
							float num3 = ((TopPopupPanel)(topPopupPanel)).GetContentTextHeight();
							if (!(num3 > -571636183))
							{
								topPopupPanel3 = topPopupPanel;
								num2 = 8;
							}
							else
							{
								topPopupPanel3 = topPopupPanel;
								num2 = 2;
							}
							continue;
						}
						case 5:
							((Btn_Common_Popup)(((TopPopupPanelBase)(topPopupPanel)).u_UIBtn_Common_Popup_2)).SetBtnName((string)(p1.OkLabel));
							((Btn_Common_Popup)(((TopPopupPanelBase)(topPopupPanel)).u_UIBtn_Common_Popup_1)).SetBtnName((string)(p1.CancelLabel));
							((Btn_Common_Popup)(((TopPopupPanelBase)(topPopupPanel)).u_UIBtn_Common_Popup_2)).SetBtnType(((int)p1.ConfirmBtnStyle));
							((Btn_Common_Popup)(((TopPopupPanelBase)(topPopupPanel)).u_UIBtn_Common_Popup_1)).SetBtnType(((int)p1.CancelBtnStyle));
							((Btn_Common_Popup)(((TopPopupPanelBase)(topPopupPanel)).u_UIBtn_Common_Popup_2)).SetBtnInteractable(((p1.ConfirmBtnInteractable ? ((byte)1) : ((byte)0))) != 0);
							((Btn_Common_Popup)(((TopPopupPanelBase)(topPopupPanel)).u_UIBtn_Common_Popup_1)).SetBtnInteractable(((p1.CancelBtnInteractable ? ((byte)1) : ((byte)0))) != 0);
							((Btn_Common_Popup)(((TopPopupPanelBase)(topPopupPanel)).u_UIBtn_Common_Popup_2)).SetBtnAudio((p1.ConfirmBtnAudioId));
							if (p1.ConfirmCutDownTime > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 7;
								continue;
							}
							goto IL_0126;
						case 1:
						{
							topPopupPanel2.m_CurrentPopupState = (CommonPopupState)currentPopupState;
							UIStateBinder popupHeight = topPopupPanel.m_PopupHeight;
							if ((object)popupHeight == null)
							{
								uIStateBinder = popupHeight;
								num2 = 18;
							}
							else
							{
								uIStateBinder = popupHeight;
								num2 = 14;
							}
							continue;
						}
						case 18:
							num2 = 15;
							continue;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0581:
							obj = text;
							textMeshProUGUI = textMeshProUGUI2;
							num2 = 0;
							continue;
							IL_05ad:
							currentPopupState = num4;
							topPopupPanel2 = topPopupPanel4;
							num2 = 1;
							continue;
							IL_0161:
							num2 = 9;
							continue;
							IL_0126:
							num2 = 3;
							continue;
							IL_0405:
							num2 = 5;
							continue;
							IL_0561:
							obj2 = text2;
							textMeshProUGUI4 = textMeshProUGUI3;
							num2 = 17;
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
		private struct <OnOpen>d__20 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 2 : 3);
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
							goto IL_00d8;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d8;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00d8:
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
		private struct <OnOpenTween>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TopPopupPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TopPopupPanel topPopupPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 3);
					CommonPopupState currentPopupState = default;
					string text2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (currentPopupState == (CommonPopupState)2)
							{
								num2 = 5;
								continue;
							}
							text2 = "UI_CommonPopup_MiddlePopup_Show";
							goto IL_0169;
						default:
							currentPopupState = topPopupPanel.m_CurrentPopupState;
							num2 = ((currentPopupState != CommonPopupState.SmallPopup) ? 0 : 1);
							continue;
						case 1:
							text2 = "UI_CommonPopup_SmallPopup_Show";
							goto IL_0169;
						case 5:
							text2 = "UI_CommonPopup_BigPopup_Show";
							goto IL_0169;
						case 4:
						{
							string text = text2;
							eTTask = ((ETTask)(((UIBase)(topPopupPanel)).PlayAnimation((string)(text), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (1913848805)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01a4;
						}
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a4;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0169:
							num2 = 4;
							continue;
							IL_01a4:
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

		private PopupData m_PopupData;

		private UIStateBinder m_PopupHeight;

		private GameObject m_BtnClose;

		private RectTransform m_ScrollViewport;

		private RectTransform m_ScrollContent;

		private CommonPopupState m_CurrentPopupState = (CommonPopupState)(1);

		private const float BigPopupContentHeight = 280f;

		public bool DoBanClose()
		{
			return (byte)(1) != 0;
		}

		[AsyncStateMachine(typeof(<ClosePanel>d__7))]
		private unsafe ETTask ClosePanel()
		{
			<ClosePanel>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Initialize()
		{
			int num = 12;
			TopPopupPanel topPopupPanel5 = default;
			Transform transform = default;
			TopPopupPanel topPopupPanel7 = default;
			Transform transform3 = default;
			TopPopupPanel topPopupPanel6 = default;
			object popupHeight = default;
			Transform transform4 = default;
			TopPopupPanel topPopupPanel3 = default;
			TopPopupPanel topPopupPanel11 = default;
			object obj5 = default;
			RectTransform rectTransform = default;
			TopPopupPanel topPopupPanel10 = default;
			TopPopupPanel topPopupPanel4 = default;
			object btnClose = default;
			TopPopupPanel topPopupPanel = default;
			object obj = default;
			while (true)
			{
				TopPopupPanel topPopupPanel8;
				object obj3;
				TopPopupPanel topPopupPanel12;
				object obj6;
				TopPopupPanel topPopupPanel2;
				object obj2;
				TopPopupPanel topPopupPanel9;
				object obj4;
				switch (num)
				{
				case 6:
					topPopupPanel8 = topPopupPanel5;
					obj3 = ((Transform)(transform)).Find((string)("Viewport"));
					goto IL_01c1;
				case 1:
					topPopupPanel8 = topPopupPanel5;
					obj3 = null;
					goto IL_01c1;
				case 3:
					topPopupPanel12 = topPopupPanel7;
					obj6 = ((UnityEngine.Component)(transform3)).gameObject;
					goto IL_0198;
				case 10:
				{
					topPopupPanel6.m_PopupHeight = (UIStateBinder)popupHeight;
					Transform transform2 = ((Transform)(OwnerRectTransform)).FindChildByName((string)("Btn_Close"));
					if ((object)transform2 == null)
					{
						transform3 = transform2;
						topPopupPanel7 = this;
						num = 2;
					}
					else
					{
						transform3 = transform2;
						topPopupPanel7 = this;
						num = 3;
					}
					break;
				}
				default:
				{
					Transform transform5 = ((Transform)(OwnerRectTransform)).FindChildByName((string)("UI_CommonPopup"));
					if ((object)transform5 == null)
					{
						transform4 = transform5;
						topPopupPanel3 = this;
						num = 0;
					}
					else
					{
						transform4 = transform5;
						topPopupPanel3 = this;
						num = 4;
					}
					break;
				}
				case 2:
					topPopupPanel12 = topPopupPanel7;
					obj6 = null;
					goto IL_0198;
				case 11:
				{
					topPopupPanel11.m_ScrollViewport = obj5 as RectTransform;
					RectTransform scrollViewport = m_ScrollViewport;
					if ((object)scrollViewport == null)
					{
						rectTransform = scrollViewport;
						topPopupPanel10 = this;
						num = 9;
					}
					else
					{
						rectTransform = scrollViewport;
						topPopupPanel10 = this;
						num = 5;
					}
					break;
				}
				case 4:
					topPopupPanel2 = topPopupPanel3;
					obj2 = ((UnityEngine.Component)(transform4)).GetComponent<UIStateBinder>();
					goto IL_016b;
				case 5:
					topPopupPanel9 = topPopupPanel10;
					obj4 = ((Transform)(rectTransform)).Find((string)("Content"));
					goto IL_01ee;
				case 9:
					topPopupPanel9 = topPopupPanel10;
					obj4 = null;
					goto IL_01ee;
				case 8:
					topPopupPanel4.m_BtnClose = (GameObject)btnClose;
					transform = ((Transform)(OwnerRectTransform)).FindChildByName((string)("ScrollView"));
					if ((object)transform == null)
					{
						topPopupPanel5 = this;
						num = 1;
					}
					else
					{
						topPopupPanel5 = this;
						num = 6;
					}
					break;
				case 0:
					topPopupPanel2 = topPopupPanel3;
					obj2 = null;
					goto IL_016b;
				case 7:
					{
						topPopupPanel.m_ScrollContent = obj as RectTransform;
						((Btn_Common_Popup)(((TopPopupPanelBase)(this)).u_UIBtn_Common_Popup_1)).SetBtnAction((UnityAction)(new UnityAction(OnCancelButtonClick)));
						((Btn_Common_Popup)(((TopPopupPanelBase)(this)).u_UIBtn_Common_Popup_2)).SetBtnAction((UnityAction)(new UnityAction(OnConfirmButtonClick)));
						return;
					}
					IL_01ee:
					obj = obj4;
					topPopupPanel = topPopupPanel9;
					num = 7;
					break;
					IL_016b:
					popupHeight = obj2;
					topPopupPanel6 = topPopupPanel2;
					num = 10;
					break;
					IL_01c1:
					obj5 = obj3;
					topPopupPanel11 = topPopupPanel8;
					num = 11;
					break;
					IL_0198:
					btnClose = obj6;
					topPopupPanel4 = topPopupPanel12;
					num = 8;
					break;
				}
			}
		}

		protected override void OnDestroy()
		{
			((Btn_Common_Popup)(((TopPopupPanelBase)(this)).u_UIBtn_Common_Popup_1)).RemoveAllBtnActions();
			((Btn_Common_Popup)(((TopPopupPanelBase)(this)).u_UIBtn_Common_Popup_2)).RemoveAllBtnActions();
		}

		private void OnConfirmButtonClick()
		{
			((TopPopupPanel)(this)).InvokeAction((MessageBoxStyle)(1));
		}

		private void OnCancelButtonClick()
		{
			((TopPopupPanel)(this)).InvokeAction((MessageBoxStyle)(2));
		}

		protected override void OnEventCloseAction()
		{
			((TopPopupPanel)(this)).InvokeAction((MessageBoxStyle)(4));
		}

		private void InvokeAction(MessageBoxStyle style)
		{
			int num = 1;
			object obj2 = default;
			PopupData popupData = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					m_PopupData.Callback(style, ClosePanel);
					return;
				case 4:
					num = ((obj2 != null) ? 0 : 3);
					continue;
				case 2:
					obj = popupData.Callback;
					goto IL_008f;
				case 5:
					obj = null;
					goto IL_008f;
				case 3:
					{
						((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
						return;
					}
					IL_008f:
					obj2 = obj;
					num = 4;
					continue;
				}
				PopupData popupData2 = m_PopupData;
				if (popupData2 == null)
				{
					popupData = popupData2;
					num = 5;
				}
				else
				{
					popupData = popupData2;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(PopupData p1)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__15))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__16))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe float GetContentTextHeight()
		{
			int num = 3;
			TextMeshProUGUI textMeshProUGUI4 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			float num2 = default;
			TextMeshProUGUI textMeshProUGUI6 = default;
			float num3 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI7;
				Rect rect;
				float num4;
				TextMeshProUGUI textMeshProUGUI5;
				switch (num)
				{
				case 5:
					textMeshProUGUI7 = textMeshProUGUI4;
					rect = ((RectTransform)(m_ScrollContent)).rect;
					num4 = ((Rect*)((nint)(&rect)))->width;
					goto IL_00e3;
				case 4:
					textMeshProUGUI5 = textMeshProUGUI2;
					rect = ((RectTransform)(m_ScrollViewport)).rect;
					num2 = ((Rect*)((nint)(&rect)))->width;
					goto IL_010c;
				case 2:
					textMeshProUGUI7 = textMeshProUGUI4;
					num4 = 1913848805;
					goto IL_00e3;
				case 1:
					textMeshProUGUI5 = textMeshProUGUI2;
					if ((UnityEngine.Object)(m_ScrollViewport) != (UnityEngine.Object)(null))
					{
						textMeshProUGUI2 = textMeshProUGUI5;
						num = 4;
						break;
					}
					goto IL_010c;
				case 0:
					textMeshProUGUI5 = textMeshProUGUI6;
					num2 = num3;
					if (num2 <= 1913848805)
					{
						textMeshProUGUI2 = textMeshProUGUI5;
						num = 1;
						break;
					}
					goto IL_010c;
				default:
				{
					TextMeshProUGUI textMeshProUGUI3 = ((TopPopupPanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI;
					if (!(UnityEngine.Object)(m_ScrollContent) != (UnityEngine.Object)(null))
					{
						textMeshProUGUI4 = textMeshProUGUI3;
						num = 2;
					}
					else
					{
						textMeshProUGUI4 = textMeshProUGUI3;
						num = 5;
					}
					break;
				}
				case 6:
					{
						TextMeshProUGUI textMeshProUGUI = textMeshProUGUI2;
						return ((TMP_Text)(textMeshProUGUI)).GetPreferredValues((string)(((TMP_Text)(textMeshProUGUI)).text), (num2), (1913848805)).y;
					}
					IL_010c:
					textMeshProUGUI2 = textMeshProUGUI5;
					num = 6;
					break;
					IL_00e3:
					num3 = num4;
					textMeshProUGUI6 = textMeshProUGUI7;
					num = 0;
					break;
				}
			}
		}

		private unsafe void RefreshContentLayout()
		{
						goto __obf_state_172_default;
			__obf_state_172_2:
				if ((UnityEngine.Object)(m_ScrollViewport) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_172_1;
			__obf_state_172_default:
				if ((UnityEngine.Object)(m_ScrollContent) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_172_2;
			__obf_state_172_1:
				{
					Canvas.ForceUpdateCanvases();
					float num2 = ((TopPopupPanel)(this)).GetContentTextHeight();
					Rect rect = ((RectTransform)(m_ScrollViewport)).rect;
					float num3 = ((Rect*)((nint)(&rect)))->height;
					((RectTransform)(m_ScrollContent)).SetSizeWithCurrentAnchors((RectTransform.Axis)(ExprUtility.Xor((-2097817526), (-2097817525))), (Mathf.Max((num2), (num3))));
					((RectTransform)(m_ScrollContent)).anchoredPosition = (Vector2.zero);
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(m_ScrollContent));
					return;
				}


		}

		[AsyncStateMachine(typeof(<OnOpen>d__20))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
