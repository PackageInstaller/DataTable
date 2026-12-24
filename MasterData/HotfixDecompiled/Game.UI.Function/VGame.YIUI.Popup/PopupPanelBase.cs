namespace VGame.YIUI.Popup
{
	public abstract class PopupPanelBase : BasePanel
	{
		public const string PkgName = "Popup";

		public const string ResName = "PopupPanel";

		public const string ResLoadPath = "VGameUI/Popup/Prefabs/PopupPanel.prefab";

		public static string Btn_Common_PopupPath = "VGameUI/Common/Prefabs/Item/Btn_Common_Popup.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Xor((-2097817526), (-2097817525));

		protected override float CachePanelTime => 1913848805;

		public VGame.YIUI.Common.CommonPopup u_UICommonPopup { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Btn_Common_PopupPath);
		}

		protected sealed override void UIBind()
		{
			((PopupPanelBase)(this)).u_UICommonPopup = (CommonPopup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CommonPopup>((string)("CommonPopup")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
