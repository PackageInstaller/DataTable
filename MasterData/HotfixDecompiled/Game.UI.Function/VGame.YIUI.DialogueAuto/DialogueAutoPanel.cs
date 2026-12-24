namespace VGame.YIUI.DialogueAuto
{
	[PanelEvent]
	public sealed class DialogueAutoPanel : DialogueAutoPanelBase, IYIUIOpen<DialogueText, int, bool>, IYIUIOpen
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass12_0
		{
			public IntPrefs skipReminderAgain;

			public bool isReminderAgain;

			internal unsafe void <OnEventBtnSkipAction>b__1(CommonPopupCallbackData data)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 3:
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
						return;
					default:
						if (data.style == (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref skipReminderAgain)))->Value = (1);
						break;
					case 2:
						if (isReminderAgain)
						{
							num = 1;
							continue;
						}
						break;
					}
					num = 3;
				}
			}

			internal void <OnEventBtnSkipAction>b__2(bool toggle)
			{
				isReminderAgain = toggle;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass12_1
		{
			public Node currentNode;

			internal void <OnEventBtnSkipAction>b__0(CommonPopupCallbackData data)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (data.style == (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							break;
						}
						return;
					case 0:
						Log.LogInfo((string)("[DialogueAutoPanel] 用户确认跳过重要剧情，开始保存手机消息"));
						PhoneSkipHelper.SaveSkipPhoneMessages((Node)(currentNode));
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<PhonePanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
						Log.LogInfo((string)("[DialogueAutoPanel] 跳过流程完成"));
						return;
					}
					num = 0;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <CloseDialoguePanelCoroutine>d__10 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public DialogueAutoPanel <>4__this;

			private int <i>5__2;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <CloseDialoguePanelCoroutine>d__10(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 1;
				int num2 = default;
				DialogueAutoPanel dialogueAutoPanel = default;
				while (true)
				{
					switch (num)
					{
					case 2:
					{
						<>1__state = -1;
						int num3 = <i>5__2;
						<i>5__2 = ExprUtility.Add((num3), (1));
						goto IL_00a3;
					}
					case 0:
						num = ((num2 == (1)) ? 2 : 7);
						break;
					case 7:
						return (byte)(0) != 0;
					case 4:
						<>1__state = -1;
						<i>5__2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00a3;
					case 6:
						num = ((<i>5__2 < 2) ? 3 : 5);
						break;
					default:
						num2 = <>1__state;
						dialogueAutoPanel = <>4__this;
						num = ((num2 == 0) ? 4 : 0);
						break;
					case 3:
						<>2__current = 338362722;
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 5:
						{
							((BasePanel)(dialogueAutoPanel)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
							return (byte)(0) != 0;
						}
						IL_00a3:
						num = 6;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__11 : IAsyncStateMachine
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
							goto IL_00d8;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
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
		private struct <OnOpen>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DialogueAutoPanel <>4__this;

			public DialogueText dialougeTextCfg;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialogueAutoPanel dialogueAutoPanel = <>4__this;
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
							goto IL_0075;
						default:
							Timing.KillCoroutines((dialogueAutoPanel.closeDialoguePanelCoroutineHandle));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0075;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								dialogueAutoPanel.dialogueTextCfg = dialougeTextCfg;
								StoryComponent storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
								string text = ((DialogueText)(dialougeTextCfg)).Dialogue;
								text = EscapeCharUtil.ToEscape((string)(text));
								string text2 = ((StringReplacer)(storyComponent.StoryStringReplacer)).ReplacePlaceholders((string)(text));
								((TMP_Text)(((DialogueAutoPanelBase)(dialogueAutoPanel)).u_ComMessageTextMeshProUGUI)).text = (string)(text2);
								flag = (byte)(1) != 0;
								break;
							}
							IL_0075:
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

		private DialogueText dialogueTextCfg;

		private CoroutineHandle closeDialoguePanelCoroutineHandle;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CloseDialoguePanel>)(new Action<Evt_CloseDialoguePanel>(OnDelayCloseDialoguePanel)), (((byte)(0))) != 0);
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UI_ShowPanel>)(new Action<Evt_UI_ShowPanel>(OnShowEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UI_HidePanel>)(new Action<Evt_UI_HidePanel>(OnHideEvent)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_UI_ShowPanel>)(new Action<Evt_UI_ShowPanel>(OnShowEvent)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_UI_HidePanel>)(new Action<Evt_UI_HidePanel>(OnHideEvent)));
		}

		private void OnShowEvent(Evt_UI_ShowPanel obj)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (obj.PanelName != "DialogueAutoPanel")
					{
						return;
					}
					break;
				case 0:
					((BasePanel)(this)).SetVisiblie((((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void OnHideEvent(Evt_UI_HidePanel obj)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (obj.PanelName != "DialogueAutoPanel")
					{
						return;
					}
					break;
				case 0:
					((BasePanel)(this)).SetVisiblie((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				num = 0;
			}
		}

		protected override void OnDestroy()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CloseDialoguePanel>)(new Action<Evt_CloseDialoguePanel>(OnDelayCloseDialoguePanel)));
		}

		private void OnDelayCloseDialoguePanel(Evt_CloseDialoguePanel evt)
		{
						goto __obf_state_706_default;
			__obf_state_706_default:
				if (((DialogueText)(dialogueTextCfg)).UI == evt.UIType)
				{
					goto __obf_state_706_2;
				}
				return;
			__obf_state_706_2:
				if (((DialogueText)(dialogueTextCfg)).GroupID != evt.DialogueID)
				{
					return;
				}
				goto __obf_state_706_1;
			__obf_state_706_1:
				Timing.KillCoroutines((closeDialoguePanelCoroutineHandle));
				closeDialoguePanelCoroutineHandle = Timing.RunCoroutine((IEnumerator<float>)(((DialogueAutoPanel)(this)).CloseDialoguePanelCoroutine()), (GameObject)(OwnerGameObject));
				return;


		}

		[IteratorStateMachine(typeof(<CloseDialoguePanelCoroutine>d__10))]
		private IEnumerator<float> CloseDialoguePanelCoroutine()
		{
			return new <CloseDialoguePanelCoroutine>d__10(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this
			};
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected unsafe override void OnEventBtnSkipAction()
		{
			int num = 4;
			<>c__DisplayClass12_0 obj4 = default;
			StoryComponent storyComponent2 = default;
			bool flag = default;
			SendPhoneRenameNode sendPhoneRenameNode = default;
			<>c__DisplayClass12_1 obj3 = default;
			SendPhoneMsgNode sendPhoneMsgNode = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 3:
				{
					obj4.isReminderAgain = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					string text2 = Lang.GetText((511426538 ^ 0x1E76044B), (((byte)(0))) != 0);
					Action<CommonPopupCallbackData> action2 = obj4.<OnEventBtnSkipAction>b__1;
					int num5 = 11;
					int num6 = 1;
					int num7 = 1;
					Action<bool> action3 = obj4.<OnEventBtnSkipAction>b__2;
					TraceRt.ViewEnter((0x7181168 ^ 206357383));
					UIHelper.ShowCommonPopup((string)(text2), (Action<CommonPopupCallbackData>)(action2), (MessageBoxStyle)(num5), (string)("提示"), (string)("确 认"), (string)("取 消"), (((byte)num6)) != 0, (CommonPopupState)(num7), (List<CommonItemData>)(null), (Action<int, Action<string>>)(null), (string)(""), (null), (string)("下次不再提示"), (Action<bool>)(action3));
					TraceRt.ViewExit();
					return;
				}
				default:
					obj4 = new <>c__DisplayClass12_0();
					Log.LogInfo((string)("[DialogueAutoPanel] OnEventBtnSkipAction 被调用"));
					storyComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent2 != null)
					{
						num = 0;
						break;
					}
					goto IL_0274;
				case 5:
					flag = (byte)(1) != 0;
					goto IL_0154;
				case 7:
					if (sendPhoneRenameNode.skipAsDefault)
					{
						num = 1;
						break;
					}
					goto IL_0154;
				case 12:
					sendPhoneRenameNode = obj3.currentNode as SendPhoneRenameNode;
					if (sendPhoneRenameNode != null)
					{
						num = 7;
						break;
					}
					goto IL_0154;
				case 0:
				{
					obj3 = new <>c__DisplayClass12_1();
					StoryComponent storyComponent = storyComponent2;
					TraceRt.ViewEnter((361530893));
					StoryPhoneComponent storyPhoneComponent = ((Entity)(storyComponent)).GetOrAddComponent<StoryPhoneComponent>();
					TraceRt.ViewExit();
					StoryPhoneComponent storyPhoneComponent2 = storyPhoneComponent;
					obj3.currentNode = ((StoryPhoneComponent)(storyPhoneComponent2)).CurrentPhoneNode;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					sendPhoneMsgNode = obj3.currentNode as SendPhoneMsgNode;
					if (sendPhoneMsgNode != null)
					{
						num = 9;
						break;
					}
					goto IL_010c;
				}
				case 11:
					obj4.skipReminderAgain = new IntPrefs("SkipActionReminderAgain", null, 0);
					num = ((((IntPrefs*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj4.skipReminderAgain)))->Value != 0) ? 6 : 3);
					break;
				case 8:
					text = "当前信息为重要剧情信息，跳过之后会影响剧情理解，是否跳过？（跳过之后如有选择分支，则会为您选择默认选项）";
					goto IL_0370;
				case 9:
					if (sendPhoneMsgNode.skipAsDefault)
					{
						num = 5;
						break;
					}
					goto IL_010c;
				case 10:
				{
					object obj2 = obj;
					Action<CommonPopupCallbackData> action = obj3.<OnEventBtnSkipAction>b__0;
					int num2 = 3;
					int num3 = 1;
					int num4 = 1;
					TraceRt.ViewEnter((314023993));
					UIHelper.ShowCommonPopup((string)(obj2), (Action<CommonPopupCallbackData>)(action), (MessageBoxStyle)(num2), (string)("提示"), (string)("确 认"), (string)("取 消"), (((byte)num3)) != 0, (CommonPopupState)(num4), (List<CommonItemData>)(null), (Action<int, Action<string>>)(null), (string)(""), (null), (string)(""), (Action<bool>)(null));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					flag = (byte)(1) != 0;
					goto IL_0154;
				case 2:
					text = Lang.GetText((ExprUtility.Add((-1192479093), (1193379101))), (((byte)(0))) != 0);
					if (text == null)
					{
						obj = text;
						num = 8;
						break;
					}
					goto IL_0370;
				case 6:
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
						return;
					}
					IL_0370:
					obj = text;
					num = 10;
					break;
					IL_0154:
					if (flag)
					{
						num = 2;
						break;
					}
					goto IL_0274;
					IL_0274:
					num = 11;
					break;
					IL_010c:
					num = 12;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__13))]
		public unsafe ETTask<bool> OnOpen(DialogueText dialougeTextCfg, int slotId, bool isAnim)
		{
			<OnOpen>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.dialougeTextCfg = dialougeTextCfg;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
