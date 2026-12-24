namespace VGame.YIUI.InBattleDialogue
{
	[PanelEvent]
	public sealed class InBattleDialoguePanel : InBattleDialoguePanelBase, IYIUIOpen<DialogueText, int>, IYIUIOpen
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass46_0
		{
			public Button btn;

			public InBattleDialoguePanel <>4__this;

			internal void <HandleChoiceButtons>b__0()
			{
				((InBattleDialoguePanel)(<>4__this)).Finalize((Button)(btn));
			}
		}

		[CompilerGenerated]
		private sealed class <DisplayText>d__36 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public InBattleDialoguePanel <>4__this;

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
			public <DisplayText>d__36(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 0;
				int num3 = default;
				InBattleDialoguePanel inBattleDialoguePanel = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 8:
						num = ((<index>5__2 >= fullText.Length) ? 11 : 4);
						break;
					case 6:
						num3 = fullText.IndexOf((char)ExprUtility.Add((982239153), (-982239091)), <index>5__2);
						num = ((num3 != -1) ? 1 : 9);
						break;
					case 5:
					{
						inBattleDialoguePanel.currentText.Append(fullText[<index>5__2]);
						int num4 = <index>5__2;
						<index>5__2 = num4 + (1);
						goto IL_0159;
					}
					case 1:
						inBattleDialoguePanel.currentText.Append(fullText.Substring(<index>5__2, num3 - <index>5__2 + (1)));
						<index>5__2 = ExprUtility.Add((num3), (1));
						goto IL_0159;
					case 12:
						return (byte)(0) != 0;
					default:
						num2 = <>1__state;
						inBattleDialoguePanel = <>4__this;
						num = ((num2 == 0) ? 3 : 2);
						break;
					case 9:
					{
						inBattleDialoguePanel.currentText.Append(fullText[<index>5__2]);
						int num4 = <index>5__2;
						<index>5__2 = num4 + (1);
						goto IL_0159;
					}
					case 7:
						<>1__state = -1;
						goto IL_00f2;
					case 4:
						num = ((fullText[<index>5__2] == 60) ? 6 : 5);
						break;
					case 10:
						((TMP_Text)(((InBattleDialoguePanelBase)(inBattleDialoguePanel)).u_ComMessageTextMeshProUGUI)).text = (string)(inBattleDialoguePanel.currentText.ToString());
						<>2__current = Timing.WaitForSeconds((inBattleDialoguePanel.textSpeed));
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 3:
						<>1__state = -1;
						inBattleDialoguePanel.currentText.Clear();
						((GameObject)(((UnityEngine.Component)(((InBattleDialoguePanelBase)(inBattleDialoguePanel)).u_ComArrowRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
						<index>5__2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00f2;
					case 2:
						num = ((num2 != (1)) ? 12 : 7);
						break;
					case 11:
						{
							inBattleDialoguePanel.self.LastDialogue = inBattleDialoguePanel.currentText.ToString();
							((GameObject)(((UnityEngine.Component)(((InBattleDialoguePanelBase)(inBattleDialoguePanel)).u_ComArrowRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((GameObject)(((UnityEngine.Component)(((InBattleDialoguePanelBase)(inBattleDialoguePanel)).u_ComClickSkipButton)).gameObject)).SetActive((((byte)(0))) != 0);
							return (byte)(0) != 0;
						}
						IL_0159:
						num = 10;
						break;
						IL_00f2:
						num = 8;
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
		private struct <HandleChoiceButtons>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public InBattleDialoguePanel <>4__this;

			public StoryComponent storyComponent;

			private int <choicesCount>5__2;

			private int <childCount>5__3;

			private int <maxCount>5__4;

			private int <i>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				InBattleDialoguePanel inBattleDialoguePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 9 : 10);
					ETTask eTTask = default;
					<>c__DisplayClass46_0 obj = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dc;
						case 3:
							if (<i>5__5 >= <maxCount>5__4)
							{
								goto end_IL_0037;
							}
							num2 = 2;
							break;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							if (<i>5__5 >= <childCount>5__3)
							{
								num2 = 0;
								break;
							}
							goto IL_02c8;
						case 11:
							((GameObject)(((UnityEngine.Component)(inBattleDialoguePanel.cachedButtons[<i>5__5])).gameObject)).SetActive((((byte)(0))) != 0);
							goto IL_0108;
						case 2:
							obj = new <>c__DisplayClass46_0();
							obj.<>4__this = inBattleDialoguePanel;
							num2 = ((<i>5__5 >= <choicesCount>5__2) ? 11 : 4);
							break;
						case 7:
						{
							int num3 = <i>5__5;
							<i>5__5 = num3 + (1);
							goto IL_0114;
						}
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_0108;
						default:
						{
							((GameObject)(((UnityEngine.Component)(((InBattleDialoguePanelBase)(inBattleDialoguePanel)).u_ComOptionsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							<choicesCount>5__2 = ((DialogueText)(inBattleDialoguePanel.dialogueTextCfg)).Choices.Count;
							<childCount>5__3 = inBattleDialoguePanel.cachedButtons.Count;
							bool flag = ((<choicesCount>5__2 > 0) ? 1 : 0) == 0;
							((GameObject)(((UnityEngine.Component)(((InBattleDialoguePanelBase)(inBattleDialoguePanel)).u_ComClickButton)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
							<maxCount>5__4 = Mathf.Max((<choicesCount>5__2), (<childCount>5__3));
							<i>5__5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0114;
						}
						case 0:
						{
							Button item = UnityEngine.Object.Instantiate((UIButton)(((InBattleDialoguePanelBase)(inBattleDialoguePanel)).u_ComButtonButton));
							inBattleDialoguePanel.cachedButtons.Add(item);
							goto IL_02c8;
						}
						case 6:
							eTTask = ((ETTask)(((InBattleDialoguePanel)(inBattleDialoguePanel)).PlayChoiceButtonsAnimation((<maxCount>5__4)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_00dc;
						case 8:
							{
								obj.btn = inBattleDialoguePanel.cachedButtons[<i>5__5];
								((GameObject)(((UnityEngine.Component)(obj.btn)).gameObject)).SetActive((((byte)(1))) != 0);
								((Transform)(((UnityEngine.Component)(obj.btn)).transform)).SetParent((Transform)(((InBattleDialoguePanelBase)(inBattleDialoguePanel)).u_ComOptionsRectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								((TMP_Text)(((UnityEngine.Component)(obj.btn)).GetComponentInChildren<TextMeshProUGUI>())).text = (string)(((StringReplacer)(storyComponent.StoryStringReplacer)).ReplacePlaceholders((string)(((CDialogueChoice)(((DialogueText)(inBattleDialoguePanel.dialogueTextCfg)).Choices[<i>5__5])).ChoiceContent)));
								((UnityEngine.Events.UnityEvent)(((Button)(obj.btn)).onClick)).AddListener((UnityAction)(new UnityAction(obj.<HandleChoiceButtons>b__0)));
								if (<choicesCount>5__2 > 0)
								{
									num2 = 6;
									break;
								}
								goto IL_0108;
							}
							IL_02c8:
							num2 = 8;
							break;
							IL_0114:
							num2 = 3;
							break;
							IL_00dc:
							num2 = 1;
							break;
							IL_0108:
							num2 = 7;
							break;
						}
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
		private struct <OnOpen>d__29 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00aa;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00aa;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00aa:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public InBattleDialoguePanel <>4__this;

			public DialogueText p1;

			public int p2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				InBattleDialoguePanel inBattleDialoguePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((Animator)(((InBattleDialoguePanelBase)(inBattleDialoguePanel)).u_ComUI_InBattleDialoguePanelAnimator)).Play((string)("BasicDialogue_show"));
							((InBattleDialoguePanel)(inBattleDialoguePanel)).Refresh((DialogueText)(p1), (p2));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_011c;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011c;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_011c:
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
		private struct <PlayChoiceButtonsAnimation>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public InBattleDialoguePanel <>4__this;

			public int maxCount;

			private int <i>5__2;

			private GameObject <go>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				InBattleDialoguePanel inBattleDialoguePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 5);
					UnityEngine.Animation animation = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num2 = 6;
							continue;
						case 8:
						{
							UnityEngine.Animation animation2 = ((GameObject)(<go>5__3)).GetComponent<UnityEngine.Animation>();
							if ((object)animation2 == null)
							{
								animation = animation2;
								num2 = 2;
							}
							else
							{
								animation = animation2;
								num2 = 0;
							}
							continue;
						}
						case 0:
							((UnityEngine.Animation)(animation)).Play();
							goto case 2;
						case 4:
							if (<i>5__2 > 0)
							{
								num2 = 11;
								continue;
							}
							break;
						case 11:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((100) * <i>5__2), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008a;
						case 9:
							if (<i>5__2 >= maxCount)
							{
								goto end_IL_0037;
							}
							num2 = 10;
							continue;
						case 1:
							((ETTask)(eTTask)).GetResult();
							break;
						case 6:
						{
							<go>5__3 = null;
							int num3 = <i>5__2;
							<i>5__2 = num3 + ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0093;
						}
						default:
							<i>5__2 = 0;
							goto IL_0093;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008a;
						case 10:
							<go>5__3 = ((UnityEngine.Component)(inBattleDialoguePanel.cachedButtons[<i>5__2])).gameObject;
							if (((GameObject)(<go>5__3)).activeSelf)
							{
								num2 = 4;
								continue;
							}
							goto case 2;
						case 3:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_0093:
							num2 = 9;
							continue;
							IL_008a:
							num2 = 1;
							continue;
						}
						num2 = 8;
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

		private List<Button> cachedButtons;

		private float textSpeed = 1657413863;

		private DialogueText dialogueTextCfg;

		private string dialogueContent;

		private YIUI_InBattleDialogueComponent self;

		private CoroutineHandle dialogueCoroutineHandle;

		private UIType lastUIType;

		private int currentSlot;

		private Dictionary<SpeakerPosition, RectTransform> speakerList = new Dictionary<SpeakerPosition, RectTransform>();

		private List<YIUI3DDisplayExtend> playerDisplayList = new List<YIUI3DDisplayExtend>();

		private List<YIUI3DDisplayExtend> enemyDisplayList = new List<YIUI3DDisplayExtend>();

		private List<UI3DDisplay> playerModelList = new List<UI3DDisplay>();

		private List<UI3DDisplay> enemyModelList = new List<UI3DDisplay>();

		private StoryComponent storyComponent;

		private Dictionary<SpeakerPosition, CommuStatus> commuStatusDict;

		private List<Image> teamHpList = new List<Image>();

		private List<Camera> teamCameraList = new List<Camera>();

		private Color _silent = new Color(-1889653745, 114821964, -1648172257, 1908845755);

		private Color _speak = new Color(381379855, 438789423, 1629341834, 1908845755);

		private StringBuilder currentText = new StringBuilder();

		protected override void Initialize()
		{
			self = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_InBattleDialogueComponent>();
			((BindableProperty<bool>)(self.IsActive)).RegisterWithInitValue((Action<bool>)(new Action<bool>(OnActiveChange)));
			cachedButtons = new List<Button> { ((InBattleDialoguePanelBase)(this)).u_ComButtonButton };
			((UnityEngine.Events.UnityEvent)(((Button)(((InBattleDialoguePanelBase)(this)).u_ComClickButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClick)));
			((UnityEngine.Events.UnityEvent)(((Button)(((InBattleDialoguePanelBase)(this)).u_ComClickSkipButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickSkip)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PlayUIAnimation>)(new Action<Evt_PlayUIAnimation>(OnCutScenePlayUIAnim)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_ChangeCommunicationStatus>)(new Action<Evt_ChangeCommunicationStatus>(OnCharaCommuStatusChange)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_InBattleDialogRefresh>)(new Action<Evt_UI_InBattleDialogRefresh>(OnRefresh)), (((byte)(0))) != 0);
			speakerList.Add((SpeakerPosition)5, ((InBattleDialoguePanelBase)(this)).u_ComTeam_1RectTransform);
			speakerList.Add((SpeakerPosition)6, ((InBattleDialoguePanelBase)(this)).u_ComTeam_2RectTransform);
			speakerList.Add((SpeakerPosition)7, ((InBattleDialoguePanelBase)(this)).u_ComTeam_3RectTransform);
			speakerList.Add((SpeakerPosition)8, ((InBattleDialoguePanelBase)(this)).u_ComEnemy_1RectTransform);
			speakerList.Add((SpeakerPosition)9, ((InBattleDialoguePanelBase)(this)).u_ComEnemy_2RectTransform);
			speakerList.Add((SpeakerPosition)ExprUtility.Add((-201418147), (201418157)), ((InBattleDialoguePanelBase)(this)).u_ComEnemy_3RectTransform);
			storyComponent = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<StoryComponent>();
			playerDisplayList.Add(new YIUI3DDisplayExtend(((InBattleDialoguePanelBase)(this)).u_ComTeam_1_ModelUI3DDisplay));
			playerDisplayList.Add(new YIUI3DDisplayExtend(((InBattleDialoguePanelBase)(this)).u_ComTeam_2_ModelUI3DDisplay));
			playerDisplayList.Add(new YIUI3DDisplayExtend(((InBattleDialoguePanelBase)(this)).u_ComTeam_3_ModelUI3DDisplay));
			playerModelList.Add(((InBattleDialoguePanelBase)(this)).u_ComTeam_1_ModelUI3DDisplay);
			playerModelList.Add(((InBattleDialoguePanelBase)(this)).u_ComTeam_2_ModelUI3DDisplay);
			playerModelList.Add(((InBattleDialoguePanelBase)(this)).u_ComTeam_3_ModelUI3DDisplay);
			enemyDisplayList.Add(new YIUI3DDisplayExtend(((InBattleDialoguePanelBase)(this)).u_ComEnemy_1_ModelUI3DDisplay));
			enemyDisplayList.Add(new YIUI3DDisplayExtend(((InBattleDialoguePanelBase)(this)).u_ComEnemy_2_ModelUI3DDisplay));
			enemyDisplayList.Add(new YIUI3DDisplayExtend(((InBattleDialoguePanelBase)(this)).u_ComEnemy_3_ModelUI3DDisplay));
			enemyModelList.Add(((InBattleDialoguePanelBase)(this)).u_ComEnemy_1_ModelUI3DDisplay);
			enemyModelList.Add(((InBattleDialoguePanelBase)(this)).u_ComEnemy_2_ModelUI3DDisplay);
			enemyModelList.Add(((InBattleDialoguePanelBase)(this)).u_ComEnemy_3_ModelUI3DDisplay);
			teamHpList.Add(((InBattleDialoguePanelBase)(this)).u_ComSliderTeam_1Image);
			teamHpList.Add(((InBattleDialoguePanelBase)(this)).u_ComSliderTeam_2Image);
			teamHpList.Add(((InBattleDialoguePanelBase)(this)).u_ComSliderTeam_3Image);
			teamCameraList.Add(((InBattleDialoguePanelBase)(this)).u_ComUI3DCameraTeam_1Camera);
			teamCameraList.Add(((InBattleDialoguePanelBase)(this)).u_ComUI3DCameraTeam_2Camera);
			teamCameraList.Add(((InBattleDialoguePanelBase)(this)).u_ComUI3DCameraTeam_3Camera);
			commuStatusDict = self.CommuStatus;
		}

		private void OnActiveChange(bool isAcive)
		{
			int num = 0;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((GameObject)(gameObject)).SetActive(((isAcive ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				GameObject ownerGameObject = OwnerGameObject;
				if ((object)ownerGameObject == null)
				{
					gameObject = ownerGameObject;
					num = 2;
				}
				else
				{
					gameObject = ownerGameObject;
					num = 1;
				}
			}
		}

		private void OnClick()
		{
			if (!DialogueClickableWrapper.GDialogueClickable)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((InBattleDialoguePanel)(this)).GetStatusSkipBlock())
					{
						return;
					}
					break;
				case 0:
					((InBattleDialoguePanel)(this)).Finalize((-1));
					return;
				}
				num = 0;
			}
		}

		private void OnClickSkip()
		{
			if (!DialogueClickableWrapper.GDialogueClickable)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((InBattleDialoguePanel)(this)).GetStatusSkipBlock())
					{
						return;
					}
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(((InBattleDialoguePanelBase)(this)).u_ComClickSkipButton)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((InBattleDialoguePanelBase)(this)).u_ComArrowRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					Timing.KillCoroutines((dialogueCoroutineHandle));
					((TMP_Text)(((InBattleDialoguePanelBase)(this)).u_ComMessageTextMeshProUGUI)).text = (string)(dialogueContent);
					self.LastDialogue = dialogueContent;
					return;
				}
				num = 1;
			}
		}

		private bool GetStatusSkipBlock()
		{
			UIType currentType = default;
						goto __obf_state_578_default;
			__obf_state_578_3:
				if (currentType == (UIType)5)
				{
					goto IL_0062;
				}
				goto __obf_state_578_0;
			__obf_state_578_1:
				return (self.CallingPhonePickedUp ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			__obf_state_578_default:
				currentType = self.CurrentType;
				if (currentType != (UIType)(4))
				{
					goto __obf_state_578_3;
				}
				goto IL_0062;
			__obf_state_578_0:
				{
					return (byte)(0) != 0;
				}
			IL_0062:
				goto __obf_state_578_1;


		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			UnityEngine.Debug.Log(("InBattleDialoguePanel OnEnable"));
		}

		protected override void OnDisable()
		{
			switch (0)
			{
			}
			UnityEngine.Debug.Log(("InBattleDialoguePanel OnDisable"));
			List<UI3DDisplay>.Enumerator enumerator = playerModelList.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0060:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_003d;
							}
							num = 1;
							continue;
						}
						((UI3DDisplay)(enumerator.Current)).ClearShow();
						goto IL_0060;
						continue;
						end_IL_003d:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			((YIUI_InBattleDialogueComponent)(self)).ClearCachedData();
		}

		protected override void OnClose()
		{
			((Animator)(((InBattleDialoguePanelBase)(this)).u_ComUI_InBattleDialoguePanelAnimator)).Play((string)("BasicDialogue_tuichu"));
			((BaseWindow)(this)).OnClose();
		}

		protected override void OnDestroy()
		{
			Timing.KillCoroutines((dialogueCoroutineHandle));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PlayUIAnimation>)(new Action<Evt_PlayUIAnimation>(OnCutScenePlayUIAnim)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_ChangeCommunicationStatus>)(new Action<Evt_ChangeCommunicationStatus>(OnCharaCommuStatusChange)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_InBattleDialogRefresh>)(new Action<Evt_UI_InBattleDialogRefresh>(OnRefresh)));
			((BindableProperty<bool>)(self.IsActive)).UnRegister((Action<bool>)(new Action<bool>(OnActiveChange)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__29))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventOnCallingBtnClickAction()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (self.CurrentType == (UIType)(4))
					{
						num = 1;
						break;
					}
					goto IL_0060;
				default:
					if (!self.CallingPhonePickedUp)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					((InBattleDialoguePanel)(this)).TryDisplayText();
					return;
				case 4:
					self.CallingPhonePickedUp = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					num = ((self.CurrentType == (UIType)5) ? 0 : 3);
					break;
				case 1:
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComCallingBtnUIDOTweenEx)).PlayAnime((string)("PickUp"), (943836882), (1913848805));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComEnemyAreaUIDOTweenEx)).PlayAnime((string)("Enemy_StartSpeak"), (943836882), (1913848805));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComMiddleAreaUIDOTweenEx)).PlayAnime((string)("TEAM_move_to_left_with_enemy"), (943836882), (1913848805));
					goto IL_0060;
				case 0:
					{
						((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComCallingBtnUIDOTweenEx)).PlayAnime((string)("PickUp"), (943836882), (1913848805));
						((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComSP_WAITINGUIDOTweenEx)).PlayAnime((string)("StartSpeak"), (943836882), (1913848805));
						((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComMiddleAreaUIDOTweenEx)).PlayAnime((string)("TEAM_move_to_left"), (943836882), (1913848805));
						goto IL_0060;
					}
					IL_0060:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__31))]
		public unsafe ETTask<bool> OnOpen(DialogueText p1, int p2)
		{
			<OnOpen>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.p2 = p2;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnRefresh(Evt_UI_InBattleDialogRefresh evt)
		{
			((InBattleDialoguePanel)(this)).Refresh((DialogueText)(evt.p1), (evt.p2));
		}

		private void Refresh(DialogueText p1, int p2)
		{
			int num = 12;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((InBattleDialoguePanel)(this)).SetUpAvatars())
					{
						num = 3;
						break;
					}
					goto IL_0099;
				case 1:
					((TMP_Text)(((InBattleDialoguePanelBase)(this)).u_ComNameTextMeshProUGUI)).text = (string)(self.LastSpeakerName);
					goto IL_01cb;
				case 6:
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComCallingBtnUIDOTweenEx)).SetState((string)("Out"));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComMiddleAreaUIDOTweenEx)).SetState((string)("Normal"));
					goto IL_02cb;
				case 10:
				{
					UIType uIType = ((DialogueText)(dialogueTextCfg)).UI;
					switch (uIType - 3)
					{
					case UIType.UI_CHOICE:
						num = 8;
						goto end_IL_0007;
					case UIType.UI_BLACK:
						num = 4;
						goto end_IL_0007;
					case UIType.UI_DEFAULT:
						num = 6;
						goto end_IL_0007;
					}
					goto IL_02cb;
				}
				case 9:
					((TMP_Text)(((InBattleDialoguePanelBase)(this)).u_ComMessageTextMeshProUGUI)).text = (string)(self.LastDialogue);
					goto IL_03b3;
				case 4:
					self.CallingPhonePickedUp = (byte)(0) != 0;
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComEnemyAreaUIDOTweenEx)).SetState((string)("Hide"));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComMiddleAreaUIDOTweenEx)).SetState((string)("Normal"));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComSP_WAITINGUIDOTweenEx)).SetState((string)("Hide"));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComCallingBtnUIDOTweenEx)).SetState((string)("Out"));
					goto IL_02cb;
				case 2:
					((InBattleDialoguePanel)(this)).SetLastDialogueStatus();
					((GameObject)(((UnityEngine.Component)(((InBattleDialoguePanelBase)(this)).u_ComMiddleAreaRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					if (self.LastDialogue == null)
					{
						num = 10;
						break;
					}
					goto IL_02cb;
				case 8:
					self.CallingPhonePickedUp = (byte)(0) != 0;
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComEnemyAreaUIDOTweenEx)).SetState((string)("Hide"));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComMiddleAreaUIDOTweenEx)).SetState((string)("Normal"));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComSP_WAITINGUIDOTweenEx)).SetState((string)("Hide"));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComCallingBtnUIDOTweenEx)).SetState((string)("Out"));
					goto IL_02cb;
				case 11:
					if (self.LastSpeakerName != null)
					{
						num = 1;
						break;
					}
					goto IL_01cb;
				default:
					dialogueTextCfg = p1;
					currentSlot = p2;
					lastUIType = self.CurrentType;
					self.CurrentType = ((DialogueText)(dialogueTextCfg)).UI;
					commuStatusDict = self.CommuStatus;
					((GameObject)(((UnityEngine.Component)(((InBattleDialoguePanelBase)(this)).u_ComBtn_SpeakerRectTransform)).gameObject)).SetActive(((self.IsExplainClosed ? ((byte)1) : ((byte)0))) != 0);
					((InBattleDialoguePanel)(this)).SetCommunicationStatus((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((InBattleDialoguePanelBase)(this)).u_ComEnemyAreaRectTransform)).gameObject)).SetActive((((self.CurrentType == (UIType)(4)) ? ((byte)1) : ((byte)0))) != 0);
					if (self.LastDialogue != null)
					{
						num = 9;
						break;
					}
					goto IL_03b3;
				case 3:
					self.AvatarInitialized = (byte)(1) != 0;
					goto IL_0099;
				case 0:
					if (!self.AvatarInitialized)
					{
						num = 7;
						break;
					}
					goto IL_0099;
				case 5:
					{
						((GameObject)(((UnityEngine.Component)(((InBattleDialoguePanelBase)(this)).u_ComArrowRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((InBattleDialoguePanel)(this)).TryDisplayText();
						return;
					}
					IL_01cb:
					num = 2;
					break;
					IL_0099:
					num = 5;
					break;
					IL_03b3:
					num = 11;
					break;
					IL_02cb:
					num = 0;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private void Finalize(Button btn)
		{
			int num = cachedButtons.IndexOf(btn);
			((InBattleDialoguePanel)(this)).Finalize((num));
		}

		[IteratorStateMachine(typeof(<DisplayText>d__36))]
		private IEnumerator<float> DisplayText(string fullText)
		{
			return new <DisplayText>d__36(0)
			{
				<>4__this = this,
				fullText = fullText
			};
		}

		private void OnCutScenePlayUIAnim(Evt_PlayUIAnimation evt)
		{
			int num = 0;
			UnityEngine.Animation animation = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					UnityEngine.Animation animation2 = ((UnityEngine.Component)(((InBattleDialoguePanelBase)(this)).u_ComClickSkipButton)).GetComponent<UnityEngine.Animation>();
					if ((object)animation2 == null)
					{
						animation = animation2;
						num = 1;
					}
					else
					{
						animation = animation2;
						num = 2;
					}
					break;
				}
				default:
					if (evt.panelName == "InBattleDialoguePanel")
					{
						num = 3;
						break;
					}
					return;
				case 2:
					((UnityEngine.Animation)(animation)).Play((string)(evt.animationName));
					return;
				case 1:
					return;
				}
			}
		}

		private void OnCharaCommuStatusChange(Evt_ChangeCommunicationStatus evt)
		{
			commuStatusDict = evt.status;
			((InBattleDialoguePanel)(this)).SetCommunicationStatus((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private void Finalize(int index)
		{
			Log.Info((string)($"Finalize:{index}"));
			self.LastSpeakerSlot = currentSlot;
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_DialogueSelectComplete
			{
				Cfg = dialogueTextCfg,
				SelectIdx = index
			}));
		}

		private void PlayCharacterUIEffect(SpeakerPosition speaker, bool isSpeaking, bool setState = false)
		{
			object obj = (isSpeaking ? "_speak" : "_normal");
			int num = 10;
			Camera camera8 = default;
			string text3 = default;
			Camera camera6 = default;
			string text = default;
			Camera camera9 = default;
			Color color4 = default;
			string text2 = default;
			Camera camera10 = default;
			Color color5 = default;
			Camera camera3 = default;
			Camera camera = default;
			Color color = default;
			while (true)
			{
				Camera camera7;
				Color color3;
				Camera camera11;
				Color color6;
				Camera camera5;
				Camera camera12;
				Camera camera2;
				Camera camera4;
				Color color2;
				switch (num)
				{
				case 1:
					camera7 = camera8;
					color3 = _silent;
					goto IL_0434;
				case 2:
					if ((int)speaker <= 10)
					{
						num = 11;
						break;
					}
					goto IL_0116;
				case 11:
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComEnemyAreaUIDOTweenEx)).PlayAnime((string)(text3), (943836882), (1913848805));
					return;
				case 4:
					camera11 = camera6;
					color6 = _speak;
					goto IL_03c8;
				case 0:
					text3 = text;
					if ((int)speaker >= 5)
					{
						num = 25;
						break;
					}
					goto IL_00a7;
				case 25:
					if ((int)speaker <= 7)
					{
						num = 9;
						break;
					}
					goto IL_00a7;
				case 9:
					camera5 = ((InBattleDialoguePanelBase)(this)).u_ComUI3DCameraTeam_1Camera;
					if (isSpeaking)
					{
						camera6 = camera5;
						num = 15;
						break;
					}
					goto IL_03ae;
				case 12:
					camera12 = camera8;
					if (speaker != (SpeakerPosition)7)
					{
						goto IL_041a;
					}
					camera8 = camera12;
					num = 5;
					break;
				case 16:
					((Camera)(camera9)).backgroundColor = (color4);
					camera12 = ((InBattleDialoguePanelBase)(this)).u_ComUI3DCameraTeam_3Camera;
					if (isSpeaking)
					{
						camera8 = camera12;
						num = 12;
						break;
					}
					goto IL_041a;
				case 23:
					camera11 = camera6;
					color6 = _silent;
					goto IL_03c8;
				case 14:
					if ((int)speaker >= 8)
					{
						num = 2;
						break;
					}
					goto IL_0116;
				case 19:
					text = ZString.Format((string)("ENEMY_3{0}"), (string)(text2));
					goto IL_01c8;
				case 24:
					((Camera)(camera10)).backgroundColor = (color5);
					camera2 = ((InBattleDialoguePanelBase)(this)).u_ComUI3DCameraTeam_2Camera;
					if (isSpeaking)
					{
						camera3 = camera2;
						num = 20;
						break;
					}
					goto IL_03e4;
				case 5:
					camera7 = camera8;
					color3 = _speak;
					goto IL_0434;
				case 21:
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComSP_WAITINGUIDOTweenEx)).SetState((string)("Speak"));
					return;
				case 13:
					text = ZString.Format((string)("TEAM_1{0}"), (string)(text2));
					goto IL_01c8;
				case 8:
					camera4 = camera3;
					color2 = _silent;
					goto IL_03fe;
				default:
					text2 = (string)obj;
					UnityEngine.Debug.Log(("InBattleDialogue Play Anim: " + speaker.ToString() + text2));
					switch (speaker - 5)
					{
					case SpeakerPosition.SP_1:
						num = 26;
						goto end_IL_0009;
					case SpeakerPosition.SP_SELF:
						num = 13;
						goto end_IL_0009;
					case SpeakerPosition.SP_2:
						num = 7;
						goto end_IL_0009;
					case SpeakerPosition.SP_4:
						num = 6;
						goto end_IL_0009;
					case SpeakerPosition.TEAM_1:
						num = 19;
						goto end_IL_0009;
					case SpeakerPosition.SP_3:
						num = 22;
						goto end_IL_0009;
					}
					text = string.Empty;
					goto IL_01c8;
				case 26:
					text = ZString.Format((string)("TEAM_2{0}"), (string)(text2));
					goto IL_01c8;
				case 15:
					camera5 = camera6;
					if (speaker != (SpeakerPosition)5)
					{
						goto IL_03ae;
					}
					camera6 = camera5;
					num = 4;
					break;
				case 17:
					camera4 = camera3;
					color2 = _speak;
					goto IL_03fe;
				case 7:
					text = ZString.Format((string)("TEAM_3{0}"), (string)(text2));
					goto IL_01c8;
				case 3:
					if (speaker == (SpeakerPosition)(11))
					{
						num = 21;
						break;
					}
					return;
				case 6:
					text = ZString.Format((string)("ENEMY_2{0}"), (string)(text2));
					goto IL_01c8;
				case 20:
					camera2 = camera3;
					if (speaker != (SpeakerPosition)6)
					{
						goto IL_03e4;
					}
					camera3 = camera2;
					num = 17;
					break;
				case 22:
					text = ZString.Format((string)("ENEMY_1{0}"), (string)(text2));
					goto IL_01c8;
				case 18:
					{
						((Camera)(camera)).backgroundColor = (color);
						return;
					}
					IL_0116:
					num = 3;
					break;
					IL_00a7:
					num = 14;
					break;
					IL_03fe:
					color4 = color2;
					camera9 = camera4;
					num = 16;
					break;
					IL_03e4:
					camera3 = camera2;
					num = 8;
					break;
					IL_01c8:
					num = 0;
					break;
					IL_03c8:
					color5 = color6;
					camera10 = camera11;
					num = 24;
					break;
					IL_041a:
					camera8 = camera12;
					num = 1;
					break;
					IL_0434:
					color = color3;
					camera = camera7;
					num = 18;
					break;
					IL_03ae:
					camera6 = camera5;
					num = 23;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		private void ChangeSpeakers()
		{
						goto __obf_state_579_default;
			__obf_state_579_2:
				if (currentSlot > 0)
				{
					goto __obf_state_579_5;
				}
				goto IL_0085;
			__obf_state_579_0:
				if (self.CallingPhonePickedUp)
				{
					goto __obf_state_579_1;
				}
				return;
			__obf_state_579_5:
				((InBattleDialoguePanel)(this)).PlayCharacterUIEffect((SpeakerPosition)(currentSlot), (((byte)(1))) != 0, (((byte)(0))) != 0);
				goto IL_0085;
			__obf_state_579_4:
				if (self.CurrentType == (UIType)5)
				{
					goto __obf_state_579_0;
				}
				return;
			__obf_state_579_default:
				if (self.LastSpeakerSlot > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_579_3;
				}
				goto IL_0111;
			__obf_state_579_3:
				((InBattleDialoguePanel)(this)).PlayCharacterUIEffect((SpeakerPosition)(self.LastSpeakerSlot), (((byte)(0))) != 0, (((byte)(0))) != 0);
				goto IL_0111;
			__obf_state_579_1:
				{
					((InBattleDialoguePanel)(this)).PlayCharacterUIEffect((SpeakerPosition)(11), (((byte)(1))) != 0, (((byte)(0))) != 0);
					return;
				}
			IL_0085:
				goto __obf_state_579_4;
			IL_0111:
				goto __obf_state_579_2;


		}

		private void PlayDefaultText()
		{
			((InBattleDialoguePanel)(this)).ChangeSpeakers();
			((InBattleDialoguePanel)(this)).DisplaySpeakerName();
			dialogueCoroutineHandle = Timing.RunCoroutine((IEnumerator<float>)(((InBattleDialoguePanel)(this)).DisplayText((string)(dialogueContent))));
		}

		private void PlayWaitingText()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = (self.CallingPhonePickedUp ? 1 : 0);
					break;
				case 1:
					((InBattleDialoguePanel)(this)).ChangeSpeakers();
					((InBattleDialoguePanel)(this)).DisplaySpeakerName();
					dialogueCoroutineHandle = Timing.RunCoroutine((IEnumerator<float>)(((InBattleDialoguePanel)(this)).DisplayText((string)(dialogueContent))));
					return;
				case 0:
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComCallingBtnUIDOTweenEx)).PlayAnime((string)("Enter"), (943836882), (1913848805));
					return;
				}
			}
		}

		private void PlayArenaText()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = (self.CallingPhonePickedUp ? 2 : 1);
					break;
				case 2:
					((InBattleDialoguePanel)(this)).ChangeSpeakers();
					((InBattleDialoguePanel)(this)).DisplaySpeakerName();
					dialogueCoroutineHandle = Timing.RunCoroutine((IEnumerator<float>)(((InBattleDialoguePanel)(this)).DisplayText((string)(dialogueContent))));
					return;
				case 1:
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComCallingBtnUIDOTweenEx)).PlayAnime((string)("Enter"), (943836882), (1913848805));
					return;
				}
			}
		}

		private void DisplaySpeakerName()
		{
			int num = 12;
			string text = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num5 = default;
			int num3 = default;
			string text3 = default;
			InBattleDialoguePanel inBattleDialoguePanel3 = default;
			int num4 = default;
			InBattleDialoguePanel inBattleDialoguePanel = default;
			object obj = default;
			while (true)
			{
				int num2;
				InBattleDialoguePanel inBattleDialoguePanel2;
				string text2;
				switch (num)
				{
				case 0:
					if (storyComponent != null)
					{
						num = 14;
						break;
					}
					goto IL_014d;
				case 17:
					text = InBattleDialoguePanel.MemberName((BattleWorldSnapshot)(battleWorldSnapshot), (num5), (2));
					goto IL_0215;
				case 16:
					text = InBattleDialoguePanel.MemberName((BattleWorldSnapshot)(battleWorldSnapshot), (num3), (1));
					goto IL_0215;
				case 3:
					text = InBattleDialoguePanel.MemberName((BattleWorldSnapshot)(battleWorldSnapshot), (num3), (2));
					goto IL_0215;
				case 1:
					text = InBattleDialoguePanel.MemberName((BattleWorldSnapshot)(battleWorldSnapshot), (num5), (1));
					goto IL_0215;
				case 8:
					((TMP_Text)(((InBattleDialoguePanelBase)(this)).u_ComNameTextMeshProUGUI)).text = (string)(((DialogueText)(dialogueTextCfg)).SpeakerName);
					goto IL_022d;
				case 11:
					((TMP_Text)(((InBattleDialoguePanelBase)(this)).u_ComNameTextMeshProUGUI)).text = (string)(text);
					goto IL_022d;
				case 10:
					text = InBattleDialoguePanel.MemberName((BattleWorldSnapshot)(battleWorldSnapshot), (num5), (0));
					goto IL_0215;
				case 14:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId == 0)
					{
						num2 = -1;
						goto IL_0370;
					}
					num = 7;
					break;
				case 15:
					text = "我";
					goto IL_0215;
				case 13:
					text = InBattleDialoguePanel.MemberName((BattleWorldSnapshot)(battleWorldSnapshot), (num3), (0));
					goto IL_0215;
				case 5:
					self.LastSpeakerName = ((TMP_Text)(((InBattleDialoguePanelBase)(this)).u_ComNameTextMeshProUGUI)).text;
					text3 = ((DialogueText)(dialogueTextCfg)).Dialogue;
					text3 = EscapeCharUtil.ToEscape((string)(text3));
					if (storyComponent != null)
					{
						inBattleDialoguePanel3 = this;
						num = 9;
					}
					else
					{
						inBattleDialoguePanel3 = this;
						num = 6;
					}
					break;
				case 9:
					inBattleDialoguePanel2 = inBattleDialoguePanel3;
					text2 = ((StringReplacer)(storyComponent.StoryStringReplacer)).ReplacePlaceholders((string)(text3));
					goto IL_039a;
				case 6:
					inBattleDialoguePanel2 = inBattleDialoguePanel3;
					text2 = ((DialogueText)(dialogueTextCfg)).Dialogue;
					goto IL_039a;
				case 2:
					num3 = num4;
					num5 = InBattleDialoguePanel.OtherTeamIndex((BattleWorldSnapshot)(battleWorldSnapshot), (num3));
					text = string.Empty;
					switch ((SpeakerPosition)currentSlot)
					{
					case SpeakerPosition.TEAM_2:
						num = 16;
						goto end_IL_0009;
					case SpeakerPosition.SP_SELF:
						num = 15;
						goto end_IL_0009;
					case SpeakerPosition.ENEMY_3:
						num = 17;
						goto end_IL_0009;
					case SpeakerPosition.TEAM_1:
						num = 13;
						goto end_IL_0009;
					case SpeakerPosition.ENEMY_2:
						num = 1;
						goto end_IL_0009;
					case SpeakerPosition.ENEMY_1:
						num = 10;
						goto end_IL_0009;
					case SpeakerPosition.TEAM_3:
						num = 3;
						goto end_IL_0009;
					}
					goto IL_0215;
				default:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((321986866));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (string.IsNullOrEmpty(((DialogueText)(dialogueTextCfg)).SpeakerName) && battleWorldSnapshot != null)
					{
						num = 0;
						break;
					}
					goto IL_014d;
				}
				case 7:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId));
					goto IL_0370;
				case 4:
					{
						inBattleDialoguePanel.dialogueContent = (string)obj;
						((GameObject)(((UnityEngine.Component)(((InBattleDialoguePanelBase)(this)).u_ComClickSkipButton)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((InBattleDialoguePanel)(this)).HandleChoiceButtons((StoryComponent)(storyComponent));
						return;
					}
					IL_039a:
					obj = text2;
					inBattleDialoguePanel = inBattleDialoguePanel2;
					num = 4;
					break;
					IL_0215:
					num = 11;
					break;
					IL_0370:
					num4 = num2;
					num = 2;
					break;
					IL_014d:
					num = 8;
					break;
					IL_022d:
					num = 5;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<HandleChoiceButtons>d__46))]
		private unsafe ETTask HandleChoiceButtons(StoryComponent storyComponent)
		{
			<HandleChoiceButtons>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.storyComponent = storyComponent;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayChoiceButtonsAnimation>d__47))]
		private unsafe ETTask PlayChoiceButtonsAnimation(int maxCount)
		{
			<PlayChoiceButtonsAnimation>d__47 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.maxCount = maxCount;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void TryDisplayText()
		{
			int num = 18;
			bool flag = default;
			bool flag2 = default;
			UIType currentType = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					flag = (byte)(1) != 0;
					goto IL_00d0;
				case 10:
					flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0361;
				case 9:
					if (self.CurrentType != (UIType)(4))
					{
						num = 12;
						break;
					}
					goto IL_0361;
				case 1:
					if (flag & flag2)
					{
						num = 16;
						break;
					}
					goto IL_0281;
				case 13:
					((InBattleDialoguePanel)(this)).PlayArenaText();
					goto IL_01ab;
				case 15:
					currentType = self.CurrentType;
					if (currentType != (UIType)5)
					{
						num = 4;
						break;
					}
					return;
				case 14:
					((InBattleDialoguePanel)(this)).PlayDefaultText();
					goto IL_01ab;
				case 3:
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComCallingBtnUIDOTweenEx)).PlayAnime((string)("Exit"), (943836882), (1913848805));
					return;
				default:
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					if (lastUIType == (UIType)5)
					{
						num = 2;
						break;
					}
					goto IL_00d0;
				case 0:
					((InBattleDialoguePanel)(this)).PlayWaitingText();
					goto IL_01ab;
				case 16:
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComSP_WAITINGUIDOTweenEx)).PlayAnime((string)("StopSpeak"), (943836882), (1913848805));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComCallingBtnUIDOTweenEx)).PlayAnime((string)("Exit"), (943836882), (1671585825));
					self.CallingPhonePickedUp = (byte)(0) != 0;
					if (self.CurrentType == (UIType)3)
					{
						num = 11;
						break;
					}
					goto IL_0281;
				case 4:
					if (currentType != (UIType)(4))
					{
						num = 8;
						break;
					}
					return;
				case 8:
					if (self.CallingPhonePickedUp)
					{
						num = 3;
						break;
					}
					return;
				case 7:
					if (lastUIType == (UIType)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 9;
						break;
					}
					goto IL_0361;
				case 2:
					if (self.CurrentType != (UIType)5)
					{
						num = 17;
						break;
					}
					goto IL_00d0;
				case 11:
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComMiddleAreaUIDOTweenEx)).PlayAnime((string)("TEAM_move_to_middle"), (943836882), (1913848805));
					goto IL_0281;
				case 12:
					if (self.CallingPhonePickedUp)
					{
						num = 10;
						break;
					}
					goto IL_0361;
				case 17:
					if (self.CallingPhonePickedUp)
					{
						num = 5;
						break;
					}
					goto IL_00d0;
				case 6:
					{
						currentType = self.CurrentType;
						switch (ExprUtility.Subtract(((int)currentType), (3)))
						{
						case 0:
							num = 14;
							goto end_IL_0007;
						case 1:
							num = 13;
							goto end_IL_0007;
						case 2:
							num = 0;
							goto end_IL_0007;
						}
						goto IL_01ab;
					}
					IL_01ab:
					num = 15;
					break;
					IL_0281:
					num = 6;
					break;
					IL_00d0:
					num = 7;
					break;
					IL_0361:
					num = 1;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private unsafe bool SetUpAvatars()
		{
			int num = 10;
			ref BattleWorldTeam reference2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num7 = default;
			int num11 = default;
			int num8 = default;
			int num2 = default;
			int num10 = default;
			int num3 = default;
			int num13 = default;
			int num4 = default;
			ref BattleWorldTeam reference = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
			int num6 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 13:
					reference2 = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num7));
					num11 = 0;
					num8 = 0;
					goto IL_032b;
				case 21:
					if (num2 >= 0)
					{
						num = 5;
						break;
					}
					goto IL_02ef;
				default:
					num = ((storyComponent == null) ? 6 : 14);
					break;
				case 8:
				{
					ref BattleWorldUnit reference3 = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num10));
					FP guard = reference3.Guard;
					FP guardMax = reference3.GuardMax;
					((Image)(teamHpList[num3])).fillAmount = ((float)((guard) / (guardMax)));
					Log.LogInfo((string)("当前角色：{0} 当前血量 {1} 最大血量 {2}"), (string)(InBattleDialoguePanel.UnitDisplayName(in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3)))), (guard), (guardMax));
					goto IL_0428;
				}
				case 7:
					num11 += ExprUtility.Xor((-2097817526), (-2097817525));
					num8 += 1;
					goto IL_032b;
				case 4:
					if (num8 < reference2.MemberCount)
					{
						num = 1;
						break;
					}
					goto IL_02a5;
				case 9:
					if (num3 >= playerModelList.Count)
					{
						goto IL_02ef;
					}
					num = 15;
					break;
				case 18:
				{
					ref BattleWorldUnit reference4 = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num13));
					Log.LogInfo((string)("当前角色：{0} 当前血量 {1} 最大血量 {2}"), (string)(InBattleDialoguePanel.UnitDisplayName(in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference4)))), (reference4.Guard), (reference4.GuardMax));
					goto IL_0313;
				}
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
				{
					int num12 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2)), (num8));
					GameObject gameObject2 = ((StoryComponent)(storyComponent)).GetInBattleCharacterGameObject((8 + num11));
					((YIUI3DDisplayExtend)(enemyDisplayList[num11])).Show((GameObject)(gameObject2), (string)(""));
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((num12), out num13))
					{
						num = 18;
						break;
					}
					goto IL_0313;
				}
				case 11:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId == 0)
					{
						num5 = -1;
						goto IL_0535;
					}
					num = 16;
					break;
				case 20:
					num3 += 1;
					num4 = ExprUtility.Add((num4), (1));
					goto IL_02fb;
				case 14:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((1237156));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					num = ((battleWorldSnapshot != null) ? 11 : 19);
					break;
				}
				case 1:
					if (num11 < enemyDisplayList.Count)
					{
						num = 2;
						break;
					}
					goto IL_02a5;
				case 15:
				{
					int num9 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num4));
					GameObject gameObject = ((StoryComponent)(storyComponent)).GetInBattleCharacterGameObject((5 + num3));
					((GameObject)(gameObject)).layer = (LayerMask.NameToLayer((string)("YIUI3DLayer")));
					UI3DDisplay uI3DDisplay = playerModelList[num3];
					((StoryComponent)(storyComponent)).GetInBattleModelOffset((ExprUtility.Add((5), (num3))), out vector, out vector2);
					((UI3DDisplay)(uI3DDisplay)).SetCameraOffset((vector));
					((YIUI3DDisplayExtend)(playerDisplayList[num3])).Show((GameObject)(gameObject), (string)(""));
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((num9), out num10))
					{
						num = 8;
						break;
					}
					goto IL_0428;
				}
				case 3:
					if (num7 >= 0)
					{
						num = 13;
						break;
					}
					goto IL_02a5;
				case 19:
					return (byte)(0) != 0;
				case 12:
					if (num4 < reference.MemberCount)
					{
						num = 9;
						break;
					}
					goto IL_02ef;
				case 17:
					num2 = num6;
					num7 = InBattleDialoguePanel.OtherTeamIndex((BattleWorldSnapshot)(battleWorldSnapshot), (num2));
					if (self.CurrentType == (UIType)(4))
					{
						num = 3;
						break;
					}
					goto IL_02a5;
				case 16:
					num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId));
					goto IL_0535;
				case 5:
					reference = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2));
					num3 = 0;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02fb;
				case 0:
					{
						return (byte)(1) != 0;
					}
					IL_032b:
					num = 4;
					break;
					IL_02a5:
					num = 21;
					break;
					IL_0428:
					num = 20;
					break;
					IL_02fb:
					num = 12;
					break;
					IL_0535:
					num6 = num5;
					num = 17;
					break;
					IL_02ef:
					num = 0;
					break;
					IL_0313:
					num = 7;
					break;
				}
			}
		}

		private static int OtherTeamIndex(BattleWorldSnapshot snapshot, int myIndex)
		{
			if (snapshot != null)
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						if (num2 != myIndex)
						{
							num = 3;
							continue;
						}
						goto IL_003c;
					case 5:
						if (num2 < ((BattleWorldSnapshot)(snapshot)).TeamCount)
						{
							num = 2;
							continue;
						}
						return -1;
					case 0:
						num2 += 1;
						goto IL_0044;
					case 3:
						if (((BattleWorldSnapshot)(snapshot)).TeamAt((num2)).TeamId != 0)
						{
							return num2;
						}
						goto IL_003c;
					case 4:
						{
							num2 = 0;
							goto IL_0044;
						}
						IL_003c:
						num = 0;
						continue;
						IL_0044:
						num = 5;
						continue;
					}
					if (myIndex >= 0)
					{
						num = 4;
						continue;
					}
					break;
				}
			}
			return -1;
		}

		private unsafe static string MemberName(BattleWorldSnapshot snapshot, int teamIndex, int memberIndex)
		{
			if (snapshot != null)
			{
				int num = 2;
				ref BattleWorldTeam reference = default;
				int num3 = default;
				object result = default;
				while (true)
				{
					string text;
					switch (num)
					{
					case 1:
						reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((teamIndex));
						if ((uint)memberIndex >= (uint)reference.MemberCount)
						{
							return string.Empty;
						}
						num = 0;
						continue;
					case 4:
						text = string.Empty;
						goto IL_00ee;
					case 3:
						text = InBattleDialoguePanel.UnitDisplayName(in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num3)))));
						if (text == null)
						{
							result = text;
							num = 4;
							continue;
						}
						goto IL_00ee;
					case 0:
					{
						int num2 = ((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (memberIndex));
						if (!((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((num2), out num3))
						{
							return string.Empty;
						}
						num = 3;
						continue;
					}
					case 5:
						{
							return (string)result;
						}
						IL_00ee:
						result = text;
						num = 5;
						continue;
					}
					if (teamIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					break;
				}
			}
			return string.Empty;
		}

		private static string UnitDisplayName(in BattleWorldUnit unit)
		{
			CUnit cUnit = default;
						goto __obf_state_580_default;
			__obf_state_580_default:
				if (unit.Type != (EEntityType)(4))
				{
					goto __obf_state_580_0;
				}
				return "导演";
			__obf_state_580_0:
				cUnit = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((unit.ConfigId));
				if (cUnit != null)
				{
					goto __obf_state_580_2;
				}
				return string.Empty;
			__obf_state_580_2:
				return ((CUnit)(cUnit)).Name;


		}

		private void SetLastDialogueStatus()
		{
			int num = 1;
			UIDOTweenEx uIDOTweenEx3 = default;
			object obj = default;
			UIDOTweenEx uIDOTweenEx2 = default;
			UIType currentType = default;
			while (true)
			{
				UIDOTweenEx uIDOTweenEx4;
				string text;
				switch (num)
				{
				case 12:
					((Transform)(((InBattleDialoguePanelBase)(this)).u_ComSP_WAITINGRectTransform)).SetLocalScale((1913848805), (1913848805), (1908845755));
					num = ((!self.CallingPhonePickedUp) ? 6 : 4);
					break;
				case 5:
					((UIDOTweenEx)(uIDOTweenEx3)).SetState((string)(obj));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComEnemyAreaUIDOTweenEx)).SetState((string)("Hide"));
					num = (self.CallingPhonePickedUp ? 10 : 2);
					break;
				case 0:
					uIDOTweenEx4 = uIDOTweenEx2;
					text = "Out";
					goto IL_0323;
				case 3:
					num = ((currentType != (UIType)5) ? 7 : 8);
					break;
				case 9:
					uIDOTweenEx4 = uIDOTweenEx2;
					text = "In";
					goto IL_0323;
				default:
					currentType = self.CurrentType;
					((GameObject)(((UnityEngine.Component)(((InBattleDialoguePanelBase)(this)).u_ComOptionsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num = ((currentType == (UIType)(4)) ? 12 : 3);
					break;
				case 6:
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComCallingBtnUIDOTweenEx)).SetState((string)("Out"));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComMiddleAreaUIDOTweenEx)).SetState((string)("Normal"));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComEnemyAreaUIDOTweenEx)).SetState((string)("Hide"));
					goto IL_026b;
				case 7:
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComCallingBtnUIDOTweenEx)).SetState((string)("Out"));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComEnemyAreaUIDOTweenEx)).SetState((string)("Hide"));
					goto IL_026b;
				case 10:
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComSP_WAITINGUIDOTweenEx)).SetState((string)("Speak"));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComMiddleAreaUIDOTweenEx)).SetState((string)("LeftNormal"));
					goto IL_026b;
				case 8:
				{
					UIDOTweenEx uIDOTweenEx = ((InBattleDialoguePanelBase)(this)).u_ComCallingBtnUIDOTweenEx;
					if (!self.CallingPhonePickedUp)
					{
						uIDOTweenEx2 = uIDOTweenEx;
						num = 0;
					}
					else
					{
						uIDOTweenEx2 = uIDOTweenEx;
						num = 9;
					}
					break;
				}
				case 4:
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComCallingBtnUIDOTweenEx)).SetState((string)("PickUp"));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComMiddleAreaUIDOTweenEx)).SetState((string)("LeftWithEnemy"));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComEnemyAreaUIDOTweenEx)).SetState((string)("Speaking"));
					goto IL_026b;
				case 2:
					((Transform)(((InBattleDialoguePanelBase)(this)).u_ComSP_WAITINGRectTransform)).SetLocalScale((1913848805), (1913848805), (1908845755));
					((UIDOTweenEx)(((InBattleDialoguePanelBase)(this)).u_ComMiddleAreaUIDOTweenEx)).SetState((string)("Normal"));
					goto IL_026b;
				case 11:
					{
						Dictionary<SpeakerPosition, RectTransform>.Enumerator enumerator = speakerList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									}
									break;
								}
								((Transform)(enumerator.Current.Value)).SetLocalScale((1908845755), (1908845755), (1908845755));
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_026b:
					num = 11;
					break;
					IL_0323:
					obj = text;
					uIDOTweenEx3 = uIDOTweenEx4;
					num = 5;
					break;
				}
			}
		}

		private void SetCommunicationStatus(bool needAnim = false)
		{
			switch (0)
			{
			default:
			{
				Dictionary<SpeakerPosition, CommuStatus>.Enumerator enumerator = commuStatusDict.GetEnumerator();
				try
				{
					int num2 = default;
					CommuStatus value = default;
					KeyValuePair<SpeakerPosition, CommuStatus> current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							int num3;
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							case 6:
								num = ((ExprUtility.And((num2), (needAnim ? 1 : 0)) == 0) ? 3 : 4);
								continue;
							case 2:
								num3 = 1;
								goto IL_012c;
							case 5:
								num3 = ((value == (CommuStatus)ExprUtility.Add((2018297415), (-2018297411))) ? 1 : 0);
								goto IL_012c;
							case 3:
								Log.LogInfo((string)("通讯状态轨道 说话位置{0}, 状态{1}"), (SpeakerPosition)((int)current.Key), (CommuStatus)((int)current.Value));
								break;
							case 4:
								Log.LogInfo((string)("通讯状态轨道 说话位置{0} 播放离线动画"), (SpeakerPosition)((int)current.Key));
								break;
							default:
								{
									current = enumerator.Current;
									value = current.Value;
									num = ((value != (CommuStatus)5) ? 5 : 2);
									continue;
								}
								IL_012c:
								num2 = num3;
								num = 6;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}
}
