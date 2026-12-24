namespace VGame.YIUI.NewbieGuideStyle
{
	public abstract class NewbieGuideStyleItemBase : BaseComponent
	{
		public const string PkgName = "NewbieGuideStyle";

		public const string ResName = "NewbieGuideStyleItem";

		public const string ResLoadPath = "VGameUI/NewbieGuideStyle/Prefabs/DependentRes/NewbieGuideStyleItem.prefab";

		public UIAnimationAdapter u_ComNewbieGuideStyleItemUIAnimationAdapter { get; private set; }

		public RectTransform u_ComTxtRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((NewbieGuideStyleItemBase)(this)).u_ComNewbieGuideStyleItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComNewbieGuideStyleItemUIAnimationAdapter")));
			((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTxtRectTransform")));
			((NewbieGuideStyleItemBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
