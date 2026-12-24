namespace VGame.YIUI.Common
{
	public abstract class Panel_SmallTipsBase : BaseComponent
	{
		public enum EWidth
		{
			Small,
			Big,
			Mid
		}

		public const string PkgName = "Common";

		public const string ResName = "Panel_SmallTips";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Panel_SmallTips.prefab";

		public UIAnimationAdapter u_ComPanel_SmallTipsUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComWidth { get; private set; }

		public TextMeshProUGUI u_ComTitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComPanel_ListRectTransform { get; private set; }

		public RectTransform u_ComTitleBg_1RectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_WarningTextMeshProUGUI { get; private set; }

		public RectTransform u_ComDescriptionRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Panel_SmallTipsBase)(this)).u_ComPanel_SmallTipsUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComPanel_SmallTipsUIAnimationAdapter")));
			((Panel_SmallTipsBase)(this)).u_ComWidth = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComWidth")));
			((Panel_SmallTipsBase)(this)).u_ComTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTitleTextMeshProUGUI")));
			((Panel_SmallTipsBase)(this)).u_ComPanel_ListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_ListRectTransform")));
			((Panel_SmallTipsBase)(this)).u_ComTitleBg_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTitleBg_1RectTransform")));
			((Panel_SmallTipsBase)(this)).u_ComTxt_WarningTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_WarningTextMeshProUGUI")));
			((Panel_SmallTipsBase)(this)).u_ComDescriptionRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDescriptionRectTransform")));
			((Panel_SmallTipsBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateWidth(EWidth stateEnum)
		{
			((UIStateBinder)(((Panel_SmallTipsBase)(this)).u_ComWidth)).ApplyState(((int)stateEnum));
		}
	}
}
