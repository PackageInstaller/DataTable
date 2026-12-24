namespace VGame.YIUI.BlackScreenLoading
{
	public abstract class BlackScreenLoadingPanelBase : BasePanel
	{
		public const string PkgName = "BlackScreenLoading";

		public const string ResName = "BlackScreenLoadingPanel";

		public const string ResLoadPath = "VGameUI/BlackScreenLoading/Prefabs/BlackScreenLoadingPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComBlackScreenLoadingPanelUIAnimationAdapter { get; private set; }

		public CanvasGroup u_ComW_TransitionCanvasGroup { get; private set; }

		protected sealed override void UIBind()
		{
			((BlackScreenLoadingPanelBase)(this)).u_ComBlackScreenLoadingPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComBlackScreenLoadingPanelUIAnimationAdapter")));
			((BlackScreenLoadingPanelBase)(this)).u_ComW_TransitionCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComW_TransitionCanvasGroup")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
