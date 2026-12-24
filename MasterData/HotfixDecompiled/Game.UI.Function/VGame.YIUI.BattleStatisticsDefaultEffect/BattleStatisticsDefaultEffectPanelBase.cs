namespace VGame.YIUI.BattleStatisticsDefaultEffect
{
	public abstract class BattleStatisticsDefaultEffectPanelBase : BasePanel
	{
		public const string PkgName = "BattleStatisticsDefaultEffect";

		public const string ResName = "BattleStatisticsDefaultEffectPanel";

		public const string ResLoadPath = "VGameUI/BattleStatisticsDefaultEffect/Prefabs/BattleStatisticsDefaultEffectPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComBattleStatisticsDefaultEffectPanelUIAnimationAdapter { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((BattleStatisticsDefaultEffectPanelBase)(this)).u_ComBattleStatisticsDefaultEffectPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComBattleStatisticsDefaultEffectPanelUIAnimationAdapter")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
