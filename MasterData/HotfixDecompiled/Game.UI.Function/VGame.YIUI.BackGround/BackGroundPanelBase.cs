namespace VGame.YIUI.BackGround
{
	public abstract class BackGroundPanelBase : BasePanel
	{
		public const string PkgName = "BackGround";

		public const string ResName = "BackGroundPanel";

		public const string ResLoadPath = "VGameUI/BackGround/Prefabs/BackGroundPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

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
