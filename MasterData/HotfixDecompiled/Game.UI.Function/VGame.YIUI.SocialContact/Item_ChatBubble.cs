namespace VGame.YIUI.SocialContact
{
	public sealed class Item_ChatBubble : Item_ChatBubbleBase
	{
		private ZoneChatInfoMsg _chatMsg;

		private bool _isSelfMessage;

		private ulong _selfPlayerId;

		public bool IsSelfMessage => _isSelfMessage;

		protected override void Initialize()
		{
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
		}

		public void SetData(ZoneChatInfoMsg chatMsg, ulong selfPlayerId)
		{
			int num = 4;
			Item_ChatBubble item_ChatBubble3 = default;
			Item_ChatBubble item_ChatBubble6 = default;
			ZoneChatRoleInfoMsg zoneChatRoleInfoMsg2 = default;
			Item_ChatBubble item_ChatBubble4 = default;
			ulong? num4 = default;
			Item_ChatBubble item_ChatBubble = default;
			int isSelfMessage = default;
			while (true)
			{
				Item_ChatBubble item_ChatBubble7;
				ulong? num5;
				Item_ChatBubble item_ChatBubble2;
				int num2;
				switch (num)
				{
				default:
					_chatMsg = chatMsg;
					_selfPlayerId = selfPlayerId;
					if (chatMsg == null)
					{
						item_ChatBubble3 = this;
						num = 0;
					}
					else
					{
						item_ChatBubble3 = this;
						num = 2;
					}
					break;
				case 5:
					item_ChatBubble7 = item_ChatBubble6;
					num5 = null;
					goto IL_00eb;
				case 6:
					item_ChatBubble7 = item_ChatBubble6;
					num5 = ((ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg2)).PlayerId;
					goto IL_00eb;
				case 2:
				{
					Item_ChatBubble item_ChatBubble5 = item_ChatBubble3;
					ZoneChatRoleInfoMsg zoneChatRoleInfoMsg = ((ZoneChatInfoMsg)(chatMsg)).Sender;
					if (zoneChatRoleInfoMsg == null)
					{
						zoneChatRoleInfoMsg2 = zoneChatRoleInfoMsg;
						item_ChatBubble6 = item_ChatBubble5;
						num = 5;
					}
					else
					{
						zoneChatRoleInfoMsg2 = zoneChatRoleInfoMsg;
						item_ChatBubble6 = item_ChatBubble5;
						num = 6;
					}
					break;
				}
				case 3:
				{
					item_ChatBubble2 = item_ChatBubble4;
					ulong? num3 = num4;
					num2 = ExprUtility.And(((num3.GetValueOrDefault() == selfPlayerId) ? 1 : 0), (num3.HasValue ? 1 : 0));
					goto IL_00fa;
				}
				case 0:
					item_ChatBubble2 = item_ChatBubble3;
					num2 = 0;
					goto IL_00fa;
				case 1:
					{
						item_ChatBubble._isSelfMessage = (byte)isSelfMessage != 0;
						((Item_ChatBubble)(this)).RefreshUI();
						return;
					}
					IL_00fa:
					isSelfMessage = num2;
					item_ChatBubble = item_ChatBubble2;
					num = 1;
					break;
					IL_00eb:
					num4 = num5;
					item_ChatBubble4 = item_ChatBubble7;
					num = 3;
					break;
				}
			}
		}

		private void RefreshUI()
		{
			int num = 12;
			string text2 = default;
			string text = default;
			UIStateBinder uIStateBinder3 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			object obj2 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num3;
				TextMeshProUGUI textMeshProUGUI3;
				string text3;
				TextMeshProUGUI textMeshProUGUI4;
				string text4;
				switch (num)
				{
				case 17:
					((TMP_Text)(((Item_ChatBubbleBase)(this)).u_ComU_SelfChatItemMsg_TimeHour)).text = (string)(text2);
					return;
				case 5:
				{
					DateTime localDateTime = DateTimeOffset.FromUnixTimeSeconds(((ZoneChatInfoMsg)(_chatMsg)).SendTime).LocalDateTime;
					text = localDateTime.ToString("yyyy年MM月dd日");
					text2 = localDateTime.ToString("HH:mm");
					num = ((!_isSelfMessage) ? 20 : 18);
					break;
				}
				case 10:
					uIStateBinder2 = uIStateBinder3;
					num3 = 1;
					goto IL_03bc;
				case 14:
					textMeshProUGUI3 = textMeshProUGUI2;
					text3 = string.Empty;
					goto IL_03dc;
				default:
					if (_chatMsg == null)
					{
						return;
					}
					num = 19;
					break;
				case 21:
					uIStateBinder2 = uIStateBinder3;
					num3 = 0;
					goto IL_03bc;
				case 11:
					((TMP_Text)(((Item_ChatBubbleBase)(this)).u_ComU_FriendChatItemMsg_TimeHour)).text = (string)(text2);
					return;
				case 19:
					if ((UnityEngine.Object)(((Item_ChatBubbleBase)(this)).u_ComU_ChatBubbleUIStateBinder) != (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_00e3;
				case 4:
					textMeshProUGUI4 = textMeshProUGUI;
					text4 = string.Empty;
					goto IL_03fc;
				case 18:
					if ((UnityEngine.Object)(((Item_ChatBubbleBase)(this)).u_ComU_SelfChatItemMsg) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0163;
				case 9:
					if ((UnityEngine.Object)(((Item_ChatBubbleBase)(this)).u_ComU_SelfChatItemMsg_TimeYear) != (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_016f;
				case 13:
				{
					UIStateBinder uIStateBinder4 = ((Item_ChatBubbleBase)(this)).u_ComU_ChatBubbleUIStateBinder;
					if (!_isSelfMessage)
					{
						uIStateBinder3 = uIStateBinder4;
						num = 21;
					}
					else
					{
						uIStateBinder3 = uIStateBinder4;
						num = 10;
					}
					break;
				}
				case 20:
					if ((UnityEngine.Object)(((Item_ChatBubbleBase)(this)).u_ComU_FriendChatItemMsg) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_00cb;
				case 3:
					textMeshProUGUI4 = ((Item_ChatBubbleBase)(this)).u_ComU_FriendChatItemMsg;
					text4 = ((ZoneChatInfoMsg)(_chatMsg)).Content;
					if (text4 == null)
					{
						obj = text4;
						textMeshProUGUI = textMeshProUGUI4;
						num = 4;
						break;
					}
					goto IL_03fc;
				case 2:
					textMeshProUGUI3 = ((Item_ChatBubbleBase)(this)).u_ComU_SelfChatItemMsg;
					text3 = ((ZoneChatInfoMsg)(_chatMsg)).Content;
					if (text3 == null)
					{
						obj2 = text3;
						textMeshProUGUI2 = textMeshProUGUI3;
						num = 14;
						break;
					}
					goto IL_03dc;
				case 7:
					((TMP_Text)(((Item_ChatBubbleBase)(this)).u_ComU_FriendChatItemMsg_TimeYear)).text = (string)(text);
					goto IL_036b;
				case 0:
					((TMP_Text)(textMeshProUGUI2)).text = (string)(obj2);
					goto IL_0163;
				case 16:
					((TMP_Text)(((Item_ChatBubbleBase)(this)).u_ComU_SelfChatItemMsg_TimeYear)).text = (string)(text);
					goto IL_016f;
				case 15:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					goto IL_00cb;
				case 8:
					if ((UnityEngine.Object)(((Item_ChatBubbleBase)(this)).u_ComU_SelfChatItemMsg_TimeHour) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					return;
				case 6:
					((UIStateBinder)(uIStateBinder)).ApplyState((num2));
					goto IL_00e3;
				case 22:
					if ((UnityEngine.Object)(((Item_ChatBubbleBase)(this)).u_ComU_FriendChatItemMsg_TimeYear) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_036b;
				case 1:
					{
						if ((UnityEngine.Object)(((Item_ChatBubbleBase)(this)).u_ComU_FriendChatItemMsg_TimeHour) != (UnityEngine.Object)(null))
						{
							num = 11;
							break;
						}
						return;
					}
					IL_00e3:
					num = 5;
					break;
					IL_036b:
					num = 1;
					break;
					IL_00cb:
					num = 22;
					break;
					IL_03dc:
					obj2 = text3;
					textMeshProUGUI2 = textMeshProUGUI3;
					num = 0;
					break;
					IL_016f:
					num = 8;
					break;
					IL_03bc:
					num2 = num3;
					uIStateBinder = uIStateBinder2;
					num = 6;
					break;
					IL_0163:
					num = 9;
					break;
					IL_03fc:
					obj = text4;
					textMeshProUGUI = textMeshProUGUI4;
					num = 15;
					break;
				}
			}
		}

		public ZoneChatInfoMsg GetData()
		{
			return _chatMsg;
		}
	}
}
