namespace VGame.YIUI.Common
{
	public abstract class Tips_BuffDetailBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Tips_BuffDetail";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Tips_BuffDetail.prefab";

		public UIAnimationAdapter u_ComTips_BuffDetailUIAnimationAdapter { get; private set; }

		public RectTransform u_ComNode_TipsRectTransform { get; private set; }

		public RectTransform u_ComBg_TipsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public ScrollRect u_ComScrollRectScrollRect { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public VerticalLayoutGroup u_ComContentVerticalLayoutGroup { get; private set; }

		protected sealed override void UIBind()
		{
			((Tips_BuffDetailBase)(this)).u_ComTips_BuffDetailUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComTips_BuffDetailUIAnimationAdapter")));
			((Tips_BuffDetailBase)(this)).u_ComNode_TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_TipsRectTransform")));
			((Tips_BuffDetailBase)(this)).u_ComBg_TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_TipsRectTransform")));
			((Tips_BuffDetailBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Tips_BuffDetailBase)(this)).u_ComScrollRectScrollRect = (ScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ScrollRect>((string)("u_ComScrollRectScrollRect")));
			((Tips_BuffDetailBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((Tips_BuffDetailBase)(this)).u_ComContentVerticalLayoutGroup = (VerticalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VerticalLayoutGroup>((string)("u_ComContentVerticalLayoutGroup")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
