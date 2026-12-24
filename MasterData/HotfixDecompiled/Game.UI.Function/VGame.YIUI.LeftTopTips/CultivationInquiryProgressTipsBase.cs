namespace VGame.YIUI.LeftTopTips
{
	public abstract class CultivationInquiryProgressTipsBase : BaseComponent
	{
		public const string PkgName = "LeftTopTips";

		public const string ResName = "CultivationInquiryProgressTips";

		public const string ResLoadPath = "VGameUI/LeftTopTips/Prefabs/DependentRes/CultivationInquiryProgressTips.prefab";

		public RectTransform u_ComSection_3RectTransform { get; private set; }

		public RectTransform u_ComSection_2RectTransform { get; private set; }

		public RectTransform u_ComSection_1RectTransform { get; private set; }

		public RectTransform u_ComSectionRectTransform { get; private set; }

		public CanvasGroup u_ComCultivationInquiryProgressTipsCanvasGroup { get; private set; }

		public Animator u_ComCultivationInquiryProgressTipsAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationInquiryProgressTipsBase)(this)).u_ComSection_3RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSection_3RectTransform")));
			((CultivationInquiryProgressTipsBase)(this)).u_ComSection_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSection_2RectTransform")));
			((CultivationInquiryProgressTipsBase)(this)).u_ComSection_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSection_1RectTransform")));
			((CultivationInquiryProgressTipsBase)(this)).u_ComSectionRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSectionRectTransform")));
			((CultivationInquiryProgressTipsBase)(this)).u_ComCultivationInquiryProgressTipsCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComCultivationInquiryProgressTipsCanvasGroup")));
			((CultivationInquiryProgressTipsBase)(this)).u_ComCultivationInquiryProgressTipsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationInquiryProgressTipsAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
