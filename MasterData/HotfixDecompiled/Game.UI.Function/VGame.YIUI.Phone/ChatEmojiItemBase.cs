namespace VGame.YIUI.Phone
{
	public abstract class ChatEmojiItemBase : BaseComponent
	{
		public const string PkgName = "Phone";

		public const string ResName = "ChatEmojiItem";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatEmojiItem.prefab";

		public TextMeshProUGUI u_ComTxtNameTextMeshProUGUI { get; private set; }

		public RawImage u_ComImgHeadRawImage { get; private set; }

		public UISpineController u_ComUISpineControllerUISpineController { get; private set; }

		protected sealed override void UIBind()
		{
			((ChatEmojiItemBase)(this)).u_ComTxtNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtNameTextMeshProUGUI")));
			((ChatEmojiItemBase)(this)).u_ComImgHeadRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComImgHeadRawImage")));
			((ChatEmojiItemBase)(this)).u_ComUISpineControllerUISpineController = (UISpineController)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UISpineController>((string)("u_ComUISpineControllerUISpineController")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
