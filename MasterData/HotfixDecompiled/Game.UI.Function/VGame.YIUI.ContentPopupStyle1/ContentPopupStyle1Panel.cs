namespace VGame.YIUI.ContentPopupStyle1
{
	[PanelEvent]
	public sealed class ContentPopupStyle1Panel : ContentPopupStyle1PanelBase, IYIUIOpen<ContentPopupStyle1Data>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClosePanel>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ContentPopupStyle1Panel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ContentPopupStyle1Panel contentPopupStyle1Panel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((BasePanel)(contentPopupStyle1Panel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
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
		private struct <OnButtonClick>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ContentPopupStyle1Panel <>4__this;

			public MessageBoxStyle style;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ContentPopupStyle1Panel contentPopupStyle1Panel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ContentPopupStyle1Data contentPopupStyle1Data = default;
					ETTask eTTask = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 7:
							obj = contentPopupStyle1Data.Callback;
							break;
						default:
						{
							ContentPopupStyle1Data popupData = contentPopupStyle1Panel.m_PopupData;
							if (popupData == null)
							{
								contentPopupStyle1Data = popupData;
								num2 = 5;
							}
							else
							{
								contentPopupStyle1Data = popupData;
								num2 = 7;
							}
							continue;
						}
						case 6:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 8:
							((BasePanel)(contentPopupStyle1Panel)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
							goto end_IL_0037;
						case 4:
							eTTask = ((ETTask)(contentPopupStyle1Panel.m_PopupData.Callback(style, contentPopupStyle1Panel.ClosePanel))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0130;
						case 0:
							num2 = ((obj2 != null) ? 4 : 8);
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0130;
						case 5:
							obj = null;
							break;
						case 1:
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_0130:
							num2 = 6;
							continue;
						}
						obj2 = obj;
						num2 = 0;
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
		private struct <OnOpen>d__10 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0088;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0088;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0088:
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
		private struct <OnOpen>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ContentPopupStyle1Panel <>4__this;

			public ContentPopupStyle1Data p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ContentPopupStyle1Panel contentPopupStyle1Panel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 18 : 13);
					object obj3 = default;
					ContentPopupStyle1Data contentPopupStyle1Data5 = default;
					ETTask eTTask = default;
					ContentPopupStyle1Data contentPopupStyle1Data3 = default;
					Action<object> action = default;
					object obj4 = default;
					ContentPopupStyle1Data contentPopupStyle1Data = default;
					while (true)
					{
						object obj;
						object obj2;
						switch (num2)
						{
						case 0:
							if ((System.Type)obj3 != null)
							{
								num2 = 15;
								continue;
							}
							goto IL_0342;
						case 7:
						{
							ContentPopupStyle1Data contentPopupStyle1Data6 = p1;
							if (contentPopupStyle1Data6 == null)
							{
								contentPopupStyle1Data5 = contentPopupStyle1Data6;
								num2 = 4;
							}
							else
							{
								contentPopupStyle1Data5 = contentPopupStyle1Data6;
								num2 = 11;
							}
							continue;
						}
						case 5:
							obj = null;
							goto IL_03ab;
						default:
							contentPopupStyle1Panel.m_PopupData = p1;
							((ContentPopupStyle1Panel)(contentPopupStyle1Panel)).ApplyShell((ContentPopupStyle1Data)(p1));
							if (contentPopupStyle1Panel.m_ContentUIBase != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0342;
						case 15:
							if (contentPopupStyle1Panel.m_ContentUIBase.GetType() != p1.UIType)
							{
								num2 = 21;
								continue;
							}
							goto IL_0342;
						case 4:
							obj2 = null;
							goto IL_0381;
						case 8:
							if (p1.ContentPrefabPath != null)
							{
								num2 = 17;
								continue;
							}
							goto IL_0336;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_024d;
						case 11:
							obj2 = contentPopupStyle1Data5.UIType;
							goto IL_0381;
						case 14:
						{
							ContentPopupStyle1Data contentPopupStyle1Data4 = p1;
							if (contentPopupStyle1Data4 == null)
							{
								contentPopupStyle1Data3 = contentPopupStyle1Data4;
								num2 = 22;
							}
							else
							{
								contentPopupStyle1Data3 = contentPopupStyle1Data4;
								num2 = 3;
							}
							continue;
						}
						case 6:
						case 22:
							num2 = 9;
							continue;
						case 19:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
						{
							Action<object> setupUIAction = contentPopupStyle1Data3.SetupUIAction;
							if (setupUIAction == null)
							{
								action = setupUIAction;
								num2 = 6;
							}
							else
							{
								action = setupUIAction;
								num2 = 2;
							}
							continue;
						}
						case 9:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_024d;
						case 10:
							if ((System.Type)obj4 != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_0336;
						case 20:
						{
							ContentPopupStyle1Data contentPopupStyle1Data2 = p1;
							if (contentPopupStyle1Data2 == null)
							{
								contentPopupStyle1Data = contentPopupStyle1Data2;
								num2 = 5;
							}
							else
							{
								contentPopupStyle1Data = contentPopupStyle1Data2;
								num2 = 12;
							}
							continue;
						}
						case 12:
							obj = contentPopupStyle1Data.UIType;
							goto IL_03ab;
						case 17:
							contentPopupStyle1Panel.m_ContentUIBase = YIUIFactory.Instantiate((System.Type)(p1.UIType), (RectTransform)(((ContentPopupStyle1PanelBase)(contentPopupStyle1Panel)).u_ComContentRectTransform));
							((Transform)(contentPopupStyle1Panel.m_ContentUIBase.OwnerRectTransform)).SetAsFirstSibling();
							goto IL_0336;
						case 1:
							if (contentPopupStyle1Panel.m_ContentUIBase == null)
							{
								num2 = 20;
								continue;
							}
							goto IL_0336;
						case 21:
							((Transform)(((GameObject)(contentPopupStyle1Panel.m_ContentUIBase.OwnerGameObject)).transform)).SetParent((Transform)(null));
							UnityEngine.Object.Destroy((UnityEngine.Object)(contentPopupStyle1Panel.m_ContentUIBase.OwnerGameObject));
							contentPopupStyle1Panel.m_ContentUIBase = null;
							goto IL_0342;
						case 2:
							action(contentPopupStyle1Panel.m_ContentUIBase);
							goto case 6;
						case 16:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0336:
							num2 = 14;
							continue;
							IL_0381:
							obj3 = obj2;
							num2 = 0;
							continue;
							IL_0342:
							num2 = 1;
							continue;
							IL_03ab:
							obj4 = obj;
							num2 = 10;
							continue;
							IL_024d:
							num2 = 16;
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

		private ContentPopupStyle1Data m_PopupData;

		private UIBase m_ContentUIBase;

		private UnityAction m_OnOkClick;

		private UnityAction m_OnCancelClick;

		private UnityAction m_OnCloseClick;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			int num = 1;
			ContentPopupStyle1Data contentPopupStyle1Data = default;
			object obj3 = default;
			object obj2 = default;
			ContentPopupStyle1Data contentPopupStyle1Data2 = default;
			while (true)
			{
				object obj;
				object obj4;
				switch (num)
				{
				default:
				{
					((ContentPopupStyle1PanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
					m_PopupData = ((ParamVo)(paramVo)).Get((0), (ContentPopupStyle1Data)(null));
					ContentPopupStyle1Data popupData2 = m_PopupData;
					if (popupData2 == null)
					{
						contentPopupStyle1Data = popupData2;
						num = 5;
					}
					else
					{
						contentPopupStyle1Data = popupData2;
						num = 7;
					}
					continue;
				}
				case 9:
					if (obj3 != null)
					{
						num = 6;
						continue;
					}
					return;
				case 5:
					obj = null;
					goto IL_0117;
				case 4:
					if (obj2 != null)
					{
						num = 2;
						continue;
					}
					goto IL_00e1;
				case 6:
					lstRes.AddRange(m_PopupData.DependentItems);
					return;
				case 3:
					obj4 = contentPopupStyle1Data2.DependentItems;
					break;
				case 8:
					obj4 = null;
					break;
				case 0:
				{
					ContentPopupStyle1Data popupData = m_PopupData;
					if (popupData == null)
					{
						contentPopupStyle1Data2 = popupData;
						num = 8;
					}
					else
					{
						contentPopupStyle1Data2 = popupData;
						num = 3;
					}
					continue;
				}
				case 2:
					lstRes.Add(m_PopupData.ContentPrefabPath);
					goto IL_00e1;
				case 7:
					{
						obj = contentPopupStyle1Data.ContentPrefabPath;
						goto IL_0117;
					}
					IL_0117:
					obj2 = obj;
					num = 4;
					continue;
					IL_00e1:
					num = 0;
					continue;
				}
				obj3 = obj4;
				num = 9;
			}
		}

		[AsyncStateMachine(typeof(<ClosePanel>d__6))]
		private unsafe ETTask ClosePanel()
		{
			<ClosePanel>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Initialize()
		{
			int num = 3;
			object obj2 = default;
			Action<object> action = default;
			ContentPopupStyle1Data contentPopupStyle1Data = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 9:
					if ((System.Type)obj2 != null)
					{
						num = 11;
						continue;
					}
					goto case 10;
				case 2:
					action(m_ContentUIBase);
					goto case 10;
				case 4:
					if (m_PopupData != null)
					{
						num = 5;
						continue;
					}
					return;
				case 6:
					num = (typeof(BaseComponent).IsAssignableFrom(m_PopupData.UIType) ? 0 : 1);
					continue;
				case 8:
					obj = null;
					goto IL_023d;
				case 11:
					if (m_PopupData.ContentPrefabPath != null)
					{
						num = 6;
						continue;
					}
					goto case 10;
				case 10:
					num = 4;
					continue;
				case 1:
					Log.LogError((string)("[ContentPopupStyle1Panel] UIType 必须是 BaseComponent 或其子类 非法类型: {0}"), (string)(m_PopupData.UIType.FullName));
					goto case 10;
				case 5:
					((ContentPopupStyle1Panel)(this)).ApplyShell((ContentPopupStyle1Data)(m_PopupData));
					return;
				case 0:
				{
					m_ContentUIBase = YIUIFactory.Instantiate((System.Type)(m_PopupData.UIType), (RectTransform)(((ContentPopupStyle1PanelBase)(this)).u_ComContentRectTransform));
					((Transform)(m_ContentUIBase.OwnerRectTransform)).SetAsFirstSibling();
					Action<object> setupUIAction = m_PopupData.SetupUIAction;
					if (setupUIAction == null)
					{
						action = setupUIAction;
						num = 10;
					}
					else
					{
						action = setupUIAction;
						num = 2;
					}
					continue;
				}
				case 7:
					{
						obj = contentPopupStyle1Data.UIType;
						goto IL_023d;
					}
					IL_023d:
					obj2 = obj;
					num = 9;
					continue;
				}
				m_OnOkClick = OnOkButtonClick;
				m_OnCancelClick = OnCancelButtonClick;
				m_OnCloseClick = OnCloseButtonClick;
				((Btn_Common_Mid)(((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_1)).SetBtnAction((UnityAction)(m_OnOkClick));
				((Btn_Common_Mid)(((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_2)).SetBtnAction((UnityAction)(m_OnCancelClick));
				((UnityEngine.Events.UnityEvent)(((Button)(((ContentPopupStyle1PanelBase)(this)).u_ComBtn_CloseUIButton)).onClick)).AddListener((UnityAction)(m_OnCloseClick));
				ContentPopupStyle1Data popupData = m_PopupData;
				if (popupData == null)
				{
					contentPopupStyle1Data = popupData;
					num = 8;
				}
				else
				{
					contentPopupStyle1Data = popupData;
					num = 7;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Transform)(((GameObject)(m_ContentUIBase.OwnerGameObject)).transform)).SetParent((Transform)(null));
					UnityEngine.Object.Destroy((UnityEngine.Object)(m_ContentUIBase.OwnerGameObject));
					m_ContentUIBase = null;
					return;
				}
				((Btn_Common_Mid)(((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_1)).RemoveBtnAction((UnityAction)(m_OnOkClick));
				((Btn_Common_Mid)(((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_2)).RemoveBtnAction((UnityAction)(m_OnCancelClick));
				((UnityEngine.Events.UnityEvent)(((Button)(((ContentPopupStyle1PanelBase)(this)).u_ComBtn_CloseUIButton)).onClick)).RemoveListener((UnityAction)(m_OnCloseClick));
				if (m_ContentUIBase != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		public unsafe ETTask<bool> OnOpen(ContentPopupStyle1Data p1)
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyShell(ContentPopupStyle1Data data)
		{
			if (data == null)
			{
				return;
			}
			int num = 1;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 2:
					textMeshProUGUI2 = textMeshProUGUI;
					text = string.Empty;
					goto IL_0054;
				default:
					textMeshProUGUI2 = ((ContentPopupStyle1PanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI;
					text = data.Title;
					if (text == null)
					{
						obj = text;
						textMeshProUGUI = textMeshProUGUI2;
						num = 2;
						break;
					}
					goto IL_0054;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						((GameObject)(((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_1.OwnerGameObject)).SetActive((((((uint)data.Style & (uint)(1)) == (uint)(1)) ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_2.OwnerGameObject)).SetActive((((ExprUtility.And(((int)data.Style), (2)) == 2) ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((UnityEngine.Component)(((ContentPopupStyle1PanelBase)(this)).u_ComBtn_CloseUIButton)).gameObject)).SetActive((((((uint)data.Style & (uint)(4)) == (uint)(4)) ? ((byte)1) : ((byte)0))) != 0);
						((Btn_Common_Mid)(((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_1)).SetBtnState((BtnPopupStyle)((int)data.CancelBtnStyle));
						((Btn_Common_Mid)(((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_1)).SetBtnState((BtnPopupStyle)((int)data.ConfirmBtnStyle));
						((Btn_Common_Mid)(((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_1)).SetBtnName((string)(data.OkLabel));
						((Btn_Common_Mid)(((ContentPopupStyle1PanelBase)(this)).u_UIBtn_Common_Mid_2)).SetBtnName((string)(data.CancelLabel));
						return;
					}
					IL_0054:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					break;
				}
			}
		}

		private void OnOkButtonClick()
		{
			((ETTask)(((ContentPopupStyle1Panel)(this)).OnButtonClick((MessageBoxStyle)(1)))).Coroutine();
		}

		private void OnCancelButtonClick()
		{
			((ETTask)(((ContentPopupStyle1Panel)(this)).OnButtonClick((MessageBoxStyle)(2)))).Coroutine();
		}

		private void OnCloseButtonClick()
		{
			((ETTask)(((ContentPopupStyle1Panel)(this)).OnButtonClick((MessageBoxStyle)(4)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnButtonClick>d__15))]
		private unsafe ETTask OnButtonClick(MessageBoxStyle style)
		{
			<OnButtonClick>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.style = style;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
