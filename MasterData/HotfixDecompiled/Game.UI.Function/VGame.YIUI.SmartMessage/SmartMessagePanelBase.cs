namespace VGame.YIUI.SmartMessage
{
	public abstract class SmartMessagePanelBase : BasePanel
	{
		public const string PkgName = "SmartMessage";

		public const string ResName = "SmartMessagePanel";

		public const string ResLoadPath = "VGameUI/SmartMessage/Prefabs/SmartMessagePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		protected sealed override void UIBind()
		{
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
