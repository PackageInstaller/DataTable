namespace VGame.YIUI.Popup_CardTips
{
	public abstract class Popup_CardTipsPanelBase : BasePanel
	{
		public const string PkgName = "Popup_CardTips";

		public const string ResName = "Popup_CardTipsPanel";

		public const string ResLoadPath = "VGameUI/Popup_CardTips/Prefabs/Popup_CardTipsPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public Panel_CardTips u_UIPanel_CardTips { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((Popup_CardTipsPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((Popup_CardTipsPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((Popup_CardTipsPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((Popup_CardTipsPanelBase)(this)).u_UIPanel_CardTips = (Panel_CardTips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_CardTips>((string)("Panel_CardTips")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Popup_CardTipsPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((Popup_CardTipsPanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}
	}
}
