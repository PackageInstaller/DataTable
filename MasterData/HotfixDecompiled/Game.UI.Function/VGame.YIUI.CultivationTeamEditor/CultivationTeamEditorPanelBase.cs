namespace VGame.YIUI.CultivationTeamEditor
{
	public abstract class CultivationTeamEditorPanelBase : BasePanel
	{
		public const string PkgName = "CultivationTeamEditor";

		public const string ResName = "CultivationTeamEditorPanel";

		public const string ResLoadPath = "VGameUI/CultivationTeamEditor/Prefabs/CultivationTeamEditorPanel.prefab";

		public static string Item_StrategySetPath = "VGameUI/BattleTeamEditor/Prefabs/DependentRes/Item/Item_StrategySet.prefab";

		public static string Tips_StrategyDetailsPath = "VGameUI/BattleTeamEditor/Prefabs/Tips_StrategyDetails.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComCultivationTeamEditorPanelUIAnimationAdapter { get; private set; }

		public CommonTeamEditor u_UICommonTeamEditor { get; private set; }

		public UIEventP0 u_EventBtn_TacticalAdjustment { get; private set; }

		protected UIEventHandleP0 u_EventBtn_TacticalAdjustmentHandle { get; private set; }

		public UIEventP0 u_EventBtn_Help { get; private set; }

		protected UIEventHandleP0 u_EventBtn_HelpHandle { get; private set; }

		public UIEventP0 u_EventBtn_MyTeamDetail { get; private set; }

		protected UIEventHandleP0 u_EventBtn_MyTeamDetailHandle { get; private set; }

		public UIEventP0 u_EventBtn_EnemyTeamDetail { get; private set; }

		protected UIEventHandleP0 u_EventBtn_EnemyTeamDetailHandle { get; private set; }

		public UIEventP0 u_EventBtn_StrategyDetails { get; private set; }

		protected UIEventHandleP0 u_EventBtn_StrategyDetailsHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_StrategySetPath);
			lstRes.Add(Tips_StrategyDetailsPath);
		}

		protected sealed override void UIBind()
		{
			((CultivationTeamEditorPanelBase)(this)).u_ComCultivationTeamEditorPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationTeamEditorPanelUIAnimationAdapter")));
			((CultivationTeamEditorPanelBase)(this)).u_EventBtn_TacticalAdjustment = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_TacticalAdjustment")));
			((CultivationTeamEditorPanelBase)(this)).u_EventBtn_TacticalAdjustmentHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationTeamEditorPanelBase)(this)).u_EventBtn_TacticalAdjustment)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_TacticalAdjustmentAction))));
			((CultivationTeamEditorPanelBase)(this)).u_EventBtn_Help = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_Help")));
			((CultivationTeamEditorPanelBase)(this)).u_EventBtn_HelpHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationTeamEditorPanelBase)(this)).u_EventBtn_Help)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_HelpAction))));
			((CultivationTeamEditorPanelBase)(this)).u_EventBtn_MyTeamDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_MyTeamDetail")));
			((CultivationTeamEditorPanelBase)(this)).u_EventBtn_MyTeamDetailHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationTeamEditorPanelBase)(this)).u_EventBtn_MyTeamDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_MyTeamDetailAction))));
			((CultivationTeamEditorPanelBase)(this)).u_EventBtn_EnemyTeamDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_EnemyTeamDetail")));
			((CultivationTeamEditorPanelBase)(this)).u_EventBtn_EnemyTeamDetailHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationTeamEditorPanelBase)(this)).u_EventBtn_EnemyTeamDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_EnemyTeamDetailAction))));
			((CultivationTeamEditorPanelBase)(this)).u_EventBtn_StrategyDetails = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_StrategyDetails")));
			((CultivationTeamEditorPanelBase)(this)).u_EventBtn_StrategyDetailsHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationTeamEditorPanelBase)(this)).u_EventBtn_StrategyDetails)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_StrategyDetailsAction))));
			((CultivationTeamEditorPanelBase)(this)).u_UICommonTeamEditor = (CommonTeamEditor)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CommonTeamEditor>((string)("CommonTeamEditor")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivationTeamEditorPanelBase)(this)).u_EventBtn_TacticalAdjustment)).Remove((UIEventHandleP0)(((CultivationTeamEditorPanelBase)(this)).u_EventBtn_TacticalAdjustmentHandle));
			((UIEventP0)(((CultivationTeamEditorPanelBase)(this)).u_EventBtn_Help)).Remove((UIEventHandleP0)(((CultivationTeamEditorPanelBase)(this)).u_EventBtn_HelpHandle));
			((UIEventP0)(((CultivationTeamEditorPanelBase)(this)).u_EventBtn_MyTeamDetail)).Remove((UIEventHandleP0)(((CultivationTeamEditorPanelBase)(this)).u_EventBtn_MyTeamDetailHandle));
			((UIEventP0)(((CultivationTeamEditorPanelBase)(this)).u_EventBtn_EnemyTeamDetail)).Remove((UIEventHandleP0)(((CultivationTeamEditorPanelBase)(this)).u_EventBtn_EnemyTeamDetailHandle));
			((UIEventP0)(((CultivationTeamEditorPanelBase)(this)).u_EventBtn_StrategyDetails)).Remove((UIEventHandleP0)(((CultivationTeamEditorPanelBase)(this)).u_EventBtn_StrategyDetailsHandle));
		}

		protected virtual void OnEventBtn_TacticalAdjustmentAction()
		{
		}

		protected virtual void OnEventBtn_HelpAction()
		{
		}

		protected virtual void OnEventBtn_MyTeamDetailAction()
		{
		}

		protected virtual void OnEventBtn_EnemyTeamDetailAction()
		{
		}

		protected virtual void OnEventBtn_StrategyDetailsAction()
		{
		}
	}
}
