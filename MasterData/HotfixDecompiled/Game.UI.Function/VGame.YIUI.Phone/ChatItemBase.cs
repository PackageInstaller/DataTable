namespace VGame.YIUI.Phone
{
	public abstract class ChatItemBase : BaseComponent
	{
		public const string PkgName = "Phone";

		public const string ResName = "ChatItem";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatItem.prefab";

		public TextMeshProUGUI u_ComTxt_ChatTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxtIsReadTextMeshProUGUI { get; private set; }

		public RawImage u_ComRawImgHeadRawImage { get; private set; }

		public LayoutElement u_ComChatItemLayoutElement { get; private set; }

		public RectTransform u_ComImgChatBGRectTransform { get; private set; }

		public RectTransform u_ComHeadbgRectTransform { get; private set; }

		public Animator u_ComChatItemAnimator { get; private set; }

		public Image u_ComImg_WarningImage { get; private set; }

		protected sealed override void UIBind()
		{
			((ChatItemBase)(this)).u_ComTxt_ChatTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ChatTextMeshProUGUI")));
			((ChatItemBase)(this)).u_ComTxtIsReadTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtIsReadTextMeshProUGUI")));
			((ChatItemBase)(this)).u_ComRawImgHeadRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComRawImgHeadRawImage")));
			((ChatItemBase)(this)).u_ComChatItemLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComChatItemLayoutElement")));
			((ChatItemBase)(this)).u_ComImgChatBGRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImgChatBGRectTransform")));
			((ChatItemBase)(this)).u_ComHeadbgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComHeadbgRectTransform")));
			((ChatItemBase)(this)).u_ComChatItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComChatItemAnimator")));
			((ChatItemBase)(this)).u_ComImg_WarningImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_WarningImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
