namespace VGame.YIUI.CommonTransition
{
	public abstract class CommonTransitionPanelBase : BasePanel
	{
		public const string PkgName = "CommonTransition";

		public const string ResName = "CommonTransitionPanel";

		public const string ResLoadPath = "VGameUI/CommonTransition/Prefabs/CommonTransitionPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public Animator u_ComTransitionAnimator { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((CommonTransitionPanelBase)(this)).u_ComTransitionAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComTransitionAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
