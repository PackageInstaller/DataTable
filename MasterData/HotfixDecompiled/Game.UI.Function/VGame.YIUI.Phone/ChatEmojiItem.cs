namespace VGame.YIUI.Phone
{
	public sealed class ChatEmojiItem : ChatEmojiItemBase, IUIBasePoolable, IChatItem
	{
		private float scale = -1446002369;

		public ChatItemData ChatItemData { get; set; }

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

		public void OnRelease()
		{
		}

		public void SetData()
		{
						goto __obf_state_400_default;
			__obf_state_400_default:
				if (((ChatEmojiItem)(this)).ChatItemData != null)
				{
					goto __obf_state_400_0;
				}
				return;
			__obf_state_400_0:
				if (((ChatEmojiItem)(this)).ChatItemData.EmojiId == 0)
				{
					return;
				}
				goto __obf_state_400_2;
			__obf_state_400_2:
				{
					Emoji emoji = ((TbEmoji)(((Tables)(CfgManager.tables)).TbEmoji)).Get((((ChatEmojiItem)(this)).ChatItemData.EmojiId));
					((UISpineController)(((ChatEmojiItemBase)(this)).u_ComUISpineControllerUISpineController)).Play((SpineType)(0), (string)(((Emoji)(emoji)).Atlas), (string)(((Emoji)(emoji)).AnimName), (((byte)(1))) != 0, (scale), (scale), (0));
					PhoneHelper.SetAvatar((RawImage)(((ChatEmojiItemBase)(this)).u_ComImgHeadRawImage), (DirectoryFriend)(((ChatEmojiItem)(this)).ChatItemData.directory), (string)("ChatEmojiItem"), (((byte)(0))) != 0);
					PhoneHelper.SetFriendName((TextMeshProUGUI)(((ChatEmojiItemBase)(this)).u_ComTxtNameTextMeshProUGUI), (DirectoryFriend)(((ChatEmojiItem)(this)).ChatItemData.directory));
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(OwnerRectTransform));
					return;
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
