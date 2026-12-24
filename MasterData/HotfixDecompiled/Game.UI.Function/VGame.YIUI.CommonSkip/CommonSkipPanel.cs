namespace VGame.YIUI.CommonSkip
{
	[PanelEvent]
	public sealed class CommonSkipPanel : CommonSkipPanelBase, IYIUIOpen<SkipPanelStyle>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CommonSkipPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonSkipPanel commonSkipPanel = <>4__this;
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
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							commonSkipPanel.isOpened = (byte)(0) != 0;
							eTTask = ((ETTask)(((Animator)(((CommonSkipPanelBase)(commonSkipPanel)).u_ComSkipBtnAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)(UIAnimNameDefine.Hide))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0116;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0116;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0116:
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
		private struct <OnOpen>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CommonSkipPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonSkipPanel commonSkipPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b4;
						default:
							eTTask = ((ETTask<bool>)(((CommonSkipPanel)(commonSkipPanel)).OnOpen((SkipPanelStyle)(1)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00b4;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00b4:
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

			public CommonSkipPanel <>4__this;

			public SkipPanelStyle style;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonSkipPanel commonSkipPanel = <>4__this;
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
							goto IL_00ee;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ee;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((CommonSkipPanel)(commonSkipPanel)).SetStyle((SkipPanelStyle)((int)style));
								flag = (byte)(1) != 0;
								break;
							}
							IL_00ee:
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
		private struct <OnOpenTween>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CommonSkipPanel <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				CommonSkipPanel commonSkipPanel = <>4__this;
				try
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 3:
							if (((Behaviour)(((CommonSkipPanelBase)(commonSkipPanel)).u_ComHideUiBtnAnimator)).isActiveAndEnabled)
							{
								num = 7;
								continue;
							}
							goto IL_016e;
						case 1:
							((Animator)(((CommonSkipPanelBase)(commonSkipPanel)).u_ComSkipBtnAnimator)).Play((string)(UIAnimNameDefine.Show));
							goto IL_0106;
						case 7:
							((Animator)(((CommonSkipPanelBase)(commonSkipPanel)).u_ComHideUiBtnAnimator)).Play((string)(UIAnimNameDefine.Show));
							goto IL_016e;
						case 6:
							if (((Behaviour)(((CommonSkipPanelBase)(commonSkipPanel)).u_ComLogBtnAnimator)).isActiveAndEnabled)
							{
								num = 2;
								continue;
							}
							break;
						case 2:
							((Animator)(((CommonSkipPanelBase)(commonSkipPanel)).u_ComLogBtnAnimator)).Play((string)(UIAnimNameDefine.Show));
							break;
						case 4:
							if (((Behaviour)(((CommonSkipPanelBase)(commonSkipPanel)).u_ComAutoBtnAnimator)).isActiveAndEnabled)
							{
								num = 5;
								continue;
							}
							goto IL_0056;
						case 8:
							commonSkipPanel.isOpened = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							if (((Behaviour)(((CommonSkipPanelBase)(commonSkipPanel)).u_ComSkipBtnAnimator)).isActiveAndEnabled)
							{
								num = 1;
								continue;
							}
							goto IL_0106;
						case 5:
							((Animator)(((CommonSkipPanelBase)(commonSkipPanel)).u_ComAutoBtnAnimator)).Play((string)(UIAnimNameDefine.Show));
							goto IL_0056;
						default:
							{
								if (commonSkipPanel.isOpened)
								{
									break;
								}
								num = 8;
								continue;
							}
							IL_0106:
							num = 4;
							continue;
							IL_0056:
							num = 3;
							continue;
							IL_016e:
							num = 6;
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
		private struct <SetActiveWithPlayAnim>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool active;

			public Animator animator;

			public CommonSkipPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonSkipPanel commonSkipPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 6);
					string text = default;
					object obj = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							text = (string)obj;
							num2 = ((!active) ? 10 : 0);
							continue;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto IL_01df;
						case 8:
							((GameObject)(((UnityEngine.Component)(animator)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							if (commonSkipPanel.isOpened)
							{
								num2 = 9;
								continue;
							}
							break;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							if (((GameObject)(((UnityEngine.Component)(animator)).gameObject)).activeSelf)
							{
								num2 = 11;
								continue;
							}
							break;
						case 1:
							eTTask = ((ETTask)(((Animator)(animator)).PlayAndWaitAnimation((string)(text), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_007c;
						case 9:
							((Animator)(animator)).Play((string)(text));
							break;
						default:
							obj = (active ? UIAnimNameDefine.Show : UIAnimNameDefine.Hide);
							num2 = 7;
							continue;
						case 5:
							((GameObject)(((UnityEngine.Component)(animator)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							break;
						case 11:
							if (commonSkipPanel.isOpened)
							{
								num2 = 1;
								continue;
							}
							goto IL_01df;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007c;
						case 0:
							{
								if (!((GameObject)(((UnityEngine.Component)(animator)).gameObject)).activeSelf)
								{
									num2 = 8;
									continue;
								}
								break;
							}
							IL_01df:
							num2 = 5;
							continue;
							IL_007c:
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

		private bool isOpened;

		public SkipPanelStyle currentStyle;

		private const string AutoActiveColStr = "#fffe75";

		public static Color AutoActiveCol;

		protected unsafe override void Initialize()
		{
			((GameObject)(((UnityEngine.Component)(((CommonSkipPanelBase)(this)).u_ComUI_Button_dianji_EffectRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			UnityEngine.ColorUtility.TryParseHtmlString((string)("#fffe75"), out AutoActiveCol);
		}

		[AsyncStateMachine(typeof(<OnOpen>d__5))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__6))]
		public unsafe ETTask<bool> OnOpen(SkipPanelStyle style)
		{
			<OnOpen>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.style = style;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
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

		protected override void OnClose()
		{
			isOpened = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((GameObject)(((UnityEngine.Component)(((CommonSkipPanelBase)(this)).u_ComUI_Button_dianji_EffectRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__9))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickSkipBtnAction()
		{
			((GameObject)(((UnityEngine.Component)(((CommonSkipPanelBase)(this)).u_ComUI_Button_dianji_EffectRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CommonSkipPanelBase)(this)).u_ComUI_Button_dianji_EffectRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).TriggerSkipOperation((SkipOperation)(0), (string)(null));
		}

		protected override void OnEventClikScreenBtnAction()
		{
			((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).TriggerSkipOperation((SkipOperation)(1), (string)(null));
			((CommonSkipPanel)(this)).SetFuncBtnsActive((((byte)(1))) != 0);
		}

		protected override void OnEventClickAutoBtnAction()
		{
			((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).TriggerSkipOperation((SkipOperation)(2), (string)(null));
			((CommonSkipPanel)(this)).RefreshAutoBtnState();
		}

		protected override void OnEventClikSkipScreenBtnAction()
		{
			((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).TriggerSkipOperation((SkipOperation)(5), (string)(null));
		}

		protected override void OnEventClickLogBtnAction()
		{
			((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).TriggerSkipOperation((SkipOperation)(ExprUtility.Add((2018297415), (-2018297411))), (string)(null));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).Dispatch((default));
			((ETTask<DialoguePlotView>)(((BasePanel)(this)).OpenViewAsync<DialoguePlotView>())).Coroutine();
		}

		protected override void OnEventClickHideUIBtnAction()
		{
			((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).TriggerSkipOperation((SkipOperation)(3), (string)(null));
			((CommonSkipPanel)(this)).SetFuncBtnsActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void SetFuncBtnsActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((CommonSkipPanelBase)(this)).u_ComTopRightRectTransform)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CommonSkipPanelBase)(this)).u_ComLogBtnRectTransform)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CommonSkipPanelBase)(this)).u_ComScreenBtnRectTransform)).gameObject)).SetActive(((((active ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void RefreshAutoBtnState()
		{
			switch (DialogueUtil.IsAutoPlay ? 0 : 1)
			{
			default:
				((Graphic)(((CommonSkipPanelBase)(this)).u_ComAutoBtnTextTMPTextMeshProUGUI)).color = (AutoActiveCol);
				((Graphic)(((CommonSkipPanelBase)(this)).u_ComAutoBtnAnjianImage)).color = (AutoActiveCol);
				break;
			case 1:
				((Graphic)(((CommonSkipPanelBase)(this)).u_ComAutoBtnTextTMPTextMeshProUGUI)).color = (Color.white);
				((Graphic)(((CommonSkipPanelBase)(this)).u_ComAutoBtnAnjianImage)).color = (Color.white);
				break;
			}
		}

		public void SetStyle(SkipPanelStyle style)
		{
						goto __obf_state_816_default;
			__obf_state_816_3:
				((CommonSkipPanel)(this)).RefreshAutoBtnState();
				goto IL_005b;
			__obf_state_816_default:
				if (style.HasFlag((SkipPanelStyle)(4)))
				{
					goto __obf_state_816_3;
				}
				goto IL_005b;
			__obf_state_816_2:
				if (currentStyle != style)
				{
					goto __obf_state_816_1;
				}
				return;
			__obf_state_816_1:
				{
					((GameObject)(((UnityEngine.Component)(((CommonSkipPanelBase)(this)).u_ComClickSkip_ScreenBtnRectTransform)).gameObject)).SetActive(((style.HasFlag((SkipPanelStyle)64) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((CommonSkipPanelBase)(this)).u_ComScreenBtnRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((CommonSkipPanelBase)(this)).u_ComRef_TextTMP_testTextMeshProUGUI)).gameObject)).SetActive(((style.HasFlag((SkipPanelStyle)32) ? ((byte)1) : ((byte)0))) != 0);
					((ETTask)(((CommonSkipPanel)(this)).SetActiveWithPlayAnim((Animator)(((CommonSkipPanelBase)(this)).u_ComSkipBtnAnimator), ((style.HasFlag((SkipPanelStyle)(1)) ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					((ETTask)(((CommonSkipPanel)(this)).SetActiveWithPlayAnim((Animator)(((CommonSkipPanelBase)(this)).u_ComAutoBtnAnimator), ((style.HasFlag((SkipPanelStyle)(4)) ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					((ETTask)(((CommonSkipPanel)(this)).SetActiveWithPlayAnim((Animator)(((CommonSkipPanelBase)(this)).u_ComHideUiBtnAnimator), ((style.HasFlag((SkipPanelStyle)8) ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					((ETTask)(((CommonSkipPanel)(this)).SetActiveWithPlayAnim((Animator)(((CommonSkipPanelBase)(this)).u_ComLogBtnAnimator), ((style.HasFlag((SkipPanelStyle)16) ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					currentStyle = style;
					return;
				}
			IL_005b:
				goto __obf_state_816_2;


		}

		[AsyncStateMachine(typeof(<SetActiveWithPlayAnim>d__19))]
		private unsafe ETTask SetActiveWithPlayAnim(Animator animator, bool active)
		{
			<SetActiveWithPlayAnim>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.animator = animator;
			obj.active = active;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
