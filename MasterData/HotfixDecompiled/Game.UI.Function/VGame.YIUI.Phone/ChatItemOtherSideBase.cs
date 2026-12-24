namespace VGame.YIUI.Phone
{
	public abstract class ChatItemOtherSideBase : BaseComponent
	{
		public const string PkgName = "Phone";

		public const string ResName = "ChatItemOtherSide";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatItemOtherSide.prefab";

		public TextMeshProUGUI u_ComTxtNameTextMeshProUGUI { get; private set; }

		public RawImage u_ComAaronRawImage { get; private set; }

		public TextMeshProUGUI u_ComTxtChatMsgTextMeshProUGUI { get; private set; }

		public RectTransform u_ComChatBGRectTransform { get; private set; }

		public LayoutElement u_ComChatItemOtherSideLayoutElement { get; private set; }

		public Animator u_ComChatItemOtherSideAnimator { get; private set; }

		public RawImage u_ComImgwanringRawImage { get; private set; }

		public UIDataValueBool u_DataReject { get; private set; }

		protected sealed override void UIBind()
		{
			((ChatItemOtherSideBase)(this)).u_ComTxtNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtNameTextMeshProUGUI")));
			((ChatItemOtherSideBase)(this)).u_ComAaronRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComAaronRawImage")));
			((ChatItemOtherSideBase)(this)).u_ComTxtChatMsgTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtChatMsgTextMeshProUGUI")));
			((ChatItemOtherSideBase)(this)).u_ComChatBGRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComChatBGRectTransform")));
			((ChatItemOtherSideBase)(this)).u_ComChatItemOtherSideLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComChatItemOtherSideLayoutElement")));
			((ChatItemOtherSideBase)(this)).u_ComChatItemOtherSideAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComChatItemOtherSideAnimator")));
			((ChatItemOtherSideBase)(this)).u_ComImgwanringRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComImgwanringRawImage")));
			((ChatItemOtherSideBase)(this)).u_DataReject = (UIDataValueBool)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueBool>((string)("u_DataReject")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
