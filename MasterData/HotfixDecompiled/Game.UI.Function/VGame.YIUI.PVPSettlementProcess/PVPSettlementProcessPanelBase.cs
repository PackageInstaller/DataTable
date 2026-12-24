namespace VGame.YIUI.PVPSettlementProcess
{
	public abstract class PVPSettlementProcessPanelBase : BasePanel
	{
		public const string PkgName = "PVPSettlementProcess";

		public const string ResName = "PVPSettlementProcessPanel";

		public const string ResLoadPath = "VGameUI/PVPSettlementProcess/Prefabs/PVPSettlementProcessPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
