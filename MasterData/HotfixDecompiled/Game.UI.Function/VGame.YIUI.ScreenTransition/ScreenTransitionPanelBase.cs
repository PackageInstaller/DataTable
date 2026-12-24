namespace VGame.YIUI.ScreenTransition
{
	public abstract class ScreenTransitionPanelBase : BasePanel
	{
		public const string PkgName = "ScreenTransition";

		public const string ResName = "ScreenTransitionPanel";

		public const string ResLoadPath = "VGameUI/ScreenTransition/Prefabs/ScreenTransitionPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)2;

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public CanvasGroup u_ComW_TransitionCanvasGroup { get; private set; }

		public RawImage u_ComW_TransitionRawImage { get; private set; }

		public Animator u_ComBgPanel_loadingAnimator { get; private set; }

		public UIStateBinder u_ComUIBinder { get; private set; }

		protected sealed override void UIBind()
		{
			((ScreenTransitionPanelBase)(this)).u_ComW_TransitionCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComW_TransitionCanvasGroup")));
			((ScreenTransitionPanelBase)(this)).u_ComW_TransitionRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComW_TransitionRawImage")));
			((ScreenTransitionPanelBase)(this)).u_ComBgPanel_loadingAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBgPanel_loadingAnimator")));
			((ScreenTransitionPanelBase)(this)).u_ComUIBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComUIBinder")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
