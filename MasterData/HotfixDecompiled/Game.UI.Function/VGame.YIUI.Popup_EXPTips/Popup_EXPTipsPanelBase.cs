namespace VGame.YIUI.Popup_EXPTips
{
	public abstract class Popup_EXPTipsPanelBase : BasePanel
	{
		public const string PkgName = "Popup_EXPTips";

		public const string ResName = "Popup_EXPTipsPanel";

		public const string ResLoadPath = "VGameUI/Popup_EXPTips/Prefabs/Popup_EXPTipsPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)2;

		protected override float CachePanelTime => -649406715;

		public ClickEventPenetration u_ComBGCloseClickEventPenetration { get; private set; }

		public VGame.YIUI.Common.Pnl_EXPTips u_UIPnl_EXPTips { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((Popup_EXPTipsPanelBase)(this)).u_ComBGCloseClickEventPenetration = (ClickEventPenetration)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ClickEventPenetration>((string)("u_ComBGCloseClickEventPenetration")));
			((Popup_EXPTipsPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((Popup_EXPTipsPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((Popup_EXPTipsPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((Popup_EXPTipsPanelBase)(this)).u_UIPnl_EXPTips = (Pnl_EXPTips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Pnl_EXPTips>((string)("Pnl_EXPTips")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Popup_EXPTipsPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((Popup_EXPTipsPanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}
	}
}
