namespace VGame.YIUI.Dialogue
{
	public sealed class ChoseButton : ChoseButtonBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Update>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChoseButton <>4__this;

			public int idx;

			public CDialogueChoice data;

			public Action<int, CDialogueChoice> callback;

			public bool isShowSelected;

			public CDialogueChoiceCondition conditionData;

			public bool choiceCanClick;

			public EReviewChoiceBlockReason reviewBlockReason;

			public float pTimeLimit;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChoseButton choseButton = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 8 : 2);
					StoryComponent storyComponent = default;
					Transform transform2 = default;
					int num3 = default;
					Transform transform7 = default;
					Vector3 vector4 = default;
					bool flag = default;
					Transform transform5 = default;
					int num5 = default;
					ETTask eTTask = default;
					string[] array = default;
					Transform transform3 = default;
					Vector3 vector2 = default;
					while (true)
					{
						Transform transform;
						Vector3 vector;
						int num4;
						Transform transform6;
						Vector3 vector3;
						switch (num2)
						{
						case 18:
						{
							string text = EscapeCharUtil.ToEscape((string)(((CDialogueChoice)(data)).ChoiceContent));
							((TMP_Text)(((ChoseButtonBase)(choseButton)).u_ComTextTextMeshProUGUI)).text = (string)(((StringReplacer)(storyComponent.StoryStringReplacer)).ReplacePlaceholders((string)(text)));
							goto IL_0390;
						}
						case 9:
							transform = transform2;
							vector = Vector3.zero;
							goto IL_0762;
						case 7:
							if (num3 == 2)
							{
								num2 = 16;
								continue;
							}
							goto IL_067e;
						case 6:
							((Transform)(transform7)).localScale = (vector4);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComIcon_RepeatSelectedRectTransform)).gameObject)).SetActive(((choseButton._isSelected ? ((byte)1) : ((byte)0))) != 0);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComCannotSelectRectTransform)).gameObject)).SetActive(((((choseButton._isChoiceCanSelect ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
							((ChoseButton)(choseButton)).SetTextColorByType((num3));
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComReplaceCaptainRectTransform)).gameObject)).SetActive((((num3 == (1)) ? ((byte)1) : ((byte)0))) != 0);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComNomalRectTransform)).gameObject)).SetActive((((((num3 == ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComBg_StoryRPRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComTxt_ReplaceCaptainTextMeshProUGUI)).gameObject)).SetActive((((num3 == (1)) ? ((byte)1) : ((byte)0))) != 0);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComIcon_ReplaceCaptainRectTransform)).gameObject)).SetActive(((((num3 == (1)) & flag) ? ((byte)1) : ((byte)0))) != 0);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComTxt_SelectedRewardTextMeshProUGUI)).gameObject)).SetActive((((num3 == 2) ? ((byte)1) : ((byte)0))) != 0);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComIcon_SelectedRewardRectTransform)).gameObject)).SetActive(((((num3 == 2) & flag) ? ((byte)1) : ((byte)0))) != 0);
							((PointerUpDownActive)(((ChoseButtonBase)(choseButton)).u_ComChoseButtonPointerUpDownActive)).Switch((((byte)(1))) != 0);
							storyComponent = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<StoryComponent>();
							if (!string.IsNullOrEmpty(((CDialogueChoice)(data)).ChoiceContent))
							{
								num2 = 11;
								continue;
							}
							goto IL_067e;
						case 1:
							num4 = 0;
							goto IL_0738;
						case 14:
							transform6 = transform5;
							vector3 = Vector3.one;
							break;
						case 13:
						{
							flag = (byte)num5 != 0;
							Transform transform8 = ((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComPoint_nomalRectTransform)).transform;
							if (!((num3 == 0) & flag))
							{
								transform2 = transform8;
								num2 = 9;
							}
							else
							{
								transform2 = transform8;
								num2 = 15;
							}
							continue;
						}
						case 10:
							transform6 = transform5;
							vector3 = Vector3.zero;
							break;
						case 17:
							choseButton.mDownCountFull = pTimeLimit;
							choseButton.mDownCountCur = pTimeLimit;
							goto end_IL_0037;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_067e;
						case 16:
							eTTask = ((ETTask)(((Image)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComIcon_SelectedRewardRectTransform)).GetComponent<Image>())).SetImageSprite((string)(((CDialogueChoice)(data)).ChoiceParam), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_068a;
						case 11:
							array = ((CDialogueChoice)(data)).ChoiceContent.Split((char)(124), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
							num2 = ((array.Length > (1)) ? 0 : 18);
							continue;
						case 0:
						{
							string text2 = array[0];
							string text3 = array[1];
							text2 = EscapeCharUtil.ToEscape((string)(text2));
							text3 = EscapeCharUtil.ToEscape((string)(text3));
							((TMP_Text)(((ChoseButtonBase)(choseButton)).u_ComTextTextMeshProUGUI)).text = (string)(((StringReplacer)(storyComponent.StoryStringReplacer)).ReplacePlaceholders((string)(text2)));
							((TMP_Text)(((ChoseButtonBase)(choseButton)).u_ComTxt_SelectedRewardTextMeshProUGUI)).text = (string)(((StringReplacer)(storyComponent.StoryStringReplacer)).ReplacePlaceholders((string)(text3)));
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComTxt_SelectedRewardTextMeshProUGUI)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComTxt_ReplaceCaptainTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
							goto IL_0390;
						}
						case 4:
							if (pTimeLimit > 1913848805)
							{
								num2 = 17;
								continue;
							}
							goto end_IL_0037;
						default:
							choseButton._idx = idx;
							choseButton._data = data;
							choseButton._callback = callback;
							choseButton._isSelected = isShowSelected;
							choseButton._choiceCondition = conditionData;
							choseButton._isChoiceCanSelect = choiceCanClick;
							choseButton._reviewBlockReason = reviewBlockReason;
							((ChoseButton)(choseButton)).RefreshReviewLock();
							num3 = ((CDialogueChoice)(data)).ChoiceType;
							num2 = (choseButton._isSelected ? 1 : 3);
							continue;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_068a;
						case 3:
							num4 = (choseButton._isChoiceCanSelect ? 1 : 0);
							goto IL_0738;
						case 19:
						{
							((Transform)(transform3)).localScale = (vector2);
							Transform transform4 = ((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComPoint_SelectedRectTransform)).transform;
							if (!((num3 == 0) & flag))
							{
								transform5 = transform4;
								num2 = 10;
							}
							else
							{
								transform5 = transform4;
								num2 = 14;
							}
							continue;
						}
						case 15:
							transform = transform2;
							vector = Vector3.one;
							goto IL_0762;
						case 12:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_0738:
							num5 = num4;
							num2 = 13;
							continue;
							IL_0390:
							num2 = 7;
							continue;
							IL_067e:
							num2 = 4;
							continue;
							IL_068a:
							num2 = 5;
							continue;
							IL_0762:
							vector2 = vector;
							transform3 = transform;
							num2 = 19;
							continue;
						}
						vector4 = vector3;
						transform7 = transform6;
						num2 = 6;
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
		private struct <UpdateDynamic>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChoseButton <>4__this;

			public DynamicChoiceOptionData data;

			public Action<int, CDialogueChoice> callback;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChoseButton choseButton = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							choseButton._idx = data.OptionID;
							choseButton._dynamicOptionId = data.OptionID;
							choseButton._data = null;
							choseButton._callback = callback;
							choseButton._isSelected = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							choseButton._choiceCondition = null;
							choseButton._isChoiceCanSelect = (byte)(1) != 0;
							choseButton._reviewBlockReason = (EReviewChoiceBlockReason)ExprUtility.Multiply((-1691519837), (0));
							((ChoseButton)(choseButton)).RefreshReviewLock();
							((Transform)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComPoint_nomalRectTransform)).transform)).localScale = (Vector3.zero);
							((Transform)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComPoint_SelectedRectTransform)).transform)).localScale = (Vector3.zero);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComIcon_RepeatSelectedRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComCannotSelectRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComReplaceCaptainRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComNomalRectTransform)).gameObject)).SetActive(((((data.SpecialStyle ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComBg_StoryRPRectTransform)).gameObject)).SetActive(((data.SpecialStyle ? ((byte)1) : ((byte)0))) != 0);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComTxt_ReplaceCaptainTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComIcon_ReplaceCaptainRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComTxt_SelectedRewardTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComIcon_SelectedRewardRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((PointerUpDownActive)(((ChoseButtonBase)(choseButton)).u_ComChoseButtonPointerUpDownActive)).Switch((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((ChoseButton)(choseButton)).SetTextColorByType((3));
							((TMP_Text)(((ChoseButtonBase)(choseButton)).u_ComTextTextMeshProUGUI)).text = (string)(EscapeCharUtil.ToEscape((string)(data.Content)));
							if (!string.IsNullOrEmpty(data.Icon))
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0037;
						case 3:
							eTTask = ((ETTask)(((Image)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComIcon_SelectedRewardRectTransform)).GetComponent<Image>())).SetImageSprite((string)(data.Icon), (((byte)(1))) != 0, (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							break;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 0:
							((ETTask)(eTTask)).GetResult();
							((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(choseButton)).u_ComIcon_SelectedRewardRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							goto end_IL_0037;
						}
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

		private float mDownCountFull;

		private float mDownCountCur;

		private int _idx;

		private int _dynamicOptionId = -1;

		private CDialogueChoice _data;

		private CDialogueChoiceCondition _choiceCondition;

		private Action<int, CDialogueChoice> _callback;

		private bool _isSelected;

		private bool _isChoiceCanSelect = (byte)(1) != 0;

		private EReviewChoiceBlockReason _reviewBlockReason;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((ChoseButtonBase)(this)).u_ComChoseButtonButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClick)));
		}

		private void OnClick()
		{
			int num = 8;
			Action<int, CDialogueChoice> action = default;
			Action<int, CDialogueChoice> action2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return;
				case 10:
					num = (_isChoiceCanSelect ? 2 : 9);
					break;
				case 9:
				{
					PopupData popupData = new PopupData
					{
						CloseOnClickBackground = ((byte)(1) != 0),
						ContentText = DialoguePanel.GetChoiceConditionTips((CDialogueChoiceCondition)(_choiceCondition)),
						Style = (MessageBoxStyle)(1)
					};
					TraceRt.ViewEnter((149696800));
					UIHelper.ShowPopup((PopupData)(popupData));
					TraceRt.ViewExit();
					return;
				}
				default:
					num = ((_reviewBlockReason != EReviewChoiceBlockReason.None) ? 4 : 10);
					break;
				case 6:
				{
					Action<int, CDialogueChoice> callback = _callback;
					if (callback == null)
					{
						action = callback;
						num = 3;
					}
					else
					{
						action = callback;
						num = 7;
					}
					break;
				}
				case 4:
					((ChoseButton)(this)).ShowReviewBlockedTip();
					return;
				case 0:
				{
					Action<int, CDialogueChoice> callback2 = _callback;
					if (callback2 == null)
					{
						action2 = callback2;
						num = 5;
					}
					else
					{
						action2 = callback2;
						num = 1;
					}
					break;
				}
				case 1:
					action2(_dynamicOptionId, null);
					return;
				case 2:
					num = ((_dynamicOptionId >= 0) ? 0 : 6);
					break;
				case 5:
					return;
				case 7:
					action(_idx, _data);
					return;
				}
			}
		}

		public void RefreshFillValue(float pFillVal)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!(pFillVal > 1913848805)) ? 2 : 1);
					break;
				case 1:
					((UIPolar)(((ChoseButtonBase)(this)).u_ComDownCountUIPolar)).SetPolarSpeed((pFillVal));
					((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(this)).u_ComDownCountImage)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(this)).u_ComBg_CountdownRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 2:
					((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(this)).u_ComDownCountImage)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(this)).u_ComBg_CountdownRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		private void RefreshReviewLock()
		{
			int num = 2;
			EReviewChoiceBlockReason reviewBlockReason = default;
			string text = default;
			TextMeshProUGUI textMeshProUGUI = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (reviewBlockReason != (EReviewChoiceBlockReason)2)
					{
						text = string.Empty;
						goto IL_002d;
					}
					num = 4;
					break;
				default:
				{
					bool flag = (uint)_reviewBlockReason > (uint)(0);
					((GameObject)(((UnityEngine.Component)(((ChoseButtonBase)(this)).u_ComLockUIAnimationAdapter)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					textMeshProUGUI = ((ChoseButtonBase)(this)).u_ComTextTextMeshProUGUI_1;
					reviewBlockReason = _reviewBlockReason;
					num = ((reviewBlockReason == (EReviewChoiceBlockReason)ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 1);
					break;
				}
				case 3:
					text = Lang.GetText((300737), (((byte)(0))) != 0);
					goto IL_002d;
				case 4:
					text = Lang.GetText((300738), (((byte)(0))) != 0);
					goto IL_002d;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(text);
						return;
					}
					IL_002d:
					num = 0;
					break;
				}
			}
		}

		private void ShowReviewBlockedTip()
		{
			int num = 6;
			EReviewChoiceBlockReason reviewBlockReason = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					reviewBlockReason = _reviewBlockReason;
					num = ((reviewBlockReason != (EReviewChoiceBlockReason)(1)) ? 1 : 4);
					break;
				case 4:
					num3 = 300797;
					goto IL_004c;
				case 0:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_004c;
				case 2:
					num3 = 300798;
					goto IL_004c;
				case 5:
					num2 = num3;
					if (num2 != 0)
					{
						num = 3;
						break;
					}
					return;
				case 1:
					num = ((reviewBlockReason != (EReviewChoiceBlockReason)2) ? 0 : 2);
					break;
				case 3:
					{
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<TipsPanel, string, TipsMode>((string)(Lang.GetText((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (TipsMode)(1), (EWindowOpenOption)(0)))).Coroutine();
						return;
					}
					IL_004c:
					num = 5;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<Update>d__15))]
		public unsafe ETTask Update(int idx, CDialogueChoice data, Action<int, CDialogueChoice> callback, float pTimeLimit, CDialogueChoiceCondition conditionData = null, bool choiceCanClick = true, bool isShowSelected = false, EReviewChoiceBlockReason reviewBlockReason = EReviewChoiceBlockReason.None)
		{
			<Update>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.idx = idx;
			obj.data = data;
			obj.callback = callback;
			obj.pTimeLimit = pTimeLimit;
			obj.conditionData = conditionData;
			obj.choiceCanClick = choiceCanClick;
			obj.isShowSelected = isShowSelected;
			obj.reviewBlockReason = reviewBlockReason;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UpdateDynamic>d__16))]
		public unsafe ETTask UpdateDynamic(DynamicChoiceOptionData data, Action<int, CDialogueChoice> callback)
		{
			<UpdateDynamic>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.callback = callback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetTextColorByType(int type)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Graphic)(((ChoseButtonBase)(this)).u_ComTextTextMeshProUGUI)).color = (Color.black);
					((Graphic)(((ChoseButtonBase)(this)).u_ComTxt_SelectedRewardTextMeshProUGUI)).color = (new Color(1913848805, 1913848805, 1913848805, -1889653745));
					((PointerUpDownChangeColor)(((ChoseButtonBase)(this)).u_ComChoseButtonPointerUpDownChangeColor)).SetColor((Color.black), (Color.black));
					return;
				default:
					num = ((type == (1)) ? 1 : 0);
					break;
				case 0:
					((Graphic)(((ChoseButtonBase)(this)).u_ComTextTextMeshProUGUI)).color = (Color.white);
					((Graphic)(((ChoseButtonBase)(this)).u_ComTxt_SelectedRewardTextMeshProUGUI)).color = (new Color(1908845755, 1908845755, 1908845755, -1889653745));
					((PointerUpDownChangeColor)(((ChoseButtonBase)(this)).u_ComChoseButtonPointerUpDownChangeColor)).SetColor((Color.black), (Color.white));
					((PointerUpDownChangeColor)(((ChoseButtonBase)(this)).u_ComChoseButtonPointerUpDownChangeColor_1)).SetColor((Color.black), (new Color(1908845755, 1908845755, 1908845755, -1889653745)));
					return;
				}
			}
		}
	}
}
