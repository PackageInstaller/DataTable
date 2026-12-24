namespace VGame.YIUI.CommonSkip
{
	public sealed class DialogueItem : DialogueItemBase
	{
		private int _conversationID;

		private DialogueText _cfg;

		private ulong _sndInstanceId;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_StopLogVoice>)(new Action<Evt_StopLogVoice>(OnStopLogVoice)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_StopLogVoice>)(new Action<Evt_StopLogVoice>(OnStopLogVoice)));
			((DialogueItem)(this)).StopVoice();
		}

		protected override void OnDestroy()
		{
		}

		private void StopVoice()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_sndInstanceId != 0L)
					{
						break;
					}
					return;
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((_sndInstanceId), (((byte)(1))) != 0);
					return;
				}
				num = 1;
			}
		}

		public void UpdateData(ConversationData conversationData)
		{
			int num = 12;
			string text4 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			object obj = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI7 = default;
			object obj3 = default;
			object obj4 = default;
			TextMeshProUGUI textMeshProUGUI5 = default;
			int choiceIndex = default;
			object obj2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI8;
				string text5;
				TextMeshProUGUI textMeshProUGUI6;
				string text3;
				TextMeshProUGUI textMeshProUGUI4;
				string text2;
				TextMeshProUGUI textMeshProUGUI;
				string text;
				switch (num)
				{
				case 29:
					if ((UnityEngine.Object)(((DialogueItemBase)(this)).u_ComTxt_nameTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_0493;
				case 11:
					if (!(UnityEngine.Object)(((DialogueItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 25;
					break;
				case 1:
					if (!string.IsNullOrEmpty(text4))
					{
						num = 13;
						break;
					}
					goto IL_028f;
				case 31:
					((TMP_Text)(textMeshProUGUI2)).text = (string)(obj);
					goto IL_0493;
				case 13:
					text4 = Regex.Replace((string)(text4), (string)("<color=#fffd76><b>.*?</b></color>"), (string)(string.Empty), (RegexOptions)(16));
					goto IL_028f;
				default:
					_conversationID = conversationData.ConversationId;
					_cfg = ((TbDialogue)(((Tables)(CfgManager.tables)).TbDialogue)).Get((_conversationID), (cfg.ip_character.IPCharacterEnum)(0));
					num = ((_cfg == null) ? 0 : 15);
					break;
				case 15:
					num = ((conversationData.ConversationType == ConversationType.Normal) ? 29 : 6);
					break;
				case 6:
					if (conversationData.ConversationType == (ConversationType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 7;
						break;
					}
					goto IL_029a;
				case 27:
					if (string.IsNullOrEmpty(((DialogueText)(_cfg)).WwiseID))
					{
						goto IL_0119;
					}
					num = 28;
					break;
				case 3:
					text4 = ((DialogueText)(_cfg)).Dialogue;
					if (((DialogueText)(_cfg)).UI == (UIType)7)
					{
						num = 1;
						break;
					}
					goto IL_028f;
				case 25:
					((TMP_Text)(((DialogueItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI)).text = (string)(string.Empty);
					return;
				case 5:
					textMeshProUGUI8 = textMeshProUGUI3;
					text5 = string.Empty;
					goto IL_05bd;
				case 17:
					((TMP_Text)(textMeshProUGUI7)).text = (string)(obj3);
					goto IL_029a;
				case 14:
					((TMP_Text)(((DialogueItemBase)(this)).u_ComTxt_nameTextMeshProUGUI)).text = (string)(string.Empty);
					goto IL_00a8;
				case 16:
					if (conversationData.ConversationType != (ConversationType)(1))
					{
						num = 27;
						break;
					}
					goto IL_0119;
				case 22:
					textMeshProUGUI6 = textMeshProUGUI7;
					text3 = string.Empty;
					goto IL_0581;
				case 21:
					textMeshProUGUI4 = ((DialogueItemBase)(this)).u_ComTxt_nameTextMeshProUGUI;
					text2 = EscapeCharUtil.ToEscape((string)("{selfname}"));
					if (text2 == null)
					{
						obj4 = text2;
						textMeshProUGUI5 = textMeshProUGUI4;
						num = 26;
						break;
					}
					goto IL_059f;
				case 0:
					if ((UnityEngine.Object)(((DialogueItemBase)(this)).u_ComTxt_nameTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_00a8;
				case 2:
					if ((UnityEngine.Object)(((DialogueItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_029a;
				case 24:
					((TMP_Text)(textMeshProUGUI5)).text = (string)(obj4);
					goto IL_0124;
				case 19:
					if (choiceIndex >= ((DialogueText)(_cfg)).Choices.Count)
					{
						return;
					}
					num = 4;
					break;
				case 4:
				{
					CDialogueChoice cDialogueChoice = ((DialogueText)(_cfg)).Choices[choiceIndex];
					textMeshProUGUI8 = ((DialogueItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI;
					text5 = EscapeCharUtil.ToEscape((string)(((CDialogueChoice)(cDialogueChoice)).ChoiceContent));
					if (text5 == null)
					{
						obj2 = text5;
						textMeshProUGUI3 = textMeshProUGUI8;
						num = 5;
						break;
					}
					goto IL_05bd;
				}
				case 18:
					textMeshProUGUI = ((DialogueItemBase)(this)).u_ComTxt_nameTextMeshProUGUI;
					text = EscapeCharUtil.ToEscape((string)(((DialogueText)(_cfg)).SpeakerName));
					if (text == null)
					{
						obj = text;
						textMeshProUGUI2 = textMeshProUGUI;
						num = 23;
						break;
					}
					goto IL_0563;
				case 8:
					choiceIndex = conversationData.ChoiceIndex;
					if (choiceIndex < 0)
					{
						return;
					}
					num = 19;
					break;
				case 20:
					textMeshProUGUI6 = ((DialogueItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI;
					text3 = EscapeCharUtil.ToEscape((string)(text4));
					if (text3 == null)
					{
						obj3 = text3;
						textMeshProUGUI7 = textMeshProUGUI6;
						num = 22;
						break;
					}
					goto IL_0581;
				case 26:
					textMeshProUGUI4 = textMeshProUGUI5;
					text2 = string.Empty;
					goto IL_059f;
				case 30:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj2);
					goto IL_029a;
				case 9:
					if ((UnityEngine.Object)(((DialogueItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_029a;
				case 10:
					((GameObject)(((UnityEngine.Component)(((DialogueItemBase)(this)).u_ComBtn_loudRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 7:
					if ((UnityEngine.Object)(((DialogueItemBase)(this)).u_ComTxt_nameTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 21;
						break;
					}
					goto IL_0124;
				case 23:
					textMeshProUGUI = textMeshProUGUI2;
					text = string.Empty;
					goto IL_0563;
				case 28:
					{
						((GameObject)(((UnityEngine.Component)(((DialogueItemBase)(this)).u_ComBtn_loudRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
						return;
					}
					IL_0119:
					num = 10;
					break;
					IL_029a:
					num = 16;
					break;
					IL_0563:
					obj = text;
					textMeshProUGUI2 = textMeshProUGUI;
					num = 31;
					break;
					IL_0124:
					num = 9;
					break;
					IL_028f:
					num = 20;
					break;
					IL_059f:
					obj4 = text2;
					textMeshProUGUI5 = textMeshProUGUI4;
					num = 24;
					break;
					IL_0581:
					obj3 = text3;
					textMeshProUGUI7 = textMeshProUGUI6;
					num = 17;
					break;
					IL_0493:
					num = 2;
					break;
					IL_00a8:
					num = 11;
					break;
					IL_05bd:
					obj2 = text5;
					textMeshProUGUI3 = textMeshProUGUI8;
					num = 30;
					break;
				}
			}
		}

		public int GetConversationID()
		{
			return _conversationID;
		}

		protected override void OnEventOnVoiceBtnClickAction()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).Dispatch((default));
			_sndInstanceId = ((VGameAudioManager)(VGameAudioManager.Instance)).PlayVoice((string)(((DialogueText)(_cfg)).WwiseID), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null));
		}

		private void OnStopLogVoice(Evt_StopLogVoice obj)
		{
			((DialogueItem)(this)).StopVoice();
		}
	}
}
