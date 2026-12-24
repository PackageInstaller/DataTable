namespace VGame.YIUI.LeftTopTips
{
	public abstract class CultivationInquiryCompleteTipsBase : BaseComponent
	{
		public const string PkgName = "LeftTopTips";

		public const string ResName = "CultivationInquiryCompleteTips";

		public const string ResLoadPath = "VGameUI/LeftTopTips/Prefabs/DependentRes/CultivationInquiryCompleteTips.prefab";

		public TextMeshProUGUI u_ComText_progressTextMeshProUGUI { get; private set; }

		public CanvasGroup u_ComCultivationInquiryCompleteTipsCanvasGroup { get; private set; }

		public Animator u_ComCultivationInquiryCompleteTipsAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationInquiryCompleteTipsBase)(this)).u_ComText_progressTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_progressTextMeshProUGUI")));
			((CultivationInquiryCompleteTipsBase)(this)).u_ComCultivationInquiryCompleteTipsCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComCultivationInquiryCompleteTipsCanvasGroup")));
			((CultivationInquiryCompleteTipsBase)(this)).u_ComCultivationInquiryCompleteTipsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationInquiryCompleteTipsAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
