namespace VGame.YIUI.BattleTeamEditor
{
	public abstract class BattleTeamEditorPanelBase : BasePanel
	{
		public const string PkgName = "BattleTeamEditor";

		public const string ResName = "BattleTeamEditorPanel";

		public const string ResLoadPath = "VGameUI/BattleTeamEditor/Prefabs/BattleTeamEditorPanel.prefab";

		public static string Btn_TacticalAdjustment = "VGameUI/BattleTeamEditor/Prefabs/DependentRes/Item/Btn_TacticalAdjustment.prefab";

		public static string Item_Role_Big = "VGameUI/BattleTeamEditor/Prefabs/DependentRes/Item/Item_Role_Big.prefab";

		public static string Item_Role_Small = "VGameUI/BattleTeamEditor/Prefabs/DependentRes/Item/Item_Role_Small.prefab";

		public static string Item_Slider = "VGameUI/BattleTeamEditor/Prefabs/DependentRes/Item/Item_Slider.prefab";

		public static string Item_StrategySet = "VGameUI/BattleTeamEditor/Prefabs/DependentRes/Item/Item_StrategySet.prefab";

		public static string Tips_StrategyDetailsPath = "VGameUI/BattleTeamEditor/Prefabs/Tips_StrategyDetails.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComBattleTeamEditorPanelUIAnimationAdapter { get; private set; }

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
			lstRes.Add(Btn_TacticalAdjustment);
			lstRes.Add(Item_Role_Big);
			lstRes.Add(Item_Role_Small);
			lstRes.Add(Item_Slider);
			lstRes.Add(Item_StrategySet);
			lstRes.Add(Tips_StrategyDetailsPath);
		}

		protected sealed override void UIBind()
		{
			((BattleTeamEditorPanelBase)(this)).u_ComBattleTeamEditorPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComBattleTeamEditorPanelUIAnimationAdapter")));
			((BattleTeamEditorPanelBase)(this)).u_EventBtn_TacticalAdjustment = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_TacticalAdjustment")));
			((BattleTeamEditorPanelBase)(this)).u_EventBtn_TacticalAdjustmentHandle = (UIEventHandleP0)(((UIEventP0)(((BattleTeamEditorPanelBase)(this)).u_EventBtn_TacticalAdjustment)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_TacticalAdjustmentAction))));
			((BattleTeamEditorPanelBase)(this)).u_EventBtn_Help = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_Help")));
			((BattleTeamEditorPanelBase)(this)).u_EventBtn_HelpHandle = (UIEventHandleP0)(((UIEventP0)(((BattleTeamEditorPanelBase)(this)).u_EventBtn_Help)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_HelpAction))));
			((BattleTeamEditorPanelBase)(this)).u_EventBtn_MyTeamDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_MyTeamDetail")));
			((BattleTeamEditorPanelBase)(this)).u_EventBtn_MyTeamDetailHandle = (UIEventHandleP0)(((UIEventP0)(((BattleTeamEditorPanelBase)(this)).u_EventBtn_MyTeamDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_MyTeamDetailAction))));
			((BattleTeamEditorPanelBase)(this)).u_EventBtn_EnemyTeamDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_EnemyTeamDetail")));
			((BattleTeamEditorPanelBase)(this)).u_EventBtn_EnemyTeamDetailHandle = (UIEventHandleP0)(((UIEventP0)(((BattleTeamEditorPanelBase)(this)).u_EventBtn_EnemyTeamDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_EnemyTeamDetailAction))));
			((BattleTeamEditorPanelBase)(this)).u_EventBtn_StrategyDetails = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_StrategyDetails")));
			((BattleTeamEditorPanelBase)(this)).u_EventBtn_StrategyDetailsHandle = (UIEventHandleP0)(((UIEventP0)(((BattleTeamEditorPanelBase)(this)).u_EventBtn_StrategyDetails)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_StrategyDetailsAction))));
			((BattleTeamEditorPanelBase)(this)).u_UICommonTeamEditor = (CommonTeamEditor)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CommonTeamEditor>((string)("CommonTeamEditor")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((BattleTeamEditorPanelBase)(this)).u_EventBtn_TacticalAdjustment)).Remove((UIEventHandleP0)(((BattleTeamEditorPanelBase)(this)).u_EventBtn_TacticalAdjustmentHandle));
			((UIEventP0)(((BattleTeamEditorPanelBase)(this)).u_EventBtn_Help)).Remove((UIEventHandleP0)(((BattleTeamEditorPanelBase)(this)).u_EventBtn_HelpHandle));
			((UIEventP0)(((BattleTeamEditorPanelBase)(this)).u_EventBtn_MyTeamDetail)).Remove((UIEventHandleP0)(((BattleTeamEditorPanelBase)(this)).u_EventBtn_MyTeamDetailHandle));
			((UIEventP0)(((BattleTeamEditorPanelBase)(this)).u_EventBtn_EnemyTeamDetail)).Remove((UIEventHandleP0)(((BattleTeamEditorPanelBase)(this)).u_EventBtn_EnemyTeamDetailHandle));
			((UIEventP0)(((BattleTeamEditorPanelBase)(this)).u_EventBtn_StrategyDetails)).Remove((UIEventHandleP0)(((BattleTeamEditorPanelBase)(this)).u_EventBtn_StrategyDetailsHandle));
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
