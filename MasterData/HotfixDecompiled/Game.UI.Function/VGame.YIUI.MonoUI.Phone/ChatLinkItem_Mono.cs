namespace VGame.YIUI.MonoUI.Phone
{
	public class ChatLinkItem_Mono : VGameMonoUIBase, IChatItem
	{
		public const string ResPath = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatLinkItem_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "ChatLinkItem";

		public TextMeshProUGUI u_ComTxtNameTextMeshProUGUI;

		public RawImage u_ComImgLinkRawImage;

		public TextMeshProUGUI u_ComTxtLinkNameTextMeshProUGUI;

		public TextMeshProUGUI u_ComTxtLinkContentTextMeshProUGUI;

		public TextMeshProUGUI u_ComTxtSourceNameTextMeshProUGUI;

		public RawImage u_ComImgSourceRawImage;

		public RawImage u_ComImgHeadRawImage;

		public UIButton u_ComChatLinkItemButton;

		private YIUI_PhoneComponent yIUI_PhoneComponent;

		public ChatItemData ChatItemData { get; set; }

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(u_ComChatLinkItemButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickLink)));
		}

		private void OnClickLink()
		{
			int num = 3;
			SendLinkNode sendLinkNode = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					sendLinkNode = ((ChatLinkItem_Mono)(this)).GetWaitingLinkNode();
					num = ((sendLinkNode == null) ? 5 : 4);
					break;
				case 4:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_PhoneLinkClickScanObject
					{
						ChatItemId = ((ChatLinkItem_Mono)(this)).ChatItemData.ID,
						PhotoTag = ((ChatLinkItem_Mono)(this)).ChatItemData.linkPreviewImg,
						PhotoOrientation = (int)sendLinkNode.photoOrientation,
						PlayOpenAnim = sendLinkNode.playPhotoOpenAnim
					}));
					return;
				case 0:
					num = ((((ChatLinkItem_Mono)(this)).ChatItemData.linkType == (1)) ? 1 : 2);
					break;
				case 5:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((ExprUtility.Add((2047166158), (-1956531945))));
					UIHelper.ShowTips((string)("当前无法跳转该链接"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				default:
					if (((ChatLinkItem_Mono)(this)).ChatItemData == null)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					yIUI_PhoneComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>();
					((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(yIUI_PhoneComponent)).LinkPreviewProperty)).SetValueAndForceNotify((ChatItemData)(((ChatLinkItem_Mono)(this)).ChatItemData));
					return;
				}
			}
		}

		private SendLinkNode GetWaitingLinkNode()
		{
			int num = 4;
			object obj5 = default;
			Scene scene = default;
			SendLinkNode sendLinkNode = default;
			object obj10 = default;
			object obj9 = default;
			object obj2 = default;
			object obj3 = default;
			while (true)
			{
				object obj7;
				object obj6;
				object obj;
				switch (num)
				{
				case 11:
					obj7 = null;
					goto IL_0115;
				case 10:
					obj6 = ((StoryPhoneComponent)(obj5)).CurrentPhoneNode;
					goto IL_0162;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 11;
					}
					else
					{
						scene = clientScene;
						num = 0;
					}
					break;
				}
				case 2:
					obj6 = null;
					goto IL_0162;
				case 9:
					obj = null;
					goto IL_013b;
				case 1:
					if (((Node)(sendLinkNode)).GetUID64() == ((ChatLinkItem_Mono)(this)).ChatItemData.ID)
					{
						num = 5;
						break;
					}
					goto IL_00e0;
				case 6:
					sendLinkNode = obj10 as SendLinkNode;
					if (sendLinkNode != null)
					{
						num = 1;
						break;
					}
					goto IL_00e0;
				case 8:
				{
					object obj8 = obj9;
					if (obj8 == null)
					{
						obj2 = obj8;
						num = 9;
					}
					else
					{
						obj2 = obj8;
						num = 7;
					}
					break;
				}
				case 0:
					obj7 = ((Entity)(scene)).GetComponent<StoryComponent>();
					goto IL_0115;
				case 3:
				{
					object obj4 = obj3;
					if (obj4 == null)
					{
						obj5 = obj4;
						num = 2;
					}
					else
					{
						obj5 = obj4;
						num = 10;
					}
					break;
				}
				case 5:
					if (sendLinkNode._onLinkClickScanHandler == null)
					{
						goto IL_00e0;
					}
					return sendLinkNode;
				case 7:
					{
						obj = ((Entity)(obj2)).GetComponent<StoryPhoneComponent>();
						goto IL_013b;
					}
					IL_013b:
					obj3 = obj;
					num = 3;
					break;
					IL_0115:
					obj9 = obj7;
					num = 8;
					break;
					IL_0162:
					obj10 = obj6;
					num = 6;
					break;
					IL_00e0:
					return null;
				}
			}
		}

		public void OnRelease()
		{
		}

		public void SetData()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ChatLinkItem_Mono)(this)).ChatItemData == null)
					{
						return;
					}
					break;
				case 0:
					((TMP_Text)(u_ComTxtLinkNameTextMeshProUGUI)).text = (string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(((ChatLinkItem_Mono)(this)).ChatItemData.titleTxt))));
					((TMP_Text)(u_ComTxtLinkContentTextMeshProUGUI)).text = (string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(((ChatLinkItem_Mono)(this)).ChatItemData.ShareTxt))));
					((TMP_Text)(u_ComTxtSourceNameTextMeshProUGUI)).text = (string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(((ChatLinkItem_Mono)(this)).ChatItemData.ShareSourceTxt))));
					PhoneHelper.SetFriendName((TextMeshProUGUI)(u_ComTxtNameTextMeshProUGUI), (DirectoryFriend)(((ChatLinkItem_Mono)(this)).ChatItemData.directory));
					PhoneHelper.SetAvatar((RawImage)(u_ComImgHeadRawImage), (DirectoryFriend)(((ChatLinkItem_Mono)(this)).ChatItemData.directory), (string)("ChatLinkItem_Mono"), (((byte)(0))) != 0);
					VGame.YIUI.TextureLoader.SetTextureSync((RawImage)(u_ComImgSourceRawImage), (string)(((ChatLinkItem_Mono)(this)).ChatItemData.ShareSourceImg), (string)("ChatLinkItem_Mono"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					VGame.YIUI.TextureLoader.SetTextureSync((RawImage)(u_ComImgLinkRawImage), (string)(((ChatLinkItem_Mono)(this)).ChatItemData.Img), (string)("ChatLinkItem_Mono"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				num = 0;
			}
		}

		public float GetSize()
		{
			return ((RectTransform)(((VGameMonoUIBase)(this)).OwnerRectTransform)).sizeDelta.y;
		}

		public void UpdateSize(float height)
		{
		}

		public void SetIdx(int idx)
		{
		}
	}
}
