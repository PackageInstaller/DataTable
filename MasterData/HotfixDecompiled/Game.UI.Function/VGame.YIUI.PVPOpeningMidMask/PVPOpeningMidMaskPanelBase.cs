namespace VGame.YIUI.PVPOpeningMidMask
{
	public abstract class PVPOpeningMidMaskPanelBase : BasePanel
	{
		public const string PkgName = "PVPOpeningMidMask";

		public const string ResName = "PVPOpeningMidMaskPanel";

		public const string ResLoadPath = "VGameUI/PVPOpeningMidMask/Prefabs/PVPOpeningMidMaskPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(0);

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
