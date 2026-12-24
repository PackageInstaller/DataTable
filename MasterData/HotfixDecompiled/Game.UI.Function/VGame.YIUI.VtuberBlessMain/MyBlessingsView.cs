namespace VGame.YIUI.VtuberBlessMain
{
	public sealed class MyBlessingsView : MyBlessingsViewBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass48_0
		{
			public MyBlessingsView <>4__this;

			public string text;

			internal ETTask <ShowSendConsumePopup>b__0(MessageBoxStyle style, Func<ETTask> close)
			{
				return ((MyBlessingsView)(<>4__this)).OnSendConsumePopup((MessageBoxStyle)((int)style), (Func<ETTask>)(close), (string)(text));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CheckBlessTextAsync>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MyBlessingsView <>4__this;

			private string <text>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyBlessingsView myBlessingsView = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0293;
					}
					int num2 = 2;
					int num5 = default;
					ActivityCenterComponent activityCenterComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (!((MyBlessingsView)(myBlessingsView)).CheckEnoughSendItem())
							{
								goto end_IL_0037;
							}
							num2 = 5;
							continue;
						case 5:
							num5 = FestivalBlessContentHelper.GetBlessActId();
							if (num5 <= 0)
							{
								goto end_IL_0037;
							}
							num2 = 6;
							continue;
						default:
							if (myBlessingsView.checkingBlessText)
							{
								goto end_IL_0037;
							}
							num2 = 8;
							continue;
						case 9:
						{
							string text2 = Lang.GetText((1500100), (((byte)(0))) != 0);
							int num6 = ExprUtility.Multiply((-1691519837), (0));
							int num7 = 0;
							TraceRt.ViewEnter((ExprUtility.Add((-1057613740), (1413349511))));
							UIHelper.ShowTips((string)(text2), (TipsMode)(num6), (num7));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 7:
							<text>5__2 = ((TMP_InputField)(((MyBlessingsViewBase)(myBlessingsView)).u_ComInputFieldTMP_InputField)).text;
							num2 = ((!string.IsNullOrEmpty(<text>5__2)) ? 4 : 9);
							continue;
						case 0:
							myBlessingsView.checkingBlessText = (byte)(1) != 0;
							break;
						case 6:
							activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
							if (activityCenterComponent == null)
							{
								goto end_IL_0037;
							}
							num2 = 0;
							continue;
						case 1:
							num2 = ((myBlessingsView.selectedCharacterIp == cfg.ip_character.IPCharacterEnum.None) ? 3 : 7);
							continue;
						case 3:
						{
							string text = Lang.GetText((1500099), (((byte)(0))) != 0);
							int num3 = 0;
							int num4 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((185557973));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 8:
							if (!((MyBlessingsView)(myBlessingsView)).CheckPersonSendLimit())
							{
								goto end_IL_0037;
							}
							num2 = 1;
							continue;
						}
						goto IL_0293;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_0293:
					ZoneAct3BlessSendResp zoneAct3BlessSendResp;
					try
					{
						num2 = ((num != 0) ? 1 : 3);
						ETTask<ZoneAct3BlessSendResp> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask<ZoneAct3BlessSendResp>)(((ActivityCenterComponent)(activityCenterComponent)).RequestBlessSend((num5), ((int)myBlessingsView.selectedCharacterIp), (string)(<text>5__2), (((byte)(1))) != 0))).GetAwaiter();
								if (!((ETTask<ZoneAct3BlessSendResp>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_037f;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								eTTask = (ETTask<ZoneAct3BlessSendResp>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_037f;
							case 0:
								{
									zoneAct3BlessSendResp = ((ETTask<ZoneAct3BlessSendResp>)(eTTask)).GetResult();
									break;
								}
								IL_037f:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_03d8;
								}
								break;
							case 0:
								myBlessingsView.checkingBlessText = (byte)(0) != 0;
								break;
							}
							break;
							IL_03d8:
							num2 = 0;
						}
					}
					if (zoneAct3BlessSendResp != null)
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 0:
								if (((RetInfo)(((ZoneAct3BlessSendResp)(zoneAct3BlessSendResp)).RetInfo)).RetCode != 0)
								{
									break;
								}
								num2 = 1;
								continue;
							default:
								if (((ZoneAct3BlessSendResp)(zoneAct3BlessSendResp)).RetInfo == null)
								{
									break;
								}
								num2 = 0;
								continue;
							case 1:
								((MyBlessingsView)(myBlessingsView)).ShowSendConsumePopup((string)(<text>5__2));
								break;
							}
							break;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<text>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<text>5__2 = null;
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

			public MyBlessingsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyBlessingsView myBlessingsView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							((ETTask)(eTTask)).GetResult();
							num2 = ((!((UIBase)(myBlessingsView)).ActiveSelf) ? 4 : 0);
							continue;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0138;
						default:
							((MyBlessingsView)(myBlessingsView)).RefreshRoleHead();
							((MyBlessingsView)(myBlessingsView)).RefreshSendCost();
							((MyBlessingsView)(myBlessingsView)).RefreshSendBtnInteractable();
							((MyBlessingsView)(myBlessingsView)).HideBlessContent();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0138;
						case 4:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((MyBlessingsView)(myBlessingsView)).ShowBlessContent();
								((MyBlessingsView)(myBlessingsView)).RefreshMyBlessBarrage();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0138:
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
		private struct <OnSendConsumePopup>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> close;

			public MessageBoxStyle style;

			public MyBlessingsView <>4__this;

			public string text;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyBlessingsView myBlessingsView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0181;
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (style != (MessageBoxStyle)(1))
							{
								break;
							}
							num2 = 0;
							continue;
						case 5:
							eTTask = ((ETTask)(close())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0199;
						default:
							num2 = ((num != (1)) ? 5 : 1);
							continue;
						case 0:
							eTTask = ((ETTask)(((MyBlessingsView)(myBlessingsView)).SendBlessAsync((string)(text)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0181;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0199;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0181:
							num2 = 2;
							continue;
							IL_0199:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SendBlessAsync>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MyBlessingsView <>4__this;

			public string text;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyBlessingsView myBlessingsView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 8);
					ZoneAct3BlessSendResp zoneAct3BlessSendResp = default;
					ETTask<ZoneAct3BlessSendResp> eTTask = default;
					ActivityCenterComponent activityCenterComponent = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (((RetInfo)(((ZoneAct3BlessSendResp)(zoneAct3BlessSendResp)).RetInfo)).RetCode != 0)
							{
								break;
							}
							num2 = 5;
							continue;
						case 4:
							eTTask = ((ETTask<ZoneAct3BlessSendResp>)(((ActivityCenterComponent)(activityCenterComponent)).RequestBlessSend((num3), ((int)myBlessingsView.selectedCharacterIp), (string)(text), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<ZoneAct3BlessSendResp>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0124;
						default:
							num3 = FestivalBlessContentHelper.GetBlessActId();
							if (num3 > 0)
							{
								num2 = 6;
								continue;
							}
							break;
						case 6:
							activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
							if (activityCenterComponent != null)
							{
								num2 = 4;
								continue;
							}
							break;
						case 8:
							eTTask = (ETTask<ZoneAct3BlessSendResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0124;
						case 2:
							if (((ZoneAct3BlessSendResp)(zoneAct3BlessSendResp)).RetInfo == null)
							{
								break;
							}
							num2 = 1;
							continue;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							zoneAct3BlessSendResp = ((ETTask<ZoneAct3BlessSendResp>)(eTTask)).GetResult();
							if (zoneAct3BlessSendResp == null)
							{
								break;
							}
							num2 = 2;
							continue;
						case 5:
							{
								FestivalBlessContentHelper.AppendMyBlessSendItem((ZoneActVtuberBlessSendItem)(((ZoneAct3BlessSendResp)(zoneAct3BlessSendResp)).Item));
								((MyBlessingsView)(myBlessingsView)).AppendSentBlessing((ZoneActVtuberBlessSendItem)(((ZoneAct3BlessSendResp)(zoneAct3BlessSendResp)).Item));
								((TMP_InputField)(((MyBlessingsViewBase)(myBlessingsView)).u_ComInputFieldTMP_InputField)).text = (string)(string.Empty);
								((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((default));
								break;
							}
							IL_0124:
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

		private const int PersonSendLimitTextId = 1500213;

		private const float BlessBulletInterval = 300f;

		private cfg.ip_character.IPCharacterEnum selectedCharacterIp;

		private readonly List<ZoneActVtuberBlessSendItem> myBlessBarrageList = new List<ZoneActVtuberBlessSendItem>();

		private readonly List<string> blessDanmakuTexts = new List<string>();

		private readonly List<object> blessDanmakuData = new List<object>();

		private bool checkingBlessText;

		private bool showingScrollingBlessings;

		private int maxTextByteLen;

		private UIAlphaController m_toWhoAlphaController;

		private bool m_toWhoAlphaControllerQueried;

		protected override void Initialize()
		{
			int num = 2;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((UIAnimationAdapter)(uIAnimationAdapter)).SampleInitHide();
					return;
				}
				((Popup_Festival_SwitchList)(((MyBlessingsViewBase)(this)).u_UIPopup_Festival_SwitchList)).SetCloseSwitchPopup((System.Action)(new System.Action(CloseSwitchPopup)));
				((Item_EmptyState)(((MyBlessingsViewBase)(this)).u_UIItem_EmptyState)).SetEmptyText((string)(Lang.GetText((1500044), (((byte)(0))) != 0)));
				((TMP_Text)(((MyBlessingsViewBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)(Lang.GetText((1500045), (((byte)(0))) != 0));
				((MyBlessingsView)(this)).InitBlessItemIcon();
				((MyBlessingsView)(this)).ApplyMaxTextLen();
				((UnityEvent<string>)(((TMP_InputField)(((MyBlessingsViewBase)(this)).u_ComInputFieldTMP_InputField)).onValueChanged)).AddListener((UnityAction<string>)(new UnityAction<string>(OnInputValueChanged)));
				((MyBlessingsView)(this)).RefreshWordCount((string)(((TMP_InputField)(((MyBlessingsViewBase)(this)).u_ComInputFieldTMP_InputField)).text));
				((MyBlessingsViewBase)(this)).u_ComDanmakuPanelDanmakuPanel.CreateItemFunc = CreateBlessDanmakuItem;
				((MyBlessingsViewBase)(this)).u_ComDanmakuPanelDanmakuPanel.BindItemAction = BindBlessDanmakuItem;
				((MyBlessingsViewBase)(this)).u_ComDanmakuPanelDanmakuPanel.ReleaseItemAction = ReleaseBlessDanmakuItem;
				((MyBlessingsViewBase)(this)).u_ComDanmakuPanelDanmakuPanel.CanAddAfterItemFunc = CanAddAfterBlessDanmakuItem;
				((MyBlessingsViewBase)(this)).u_ComDanmakuPanelDanmakuPanel.BindDataAction = BindBlessDanmakuData;
				UIAnimationAdapter uIAnimationAdapter2 = base.uIAnimationAdapter;
				if ((object)uIAnimationAdapter2 == null)
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 1;
				}
				else
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 0;
				}
			}
		}

		protected override void OnDestroy()
		{
			((UnityEvent<string>)(((TMP_InputField)(((MyBlessingsViewBase)(this)).u_ComInputFieldTMP_InputField)).onValueChanged)).RemoveListener((UnityAction<string>)(new UnityAction<string>(OnInputValueChanged)));
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UI_VtuberBlessConfirmSwitchRole>)(new Action<Evt_UI_VtuberBlessConfirmSwitchRole>(OnConfirmSwitchRole)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UI_VtuberBlessRefreshResource>)(new Action<Evt_UI_VtuberBlessRefreshResource>(OnRefreshResource)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void CloseSwitchPopup()
		{
			((GameObject)(((UnityEngine.Component)(((MyBlessingsViewBase)(this)).u_ComNode_SwitchPopupRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_UI_VtuberBlessConfirmSwitchRole>)(new Action<Evt_UI_VtuberBlessConfirmSwitchRole>(OnConfirmSwitchRole)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_UI_VtuberBlessRefreshResource>)(new Action<Evt_UI_VtuberBlessRefreshResource>(OnRefreshResource)));
			((MyBlessingsView)(this)).HideBlessContent();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void HideBlessContent()
		{
			((MyBlessingsView)(this)).HideStaticBlessings();
			((GameObject)(((UnityEngine.Component)(((MyBlessingsViewBase)(this)).u_ComDanmakuPanelDanmakuPanel.u_ComTopRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(((MyBlessingsViewBase)(this)).u_ComEmptyRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		private void ShowBlessContent()
		{
			((GameObject)(((UnityEngine.Component)(((MyBlessingsViewBase)(this)).u_ComDanmakuPanelDanmakuPanel.u_ComTopRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
		}

		private void RefreshMyBlessBarrage()
		{
			FestivalBlessContentHelper.GetMyBlessBarrageList((List<ZoneActVtuberBlessSendItem>)(myBlessBarrageList));
			((MyBlessingsView)(this)).RefreshWatermark();
			((MyBlessingsView)(this)).PlayBlessDanmaku();
		}

		private void PlayBlessDanmaku()
		{
			int num = 7;
			int num2 = default;
			ZoneActVtuberBlessSendItem zoneActVtuberBlessSendItem = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.LogInfo((string)("[VtuberBless] MyBless index={0} item=null"), (num2));
					goto IL_015c;
				case 5:
					num2 += 1;
					goto IL_00eb;
				case 0:
					showingScrollingBlessings = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((MyBlessingsView)(this)).ShowStaticBlessings();
					blessDanmakuTexts.Clear();
					blessDanmakuData.Clear();
					((DanmakuPanel)(((MyBlessingsViewBase)(this)).u_ComDanmakuPanelDanmakuPanel)).SetLoopTexts((List<string>)(blessDanmakuTexts), (List<object>)(blessDanmakuData));
					return;
				case 3:
					if (!string.IsNullOrEmpty(((ZoneActVtuberBlessSendItem)(zoneActVtuberBlessSendItem)).Text))
					{
						num = 8;
						break;
					}
					goto IL_015c;
				case 9:
					zoneActVtuberBlessSendItem = myBlessBarrageList[num2];
					num = ((zoneActVtuberBlessSendItem != null) ? 3 : 2);
					break;
				case 4:
					num = ((blessDanmakuTexts.Count <= ((MyBlessingsViewBase)(this)).Item_Festival_BlessingFlowList.Count) ? 0 : 6);
					break;
				default:
					blessDanmakuTexts.Clear();
					blessDanmakuData.Clear();
					num2 = 0;
					goto IL_00eb;
				case 8:
					blessDanmakuTexts.Add(((ZoneActVtuberBlessSendItem)(zoneActVtuberBlessSendItem)).Text);
					blessDanmakuData.Add(zoneActVtuberBlessSendItem);
					goto IL_015c;
				case 1:
					num = ((num2 >= myBlessBarrageList.Count) ? 4 : 9);
					break;
				case 6:
					{
						showingScrollingBlessings = (byte)(1) != 0;
						((MyBlessingsView)(this)).HideStaticBlessings();
						((DanmakuPanel)(((MyBlessingsViewBase)(this)).u_ComDanmakuPanelDanmakuPanel)).SetLoopTexts((List<string>)(blessDanmakuTexts), (List<object>)(blessDanmakuData));
						return;
					}
					IL_015c:
					num = 5;
					break;
					IL_00eb:
					num = 1;
					break;
				}
			}
		}

		private void AppendSentBlessing(ZoneActVtuberBlessSendItem item)
		{
						goto __obf_state_156_default;
			__obf_state_156_2:
				((MyBlessingsView)(this)).RefreshMyBlessBarrage();
				return;
			__obf_state_156_0:
				if (!string.IsNullOrEmpty(((ZoneActVtuberBlessSendItem)(item)).Text))
				{
					goto __obf_state_156_1;
				}
				goto IL_005d;
			__obf_state_156_default:
				if (showingScrollingBlessings && item != null)
				{
					goto __obf_state_156_0;
				}
				goto IL_005d;
			__obf_state_156_1:
				{
					myBlessBarrageList.Add(item);
					((MyBlessingsView)(this)).RefreshWatermark();
					((DanmakuPanel)(((MyBlessingsViewBase)(this)).u_ComDanmakuPanelDanmakuPanel)).AppendText((string)(((ZoneActVtuberBlessSendItem)(item)).Text), (item));
					return;
				}
			IL_005d:
				goto __obf_state_156_2;


		}

		private void ShowStaticBlessings()
		{
			int num2 = default;
			Item_Festival_BlessingFlow item_Festival_BlessingFlow = default;
						goto __obf_state_157_default;
			__obf_state_157_1:
				{
					ZoneActVtuberBlessSendItem zoneActVtuberBlessSendItem = (ZoneActVtuberBlessSendItem)blessDanmakuData[num2];
					((Item_Festival_BlessingFlow)(item_Festival_BlessingFlow)).SetBlessData((ZoneActVtuberBlessSendItem)(zoneActVtuberBlessSendItem));
					goto IL_005d;
				}
			__obf_state_157_4:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0086;
			__obf_state_157_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0086;
			__obf_state_157_2:
				if (num2 >= ((MyBlessingsViewBase)(this)).Item_Festival_BlessingFlowList.Count)
				{
					return;
				}
				goto __obf_state_157_3;
			__obf_state_157_3:
				{
					item_Festival_BlessingFlow = ((MyBlessingsViewBase)(this)).Item_Festival_BlessingFlowList[num2];
					bool flag = num2 < blessDanmakuData.Count;
					((GameObject)(item_Festival_BlessingFlow.OwnerGameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						goto __obf_state_157_1;
					}
					goto IL_005d;
				}
			IL_005d:
				goto __obf_state_157_4;
			IL_0086:
				goto __obf_state_157_2;


		}

		private void HideStaticBlessings()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= ((MyBlessingsViewBase)(this)).Item_Festival_BlessingFlowList.Count)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((GameObject)(((MyBlessingsViewBase)(this)).Item_Festival_BlessingFlowList[num2].OwnerGameObject)).SetActive((((byte)(0))) != 0);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				num = 1;
			}
		}

		private GameObject CreateBlessDanmakuItem()
		{
			return YIUIFactory.Instantiate<Item_Festival_BlessingFlow>((RectTransform)(((MyBlessingsViewBase)(this)).u_ComDanmakuPanelDanmakuPanel.u_ComTopRectTransform)).OwnerGameObject;
		}

		private void BindBlessDanmakuData(IDanmakuItem item, object data)
		{
			int num = 1;
			IBlessDanmakuItem blessDanmakuItem = default;
			ZoneActVtuberBlessSendItem zoneActVtuberBlessSendItem = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((IBlessDanmakuItem)(blessDanmakuItem)).SetBlessData((ZoneActVtuberBlessSendItem)(zoneActVtuberBlessSendItem));
					return;
				}
				blessDanmakuItem = item as IBlessDanmakuItem;
				zoneActVtuberBlessSendItem = data as ZoneActVtuberBlessSendItem;
				if (blessDanmakuItem != null && zoneActVtuberBlessSendItem != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void BindBlessDanmakuItem(GameObject go)
		{
			int num = 0;
			RectTransform rectTransform = default;
			RectTransform u_ComTopRectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Transform)(rectTransform)).SetParent((Transform)(u_ComTopRectTransform), (((byte)(0))) != 0);
					return;
				}
				((GameObject)(go)).SetActive((((byte)(1))) != 0);
				rectTransform = ((GameObject)(go)).GetComponent<RectTransform>();
				u_ComTopRectTransform = ((MyBlessingsViewBase)(this)).u_ComDanmakuPanelDanmakuPanel.u_ComTopRectTransform;
				if ((UnityEngine.Object)(((Transform)(rectTransform)).parent) != (UnityEngine.Object)(u_ComTopRectTransform))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void ReleaseBlessDanmakuItem(GameObject go)
		{
			((GameObject)(go)).SetActive((((byte)(0))) != 0);
		}

		private unsafe bool CanAddAfterBlessDanmakuItem(IDanmakuItem item)
		{
			int num = 1;
			Item_Festival_BlessingFlow item_Festival_BlessingFlow = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((!(((RectTransform)(((IDanmakuItem)(item)).MoveRect)).anchoredPosition.x + -946001045 <= 1913848805)) ? 1 : 0) == 0;
				default:
					item_Festival_BlessingFlow = item as Item_Festival_BlessingFlow;
					num = ((item_Festival_BlessingFlow == null) ? 0 : 2);
					break;
				case 2:
				{
					RectTransform u_ComTopRectTransform = ((MyBlessingsViewBase)(this)).u_ComDanmakuPanelDanmakuPanel.u_ComTopRectTransform;
					RectTransform rectTransform = ((Item_Festival_BlessingFlowBase)(item_Festival_BlessingFlow)).u_ComNodeRectTransform;
					Rect rect = ((RectTransform)(rectTransform)).rect;
					Vector3 vector = ((Transform)(rectTransform)).TransformPoint((new Vector3(((Rect*)((nint)(&rect)))->xMax, 1913848805, 1913848805)));
					float x = ((Transform)(u_ComTopRectTransform)).InverseTransformPoint((vector)).x;
					TextMeshProUGUI textMeshProUGUI = ((Item_Festival_BlessingFlowBase)(item_Festival_BlessingFlow)).u_ComTxt_ToWhoTextMeshProUGUI;
					RectTransform rectTransform2 = ((TMP_Text)(textMeshProUGUI)).rectTransform;
					string text = ((TMP_Text)(textMeshProUGUI)).text;
					float num2 = 1745069271;
					rect = ((RectTransform)(rectTransform2)).rect;
					float x2 = ((TMP_Text)(textMeshProUGUI)).GetPreferredValues((string)(text), (num2), (((Rect*)((nint)(&rect)))->height)).x;
					rect = ((RectTransform)(rectTransform2)).rect;
					Vector3 vector2 = ((Transform)(rectTransform2)).TransformPoint((new Vector3(((Rect*)((nint)(&rect)))->xMin + x2, 1913848805, 1913848805)));
					float x3 = ((Transform)(u_ComTopRectTransform)).InverseTransformPoint((vector2)).x;
					float num3 = Mathf.Max((x), (x3)) + -946001045;
					rect = ((RectTransform)(u_ComTopRectTransform)).rect;
					return ((!(num3 <= ((Rect*)((nint)(&rect)))->xMax)) ? 1 : 0) == 0;
				}
				}
			}
		}

		private void RefreshWatermark()
		{
			((GameObject)(((UnityEngine.Component)(((MyBlessingsViewBase)(this)).u_ComEmptyRectTransform)).gameObject)).SetActive((((((myBlessBarrageList.Count > 0) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void InitBlessItemIcon()
		{
			int num = 1;
			CItemConf cItemConf = default;
			while (true)
			{
				switch (num)
				{
				default:
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((FestivalBlessContentHelper.GetBlessItemId()));
					if (cItemConf == null)
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((Image)(((MyBlessingsViewBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CItemConf)(cItemConf)).ItemIconName), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((ETTask)(((Image)(((MyBlessingsViewBase)(this)).u_ComImg_IconShadowImage)).SetImageSpriteByIconStr((string)(((CItemConf)(cItemConf)).ItemIconName), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		private void RefreshSendCost()
		{
			((TMP_Text)(((MyBlessingsViewBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)("x" + FestivalBlessContentHelper.GetSendBlessCost());
		}

		private void RefreshSendBtnInteractable()
		{
			int num = 3;
			Image image3 = default;
			Image image = default;
			Color color = default;
			while (true)
			{
				Image image2;
				Color color2;
				switch (num)
				{
				case 0:
					image2 = image3;
					color2 = Color.gray;
					goto IL_007b;
				case 1:
					image2 = image3;
					color2 = Color.white;
					goto IL_007b;
				case 2:
					{
						((Graphic)(image)).color = (color);
						return;
					}
					IL_007b:
					color = color2;
					image = image2;
					num = 2;
					continue;
				}
				bool flag = (((MyBlessingsView)(this)).HasEnoughSendItem() ? 1 : 0) == 0;
				Image image4 = ((MyBlessingsViewBase)(this)).u_ComBtn_SendImage;
				if (!flag)
				{
					image3 = image4;
					num = 1;
				}
				else
				{
					image3 = image4;
					num = 0;
				}
			}
		}

		private bool HasEnoughSendItem()
		{
			long num2 = default;
			BackpackComponent backpackComponent = default;
						goto __obf_state_158_default;
			__obf_state_158_2:
				num2 = ((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((FestivalBlessContentHelper.GetBlessItemId()));
				goto IL_005c;
			__obf_state_158_default:
				num2 = 0;
				backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
				if (backpackComponent != null)
				{
					goto __obf_state_158_2;
				}
				goto IL_005c;
			__obf_state_158_1:
				{
					return ((num2 < FestivalBlessContentHelper.GetSendBlessCost()) ? 1 : 0) == 0;
				}
			IL_005c:
				goto __obf_state_158_1;


		}

		private bool CheckEnoughSendItem()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = (((MyBlessingsView)(this)).HasEnoughSendItem() ? 2 : 1);
					break;
				case 2:
					return (byte)(1) != 0;
				case 1:
				{
					string text = Lang.GetText((1500098), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((189834520));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return (byte)(0) != 0;
				}
				}
			}
		}

		private bool CheckPersonSendLimit()
		{
			int num = 3;
			ActivityCenterComponent activityCenterComponent = default;
			ActivityData activityData = default;
			int num4 = default;
			ZoneAct3Detail zoneAct3Detail = default;
			while (true)
			{
				switch (num)
				{
				default:
					activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					num = ((activityCenterComponent == null) ? 5 : 4);
					break;
				case 4:
					activityData = ((ActivityCenterComponent)(activityCenterComponent)).GetActivity((activityCenterComponent.SelectedActId));
					if (activityData != null)
					{
						num = 1;
						break;
					}
					goto IL_019d;
				case 2:
					num4 = ((RepeatedField<ZoneActVtuberBlessSendItem>)(((ZoneActVtuberBlessSendInfo)(((ZoneAct3Detail)(zoneAct3Detail)).SendInfo)).ItemList)).Count;
					goto IL_0131;
				case 12:
					return (byte)(1) != 0;
				case 10:
					if (((ZoneActClientDetailInfo)(activityData.Detail)).Act3Detail == null)
					{
						goto IL_019d;
					}
					num = 9;
					break;
				case 9:
					zoneAct3Detail = ((ZoneActClientDetailInfo)(activityData.Detail)).Act3Detail;
					num = ((((ZoneAct3Detail)(zoneAct3Detail)).MaxPersonSendNum > ExprUtility.Multiply((-1691519837), (0))) ? 8 : 0);
					break;
				case 5:
					return (byte)(1) != 0;
				case 11:
					return (byte)(1) != 0;
				case 1:
					if (activityData.Detail != null)
					{
						num = 10;
						break;
					}
					goto IL_019d;
				case 8:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneAct3Detail)(zoneAct3Detail)).SendInfo != null)
					{
						num = 2;
						break;
					}
					goto IL_0131;
				case 7:
					num = ((num4 >= ((ZoneAct3Detail)(zoneAct3Detail)).MaxPersonSendNum) ? 6 : 12);
					break;
				case 0:
					return (byte)(1) != 0;
				case 6:
					{
						string text = Lang.GetText((ExprUtility.Xor((-478510658), (-479435381))), (((byte)(0))) != 0);
						int num2 = ExprUtility.Multiply((-1691519837), (0));
						int num3 = 0;
						TraceRt.ViewEnter((487688074));
						UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
						TraceRt.ViewExit();
						return (byte)(0) != 0;
					}
					IL_019d:
					num = 11;
					break;
					IL_0131:
					num = 7;
					break;
				}
			}
		}

		private void OnRefreshResource(Evt_UI_VtuberBlessRefreshResource evt)
		{
			((MyBlessingsView)(this)).RefreshSendBtnInteractable();
		}

		private void OnConfirmSwitchRole(Evt_UI_VtuberBlessConfirmSwitchRole evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					selectedCharacterIp = evt.CharacterIp;
					((MyBlessingsView)(this)).RefreshRoleHead();
					return;
				}
				if (selectedCharacterIp != evt.CharacterIp)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void RefreshRoleHead()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = (uint)selectedCharacterIp > (uint)(0);
					((GameObject)(((UnityEngine.Component)(((MyBlessingsViewBase)(this)).u_ComNoHeadRectTransform)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((MyBlessingsViewBase)(this)).u_ComHeadRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					num = ((!flag) ? 1 : 0);
					break;
				}
				case 1:
					((TMP_Text)(((MyBlessingsViewBase)(this)).u_ComTxt_ToWhoTextMeshProUGUI)).text = (string)(Lang.GetText((ExprUtility.Multiply((-985779103), (-1138119090))), (((byte)(0))) != 0));
					goto IL_001e;
				case 0:
				{
					string text = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetCharacterName(((int)selectedCharacterIp));
					((TMP_Text)(((MyBlessingsViewBase)(this)).u_ComTxt_ToWhoTextMeshProUGUI)).text = (string)("TO" + text + ":");
					((Image)(((MyBlessingsViewBase)(this)).u_ComImg_RoleImage)).sprite = (Sprite)(FestivalBlessContentHelper.GetPortraitSprite((cfg.ip_character.IPCharacterEnum)((int)selectedCharacterIp), (EVtuberBlessPortraitState)(ExprUtility.Xor((-2097817526), (-2097817525)))));
					goto IL_001e;
				}
				case 3:
					{
						((MyBlessingsView)(this)).RefreshToWhoAlpha();
						return;
					}
					IL_001e:
					num = 3;
					break;
				}
			}
		}

		private void RefreshToWhoAlpha()
		{
			int num = 1;
			TextMeshProUGUI textMeshProUGUI = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!((GameObject)(((UnityEngine.Component)(textMeshProUGUI)).gameObject)).activeInHierarchy)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((TMP_Text)(textMeshProUGUI)).ForceMeshUpdate((((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((MyBlessingsView)(this)).RebuildToWhoAlphaController((TMP_Text)(textMeshProUGUI));
					return;
				}
				textMeshProUGUI = ((MyBlessingsViewBase)(this)).u_ComTxt_ToWhoTextMeshProUGUI;
				if ((UnityEngine.Object)(textMeshProUGUI) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 2;
			}
		}

		private void RebuildToWhoAlphaController(TMP_Text tmp)
		{
			int num = 0;
			UIAlphaController uIAlphaController = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				default:
					if (!m_toWhoAlphaControllerQueried)
					{
						num = 3;
						break;
					}
					goto IL_003a;
				case 2:
				{
					UIAlphaController toWhoAlphaController = m_toWhoAlphaController;
					if ((object)toWhoAlphaController == null)
					{
						uIAlphaController = toWhoAlphaController;
						num = 1;
					}
					else
					{
						uIAlphaController = toWhoAlphaController;
						num = 4;
					}
					break;
				}
				case 3:
					m_toWhoAlphaControllerQueried = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					m_toWhoAlphaController = ((UnityEngine.Component)(tmp)).GetComponentInParent<UIAlphaController>((((byte)(1))) != 0);
					goto IL_003a;
				case 4:
					{
						((UIAlphaController)(uIAlphaController)).RebuildCache();
						return;
					}
					IL_003a:
					num = 2;
					break;
				}
			}
		}

		private void ApplyMaxTextLen()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					maxTextByteLen = 0;
					return;
				default:
					num2 = FestivalBlessContentHelper.GetMaxBlessTextLen();
					num = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 2 : 0);
					break;
				case 2:
					maxTextByteLen = num2;
					((TMP_InputField)(((MyBlessingsViewBase)(this)).u_ComInputFieldTMP_InputField)).characterLimit = (0);
					return;
				}
			}
		}

		private void OnInputValueChanged(string value)
		{
			string text = default;
						goto __obf_state_159_default;
			__obf_state_159_2:
				text = MyBlessingsView.LimitByUtf8Byte((string)(value), (maxTextByteLen));
				if (text != value)
				{
					goto __obf_state_159_3;
				}
				value = text;
				goto IL_0053;
			__obf_state_159_default:
				if (maxTextByteLen > 0)
				{
					goto __obf_state_159_2;
				}
				goto IL_0053;
			__obf_state_159_3:
				((TMP_InputField)(((MyBlessingsViewBase)(this)).u_ComInputFieldTMP_InputField)).text = (string)(text);
				return;
			__obf_state_159_0:
				{
					((MyBlessingsView)(this)).RefreshWordCount((string)(value));
					return;
				}
			IL_0053:
				goto __obf_state_159_0;


		}

		private void RefreshWordCount(string value)
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = value.Length;
					goto IL_00a7;
				default:
					num2 = 0;
					num3 = ((TMP_InputField)(((MyBlessingsViewBase)(this)).u_ComInputFieldTMP_InputField)).characterLimit;
					num = ((maxTextByteLen > 0) ? 0 : 1);
					break;
				case 0:
					num3 = maxTextByteLen;
					if (!string.IsNullOrEmpty(value))
					{
						num = 2;
						break;
					}
					goto IL_00a7;
				case 1:
					if (!string.IsNullOrEmpty(value))
					{
						num = 5;
						break;
					}
					goto IL_00a7;
				case 2:
					num2 = Encoding.UTF8.GetByteCount(value);
					goto IL_00a7;
				case 4:
					{
						((TMP_Text)(((MyBlessingsViewBase)(this)).u_ComWordCountTxtTextMeshProUGUI)).text = (string)(num2 + "/" + num3);
						return;
					}
					IL_00a7:
					num = 4;
					break;
				}
			}
		}

		private static string LimitByUtf8Byte(string value, int maxByteLen)
		{
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int byteCount = default;
						goto __obf_state_160_default;
			__obf_state_160_7:
				if (Encoding.UTF8.GetByteCount(value) <= maxByteLen)
				{
					return value;
				}
				goto __obf_state_160_5;
			__obf_state_160_3:
				if (num2 + ExprUtility.Xor((-2097817526), (-2097817525)) < value.Length)
				{
					num3 = 2;
				}
				goto IL_008f;
			__obf_state_160_0:
				if (num2 < value.Length)
				{
					goto __obf_state_160_6;
				}
				goto IL_011d;
			__obf_state_160_8:
				num4 += byteCount;
				num2 += num3;
				goto IL_00a5;
			__obf_state_160_6:
				num3 = 1;
				if (char.IsHighSurrogate(value[num2]))
				{
					goto __obf_state_160_3;
				}
				goto IL_008f;
			__obf_state_160_5:
				num4 = ExprUtility.Multiply((-1691519837), (0));
				num2 = 0;
				goto IL_00a5;
			__obf_state_160_default:
				if (string.IsNullOrEmpty(value))
				{
					return string.Empty;
				}
				goto __obf_state_160_7;
			__obf_state_160_4:
				byteCount = Encoding.UTF8.GetByteCount(value, num2, num3);
				if (ExprUtility.Add((num4), (byteCount)) <= maxByteLen)
				{
					goto __obf_state_160_8;
				}
				goto IL_011d;
			__obf_state_160_1:
				{
					return value.Substring(0, num2);
				}
			IL_011d:
				goto __obf_state_160_1;
			IL_008f:
				goto __obf_state_160_4;
			IL_00a5:
				goto __obf_state_160_0;


		}

		protected override void OnEventClickSwitchRoleBtnAction()
		{
			((MyBlessingsView)(this)).OpenSelectRole();
		}

		protected override void OnEventClickSendBtnAction()
		{
			((ETTask)(((MyBlessingsView)(this)).CheckBlessTextAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<CheckBlessTextAsync>d__47))]
		private unsafe ETTask CheckBlessTextAsync()
		{
			<CheckBlessTextAsync>d__47 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ShowSendConsumePopup(string text)
		{
			string text3 = default;
			CItemConf cItemConf = default;
			<>c__DisplayClass48_0 obj = default;
			string text4 = default;
						goto __obf_state_161_default;
			__obf_state_161_1:
				text3 = ((CItemConf)(cItemConf)).Name;
				goto IL_001c;
			__obf_state_161_default:
				obj = new <>c__DisplayClass48_0();
				obj.<>4__this = this;
				obj.text = text;
				text4 = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetCharacterName(((int)selectedCharacterIp));
				text3 = string.Empty;
				cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((FestivalBlessContentHelper.GetBlessItemId()));
				if (cItemConf != null)
				{
					goto __obf_state_161_1;
				}
				goto IL_001c;
			__obf_state_161_2:
				{
					int num2 = FestivalBlessContentHelper.GetSendBlessCost();
					string text2 = ZString.Format((string)(Lang.GetText((1500049), (((byte)(0))) != 0)), (string)(text3), (string)(text4));
					string text5 = ZString.Format((string)(Lang.GetText((1500048), (((byte)(0))) != 0)), (num2), (string)(text3));
					string contentText = text2 + text5;
					PopupData popupData = new PopupData
					{
						Title = "提示",
						ContentText = contentText,
						Style = (MessageBoxStyle)3,
						OkLabel = "确认",
						CancelLabel = "取消",
						PopupState = (CommonPopupState)ExprUtility.Xor((-2097817526), (-2097817525)),
						Callback = obj.<ShowSendConsumePopup>b__0
					};
					TraceRt.ViewEnter((177191378));
					UIHelper.ShowPopup((PopupData)(popupData));
					TraceRt.ViewExit();
					return;
				}
			IL_001c:
				goto __obf_state_161_2;


		}

		[AsyncStateMachine(typeof(<OnSendConsumePopup>d__49))]
		private unsafe ETTask OnSendConsumePopup(MessageBoxStyle style, Func<ETTask> close, string text)
		{
			<OnSendConsumePopup>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.style = style;
			obj.close = close;
			obj.text = text;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SendBlessAsync>d__50))]
		private unsafe ETTask SendBlessAsync(string text)
		{
			<SendBlessAsync>d__50 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.text = text;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OpenSelectRole()
		{
			((GameObject)(((UnityEngine.Component)(((MyBlessingsViewBase)(this)).u_ComNode_SwitchPopupRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
		}

		protected override void OnEventClickSelectRoleBtnAction()
		{
			((MyBlessingsView)(this)).OpenSelectRole();
		}
	}
}
