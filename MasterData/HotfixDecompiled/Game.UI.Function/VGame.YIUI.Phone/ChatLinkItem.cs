namespace VGame.YIUI.Phone
{
	public sealed class ChatLinkItem : ChatLinkItemBase, IUIBasePoolable, IChatItem
	{
		private YIUI_PhoneComponent yIUI_PhoneComponent;

		public ChatItemData ChatItemData { get; set; }

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((ChatLinkItemBase)(this)).u_ComChatLinkItemButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickLink)));
		}

		private void OnClickLink()
		{
			int num = 5;
			SendLinkNode sendLinkNode = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((ChatLinkItem)(this)).ChatItemData.linkType != ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 2);
					break;
				default:
					if (((ChatLinkItem)(this)).ChatItemData == null)
					{
						return;
					}
					num = 4;
					break;
				case 3:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_PhoneLinkClickScanObject
					{
						ChatItemId = ((ChatLinkItem)(this)).ChatItemData.ID,
						PhotoTag = ((ChatLinkItem)(this)).ChatItemData.linkPreviewImg,
						PhotoOrientation = (int)sendLinkNode.photoOrientation,
						PlayOpenAnim = sendLinkNode.playPhotoOpenAnim
					}));
					return;
				case 1:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((127920441));
					UIHelper.ShowTips((string)("当前无法跳转该链接"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 2:
					sendLinkNode = ((ChatLinkItem)(this)).GetWaitingLinkNode();
					num = ((sendLinkNode == null) ? 1 : 3);
					break;
				case 0:
					yIUI_PhoneComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>();
					((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(yIUI_PhoneComponent)).LinkPreviewProperty)).SetValueAndForceNotify((ChatItemData)(((ChatLinkItem)(this)).ChatItemData));
					return;
				}
			}
		}

		private SendLinkNode GetWaitingLinkNode()
		{
			int num = 6;
			object obj9 = default;
			object obj10 = default;
			SendLinkNode sendLinkNode = default;
			Scene scene = default;
			object obj7 = default;
			object obj4 = default;
			object obj5 = default;
			while (true)
			{
				object obj;
				object obj2;
				object obj3;
				switch (num)
				{
				case 7:
				{
					object obj8 = obj9;
					if (obj8 == null)
					{
						obj10 = obj8;
						num = 9;
					}
					else
					{
						obj10 = obj8;
						num = 5;
					}
					break;
				}
				case 11:
					if (((Node)(sendLinkNode)).GetUID64() == ((ChatLinkItem)(this)).ChatItemData.ID)
					{
						num = 0;
						break;
					}
					goto IL_00dd;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 1;
					}
					else
					{
						scene = clientScene;
						num = 10;
					}
					break;
				}
				case 0:
					if (sendLinkNode._onLinkClickScanHandler == null)
					{
						goto IL_00dd;
					}
					return sendLinkNode;
				case 1:
					obj = null;
					goto IL_0115;
				case 5:
					obj2 = ((StoryPhoneComponent)(obj10)).CurrentPhoneNode;
					goto IL_0162;
				case 4:
					obj3 = null;
					goto IL_013b;
				case 3:
				{
					object obj6 = obj7;
					if (obj6 == null)
					{
						obj4 = obj6;
						num = 4;
					}
					else
					{
						obj4 = obj6;
						num = 2;
					}
					break;
				}
				case 8:
					sendLinkNode = obj5 as SendLinkNode;
					if (sendLinkNode != null)
					{
						num = 11;
						break;
					}
					goto IL_00dd;
				case 2:
					obj3 = ((Entity)(obj4)).GetComponent<StoryPhoneComponent>();
					goto IL_013b;
				case 9:
					obj2 = null;
					goto IL_0162;
				case 10:
					{
						obj = ((Entity)(scene)).GetComponent<StoryComponent>();
						goto IL_0115;
					}
					IL_00dd:
					return null;
					IL_013b:
					obj9 = obj3;
					num = 7;
					break;
					IL_0162:
					obj5 = obj2;
					num = 8;
					break;
					IL_0115:
					obj7 = obj;
					num = 3;
					break;
				}
			}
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

		public void OnRelease()
		{
		}

		public void SetData()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ChatLinkItem)(this)).ChatItemData == null)
					{
						return;
					}
					break;
				case 1:
					((TMP_Text)(((ChatLinkItemBase)(this)).u_ComTxtLinkNameTextMeshProUGUI)).text = (string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(((ChatLinkItem)(this)).ChatItemData.titleTxt))));
					((TMP_Text)(((ChatLinkItemBase)(this)).u_ComTxtLinkContentTextMeshProUGUI)).text = (string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(((ChatLinkItem)(this)).ChatItemData.ShareTxt))));
					((TMP_Text)(((ChatLinkItemBase)(this)).u_ComTxtSourceNameTextMeshProUGUI)).text = (string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(((ChatLinkItem)(this)).ChatItemData.ShareSourceTxt))));
					PhoneHelper.SetFriendName((TextMeshProUGUI)(((ChatLinkItemBase)(this)).u_ComTxtNameTextMeshProUGUI), (DirectoryFriend)(((ChatLinkItem)(this)).ChatItemData.directory));
					PhoneHelper.SetAvatar((RawImage)(((ChatLinkItemBase)(this)).u_ComImgHeadRawImage), (DirectoryFriend)(((ChatLinkItem)(this)).ChatItemData.directory), (string)("ChatLinkItem"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					VGame.YIUI.TextureLoader.SetTextureSync((RawImage)(((ChatLinkItemBase)(this)).u_ComImgSourceRawImage), (string)(((ChatLinkItem)(this)).ChatItemData.ShareSourceImg), (string)("ChatLinkItem"), (((byte)(0))) != 0);
					VGame.YIUI.TextureLoader.SetTextureSync((RawImage)(((ChatLinkItemBase)(this)).u_ComImgLinkRawImage), (string)(((ChatLinkItem)(this)).ChatItemData.Img), (string)("ChatLinkItem"), (((byte)(0))) != 0);
					return;
				}
				num = 1;
			}
		}

		public float GetSize()
		{
			return ((RectTransform)(OwnerRectTransform)).sizeDelta.y;
		}

		public void UpdateSize(float height)
		{
		}

		public void SetIdx(int idx)
		{
		}
	}
}
