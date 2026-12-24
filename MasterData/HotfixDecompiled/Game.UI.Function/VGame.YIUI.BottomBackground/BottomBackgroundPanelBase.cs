namespace VGame.YIUI.BottomBackground
{
	public abstract class BottomBackgroundPanelBase : BasePanel
	{
		public const string PkgName = "BottomBackground";

		public const string ResName = "BottomBackgroundPanel";

		public const string ResLoadPath = "VGameUI/BottomBackground/Prefabs/BottomBackgroundPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)5;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public Animator u_ComPanelAnimator { get; private set; }

		public Image u_ComImageImage { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((BottomBackgroundPanelBase)(this)).u_ComPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPanelAnimator")));
			((BottomBackgroundPanelBase)(this)).u_ComImageImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImageImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
