namespace VGame.YIUI.Phone
{
	public abstract class ChatImageItemBase : BaseComponent
	{
		public const string PkgName = "Phone";

		public const string ResName = "ChatImageItem";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatImageItem.prefab";

		public RawImage u_ComImgHeadRawImage { get; private set; }

		public UIButton u_ComBtnButton { get; private set; }

		public TextMeshProUGUI u_ComTxtNameTextMeshProUGUI { get; private set; }

		public Image u_ComImgImage { get; private set; }

		protected sealed override void UIBind()
		{
			((ChatImageItemBase)(this)).u_ComImgHeadRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComImgHeadRawImage")));
			((ChatImageItemBase)(this)).u_ComBtnButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnButton")));
			((ChatImageItemBase)(this)).u_ComTxtNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtNameTextMeshProUGUI")));
			((ChatImageItemBase)(this)).u_ComImgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImgImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
