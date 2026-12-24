namespace VGame.YIUI.BeforeBattleAnimation
{
	public abstract class BeforeBattleAnimationPanelBase : BasePanel
	{
		public const string PkgName = "BeforeBattleAnimation";

		public const string ResName = "BeforeBattleAnimationPanel";

		public const string ResLoadPath = "VGameUI/BeforeBattleAnimation/Prefabs/BeforeBattleAnimationPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 1;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public Animator u_ComPanelAnimator { get; private set; }

		public CanvasGroup u_ComPnl_LoadingCanvasGroup { get; private set; }

		public CanvasGroup u_ComPanel_vx_01CanvasGroup { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((BeforeBattleAnimationPanelBase)(this)).u_ComPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPanelAnimator")));
			((BeforeBattleAnimationPanelBase)(this)).u_ComPnl_LoadingCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComPnl_LoadingCanvasGroup")));
			((BeforeBattleAnimationPanelBase)(this)).u_ComPanel_vx_01CanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComPanel_vx_01CanvasGroup")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
