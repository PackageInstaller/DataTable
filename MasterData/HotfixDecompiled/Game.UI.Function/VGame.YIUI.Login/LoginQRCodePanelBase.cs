namespace VGame.YIUI.Login
{
	public abstract class LoginQRCodePanelBase : BasePanel
	{
		public const string PkgName = "Login";

		public const string ResName = "LoginQRCodePanel";

		public const string ResLoadPath = "VGameUI/Login/Prefabs/LoginQRCodePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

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
