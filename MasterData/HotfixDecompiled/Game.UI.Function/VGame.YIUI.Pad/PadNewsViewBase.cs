namespace VGame.YIUI.Pad
{
	public abstract class PadNewsViewBase : BaseView
	{
		public const string PkgName = "Pad";

		public const string ResName = "PadNewsView";

		public const string ResLoadPath = "VGameUI/Pad/Prefabs/PadNewsView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public VerticalLayoutGroup u_ComContentVerticalLayoutGroup { get; private set; }

		public Image u_ComImg_TabImage { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public UIButton u_ComBtn_ExitUIButton { get; private set; }

		public AdPictureItem u_UIAdPictureItem { get; private set; }

		protected sealed override void UIBind()
		{
			((PadNewsViewBase)(this)).u_ComContentVerticalLayoutGroup = (VerticalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VerticalLayoutGroup>((string)("u_ComContentVerticalLayoutGroup")));
			((PadNewsViewBase)(this)).u_ComImg_TabImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_TabImage")));
			((PadNewsViewBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((PadNewsViewBase)(this)).u_ComBtn_ExitUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ExitUIButton")));
			((PadNewsViewBase)(this)).u_UIAdPictureItem = (AdPictureItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<AdPictureItem>((string)("AdPictureItem")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
