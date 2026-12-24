namespace VGame.YIUI.BattleSettleLoading
{
	public abstract class BattleSettleLoadingPanelBase : BasePanel
	{
		public const string PkgName = "BattleSettleLoading";

		public const string ResName = "BattleSettleLoadingPanel";

		public const string ResLoadPath = "VGameUI/BattleSettleLoading/Prefabs/BattleSettleLoadingPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)ExprUtility.Xor((-2097817526), (-2097817525));

		public override EPanelOption PanelOption => (EPanelOption)36;

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((BattleSettleLoadingPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
