namespace VGame.YIUI.PVPOpeningSideMask
{
	public abstract class PVPOpeningSideMaskPanelBase : BasePanel
	{
		public const string PkgName = "PVPOpeningSideMask";

		public const string ResName = "PVPOpeningSideMaskPanel";

		public const string ResLoadPath = "VGameUI/PVPOpeningSideMask/Prefabs/PVPOpeningSideMaskPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(1);

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		protected sealed override void UIBind()
		{
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
