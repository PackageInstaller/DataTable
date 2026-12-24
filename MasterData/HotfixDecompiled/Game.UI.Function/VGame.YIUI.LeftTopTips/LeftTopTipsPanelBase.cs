namespace VGame.YIUI.LeftTopTips
{
	public abstract class LeftTopTipsPanelBase : BasePanel
	{
		public const string PkgName = "LeftTopTips";

		public const string ResName = "LeftTopTipsPanel";

		public const string ResLoadPath = "VGameUI/LeftTopTips/Prefabs/LeftTopTipsPanel.prefab";

		public static string CultivationInquiryCompleteTips = "VGameUI/LeftTopTips/Prefabs/DependentRes/CultivationInquiryCompleteTips.prefab";

		public static string CultivationInquiryProgressTips = "VGameUI/LeftTopTips/Prefabs/DependentRes/CultivationInquiryProgressTips.prefab";

		public static string IconTextTips = "VGameUI/LeftTopTips/Prefabs/DependentRes/IconTextTips.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelOption PanelOption => (EPanelOption)2;

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1637440739), (-1612686977));

		public override EUICategory Category => (EUICategory)2;

		public RectTransform u_ComTipsContainerRectTransform { get; private set; }

		public RectTransform u_ComPoolRectTransform { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(CultivationInquiryCompleteTips);
			lstRes.Add(CultivationInquiryProgressTips);
			lstRes.Add(IconTextTips);
		}

		protected sealed override void UIBind()
		{
			((LeftTopTipsPanelBase)(this)).u_ComTipsContainerRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTipsContainerRectTransform")));
			((LeftTopTipsPanelBase)(this)).u_ComPoolRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPoolRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
