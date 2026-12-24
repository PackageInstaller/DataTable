namespace VGame.YIUI.Panel_SmallTips
{
	public abstract class Panel_SmallTipsPanelBase : BasePanel
	{
		public const string PkgName = "Panel_SmallTips";

		public const string ResName = "Panel_SmallTipsPanel";

		public const string ResLoadPath = "VGameUI/Panel_SmallTips/Prefabs/Panel_SmallTipsPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public ClickEventPenetration u_ComBGCloseClickEventPenetration { get; private set; }

		public Tips_UnlockCondition u_UITips_UnlockCondition { get; private set; }

		public VGame.YIUI.Common.Panel_SmallTips u_UIPanel_SmallTips { get; private set; }

		public Tips_SkillDetail u_UITips_SkillDetail { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((Panel_SmallTipsPanelBase)(this)).u_ComBGCloseClickEventPenetration = (ClickEventPenetration)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ClickEventPenetration>((string)("u_ComBGCloseClickEventPenetration")));
			((Panel_SmallTipsPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((Panel_SmallTipsPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((Panel_SmallTipsPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((Panel_SmallTipsPanelBase)(this)).u_UITips_UnlockCondition = (Tips_UnlockCondition)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Tips_UnlockCondition>((string)("Tips_UnlockCondition")));
			((Panel_SmallTipsPanelBase)(this)).u_UIPanel_SmallTips = (Panel_SmallTips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_SmallTips>((string)("Panel_SmallTips")));
			((Panel_SmallTipsPanelBase)(this)).u_UITips_SkillDetail = (Tips_SkillDetail)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Tips_SkillDetail>((string)("Tips_SkillDetail")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Panel_SmallTipsPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((Panel_SmallTipsPanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}
	}
}
