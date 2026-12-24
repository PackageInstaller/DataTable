namespace VGame.YIUI.FaultExit
{
	public abstract class SystemErrorPanelBase : BasePanel
	{
		public const string PkgName = "FaultExit";

		public const string ResName = "SystemErrorPanel";

		public const string ResLoadPath = "VGameUI/FaultExit/Prefabs/SystemErrorPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public Animator u_ComFaultExitPanelAnimator { get; private set; }

		public Animator u_ComPnl_BgAnimator { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((SystemErrorPanelBase)(this)).u_ComFaultExitPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComFaultExitPanelAnimator")));
			((SystemErrorPanelBase)(this)).u_ComPnl_BgAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPnl_BgAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
