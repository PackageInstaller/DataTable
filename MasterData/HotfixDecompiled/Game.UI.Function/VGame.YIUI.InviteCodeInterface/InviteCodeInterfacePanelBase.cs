namespace VGame.YIUI.InviteCodeInterface
{
	public abstract class InviteCodeInterfacePanelBase : BasePanel
	{
		public const string PkgName = "InviteCodeInterface";

		public const string ResName = "InviteCodeInterfacePanel";

		public const string ResLoadPath = "VGameUI/InviteCodeInterface/Prefabs/InviteCodeInterfacePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public TextMeshProUGUI u_ComTxt_CodeTextMeshProUGUI { get; private set; }

		public Popup_Inbattle_Tips u_UIPopup_Inbattle_Tips { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((InviteCodeInterfacePanelBase)(this)).u_ComTxt_CodeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CodeTextMeshProUGUI")));
			((InviteCodeInterfacePanelBase)(this)).u_UIPopup_Inbattle_Tips = (Popup_Inbattle_Tips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Popup_Inbattle_Tips>((string)("Popup_Inbattle_Tips")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
