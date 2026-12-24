namespace VGame.YIUI.Phone
{
	public abstract class PhoneLinkPreviewBase : BaseComponent
	{
		public const string PkgName = "Phone";

		public const string ResName = "PhoneLinkPreview";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/PhoneLinkPreview.prefab";

		public RectTransform u_ComImageLoadingRectTransform { get; private set; }

		public RawImage u_ComPreviewImgRawImage { get; private set; }

		public TextMeshProUGUI u_ComText_TitleNameTextMeshProUGUI { get; private set; }

		public UIButton u_ComButton_CloseButton { get; private set; }

		protected sealed override void UIBind()
		{
			((PhoneLinkPreviewBase)(this)).u_ComImageLoadingRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImageLoadingRectTransform")));
			((PhoneLinkPreviewBase)(this)).u_ComPreviewImgRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComPreviewImgRawImage")));
			((PhoneLinkPreviewBase)(this)).u_ComText_TitleNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_TitleNameTextMeshProUGUI")));
			((PhoneLinkPreviewBase)(this)).u_ComButton_CloseButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_CloseButton")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
