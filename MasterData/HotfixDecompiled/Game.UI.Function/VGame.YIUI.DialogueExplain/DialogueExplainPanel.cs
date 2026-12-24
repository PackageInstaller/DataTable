namespace VGame.YIUI.DialogueExplain
{
	[PanelEvent]
	public sealed class DialogueExplainPanel : DialogueExplainPanelBase, IYIUIOpen<DialogueText, int>, IYIUIOpen
	{
		[CompilerGenerated]
		private sealed class <DisplayText>d__17 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public DialogueExplainPanel <>4__this;

			public string fullText;

			private int <index>5__2;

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
			public <DisplayText>d__17(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 9;
				int num2 = default;
				DialogueExplainPanel dialogueExplainPanel = default;
				int num4 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						dialogueExplainPanel = <>4__this;
						num = ((num2 == 0) ? 5 : 2);
						break;
					case 7:
						num = ((<index>5__2 >= fullText.Length) ? 8 : 0);
						break;
					case 4:
					{
						dialogueExplainPanel.currentText.Append(fullText[<index>5__2]);
						int num3 = <index>5__2;
						<index>5__2 = num3 + (1);
						goto IL_0078;
					}
					case 2:
						num = ((num2 == (1)) ? 3 : 12);
						break;
					case 11:
						((TMP_Text)(((DialogueExplainPanelBase)(dialogueExplainPanel)).u_ComMessageTextMeshProUGUI)).text = (string)(dialogueExplainPanel.currentText.ToString());
						<>2__current = Timing.WaitForSeconds((dialogueExplainPanel.textSpeed));
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 3:
						<>1__state = -1;
						goto IL_021b;
					case 6:
						num4 = fullText.IndexOf((char)(62), <index>5__2);
						num = ((num4 == -1) ? 10 : 1);
						break;
					case 1:
						dialogueExplainPanel.currentText.Append(fullText.Substring(<index>5__2, num4 - <index>5__2 + (1)));
						<index>5__2 = num4 + ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0078;
					case 5:
						<>1__state = -1;
						dialogueExplainPanel.currentText.Clear();
						<index>5__2 = 0;
						goto IL_021b;
					case 12:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 10:
					{
						dialogueExplainPanel.currentText.Append(fullText[<index>5__2]);
						int num3 = <index>5__2;
						<index>5__2 = ExprUtility.Add((num3), (1));
						goto IL_0078;
					}
					case 0:
						num = ((fullText[<index>5__2] == 60) ? 6 : 4);
						break;
					case 8:
						{
							((GameObject)(((UnityEngine.Component)(((DialogueExplainPanelBase)(dialogueExplainPanel)).u_ComClickSkipButton)).gameObject)).SetActive((((byte)(0))) != 0);
							((DialogueExplainPanel)(dialogueExplainPanel)).SetNextArrowActive((((byte)(1))) != 0);
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_0078:
						num = 11;
						break;
						IL_021b:
						num = 7;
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DialogueExplainPanel <>4__this;

			public DialogueText p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialogueExplainPanel dialogueExplainPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 4);
					ETTask eTTask = default;
					GameObject gameObject3 = default;
					int num4 = default;
					StoryComponent storyComponent = default;
					CCharacter cCharacter = default;
					cfg.ip_character.CIPCharacter cIPCharacter = default;
					GameObject gameObject2 = default;
					while (true)
					{
						GameObject gameObject;
						int num3;
						switch (num2)
						{
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((GameObject)(gameObject3)).SetActive((((byte)num4)) != 0);
							((GameObject)(((UnityEngine.Component)(((DialogueExplainPanelBase)(dialogueExplainPanel)).u_ComBtn_SpeakerRectTransform)).gameObject)).SetActive((((((DialogueText)(p1)).UI == (UIType)9) ? ((byte)1) : ((byte)0))) != 0);
							dialogueExplainPanel.dialogueTextCfg = p1;
							storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
							num2 = (string.IsNullOrEmpty(((DialogueText)(dialogueExplainPanel.dialogueTextCfg)).SpeakerName) ? 5 : 8);
							continue;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_030d;
						case 5:
						{
							int num5 = ((StoryComponent)(storyComponent)).GetCharacterID((ExprUtility.Multiply((-1691519837), (0))));
							cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num5));
							if (cCharacter != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_0370;
						}
						case 8:
							((TMP_Text)(((DialogueExplainPanelBase)(dialogueExplainPanel)).u_ComNameTextMeshProUGUI)).text = (string)(((DialogueText)(dialogueExplainPanel.dialogueTextCfg)).SpeakerName);
							goto IL_0370;
						case 0:
						{
							((DialogueExplainPanel)(dialogueExplainPanel)).SetNextArrowActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							string text = ((DialogueText)(dialogueExplainPanel.dialogueTextCfg)).Dialogue;
							text = EscapeCharUtil.ToEscape((string)(text));
							dialogueExplainPanel.dialogueContent = ((StringReplacer)(storyComponent.StoryStringReplacer)).ReplacePlaceholders((string)(text));
							((GameObject)(((UnityEngine.Component)(((DialogueExplainPanelBase)(dialogueExplainPanel)).u_ComClickSkipButton)).gameObject)).SetActive((((byte)(1))) != 0);
							dialogueExplainPanel.dialogueCoroutineHandle = Timing.RunCoroutine((IEnumerator<float>)(((DialogueExplainPanel)(dialogueExplainPanel)).DisplayText((string)(dialogueExplainPanel.dialogueContent))));
							bool flag2 = ((((DialogueText)(dialogueExplainPanel.dialogueTextCfg)).Choices.Count > 0) ? 1 : 0) == 0;
							((GameObject)(((UnityEngine.Component)(((DialogueExplainPanelBase)(dialogueExplainPanel)).u_ComClickButton)).gameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_030d;
						}
						case 10:
							((TMP_Text)(((DialogueExplainPanelBase)(dialogueExplainPanel)).u_ComNameTextMeshProUGUI)).text = (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name);
							goto IL_0370;
						default:
						{
							GameObject gameObject4 = ((UnityEngine.Component)(((DialogueExplainPanelBase)(dialogueExplainPanel)).u_ComLargeStatusRectTransform)).gameObject;
							if (((DialogueText)(p1)).UI != (UIType)6)
							{
								gameObject2 = gameObject4;
								num2 = 3;
							}
							else
							{
								gameObject2 = gameObject4;
								num2 = 9;
							}
							continue;
						}
						case 3:
							gameObject = gameObject2;
							num3 = ((((DialogueText)(p1)).UI == (UIType)8) ? 1 : 0);
							goto IL_042a;
						case 11:
							cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)((CCharacter)(cCharacter)).IpId));
							if (cIPCharacter != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_0370;
						case 9:
							gameObject = gameObject2;
							num3 = 1;
							goto IL_042a;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0370:
							num2 = 0;
							continue;
							IL_042a:
							num4 = num3;
							gameObject3 = gameObject;
							num2 = 1;
							continue;
							IL_030d:
							num2 = 6;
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

		private List<Button> cachedButtons;

		private float textSpeed = 1657413863;

		private DialogueText dialogueTextCfg;

		private string dialogueContent;

		private YIUI_DialogueExplainComponent self;

		private CoroutineHandle dialogueCoroutineHandle;

		private StringBuilder currentText = new StringBuilder();

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((DialogueExplainPanelBase)(this)).u_ComClickButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClick)));
			((UnityEngine.Events.UnityEvent)(((Button)(((DialogueExplainPanelBase)(this)).u_ComClickSkipButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickSkip)));
			self = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_DialogueExplainComponent>();
		}

		private void OnClick()
		{
			if (DialogueClickableWrapper.GDialogueClickable)
			{
				switch (0)
				{
				}
				((DialogueExplainPanel)(this)).Finalize((-1));
			}
		}

		private void OnClickSkip()
		{
			if (DialogueClickableWrapper.GDialogueClickable)
			{
				switch (0)
				{
				}
				((GameObject)(((UnityEngine.Component)(((DialogueExplainPanelBase)(this)).u_ComClickSkipButton)).gameObject)).SetActive((((byte)(0))) != 0);
				Timing.KillCoroutines((dialogueCoroutineHandle));
				((TMP_Text)(((DialogueExplainPanelBase)(this)).u_ComMessageTextMeshProUGUI)).text = (string)(dialogueContent);
				((DialogueExplainPanel)(this)).SetNextArrowActive((((byte)(1))) != 0);
			}
		}

		private void SetNextArrowActive(bool isActive)
		{
			((GameObject)(((UnityEngine.Component)(((DialogueExplainPanelBase)(this)).u_ComNextSkipRectTransform)).gameObject)).SetActive((((byte)ExprUtility.And((DialogueClickableWrapper.GDialogueClickable ? 1 : 0), (isActive ? 1 : 0)))) != 0);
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
			int num = 0;
			YIUI_InBattleDialogueComponent yIUI_InBattleDialogueComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					yIUI_InBattleDialogueComponent.IsExplainClosed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
				self.isSkip = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				yIUI_InBattleDialogueComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_InBattleDialogueComponent>();
				if (yIUI_InBattleDialogueComponent != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(DialogueText p1, int slotID)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void Finalize(Button btn)
		{
			int num = cachedButtons.IndexOf(btn);
			((DialogueExplainPanel)(this)).Finalize((num));
		}

		[IteratorStateMachine(typeof(<DisplayText>d__17))]
		private IEnumerator<float> DisplayText(string fullText)
		{
			return new <DisplayText>d__17(0)
			{
				<>4__this = this,
				fullText = fullText
			};
		}

		private void Finalize(int index)
		{
			Log.Info((string)($"Finalize:{index}"));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_DialogueSelectComplete
			{
				Cfg = dialogueTextCfg,
				SelectIdx = index
			}));
		}

		protected override void OnEventClickSkipButtonAction()
		{
			((GameObject)(((UnityEngine.Component)(((DialogueExplainPanelBase)(this)).u_ComLargeStatusRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(((DialogueExplainPanelBase)(this)).u_ComBtn_SpeakerRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}
	}
}
