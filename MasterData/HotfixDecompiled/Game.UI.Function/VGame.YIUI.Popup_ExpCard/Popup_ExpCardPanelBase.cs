namespace VGame.YIUI.Popup_ExpCard
{
	public abstract class Popup_ExpCardPanelBase : BasePanel
	{
		public const string PkgName = "Popup_ExpCard";

		public const string ResName = "Popup_ExpCardPanel";

		public const string ResLoadPath = "VGameUI/Popup_ExpCard/Prefabs/Popup_ExpCardPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)2;

		protected override float CachePanelTime => -649406715;

		public ClickEventPenetration u_ComBGCloseClickEventPenetration { get; private set; }

		public Tips_Feature u_UITips_Feature { get; private set; }

		public Tips_UnlockCondition u_UITips_UnlockCondition { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((Popup_ExpCardPanelBase)(this)).u_ComBGCloseClickEventPenetration = (ClickEventPenetration)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ClickEventPenetration>((string)("u_ComBGCloseClickEventPenetration")));
			((Popup_ExpCardPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((Popup_ExpCardPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((Popup_ExpCardPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((Popup_ExpCardPanelBase)(this)).u_UITips_Feature = (Tips_Feature)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Tips_Feature>((string)("Tips_Feature")));
			((Popup_ExpCardPanelBase)(this)).u_UITips_UnlockCondition = (Tips_UnlockCondition)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Tips_UnlockCondition>((string)("Tips_UnlockCondition")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Popup_ExpCardPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((Popup_ExpCardPanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}
	}
}
