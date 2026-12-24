namespace VGame.YIUI.Common
{
	public abstract class CommonStatusTipsBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "CommonStatusTips";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/CommonStatusTips.prefab";

		public TextMeshProUGUI u_ComText_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_DescriptionTextMeshProUGUI { get; private set; }

		public Animator u_ComCommonStatusTipsAnimator { get; private set; }

		public TextMeshProUGUI u_ComTxt_StatusTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNameRectTransform { get; private set; }

		public UIStateBinder u_ComArrowDirection { get; private set; }

		protected sealed override void UIBind()
		{
			((CommonStatusTipsBase)(this)).u_ComText_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_NameTextMeshProUGUI")));
			((CommonStatusTipsBase)(this)).u_ComText_DescriptionTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_DescriptionTextMeshProUGUI")));
			((CommonStatusTipsBase)(this)).u_ComCommonStatusTipsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCommonStatusTipsAnimator")));
			((CommonStatusTipsBase)(this)).u_ComTxt_StatusTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_StatusTextMeshProUGUI")));
			((CommonStatusTipsBase)(this)).u_ComNameRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNameRectTransform")));
			((CommonStatusTipsBase)(this)).u_ComArrowDirection = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComArrowDirection")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
