namespace VGame.YIUI.Phone
{
	public abstract class ChatLinkItemBase : BaseComponent
	{
		public const string PkgName = "Phone";

		public const string ResName = "ChatLinkItem";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatLinkItem.prefab";

		public TextMeshProUGUI u_ComTxtNameTextMeshProUGUI { get; private set; }

		public RawImage u_ComImgLinkRawImage { get; private set; }

		public TextMeshProUGUI u_ComTxtLinkNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxtLinkContentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxtSourceNameTextMeshProUGUI { get; private set; }

		public RawImage u_ComImgSourceRawImage { get; private set; }

		public RawImage u_ComImgHeadRawImage { get; private set; }

		public UIButton u_ComChatLinkItemButton { get; private set; }

		protected sealed override void UIBind()
		{
			((ChatLinkItemBase)(this)).u_ComTxtNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtNameTextMeshProUGUI")));
			((ChatLinkItemBase)(this)).u_ComImgLinkRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComImgLinkRawImage")));
			((ChatLinkItemBase)(this)).u_ComTxtLinkNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtLinkNameTextMeshProUGUI")));
			((ChatLinkItemBase)(this)).u_ComTxtLinkContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtLinkContentTextMeshProUGUI")));
			((ChatLinkItemBase)(this)).u_ComTxtSourceNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtSourceNameTextMeshProUGUI")));
			((ChatLinkItemBase)(this)).u_ComImgSourceRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComImgSourceRawImage")));
			((ChatLinkItemBase)(this)).u_ComImgHeadRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComImgHeadRawImage")));
			((ChatLinkItemBase)(this)).u_ComChatLinkItemButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComChatLinkItemButton")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
