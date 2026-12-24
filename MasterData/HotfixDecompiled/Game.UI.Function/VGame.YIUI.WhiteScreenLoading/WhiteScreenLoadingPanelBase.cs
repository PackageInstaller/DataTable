namespace VGame.YIUI.WhiteScreenLoading
{
	public abstract class WhiteScreenLoadingPanelBase : BasePanel
	{
		public const string PkgName = "WhiteScreenLoading";

		public const string ResName = "WhiteScreenLoadingPanel";

		public const string ResLoadPath = "VGameUI/WhiteScreenLoading/Prefabs/WhiteScreenLoadingPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public Animator u_ComWhiteScreenLoadingPanelAnimator { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((WhiteScreenLoadingPanelBase)(this)).u_ComWhiteScreenLoadingPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComWhiteScreenLoadingPanelAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
