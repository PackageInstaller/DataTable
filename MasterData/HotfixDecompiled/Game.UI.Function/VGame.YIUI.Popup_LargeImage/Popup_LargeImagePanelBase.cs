namespace VGame.YIUI.Popup_LargeImage
{
	public abstract class Popup_LargeImagePanelBase : BasePanel
	{
		public const string PkgName = "Popup_LargeImage";

		public const string ResName = "Popup_LargeImagePanel";

		public const string ResLoadPath = "VGameUI/Popup_LargeImage/Prefabs/Popup_LargeImagePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public VGame.YIUI.Common.Popup_LargeImage u_UIPopup_LargeImage { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((Popup_LargeImagePanelBase)(this)).u_UIPopup_LargeImage = (Popup_LargeImage)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Popup_LargeImage>((string)("Popup_LargeImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
