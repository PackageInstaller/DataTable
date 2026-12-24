namespace VGame.YIUI.PVPBattleRecordDetails
{
	public abstract class PVPBattleRecordDetailsPanelBase : BasePanel
	{
		public enum EIsSelect
		{
			Yes,
			No
		}

		public const string PkgName = "PVPBattleRecordDetails";

		public const string ResName = "PVPBattleRecordDetailsPanel";

		public const string ResLoadPath = "VGameUI/PVPBattleRecordDetails/Prefabs/PVPBattleRecordDetailsPanel.prefab";

		public static string Group_CharacterAttri_Content = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Group_CharacterAttri_Content.prefab";

		public static string Group_RecordDetails_Token_1 = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Group_RecordDetails_Token_1.prefab";

		public static string Group_RecordDetails_Token_2 = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Group_RecordDetails_Token_2.prefab";

		public static string Group_SkillStatistics_Content = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Group_SkillStatistics_Content.prefab";

		public static string Item_CharacterAttriList_Cell = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_CharacterAttriList_Cell.prefab";

		public static string Item_CharacterAttri_Value = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_CharacterAttri_Value.prefab";

		public static string Item_DataCard = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_DataCard.prefab";

		public static string Item_Data_Cell = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_Data_Cell.prefab";

		public static string Item_RecordDetails_Token = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_RecordDetails_Token.prefab";

		public static string Item_SkillStatisticsList_Cell = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_SkillStatisticsList_Cell.prefab";

		public static string Item_SkillStatistics_Skill = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_SkillStatistics_Skill.prefab";

		public static string Item_Strategy_buff = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_Strategy_buff.prefab";

		public static string Item_Strategy_Details_Cell = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_Strategy_Details_Cell.prefab";

		public static string Panel_BackPath = "VGameUI/Common/Prefabs/Panel_Back.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public static string Item_EmptyStatePath = "VGameUI/Common/Prefabs/Item/Item_EmptyState.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BackYIUIPrefabSlot { get; private set; }

		public UIStateBinder u_ComBattleDataUIStateBinder { get; private set; }

		public Animator u_ComBattleDataAnimator { get; private set; }

		public UIStateBinder u_ComSkillStatisticsUIStateBinder { get; private set; }

		public Animator u_ComSkillStatisticsAnimator { get; private set; }

		public UIStateBinder u_ComCharaterAttriUIStateBinder { get; private set; }

		public Animator u_ComCharaterAttriAnimator { get; private set; }

		public YIUIPrefabSlot u_ComSlot_EmptyYIUIPrefabSlot { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Item_EmptyState u_UIItem_EmptyState { get; private set; }

		public UIEventP0 u_EventBattleData { get; private set; }

		protected UIEventHandleP0 u_EventBattleDataHandle { get; private set; }

		public UIEventP0 u_EventSkillStatistics { get; private set; }

		protected UIEventHandleP0 u_EventSkillStatisticsHandle { get; private set; }

		public UIEventP0 u_EventCharacterAttributes { get; private set; }

		protected UIEventHandleP0 u_EventCharacterAttributesHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Group_CharacterAttri_Content);
			lstRes.Add(Group_RecordDetails_Token_1);
			lstRes.Add(Group_RecordDetails_Token_2);
			lstRes.Add(Group_SkillStatistics_Content);
			lstRes.Add(Item_CharacterAttriList_Cell);
			lstRes.Add(Item_CharacterAttri_Value);
			lstRes.Add(Item_DataCard);
			lstRes.Add(Item_Data_Cell);
			lstRes.Add(Item_RecordDetails_Token);
			lstRes.Add(Item_SkillStatisticsList_Cell);
			lstRes.Add(Item_SkillStatistics_Skill);
			lstRes.Add(Item_Strategy_buff);
			lstRes.Add(Item_Strategy_Details_Cell);
			lstRes.Add(Panel_BackPath);
			lstRes.Add(Btn_MenuPath);
			lstRes.Add(Item_EmptyStatePath);
		}

		protected sealed override void UIBind()
		{
			((PVPBattleRecordDetailsPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((PVPBattleRecordDetailsPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BackYIUIPrefabSlot")));
			((PVPBattleRecordDetailsPanelBase)(this)).u_ComBattleDataUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBattleDataUIStateBinder")));
			((PVPBattleRecordDetailsPanelBase)(this)).u_ComBattleDataAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBattleDataAnimator")));
			((PVPBattleRecordDetailsPanelBase)(this)).u_ComSkillStatisticsUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSkillStatisticsUIStateBinder")));
			((PVPBattleRecordDetailsPanelBase)(this)).u_ComSkillStatisticsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComSkillStatisticsAnimator")));
			((PVPBattleRecordDetailsPanelBase)(this)).u_ComCharaterAttriUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCharaterAttriUIStateBinder")));
			((PVPBattleRecordDetailsPanelBase)(this)).u_ComCharaterAttriAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCharaterAttriAnimator")));
			((PVPBattleRecordDetailsPanelBase)(this)).u_ComSlot_EmptyYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_EmptyYIUIPrefabSlot")));
			((PVPBattleRecordDetailsPanelBase)(this)).u_EventBattleData = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBattleData")));
			((PVPBattleRecordDetailsPanelBase)(this)).u_EventBattleDataHandle = (UIEventHandleP0)(((UIEventP0)(((PVPBattleRecordDetailsPanelBase)(this)).u_EventBattleData)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBattleDataAction))));
			((PVPBattleRecordDetailsPanelBase)(this)).u_EventSkillStatistics = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSkillStatistics")));
			((PVPBattleRecordDetailsPanelBase)(this)).u_EventSkillStatisticsHandle = (UIEventHandleP0)(((UIEventP0)(((PVPBattleRecordDetailsPanelBase)(this)).u_EventSkillStatistics)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSkillStatisticsAction))));
			((PVPBattleRecordDetailsPanelBase)(this)).u_EventCharacterAttributes = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCharacterAttributes")));
			((PVPBattleRecordDetailsPanelBase)(this)).u_EventCharacterAttributesHandle = (UIEventHandleP0)(((UIEventP0)(((PVPBattleRecordDetailsPanelBase)(this)).u_EventCharacterAttributes)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCharacterAttributesAction))));
			((PVPBattleRecordDetailsPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(YIUIFactory.InstantiateResetToFullScreen<Panel_Back>((RectTransform)(((PVPBattleRecordDetailsPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIPanel_Back"), (UIBase)(((PVPBattleRecordDetailsPanelBase)(this)).u_UIPanel_Back));
			((PVPBattleRecordDetailsPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.rumTimeChildUIBase = ((PVPBattleRecordDetailsPanelBase)(this)).u_UIPanel_Back;
			((UIBase)(((PVPBattleRecordDetailsPanelBase)(this)).u_UIPanel_Back)).SetState((StateBindTreeNode)(((PVPBattleRecordDetailsPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.StateBindTreeNode));
			((PVPBattleRecordDetailsPanelBase)(this)).u_UIItem_EmptyState = (Item_EmptyState)(YIUIFactory.InstantiateResetToFullScreen<Item_EmptyState>((RectTransform)(((PVPBattleRecordDetailsPanelBase)(this)).u_ComSlot_EmptyYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_EmptyState"), (UIBase)(((PVPBattleRecordDetailsPanelBase)(this)).u_UIItem_EmptyState));
			((PVPBattleRecordDetailsPanelBase)(this)).u_ComSlot_EmptyYIUIPrefabSlot.rumTimeChildUIBase = ((PVPBattleRecordDetailsPanelBase)(this)).u_UIItem_EmptyState;
			((UIBase)(((PVPBattleRecordDetailsPanelBase)(this)).u_UIItem_EmptyState)).SetState((StateBindTreeNode)(((PVPBattleRecordDetailsPanelBase)(this)).u_ComSlot_EmptyYIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((PVPBattleRecordDetailsPanelBase)(this)).u_EventBattleData)).Remove((UIEventHandleP0)(((PVPBattleRecordDetailsPanelBase)(this)).u_EventBattleDataHandle));
			((UIEventP0)(((PVPBattleRecordDetailsPanelBase)(this)).u_EventSkillStatistics)).Remove((UIEventHandleP0)(((PVPBattleRecordDetailsPanelBase)(this)).u_EventSkillStatisticsHandle));
			((UIEventP0)(((PVPBattleRecordDetailsPanelBase)(this)).u_EventCharacterAttributes)).Remove((UIEventHandleP0)(((PVPBattleRecordDetailsPanelBase)(this)).u_EventCharacterAttributesHandle));
		}

		protected virtual void OnEventBattleDataAction()
		{
		}

		protected virtual void OnEventSkillStatisticsAction()
		{
		}

		protected virtual void OnEventCharacterAttributesAction()
		{
		}

		public virtual void ApplyStateIsSelect(EIsSelect stateEnum)
		{
			((UIStateBinder)(((PVPBattleRecordDetailsPanelBase)(this)).u_ComCharaterAttriUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
