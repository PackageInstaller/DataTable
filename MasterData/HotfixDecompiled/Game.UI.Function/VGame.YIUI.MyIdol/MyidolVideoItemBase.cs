namespace VGame.YIUI.MyIdol
{
	public abstract class MyidolVideoItemBase : BaseComponent
	{
		public const string PkgName = "MyIdol";

		public const string ResName = "MyidolVideoItem";

		public const string ResLoadPath = "VGameUI/MyIdol/Prefabs/Items/MyidolVideoItem.prefab";

		public RectTransform u_ComShortVideoItemRectTransform { get; private set; }

		public CanvasGroup u_ComShortVideoItemCanvasGroup { get; private set; }

		public RectTransform u_ComVideoRectTransform { get; private set; }

		public RawImage u_ComVideoRawImage { get; private set; }

		protected sealed override void UIBind()
		{
			((MyidolVideoItemBase)(this)).u_ComShortVideoItemRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComShortVideoItemRectTransform")));
			((MyidolVideoItemBase)(this)).u_ComShortVideoItemCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComShortVideoItemCanvasGroup")));
			((MyidolVideoItemBase)(this)).u_ComVideoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComVideoRectTransform")));
			((MyidolVideoItemBase)(this)).u_ComVideoRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComVideoRawImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
