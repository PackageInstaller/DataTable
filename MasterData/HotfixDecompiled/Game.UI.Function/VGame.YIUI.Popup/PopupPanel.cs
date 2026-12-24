namespace VGame.YIUI.Popup
{
	[PanelEvent]
	public sealed class PopupPanel : PopupPanelBase, IYIUIOpen<PopupData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClosePanel>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PopupPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PopupPanel popupPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((BasePanel)(popupPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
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
		private struct <OnCloseTween>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PopupPanel <>4__this;

			private IPopupPanelContent <content>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PopupPanel popupPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 0, 
						0 => 2, 
						2 => 11, 
						_ => 8, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = ((ETTask)(((IPopupPanelContent)(<content>5__2)).AfterOnCloseTween())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0143;
						case 7:
							((ETTask)(eTTask)).GetResult();
							break;
						case 9:
							eTTask = ((ETTask)(((IPopupPanelContent)(<content>5__2)).BeforeOnCloseTween())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0243;
						case 5:
							eTTask = ((ETTask)(((CommonPopup)(((PopupPanelBase)(popupPanel)).u_UICommonPopup)).PlayHideAnimation())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00f9;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((ETTask)(eTTask)).GetResult();
							if (<content>5__2 != null)
							{
								num2 = 6;
								continue;
							}
							goto end_IL_0037;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0243;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f9;
						case 12:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 10:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel<Panel_SmallTipsPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
							<content>5__2 = popupPanel.m_ContentUIBase as IPopupPanelContent;
							if (<content>5__2 != null)
							{
								num2 = 9;
								continue;
							}
							break;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0143;
						case 3:
							{
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_0243:
							num2 = 7;
							continue;
							IL_00f9:
							num2 = 1;
							continue;
							IL_0143:
							num2 = 12;
							continue;
						}
						num2 = 5;
						continue;
						end_IL_0037:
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
					<content>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<content>5__2 = null;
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
		private struct <OnOpen>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PopupPanel <>4__this;

			public PopupData p1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				PopupPanel popupPanel = <>4__this;
				bool flag;
				try
				{
					int num = 1;
					VGame.YIUI.Common.CommonPopup commonPopup3 = default;
					VGame.YIUI.Common.CommonPopup commonPopup = default;
					object obj = default;
					while (true)
					{
						VGame.YIUI.Common.CommonPopup commonPopup2;
						object obj2;
						switch (num)
						{
						case 0:
							commonPopup2 = commonPopup3;
							obj2 = null;
							goto IL_00ba;
						default:
						{
							Log.LogInfo((string)("PopupPanel OnOpen"));
							((CommonPopup)(((PopupPanelBase)(popupPanel)).u_UICommonPopup)).SetData((PopupDataBase)(p1));
							VGame.YIUI.Common.CommonPopup commonPopup4 = ((PopupPanelBase)(popupPanel)).u_UICommonPopup;
							if (!p1.CloseOnClickBackground)
							{
								commonPopup3 = commonPopup4;
								num = 0;
							}
							else
							{
								commonPopup3 = commonPopup4;
								num = 2;
							}
							continue;
						}
						case 2:
							commonPopup2 = commonPopup3;
							obj2 = new System.Action(popupPanel.OnBackgroundClick);
							goto IL_00ba;
						case 3:
							{
								((CommonPopup)(commonPopup)).SetBackgroundClose((System.Action)(obj));
								flag = (byte)(1) != 0;
								break;
							}
							IL_00ba:
							obj = obj2;
							commonPopup = commonPopup2;
							num = 3;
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0049;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0049;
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
							IL_0049:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PopupPanel <>4__this;

			private IPopupPanelContent <content>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PopupPanel popupPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 3, 
						2 => 2, 
						0 => 0, 
						_ => 12, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0151;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 9:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02ab;
						case 10:
							((ETTask)(eTTask)).GetResult();
							if (<content>5__2 != null)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0037;
						case 8:
							eTTask = ((ETTask)(((IPopupPanelContent)(<content>5__2)).BeforeOnOpenTween())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0151;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00da;
						case 7:
							eTTask = ((ETTask)(((CommonPopup)(((PopupPanelBase)(popupPanel)).u_UICommonPopup)).PlayShowAnimation())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00da;
						case 4:
							((ETTask)(eTTask)).GetResult();
							break;
						default:
							<content>5__2 = popupPanel.m_ContentUIBase as IPopupPanelContent;
							if (<content>5__2 != null)
							{
								num2 = 8;
								continue;
							}
							break;
						case 1:
							{
								eTTask = ((ETTask)(((IPopupPanelContent)(<content>5__2)).AfterOnOpenTween())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 9;
									continue;
								}
								goto IL_02ab;
							}
							IL_00da:
							num2 = 10;
							continue;
							IL_0151:
							num2 = 4;
							continue;
							IL_02ab:
							num2 = 5;
							continue;
						}
						num2 = 7;
						continue;
						end_IL_0037:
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
					<content>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<content>5__2 = null;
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

		private UIBase m_ContentUIBase;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			int num = 7;
			object obj4 = default;
			PopupData popupData4 = default;
			PopupData popupData2 = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				object obj;
				switch (num)
				{
				case 1:
					if (obj4 != null)
					{
						num = 8;
						continue;
					}
					return;
				case 4:
					obj3 = popupData4.DependentItems;
					break;
				case 2:
					obj = popupData2.ContentPrefabPath;
					goto IL_0120;
				case 3:
					lstRes.Add(m_PopupData.ContentPrefabPath);
					goto IL_0058;
				case 8:
					lstRes.AddRange(m_PopupData.DependentItems);
					return;
				case 9:
					obj3 = null;
					break;
				case 0:
					obj = null;
					goto IL_0120;
				case 5:
					if (obj2 != null)
					{
						num = 3;
						continue;
					}
					goto IL_0058;
				case 6:
				{
					PopupData popupData3 = m_PopupData;
					if (popupData3 == null)
					{
						popupData4 = popupData3;
						num = 9;
					}
					else
					{
						popupData4 = popupData3;
						num = 4;
					}
					continue;
				}
				default:
					{
						((PopupPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
						m_PopupData = ((ParamVo)(paramVo)).Get((ExprUtility.Multiply((-1691519837), (0))), (PopupData)(null));
						PopupData popupData = m_PopupData;
						if (popupData == null)
						{
							popupData2 = popupData;
							num = 0;
						}
						else
						{
							popupData2 = popupData;
							num = 2;
						}
						continue;
					}
					IL_0058:
					num = 6;
					continue;
					IL_0120:
					obj2 = obj;
					num = 5;
					continue;
				}
				obj4 = obj3;
				num = 1;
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
			int num = 8;
			object obj4 = default;
			PopupData popupData2 = default;
			PopupData popupData3 = default;
			object obj2 = default;
			Action<object> action = default;
			while (true)
			{
				object obj3;
				object obj;
				switch (num)
				{
				case 4:
					((CommonPopup)(((PopupPanelBase)(this)).u_UICommonPopup)).SetOnCancelAction((System.Action)((System.Action)(() =>
					{
						((PopupPanel)(this)).InvokeAction((MessageBoxStyle)(2));
					})));
					((CommonPopup)(((PopupPanelBase)(this)).u_UICommonPopup)).SetOnConfirmAction((System.Action)((System.Action)(() =>
					{
						((PopupPanel)(this)).InvokeAction((MessageBoxStyle)(1));
					})));
					((CommonPopup)(((PopupPanelBase)(this)).u_UICommonPopup)).SetOnCloseAction((System.Action)((System.Action)(() =>
					{
						((PopupPanel)(this)).InvokeAction((MessageBoxStyle)(ExprUtility.Add((2018297415), (-2018297411))));
					})));
					((CommonPopup)(((PopupPanelBase)(this)).u_UICommonPopup)).SetCancelBtnInteractable(((m_PopupData.CancelBtnInteractable ? ((byte)1) : ((byte)0))) != 0);
					((CommonPopup)(((PopupPanelBase)(this)).u_UICommonPopup)).SetConfirmBtnInteractable(((m_PopupData.ConfirmBtnInteractable ? ((byte)1) : ((byte)0))) != 0);
					((CommonPopup)(((PopupPanelBase)(this)).u_UICommonPopup)).SetConfirmBtnState((BtnPopupStyle)((int)m_PopupData.ConfirmBtnStyle));
					((CommonPopup)(((PopupPanelBase)(this)).u_UICommonPopup)).SetCancelBtnState((BtnPopupStyle)((int)m_PopupData.CancelBtnStyle));
					if (m_PopupData.ConfirmCutDownTime > 0)
					{
						num = 10;
						continue;
					}
					return;
				case 0:
					if ((System.Type)obj4 != null)
					{
						num = 2;
						continue;
					}
					goto case 3;
				case 9:
					obj3 = popupData2.UIType;
					goto IL_04bc;
				case 16:
					obj = popupData3.ContentText;
					break;
				case 13:
					obj = null;
					break;
				default:
				{
					((Behaviour)(((CommonPopupBase)(((PopupPanelBase)(this)).u_UICommonPopup)).u_ComUIAnimationAdapter)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					PopupData popupData = m_PopupData;
					if (popupData == null)
					{
						popupData2 = popupData;
						num = 14;
					}
					else
					{
						popupData2 = popupData;
						num = 9;
					}
					continue;
				}
				case 10:
					((Btn_Common_Popup)(((CommonPopup)(((PopupPanelBase)(this)).u_UICommonPopup)).u_UIBtn_Confirm)).SetBtnWithCutDownMode((string)(m_PopupData.OkLabel), (m_PopupData.ConfirmCutDownTime), (UnityAction)((UnityAction)(() =>
					{
						((PopupPanel)(this)).InvokeAction((MessageBoxStyle)(1));
					})), (Btn_Common_PopupBase.EType)((int)m_PopupData.ConfirmBtnStyle));
					return;
				case 1:
				{
					PopupData popupData4 = m_PopupData;
					if (popupData4 == null)
					{
						popupData3 = popupData4;
						num = 13;
					}
					else
					{
						popupData3 = popupData4;
						num = 16;
					}
					continue;
				}
				case 15:
					((GameObject)(((UnityEngine.Component)(((CommonPopupBase)(((PopupPanelBase)(this)).u_UICommonPopup)).u_ComTxt_Content_1TextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((CommonPopupBase)(((PopupPanelBase)(this)).u_UICommonPopup)).u_ComTxt_ContentTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((CommonPopupBase)(((PopupPanelBase)(this)).u_UICommonPopup)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(Lang.ConvertPAndHTags((string)(m_PopupData.ContentText)));
					((TMP_Text)(((CommonPopupBase)(((PopupPanelBase)(this)).u_UICommonPopup)).u_ComTxt_ContentTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(1), (string)(null), (((byte)(1))) != 0);
					goto IL_0055;
				case 3:
					num = 1;
					continue;
				case 2:
					if (m_PopupData.ContentPrefabPath != null)
					{
						num = 11;
						continue;
					}
					goto case 3;
				case 14:
					obj3 = null;
					goto IL_04bc;
				case 12:
					Log.LogError((string)("[PopupPanel] UIType 必须是 BaseComponent 或其子类 非法类型: {0}"), (string)(m_PopupData.UIType.FullName));
					goto case 3;
				case 6:
					if (obj2 != null)
					{
						num = 15;
						continue;
					}
					goto IL_0055;
				case 11:
					num = ((!typeof(BaseComponent).IsAssignableFrom(m_PopupData.UIType)) ? 12 : 5);
					continue;
				case 5:
				{
					((GameObject)(((UnityEngine.Component)(((CommonPopupBase)(((PopupPanelBase)(this)).u_UICommonPopup)).u_ComTxt_Content_1TextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((CommonPopupBase)(((PopupPanelBase)(this)).u_UICommonPopup)).u_ComTxt_ContentTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					m_ContentUIBase = YIUIFactory.Instantiate((System.Type)(m_PopupData.UIType), (RectTransform)(((CommonPopupBase)(((PopupPanelBase)(this)).u_UICommonPopup)).u_ComOtherContentRectTransform));
					((Transform)(m_ContentUIBase.OwnerRectTransform)).SetAsFirstSibling();
					Action<object> setupUIAction = m_PopupData.SetupUIAction;
					if (setupUIAction == null)
					{
						action = setupUIAction;
						num = 3;
					}
					else
					{
						action = setupUIAction;
						num = 7;
					}
					continue;
				}
				case 7:
					{
						action(m_ContentUIBase);
						goto case 3;
					}
					IL_0055:
					num = 4;
					continue;
					IL_04bc:
					obj4 = obj3;
					num = 0;
					continue;
				}
				obj2 = obj;
				num = 6;
			}
		}

		private void InvokeAction(MessageBoxStyle style)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((m_PopupData.Callback == null) ? 2 : 1);
					break;
				case 1:
					m_PopupData.Callback(style, ClosePanel);
					return;
				case 2:
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
					return;
				}
			}
		}

		private void OnBackgroundClick()
		{
			((PopupPanel)(this)).InvokeAction((MessageBoxStyle)(ExprUtility.Add((2018297415), (-2018297411))));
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
						goto __obf_state_371_default;
			__obf_state_371_0:
				((Transform)(((GameObject)(m_ContentUIBase.OwnerGameObject)).transform)).parent = (Transform)(null);
				UnityEngine.Object.Destroy((UnityEngine.Object)(m_ContentUIBase.OwnerGameObject));
				m_ContentUIBase = null;
				return;
			__obf_state_371_2:
				if ((UnityEngine.Object)(m_ContentUIBase.OwnerGameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_371_0;
				}
				return;
			__obf_state_371_default:
				if (m_ContentUIBase != null)
				{
					goto __obf_state_371_2;
				}
				return;


		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__11))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__12))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__13))]
		public unsafe ETTask<bool> OnOpen(PopupData p1)
		{
			<OnOpen>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
