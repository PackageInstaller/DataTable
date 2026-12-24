namespace VGame.YIUI.PureWhite
{
	public abstract class PureWhitePanelBase : BasePanel
	{
		public const string PkgName = "PureWhite";

		public const string ResName = "PureWhitePanel";

		public const string ResLoadPath = "VGameUI/PureWhite/Prefabs/PureWhitePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public Animator u_ComPanelAnimator { get; private set; }

		public CanvasGroup u_ComPanelCanvasGroup { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((PureWhitePanelBase)(this)).u_ComPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPanelAnimator")));
			((PureWhitePanelBase)(this)).u_ComPanelCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComPanelCanvasGroup")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
