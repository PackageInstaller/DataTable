namespace VGame.YIUI.DialogueSkip
{
	[PanelEvent]
	public sealed class DialogueSkipPanel : DialogueSkipPanelBase, IYIUIOpen<string>, IYIUIOpen, IYIUIOpen<int, bool, int, bool>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static System.Action <>9__25_0;

			public static System.Action <>9__25_1;

			internal void <HandleSkipStory>b__25_0()
			{
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((default));
			}

			internal void <HandleSkipStory>b__25_1()
			{
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((default));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass25_0
		{
			public IntPrefs skipReminderAgain;

			public bool isReminderAgain;

			internal unsafe void <HandleSkipStory>b__2(CommonPopupCallbackData data)
			{
								goto __obf_state_703_default;
				__obf_state_703_2:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					return;
				__obf_state_703_default:
					if (data.style == (MessageBoxStyle)(1))
					{
						goto __obf_state_703_0;
					}
					return;
				__obf_state_703_1:
					((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref skipReminderAgain)))->Value = (ExprUtility.Xor((-2097817526), (-2097817525)));
					goto IL_0026;
				__obf_state_703_0:
					{
						if (isReminderAgain)
						{
							goto __obf_state_703_1;
						}
						goto IL_0026;
					}
				IL_0026:
					goto __obf_state_703_2;


			}

			internal void <HandleSkipStory>b__3(bool toggle)
			{
				isReminderAgain = toggle;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClickCallback>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MessageBoxStyle style;

			private unsafe void MoveNext()
			{
				try
				{
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 0:
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
							goto IL_0063;
						default:
							if (style == (MessageBoxStyle)(1))
							{
								num = 0;
								continue;
							}
							goto IL_0063;
						case 1:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
								{
									PanelName = "OutBattlePopupPanel"
								};
								TraceRt.ViewEnter((310581274));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseUIPanel));
								TraceRt.ViewExit();
								break;
							}
							IL_0063:
							num = 1;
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
		private struct <OnCloseTween>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DialogueSkipPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialogueSkipPanel dialogueSkipPanel = <>4__this;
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
							eTTask = ((ETTask)(((Animator)(((DialogueSkipPanelBase)(dialogueSkipPanel)).u_ComButtonAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_Button_tuichu"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0126;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0126;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0126:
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
		private struct <OnOpen>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DialogueSkipPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialogueSkipPanel dialogueSkipPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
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
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00df;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00df;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((DialogueSkipPanel)(dialogueSkipPanel)).PlayButtonOpenAnim();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00df:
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
		private struct <OnOpen>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DialogueSkipPanel <>4__this;

			public string p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialogueSkipPanel dialogueSkipPanel = <>4__this;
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
							goto IL_007d;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007d;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								dialogueSkipPanel.m_text = EscapeCharUtil.ToEscape((string)(p1));
								((DialogueSkipPanel)(dialogueSkipPanel)).PlayButtonOpenAnim();
								flag = (byte)(1) != 0;
								break;
							}
							IL_007d:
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
		private struct <OnOpen>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DialogueSkipPanel <>4__this;

			public int p1;

			public bool p2;

			public int p3;

			public bool p4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialogueSkipPanel dialogueSkipPanel = <>4__this;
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
								dialogueSkipPanel.m_text = Lang.GetText((p1), (((byte)(0))) != 0);
								dialogueSkipPanel.hasLegalSkip = p2;
								dialogueSkipPanel.skipType = p3;
								dialogueSkipPanel.hasCmdNode = p4;
								((DialogueSkipPanel)(dialogueSkipPanel)).PlayButtonOpenAnim();
								flag = (byte)(1) != 0;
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

		private string m_text;

		private bool isPlayOpen;

		private bool hasLegalSkip = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private int skipType;

		private bool hasCmdNode;

		private EventDispatcherComponent m_eventDispatcher;

		protected override void Initialize()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					m_eventDispatcher = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (m_eventDispatcher == null)
					{
						return;
					}
					break;
				case 0:
					((EventDispatcherComponent)(m_eventDispatcher)).RegisterEvent((Action<Evt_PlayUIAnimation>)(new Action<Evt_PlayUIAnimation>(OnCutScenePlayUIAnim)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(m_eventDispatcher)).RegisterEvent((Action<Evt_DialogueSkipIsLegal>)(new Action<Evt_DialogueSkipIsLegal>(HandleSkipStoryIsLegal)), (((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((EventDispatcherComponent)(m_eventDispatcher)).RegisterEvent<Evt_DialogueSkipWithSummary>((System.Action)(new System.Action(HandleSkipStoryWithoutCancel)), (((byte)(0))) != 0);
					return;
				}
				if (m_eventDispatcher != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected override void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_eventDispatcher != null)
					{
						break;
					}
					return;
				case 1:
					((EventDispatcherComponent)(m_eventDispatcher)).UnRegisterEvent<Evt_DialogueSkipWithSummary>((System.Action)(new System.Action(HandleSkipStoryWithoutCancel)));
					return;
				}
				num = 1;
			}
		}

		protected override void OnDestroy()
		{
			((EventDispatcherComponent)(m_eventDispatcher)).UnRegisterEvent((Action<Evt_PlayUIAnimation>)(new Action<Evt_PlayUIAnimation>(OnCutScenePlayUIAnim)));
			((EventDispatcherComponent)(m_eventDispatcher)).UnRegisterEvent((Action<Evt_DialogueSkipIsLegal>)(new Action<Evt_DialogueSkipIsLegal>(HandleSkipStoryIsLegal)));
			m_eventDispatcher = null;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		public unsafe ETTask<bool> OnOpen(string p1)
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__13))]
		public unsafe ETTask<bool> OnOpen(int p1, bool p2, int p3, bool p4)
		{
			<OnOpen>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.p2 = p2;
			obj.p3 = p3;
			obj.p4 = p4;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__14))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayButtonOpenAnim()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Animator)(((DialogueSkipPanelBase)(this)).u_ComButtonAnimator)).Play((string)("UI_Button_show"), (0), (1913848805));
					goto IL_0099;
				case 0:
					((GameObject)(((UnityEngine.Component)(((DialogueSkipPanelBase)(this)).u_ComButtonAnimator)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0099;
				case 2:
					num = ((skipType == (1)) ? 0 : 3);
					continue;
				case 4:
					{
						isPlayOpen = (byte)(1) != 0;
						return;
					}
					IL_0099:
					num = 4;
					continue;
				}
				if (isPlayOpen)
				{
					return;
				}
				num = 2;
			}
		}

		protected override void OnEventClickSkipButtonAction()
		{
			Log.LogInfo((string)("[DialogueSkipPanel] OnEventClickSkipButtonAction 被调用"));
			((GameObject)(((UnityEngine.Component)(((DialogueSkipPanelBase)(this)).u_ComUI_Button_dianji_EffectRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((DialogueSkipPanelBase)(this)).u_ComUI_Button_dianji_EffectRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((DialogueSkipPanel)(this)).HandleSkipStory((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		protected override void OnEventClickAutoButtonAction()
		{
			Log.LogInfo((string)("[DialogueSkipPanel] OnEventClickAutoButtonAction 被调用"));
		}

		protected override void OnEventClickLogButtonAction()
		{
			Log.LogInfo((string)("[DialogueSkipPanel] OnEventClickLogButtonAction 被调用"));
		}

		protected override void OnEventClickHideUiButtonAction()
		{
			Log.LogInfo((string)("[DialogueSkipPanel] OnEventClickHideUiButtonAction 被调用"));
			DialogueUtil.IsShowUI = (byte)(0) != 0;
			((EventDispatcherComponent)(m_eventDispatcher)).Dispatch((new Evt_UI_HidePanel
			{
				PanelName = "DialoguePanel"
			}));
			((DialogueSkipPanel)(this)).SetShowState((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected override void OnEventClickShowUiButtonAction()
		{
						goto __obf_state_704_default;
			__obf_state_704_default:
				Log.LogInfo((string)("[DialogueSkipPanel] OnEventClickShowUiButtonAction 被调用"));
				DialogueUtil.IsShowUI = (byte)(1) != 0;
				((EventDispatcherComponent)(m_eventDispatcher)).Dispatch((new Evt_UI_ShowPanel
				{
					PanelName = "DialoguePanel"
				}));
				if (skipType == ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_704_1;
				}
				goto IL_00b3;
			__obf_state_704_1:
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
				goto IL_00b3;
			__obf_state_704_0:
				{
					((DialogueSkipPanel)(this)).SetShowState((((byte)(1))) != 0);
					return;
				}
			IL_00b3:
				goto __obf_state_704_0;


		}

		private void SetShowState(bool isShow)
		{
			switch ((!isShow) ? 0 : 1)
			{
			default:
				((GameObject)(((UnityEngine.Component)(((DialogueSkipPanelBase)(this)).u_ComFuncBtnsTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				((GameObject)(((UnityEngine.Component)(((DialogueSkipPanelBase)(this)).u_ComShowBtnRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				break;
			case 0:
				((GameObject)(((UnityEngine.Component)(((DialogueSkipPanelBase)(this)).u_ComFuncBtnsTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((DialogueSkipPanelBase)(this)).u_ComShowBtnRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				break;
			}
		}

		private void OnCutScenePlayUIAnim(Evt_PlayUIAnimation evt)
		{
						goto __obf_state_705_default;
			__obf_state_705_1:
				((GameObject)(((UnityEngine.Component)(((DialogueSkipPanelBase)(this)).u_ComUI_Button_dianji_EffectRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				return;
			__obf_state_705_default:
				if (evt.panelName == "DialoguePanel")
				{
					goto __obf_state_705_3;
				}
				return;
			__obf_state_705_0:
				((GameObject)(((UnityEngine.Component)(((DialogueSkipPanelBase)(this)).u_ComUI_Button_dianji_EffectRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((Animator)(((DialogueSkipPanelBase)(this)).u_ComButtonAnimator)).Play((string)(evt.animationName));
				if (evt.animationName == "UI_Button_dianji")
				{
					goto __obf_state_705_1;
				}
				return;
			__obf_state_705_3:
				if (evt.animationName.Contains("UI_Button"))
				{
					goto __obf_state_705_0;
				}
				return;


		}

		private void HandleSkipStoryWithoutCancel()
		{
			((DialogueSkipPanel)(this)).HandleSkipStory((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void HandleSkipStoryIsLegal(Evt_DialogueSkipIsLegal param)
		{
		}

		private unsafe void HandleSkipStory(bool canCancel)
		{
			int num = 7;
			MessageBoxStyle style = default;
			<>c__DisplayClass25_0 obj = default;
			ET.EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_ShowUIPanel<OutBattlePopupData> reference4 = default;
			OutBattlePopupData outBattlePopupData6 = default;
			OutBattlePopupData outBattlePopupData8 = default;
			ET.EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_ShowUIPanel<OutBattlePopupData> reference2 = default;
			OutBattlePopupData outBattlePopupData4 = default;
			OutBattlePopupData outBattlePopupData3 = default;
			System.Action onOpenAction = default;
			System.Action onCloseAction = default;
			Evt_ShowUIPanel<OutBattlePopupData> evt_ShowUIPanel = default;
			while (true)
			{
				ET.EventSystem eventSystem3;
				Scene scene3;
				ref Evt_ShowUIPanel<OutBattlePopupData> reference3;
				OutBattlePopupData outBattlePopupData5;
				OutBattlePopupData outBattlePopupData7;
				System.Action action2;
				ET.EventSystem eventSystem;
				Scene scene;
				ref Evt_ShowUIPanel<OutBattlePopupData> reference;
				OutBattlePopupData outBattlePopupData;
				OutBattlePopupData outBattlePopupData2;
				System.Action action;
				switch (num)
				{
				case 0:
					style = (MessageBoxStyle)(1);
					if (canCancel)
					{
						style = (MessageBoxStyle)3;
					}
					num = 1;
					break;
				case 4:
					obj = new <>c__DisplayClass25_0();
					obj.skipReminderAgain = new IntPrefs("SkipActionReminderAgain", null, ExprUtility.Multiply((-1691519837), (0)));
					num = ((((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.skipReminderAgain)))->Value == 0) ? 2 : 3);
					break;
				case 9:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference3 = ref reference4;
					outBattlePopupData5 = outBattlePopupData6;
					outBattlePopupData7 = outBattlePopupData8;
					action2 = (<>c.<>9__25_1 = () =>
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((default));
					});
					goto IL_030e;
				case 8:
					eventSystem3 = eventSystem2;
					scene3 = scene2;
					reference3 = ref reference2;
					outBattlePopupData5 = outBattlePopupData4;
					outBattlePopupData3.OnOpenAction = onOpenAction;
					outBattlePopupData7 = outBattlePopupData5;
					action2 = <>c.<>9__25_1;
					if (action2 == null)
					{
						onCloseAction = action2;
						outBattlePopupData8 = outBattlePopupData7;
						outBattlePopupData6 = outBattlePopupData5;
						reference4 = ref reference3;
						scene4 = scene3;
						eventSystem4 = eventSystem3;
						num = 9;
						break;
					}
					goto IL_030e;
				case 5:
				{
					ET.EventSystem eventSystem5 = eventSystem4;
					Scene scene5 = scene4;
					ref Evt_ShowUIPanel<OutBattlePopupData> reference5 = ref reference4;
					OutBattlePopupData outBattlePopupData9 = outBattlePopupData6;
					outBattlePopupData8.OnCloseAction = onCloseAction;
					outBattlePopupData9.Callback = ClickCallback;
					reference5.p1 = outBattlePopupData9;
					Evt_ShowUIPanel<OutBattlePopupData> evt_ShowUIPanel2 = evt_ShowUIPanel;
					TraceRt.ViewEnter((232736314));
					((ET.EventSystem)(eventSystem5)).Publish((Scene)(scene5), (evt_ShowUIPanel2));
					TraceRt.ViewExit();
					return;
				}
				default:
					num = (string.IsNullOrEmpty(m_text) ? 4 : 0);
					break;
				case 2:
				{
					obj.isReminderAgain = (byte)(0) != 0;
					string text = Lang.GetText((511426538 ^ 0x1E76044B), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					Action<CommonPopupCallbackData> action3 = obj.<HandleSkipStory>b__2;
					int num2 = 11;
					int num3 = 1;
					int num4 = 1;
					Action<bool> action4 = obj.<HandleSkipStory>b__3;
					TraceRt.ViewEnter((123765298));
					UIHelper.ShowCommonPopup((string)(text), (Action<CommonPopupCallbackData>)(action3), (MessageBoxStyle)(num2), (string)("提示"), (string)("确 认"), (string)("取 消"), (((byte)num3)) != 0, (CommonPopupState)(num4), (List<CommonItemData>)(null), (Action<int, Action<string>>)(null), (string)(""), (null), (string)("下次不再提示"), (Action<bool>)(action4));
					TraceRt.ViewExit();
					return;
				}
				case 6:
					eventSystem = eventSystem2;
					scene = scene2;
					reference = ref reference2;
					outBattlePopupData = outBattlePopupData4;
					outBattlePopupData2 = outBattlePopupData3;
					action = (<>c.<>9__25_0 = () =>
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((default));
					});
					goto IL_02de;
				case 1:
					eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					scene = YIUIComponent.ClientScene;
					evt_ShowUIPanel = new Evt_ShowUIPanel<OutBattlePopupData>
					{
						PanelName = "OutBattlePopupPanel"
					};
					reference = ref evt_ShowUIPanel;
					outBattlePopupData = new OutBattlePopupData
					{
						PopupState = (CommonPopupState)(1),
						Title = "剧情概要",
						Style = style,
						ContentText = m_text
					};
					outBattlePopupData2 = outBattlePopupData;
					action = <>c.<>9__25_0;
					if (action == null)
					{
						onOpenAction = action;
						outBattlePopupData3 = outBattlePopupData2;
						outBattlePopupData4 = outBattlePopupData;
						reference2 = ref reference;
						scene2 = scene;
						eventSystem2 = eventSystem;
						num = 6;
						break;
					}
					goto IL_02de;
				case 3:
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
						return;
					}
					IL_02de:
					onOpenAction = action;
					outBattlePopupData3 = outBattlePopupData2;
					outBattlePopupData4 = outBattlePopupData;
					reference2 = ref reference;
					scene2 = scene;
					eventSystem2 = eventSystem;
					num = 8;
					break;
					IL_030e:
					onCloseAction = action2;
					outBattlePopupData8 = outBattlePopupData7;
					outBattlePopupData6 = outBattlePopupData5;
					reference4 = ref reference3;
					scene4 = scene3;
					eventSystem4 = eventSystem3;
					num = 5;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<ClickCallback>d__26))]
		private unsafe ETTask ClickCallback(MessageBoxStyle style, Func<ETTask> closeAction)
		{
			<ClickCallback>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.style = style;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
