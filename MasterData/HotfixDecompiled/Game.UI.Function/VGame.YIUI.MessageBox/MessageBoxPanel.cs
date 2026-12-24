namespace VGame.YIUI.MessageBox
{
	[PanelEvent]
	public sealed class MessageBoxPanel : MessageBoxPanelBase, IYIUIOpen<MessageBoxData>, IYIUIOpen
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static TweenCallback <>9__12_0;

			internal void <OnOpen>b__12_0()
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MessageBoxPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MessageBoxPanel messageBoxPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0065;
						default:
							eTTask = ((ETTask)(((Animator)(((MessageBoxPanelBase)(messageBoxPanel)).u_ComMessageBoxPanelAnimator)).PlayAndWaitAnimation((string)("Hide"), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0065;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0065:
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
		private struct <OnOpen>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MessageBoxPanel <>4__this;

			public MessageBoxData p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MessageBoxPanel messageBoxPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 0 : 6);
					TweenCallback tweenCallback = default;
					TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = default;
					ETTask eTTask = default;
					MessageBoxData pending = default;
					System.Action action = default;
					while (true)
					{
						TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2;
						TweenCallback tweenCallback2;
						switch (num2)
						{
						case 4:
							((MessageBoxPanel)(messageBoxPanel)).SetData((MessageBoxData)(p1));
							((Transform)(messageBoxPanel.OwnerRectTransform)).localScale = (new Vector3(1671585825, 1671585825, 1908845755));
							tweenerCore2 = ((Transform)(messageBoxPanel.OwnerRectTransform)).DOScale((Vector3.one), (-1116974225));
							tweenCallback2 = <>c.<>9__12_0;
							if (tweenCallback2 == null)
							{
								tweenCallback = tweenCallback2;
								tweenerCore = tweenerCore2;
								num2 = 5;
								continue;
							}
							goto IL_0245;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0202;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							num2 = 4;
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0202;
						case 10:
							((ETTask)(eTTask)).GetResult();
							pending = messageBoxPanel.m_Pending;
							messageBoxPanel.m_Pending = p1;
							if (pending != null)
							{
								num2 = 2;
								continue;
							}
							goto case 9;
						case 1:
							action();
							goto case 9;
						case 5:
							tweenerCore2 = tweenerCore;
							tweenCallback2 = (<>c.<>9__12_0 = () =>
							{
							});
							goto IL_0245;
						case 2:
							if (pending != p1)
							{
								num2 = 3;
								continue;
							}
							goto case 9;
						case 3:
						{
							System.Action onDismiss = pending.onDismiss;
							if (onDismiss == null)
							{
								action = onDismiss;
								num2 = 9;
							}
							else
							{
								action = onDismiss;
								num2 = 1;
							}
							continue;
						}
						case 7:
							{
								((TweenerCore<Vector3, Vector3, VectorOptions>)(((TweenerCore<Vector3, Vector3, VectorOptions>)(((TweenerCore<Vector3, Vector3, VectorOptions>)(tweenerCore)).OnComplete((TweenCallback)(tweenCallback)))).SetUpdate((((byte)(1))) != 0))).SetEase((Ease)(ExprUtility.Xor((1715253908), (1715253903))));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0245:
							tweenCallback = tweenCallback2;
							tweenerCore = tweenerCore2;
							num2 = 7;
							continue;
							IL_0202:
							num2 = 10;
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
		private struct <OnOpenTween>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MessageBoxPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MessageBoxPanel messageBoxPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Animator)(((MessageBoxPanelBase)(messageBoxPanel)).u_ComMessageBoxPanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0050;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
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

		private YIUI_MessageBoxComponent self;

		private MessageBoxData m_Pending;

		protected override void Initialize()
		{
			self = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_MessageBoxComponent>();
			YIUI_MessageBoxComponent yIUI_MessageBoxComponent = self;
			TraceRt.ViewEnter((ExprUtility.Multiply((-515829959), (1359521718))));
			UIInputComponent uIInputComponent = ((Entity)(yIUI_MessageBoxComponent)).GetOrAddComponent<UIInputComponent>();
			TraceRt.ViewExit();
			((Btn_Common_Mid)(((MessageBoxPanelBase)(this)).u_UIRightButton)).SetBtnAction((UnityAction)(new UnityAction(OnClickOK)));
			((Btn_Common_Mid)(((MessageBoxPanelBase)(this)).u_UILeftButton)).SetBtnAction((UnityAction)(new UnityAction(OnClickCancel)));
			((GameObject)(((UnityEngine.Component)(((MessageBoxPanelBase)(this)).u_ComTxt_subTitle)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((UIInputComponent)(uIInputComponent)).RegisterInput((UIInputTypeEnum)(8), (new UIInputInfo
			{
				CD = -1530698754,
				Action = OnClickOK
			}));
			((UIInputComponent)(uIInputComponent)).RegisterInput((UIInputTypeEnum)(9), (new UIInputInfo
			{
				CD = -1530698754,
				Action = OnClickCancel
			}));
		}

		public void OnClickOK()
		{
			m_Pending = null;
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
			((MessageBoxPanel)(this)).ExecCallback((MessageBoxStyle)(1));
		}

		public void OnClickCancel()
		{
			m_Pending = null;
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
			((MessageBoxPanel)(this)).ExecCallback((MessageBoxStyle)(2));
		}

		private void ExecCallback(MessageBoxStyle style)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((YIUI_MessageBoxComponent)(self)).Data.callback == null)
					{
						return;
					}
					break;
				case 0:
				{
					((YIUI_MessageBoxComponent)(self)).OnCloseCallback = (Action<MessageBoxCallbackData>)(((YIUI_MessageBoxComponent)(self)).Data.callback);
					MessageBoxCallbackData messageBoxCallbackData = new MessageBoxCallbackData();
					messageBoxCallbackData.style = style;
					messageBoxCallbackData.args = self.args;
					messageBoxCallbackData.data = ((YIUI_MessageBoxComponent)(self)).Data;
					((YIUI_MessageBoxComponent)(self)).OnCloseCallback(messageBoxCallbackData);
					return;
				}
				}
				num = 0;
			}
		}

		protected override void Start()
		{
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__7))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__8))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnDestroy()
		{
			int num = 2;
			YIUI_MessageBoxComponent yIUI_MessageBoxComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
				{
					YIUI_MessageBoxComponent yIUI_MessageBoxComponent = yIUI_MessageBoxComponent2;
					TraceRt.ViewEnter((475117485));
					((DisposeObject)(yIUI_MessageBoxComponent)).Dispose();
					TraceRt.ViewExit();
					return;
				}
				}
				((Btn_Common_Mid)(((MessageBoxPanelBase)(this)).u_UIRightButton)).RemoveAllBtnAction();
				((Btn_Common_Mid)(((MessageBoxPanelBase)(this)).u_UILeftButton)).RemoveAllBtnAction();
				YIUI_MessageBoxComponent yIUI_MessageBoxComponent3 = self;
				if (yIUI_MessageBoxComponent3 == null)
				{
					yIUI_MessageBoxComponent2 = yIUI_MessageBoxComponent3;
					num = 1;
				}
				else
				{
					yIUI_MessageBoxComponent2 = yIUI_MessageBoxComponent3;
					num = 0;
				}
			}
		}

		public void SetData(MessageBoxData data)
		{
			string content = default;
			MessageBoxStyle style = default;
			string okLabel = default;
			string cancelLabel = default;
			object[] args = default;
			object obj2 = default;
			object obj = default;
						goto __obf_state_527_default;
			__obf_state_527_default:
				((YIUI_MessageBoxComponent)(self)).Data = (MessageBoxData)(data);
				content = data.content;
				style = data.style;
				okLabel = data.okLabel;
				cancelLabel = data.cancelLabel;
				args = data.args;
				if (!(UnityEngine.Object)(((MessageBoxPanelBase)(this)).u_ComTxt_subTitle) == (UnityEngine.Object)(null))
				{
					goto __obf_state_527_3;
				}
				goto IL_0166;
			__obf_state_527_5:
				((GameObject)(((UnityEngine.Component)(((MessageBoxPanelBase)(this)).u_ComTxt_subTitle)).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_01c7;
			__obf_state_527_3:
				if (string.IsNullOrEmpty(data.subtitle))
				{
					goto IL_0166;
				}
				goto __obf_state_527_4;
			__obf_state_527_4:
				((TMP_Text)(((MessageBoxPanelBase)(this)).u_ComTxt_subTitle)).text = (string)(data.subtitle);
				((GameObject)(((UnityEngine.Component)(((MessageBoxPanelBase)(this)).u_ComTxt_subTitle)).gameObject)).SetActive((((byte)(1))) != 0);
				goto IL_01c7;
			__obf_state_527_2:
				{
					string text2 = (string)obj2;
					((Btn_Common_Mid)(((MessageBoxPanelBase)(this)).u_UIRightButton)).SetBtnName((string)(text2));
					obj = ((!string.IsNullOrEmpty(cancelLabel)) ? cancelLabel : "取 消");
					goto __obf_state_527_6;
				}
			__obf_state_527_0:
				((UIDataValueBase<string>)(((MessageBoxPanelBase)(this)).u_DataTxt_TipsInfo)).SetValue((string)(content), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
				obj2 = (string.IsNullOrEmpty(okLabel) ? "确 认" : okLabel);
				goto __obf_state_527_2;
			__obf_state_527_6:
				{
					string text = (string)obj;
					((Btn_Common_Mid)(((MessageBoxPanelBase)(this)).u_UILeftButton)).SetBtnName((string)(text));
					((GameObject)(((MessageBoxPanelBase)(this)).u_UIRightButton.OwnerGameObject)).SetActive((((((uint)style & (uint)ExprUtility.Xor((-2097817526), (-2097817525))) == (uint)(1)) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((MessageBoxPanelBase)(this)).u_UILeftButton.OwnerGameObject)).SetActive((((ExprUtility.And(((int)style), (2)) == 2) ? ((byte)1) : ((byte)0))) != 0);
					((Btn_Common_Mid)(((MessageBoxPanelBase)(this)).u_UIRightButton)).SetBtnState((BtnPopupStyle)((int)MessageBoxPanel.ToBtnPopupStyle((BtnColor)((int)data.okButtonColor))));
					((Btn_Common_Mid)(((MessageBoxPanelBase)(this)).u_UILeftButton)).SetBtnState((BtnPopupStyle)((int)MessageBoxPanel.ToBtnPopupStyle((BtnColor)((int)data.cancelButtonColor))));
					self.args = args;
					return;
				}
			IL_0166:
				goto __obf_state_527_5;
			IL_01c7:
				goto __obf_state_527_0;


		}

		private static BtnPopupStyle ToBtnPopupStyle(BtnColor color)
		{
			int num;
			switch (color)
			{
			case BtnColor.Grey:
				return (BtnPopupStyle)2;
			case BtnColor.Pink:
				num = 0;
				goto IL_0008;
			case BtnColor.Black:
				return (BtnPopupStyle)3;
			default:
				num = 1;
				goto IL_0008;
			case BtnColor.Red:
				num = 2;
				goto IL_0008;
			case BtnColor.Yellow:
				{
					num = 3;
					goto IL_0008;
				}
				IL_0008:
				return num switch
				{
					0 => (BtnPopupStyle)(0), 
					2 => (BtnPopupStyle)(0), 
					1 => (BtnPopupStyle)(1), 
					_ => (BtnPopupStyle)(0), 
				};
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		public unsafe ETTask<bool> OnOpen(MessageBoxData p1)
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
