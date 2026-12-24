namespace VGame.YIUI.SkillDisplayHud
{
	public abstract class SkillDisplayHudPanelBase : BasePanel
	{
		public const string PkgName = "SkillDisplayHud";

		public const string ResName = "SkillDisplayHudPanel";

		public const string ResLoadPath = "VGameUI/SkillDisplayHud/Prefabs/SkillDisplayHudPanel.prefab";

		public static string ItemSkillCom = "VGameUI/SkillDisplayHud/Prefabs/DependentRes/Item/ItemSkillCom.prefab";

		public static string Item_Skill = "VGameUI/SkillDisplayHud/Prefabs/DependentRes/Item/Item_Skill.prefab";

		public static string Item_SkillClickTips = "VGameUI/SkillDisplayHud/Prefabs/DependentRes/Item/Item_SkillClickTips.prefab";

		public static string Item_SkillClickTipsRight = "VGameUI/SkillDisplayHud/Prefabs/DependentRes/Item/Item_SkillClickTipsRight.prefab";

		public static string Item_SkillTips = "VGameUI/SkillDisplayHud/Prefabs/DependentRes/Item/Item_SkillTips.prefab";

		public static string Item_SkillTipsRight = "VGameUI/SkillDisplayHud/Prefabs/DependentRes/Item/Item_SkillTipsRight.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)(4);

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public Animator u_ComSkillDisplayHudPanelAnimator { get; private set; }

		public UIButton u_ComSkillClose_btnUIButton { get; private set; }

		public Panel_SkillGroup u_UIPanel_SkillGroup { get; private set; }

		public Panel_SkillGroup u_UIPanel_SkillGroupR { get; private set; }

		public List<Panel_SkillGroup> Panel_SkillGroupList { get; private set; }

		public UIEventP0 u_EventCloseSkillTips { get; private set; }

		protected UIEventHandleP0 u_EventCloseSkillTipsHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(ItemSkillCom);
			lstRes.Add(Item_Skill);
			lstRes.Add(Item_SkillClickTips);
			lstRes.Add(Item_SkillClickTipsRight);
			lstRes.Add(Item_SkillTips);
			lstRes.Add(Item_SkillTipsRight);
		}

		protected sealed override void UIBind()
		{
			((SkillDisplayHudPanelBase)(this)).u_ComSkillDisplayHudPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComSkillDisplayHudPanelAnimator")));
			((SkillDisplayHudPanelBase)(this)).u_ComSkillClose_btnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComSkillClose_btnUIButton")));
			((SkillDisplayHudPanelBase)(this)).u_EventCloseSkillTips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCloseSkillTips")));
			((SkillDisplayHudPanelBase)(this)).u_EventCloseSkillTipsHandle = (UIEventHandleP0)(((UIEventP0)(((SkillDisplayHudPanelBase)(this)).u_EventCloseSkillTips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseSkillTipsAction))));
			((SkillDisplayHudPanelBase)(this)).u_UIPanel_SkillGroup = (Panel_SkillGroup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_SkillGroup>((string)("Panel_SkillGroup")));
			((SkillDisplayHudPanelBase)(this)).u_UIPanel_SkillGroupR = (Panel_SkillGroup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_SkillGroup>((string)("Panel_SkillGroupR")));
			((SkillDisplayHudPanelBase)(this)).Panel_SkillGroupList = (List<Panel_SkillGroup>)(new List<Panel_SkillGroup>(2)
			{
				((SkillDisplayHudPanelBase)(this)).u_UIPanel_SkillGroup,
				((SkillDisplayHudPanelBase)(this)).u_UIPanel_SkillGroupR
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((SkillDisplayHudPanelBase)(this)).u_EventCloseSkillTips)).Remove((UIEventHandleP0)(((SkillDisplayHudPanelBase)(this)).u_EventCloseSkillTipsHandle));
		}

		protected virtual void OnEventCloseSkillTipsAction()
		{
		}
	}
}
