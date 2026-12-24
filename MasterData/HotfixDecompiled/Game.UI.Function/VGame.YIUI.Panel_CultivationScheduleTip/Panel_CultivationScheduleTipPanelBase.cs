namespace VGame.YIUI.Panel_CultivationScheduleTip
{
	public abstract class Panel_CultivationScheduleTipPanelBase : BasePanel
	{
		public const string PkgName = "Panel_CultivationScheduleTip";

		public const string ResName = "Panel_CultivationScheduleTipPanel";

		public const string ResLoadPath = "VGameUI/Panel_CultivationScheduleTip/Prefabs/Panel_CultivationScheduleTipPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public ClickEventPenetration u_ComCloseClickEventPenetration { get; private set; }

		public CultivationScheduleTip u_UICultivationScheduleTip { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((Panel_CultivationScheduleTipPanelBase)(this)).u_ComCloseClickEventPenetration = (ClickEventPenetration)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ClickEventPenetration>((string)("u_ComCloseClickEventPenetration")));
			((Panel_CultivationScheduleTipPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((Panel_CultivationScheduleTipPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((Panel_CultivationScheduleTipPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((Panel_CultivationScheduleTipPanelBase)(this)).u_UICultivationScheduleTip = (CultivationScheduleTip)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationScheduleTip>((string)("CultivationScheduleTip")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Panel_CultivationScheduleTipPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((Panel_CultivationScheduleTipPanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}
	}
}
