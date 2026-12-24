namespace VGame.YIUI.CultivationDaySettlement
{
	public abstract class CultivationDaySettlementPanelBase : BasePanel
	{
		public const string PkgName = "CultivationDaySettlement";

		public const string ResName = "CultivationDaySettlementPanel";

		public const string ResLoadPath = "VGameUI/CultivationDaySettlement/Prefabs/CultivationDaySettlementPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)32;

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComCultivationDaySettlementPanelUIAnimationAdapter { get; private set; }

		public UIAnimationAssistant u_ComRawImage_BgUIDissolve { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationDaySettlementPanelBase)(this)).u_ComCultivationDaySettlementPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationDaySettlementPanelUIAnimationAdapter")));
			((CultivationDaySettlementPanelBase)(this)).u_ComRawImage_BgUIDissolve = (UIAnimationAssistant)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAssistant>((string)("u_ComRawImage_BgUIDissolve")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
