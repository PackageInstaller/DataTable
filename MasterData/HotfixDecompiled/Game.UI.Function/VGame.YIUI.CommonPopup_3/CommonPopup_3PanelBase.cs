namespace VGame.YIUI.CommonPopup_3
{
	public abstract class CommonPopup_3PanelBase : BasePanel
	{
		public const string PkgName = "CommonPopup_3";

		public const string ResName = "CommonPopup_3Panel";

		public const string ResLoadPath = "VGameUI/CommonPopup_3/Prefabs/CommonPopup_3Panel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public Animator u_ComCommonPopup_3Animator { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClickClose { get; private set; }

		protected UIEventHandleP0 u_EventClickCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((CommonPopup_3PanelBase)(this)).u_ComCommonPopup_3Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCommonPopup_3Animator")));
			((CommonPopup_3PanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((CommonPopup_3PanelBase)(this)).u_EventClickClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickClose")));
			((CommonPopup_3PanelBase)(this)).u_EventClickCloseHandle = (UIEventHandleP0)(((UIEventP0)(((CommonPopup_3PanelBase)(this)).u_EventClickClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CommonPopup_3PanelBase)(this)).u_EventClickClose)).Remove((UIEventHandleP0)(((CommonPopup_3PanelBase)(this)).u_EventClickCloseHandle));
		}

		protected virtual void OnEventClickCloseAction()
		{
		}
	}
}
