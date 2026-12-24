namespace VGame.YIUI.OutBattlePopup
{
	[PanelEvent]
	public sealed class OutBattlePopupPanel : OutBattlePopupPanelBase, IYIUIOpen<OutBattlePopupData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClosePanel>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public OutBattlePopupPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				OutBattlePopupPanel outBattlePopupPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((BasePanel)(outBattlePopupPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00cc;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cc;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00cc:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public OutBattlePopupPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				OutBattlePopupPanel outBattlePopupPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 1);
					OutBattlePopupData outBattlePopupData = default;
					System.Action action = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
						{
							System.Action onCloseAction = outBattlePopupData.OnCloseAction;
							if (onCloseAction == null)
							{
								action = onCloseAction;
								num2 = 3;
							}
							else
							{
								action = onCloseAction;
								num2 = 4;
							}
							continue;
						}
						case 4:
							action();
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d7;
						default:
							eTTask = ((ETTask)(((CommonPopup)(((OutBattlePopupPanelBase)(outBattlePopupPanel)).u_UICommonPopup)).PlayHideAnimation())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d7;
						case 3:
							break;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
						{
							((ETTask)(eTTask)).GetResult();
							OutBattlePopupData popupData = outBattlePopupPanel.m_PopupData;
							if (popupData == null)
							{
								outBattlePopupData = popupData;
								num2 = 5;
							}
							else
							{
								outBattlePopupData = popupData;
								num2 = 6;
							}
							continue;
						}
						case 5:
							break;
							IL_00d7:
							num2 = 0;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public OutBattlePopupPanel <>4__this;

			public OutBattlePopupData p1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				OutBattlePopupPanel outBattlePopupPanel = <>4__this;
				bool flag;
				try
				{
					int num = 6;
					System.Action action = default;
					while (true)
					{
						switch (num)
						{
						default:
							outBattlePopupPanel.m_PopupData = p1;
							((CommonPopup)(((OutBattlePopupPanelBase)(outBattlePopupPanel)).u_UICommonPopup)).SetData((PopupDataBase)(p1));
							if (outBattlePopupPanel.m_PopupData != null)
							{
								num = 0;
								continue;
							}
							goto case 4;
						case 2:
							action();
							goto case 4;
						case 0:
							if (outBattlePopupPanel.m_PopupData.IsNeedEscapeContent)
							{
								num = 1;
								continue;
							}
							goto IL_008d;
						case 1:
							outBattlePopupPanel.m_PopupData.ContentText = EscapeCharUtil.ToEscape((string)(outBattlePopupPanel.m_PopupData.ContentText));
							goto IL_008d;
						case 4:
							num = 3;
							continue;
						case 5:
						{
							((TMP_Text)(((OutBattlePopupPanelBase)(outBattlePopupPanel)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)(outBattlePopupPanel.m_PopupData.Tips);
							System.Action onOpenAction = outBattlePopupPanel.m_PopupData.OnOpenAction;
							if (onOpenAction == null)
							{
								action = onOpenAction;
								num = 4;
							}
							else
							{
								action = onOpenAction;
								num = 2;
							}
							continue;
						}
						case 3:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_008d:
							num = 5;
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
		private struct <OnOpen>d__12 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0076;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0076;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0076:
							num2 = 3;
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

			public OutBattlePopupPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				OutBattlePopupPanel outBattlePopupPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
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
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b0;
						default:
							eTTask = ((ETTask)(((CommonPopup)(((OutBattlePopupPanelBase)(outBattlePopupPanel)).u_UICommonPopup)).PlayShowAnimation())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00b0;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b0:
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

		private OutBattlePopupData m_PopupData;

		private UIBase m_ContentUIBase;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			int num = 1;
			OutBattlePopupData outBattlePopupData = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					obj = outBattlePopupData.DependentItems;
					goto IL_00a4;
				case 0:
					obj = null;
					goto IL_00a4;
				case 2:
					if (obj2 != null)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					{
						lstRes.AddRange(m_PopupData.DependentItems);
						return;
					}
					IL_00a4:
					obj2 = obj;
					num = 2;
					continue;
				}
				((OutBattlePopupPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
				m_PopupData = ((ParamVo)(paramVo)).Get((0), (OutBattlePopupData)(null));
				OutBattlePopupData popupData = m_PopupData;
				if (popupData == null)
				{
					outBattlePopupData = popupData;
					num = 0;
				}
				else
				{
					outBattlePopupData = popupData;
					num = 3;
				}
			}
		}

		[AsyncStateMachine(typeof(<ClosePanel>d__3))]
		private unsafe ETTask ClosePanel()
		{
			<ClosePanel>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Initialize()
		{
			int num = 14;
			object obj6 = default;
			OutBattlePopupData outBattlePopupData3 = default;
			OutBattlePopupData outBattlePopupData2 = default;
			OutBattlePopupData outBattlePopupData = default;
			Action<object> action = default;
			object obj = default;
			object obj5 = default;
			while (true)
			{
				object obj2;
				object obj3;
				object obj4;
				switch (num)
				{
				case 2:
					obj2 = null;
					goto IL_044d;
				case 12:
					if ((System.Type)obj6 != null)
					{
						num = 11;
						break;
					}
					goto case 5;
				case 19:
					obj2 = outBattlePopupData3.ContentText;
					goto IL_044d;
				case 7:
					obj3 = outBattlePopupData2.UIType;
					goto IL_040f;
				case 9:
					obj4 = outBattlePopupData.ContentText2;
					goto IL_0474;
				case 10:
					action(m_ContentUIBase);
					goto case 5;
				case 15:
					obj3 = null;
					goto IL_040f;
				case 20:
					if (obj != null)
					{
						num = 13;
						break;
					}
					goto IL_00af;
				case 0:
					((CommonPopup)(((OutBattlePopupPanelBase)(this)).u_UICommonPopup)).SetConfirmBtnState((BtnPopupStyle)((int)m_PopupData.ConfirmBtnStyle));
					((CommonPopup)(((OutBattlePopupPanelBase)(this)).u_UICommonPopup)).SetCancelBtnState((BtnPopupStyle)((int)m_PopupData.CancelBtnStyle));
					return;
				case 4:
					if (m_PopupData != null)
					{
						num = 8;
						break;
					}
					goto IL_00a4;
				case 17:
				{
					OutBattlePopupData popupData3 = m_PopupData;
					if (popupData3 == null)
					{
						outBattlePopupData3 = popupData3;
						num = 2;
					}
					else
					{
						outBattlePopupData3 = popupData3;
						num = 19;
					}
					break;
				}
				case 1:
					obj4 = null;
					goto IL_0474;
				case 6:
					((GameObject)(((UnityEngine.Component)(((CommonPopupBase)(((OutBattlePopupPanelBase)(this)).u_UICommonPopup)).u_ComTxt_ContentTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((CommonPopupBase)(((OutBattlePopupPanelBase)(this)).u_UICommonPopup)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(m_PopupData.ContentText);
					goto IL_018c;
				case 8:
					((TMP_Text)(((OutBattlePopupPanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)(m_PopupData.Tips);
					goto IL_00a4;
				case 16:
				{
					((GameObject)(((UnityEngine.Component)(((CommonPopupBase)(((OutBattlePopupPanelBase)(this)).u_UICommonPopup)).u_ComTxt_ContentTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					m_ContentUIBase = YIUIFactory.Instantiate((System.Type)(m_PopupData.UIType), (RectTransform)(((CommonPopupBase)(((OutBattlePopupPanelBase)(this)).u_UICommonPopup)).u_ComOtherContentRectTransform));
					((Transform)(m_ContentUIBase.OwnerRectTransform)).SetAsFirstSibling();
					Action<object> setupUIAction = m_PopupData.SetupUIAction;
					if (setupUIAction == null)
					{
						action = setupUIAction;
						num = 5;
					}
					else
					{
						action = setupUIAction;
						num = 10;
					}
					break;
				}
				case 21:
					if (obj5 != null)
					{
						num = 6;
						break;
					}
					goto IL_018c;
				default:
				{
					OutBattlePopupData popupData2 = m_PopupData;
					if (popupData2 == null)
					{
						outBattlePopupData2 = popupData2;
						num = 15;
					}
					else
					{
						outBattlePopupData2 = popupData2;
						num = 7;
					}
					break;
				}
				case 3:
					if (m_PopupData != null)
					{
						num = 22;
						break;
					}
					goto IL_00af;
				case 18:
					((CommonPopup)(((OutBattlePopupPanelBase)(this)).u_UICommonPopup)).SetOnCancelAction((System.Action)((System.Action)(() =>
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								m_PopupData.Callback((MessageBoxStyle)2, ClosePanel);
								return;
							default:
								num2 = ((m_PopupData.Callback != null) ? 0 : 2);
								break;
							case 2:
								((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
								return;
							}
						}
					})));
					((CommonPopup)(((OutBattlePopupPanelBase)(this)).u_UICommonPopup)).SetOnConfirmAction((System.Action)((System.Action)(() =>
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = ((m_PopupData.Callback != null) ? 1 : 2);
								break;
							case 1:
								m_PopupData.Callback((MessageBoxStyle)(1), ClosePanel);
								return;
							case 2:
								((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
								return;
							}
						}
					})));
					((CommonPopup)(((OutBattlePopupPanelBase)(this)).u_UICommonPopup)).SetOnCloseAction((System.Action)((System.Action)(() =>
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = ((m_PopupData.Callback == null) ? 1 : 0);
								break;
							case 0:
								m_PopupData.Callback((MessageBoxStyle)(4), ClosePanel);
								return;
							case 1:
								((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
								return;
							}
						}
					})));
					if (m_PopupData != null)
					{
						num = 0;
						break;
					}
					return;
				case 13:
					((GameObject)(((UnityEngine.Component)(((CommonPopupBase)(((OutBattlePopupPanelBase)(this)).u_UICommonPopup)).u_ComTxt_Content_1TextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((CommonPopupBase)(((OutBattlePopupPanelBase)(this)).u_UICommonPopup)).u_ComTxt_Content_1TextMeshProUGUI)).text = (string)(m_PopupData.ContentText2);
					goto IL_00af;
				case 5:
					num = 17;
					break;
				case 11:
					if (m_PopupData.ContentPrefabPath != null)
					{
						num = 16;
						break;
					}
					goto case 5;
				case 22:
					{
						OutBattlePopupData popupData = m_PopupData;
						if (popupData == null)
						{
							outBattlePopupData = popupData;
							num = 1;
						}
						else
						{
							outBattlePopupData = popupData;
							num = 9;
						}
						break;
					}
					IL_00af:
					num = 4;
					break;
					IL_0474:
					obj = obj4;
					num = 20;
					break;
					IL_040f:
					obj6 = obj3;
					num = 12;
					break;
					IL_018c:
					num = 3;
					break;
					IL_044d:
					obj5 = obj2;
					num = 21;
					break;
					IL_00a4:
					num = 18;
					break;
				}
			}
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
						goto __obf_state_468_default;
			__obf_state_468_1:
				((Transform)(((GameObject)(m_ContentUIBase.OwnerGameObject)).transform)).parent = (Transform)(null);
				UnityEngine.Object.Destroy((UnityEngine.Object)(m_ContentUIBase.OwnerGameObject));
				m_ContentUIBase = null;
				return;
			__obf_state_468_0:
				if ((UnityEngine.Object)(m_ContentUIBase.OwnerGameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_468_1;
				}
				return;
			__obf_state_468_default:
				if (m_ContentUIBase != null)
				{
					goto __obf_state_468_0;
				}
				return;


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

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		public unsafe ETTask<bool> OnOpen(OutBattlePopupData p1)
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventOnClickBgAction()
		{
		}
	}
}
