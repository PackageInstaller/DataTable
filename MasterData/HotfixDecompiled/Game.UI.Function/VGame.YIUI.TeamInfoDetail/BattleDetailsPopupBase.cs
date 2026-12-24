namespace VGame.YIUI.TeamInfoDetail
{
	public abstract class BattleDetailsPopupBase : BaseComponent
	{
		public const string PkgName = "TeamInfoDetail";

		public const string ResName = "BattleDetailsPopup";

		public const string ResLoadPath = "VGameUI/TeamInfoDetail/Prefabs/BattleDetailsPopup/BattleDetailsPopup.prefab";

		public UIAnimationAdapter u_ComBattleDetailsPopupUIAnimationAdapter { get; private set; }

		public UIButton u_ComCloseBGUIButton { get; private set; }

		public VGameToggleGroup u_ComSlot_TabsVGameToggleGroup { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_TabsYIUIMatchUIElementSlot { get; private set; }

		public RectTransform u_ComPnl_SpecificRectTransform { get; private set; }

		public YIUIPrefabSlot u_ComSlot_StyleCardYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Skill_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Skill_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Skill_3YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Skill_4YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Skill_5YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Skill_6YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Skill_7YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Skill_8YIUIPrefabSlot { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_BuffYIUIMatchUIElementSlot { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_ListYIUIMatchUIElementSlot { get; private set; }

		public UIButton u_ComBtn_ClickFeatureUIButton { get; private set; }

		public UIButton u_ComBtn_Close_FeatureTipUIButton { get; private set; }

		public YIUIPrefabSlot u_ComSlot_CoreBoxYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComPnl_AttrRectTransform { get; private set; }

		public YIUIPrefabSlot u_ComSlot_NameYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_HealthYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_ValueYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_ResistYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComPanel_EmptyRectTransform { get; private set; }

		public UIButton u_ComBtn_CloseUIButton { get; private set; }

		public YIUIPrefabSlot u_ComSlot_InBattle_SwitchTabGroupYIUIPrefabSlot { get; private set; }

		public Popup_TeamFeatures u_UIPopup_TeamFeatures { get; private set; }

		public Item_StyleCardSmall_2 u_UIItem_StyleCardSmall_2 { get; private set; }

		public Item_SkillBar_Skill u_UIItem_SkillBar_Skill_1 { get; private set; }

		public Item_SkillBar_Skill u_UIItem_SkillBar_Skill_2 { get; private set; }

		public Item_SkillBar_Skill u_UIItem_SkillBar_Skill_3 { get; private set; }

		public Item_SkillBar_Skill u_UIItem_SkillBar_Skill_4 { get; private set; }

		public Item_SkillBar_Skill u_UIItem_SkillBar_Skill_5 { get; private set; }

		public Item_SkillBar_Skill u_UIItem_SkillBar_Skill_6 { get; private set; }

		public Item_SkillBar_Skill u_UIItem_SkillBar_Skill_7 { get; private set; }

		public Item_SkillBar_Skill u_UIItem_SkillBar_Skill_8 { get; private set; }

		public List<Item_SkillBar_Skill> Item_SkillBar_SkillList { get; private set; }

		public Item_Corebox_Inbattle u_UIItem_Corebox_Inbattle { get; private set; }

		public BattleDetailNameGroup u_UIBattleDetailNameGroup { get; private set; }

		public BattleDetailHealthGroup u_UIBattleDetailHealthGroup { get; private set; }

		public BattleDetailValueGroup u_UIBattleDetailValueGroup { get; private set; }

		public BattleDetailResistGroup u_UIBattleDetailResistGroup { get; private set; }

		public Item_InBattle_SideTabGroup u_UIItem_InBattle_SideTabGroup { get; private set; }

		public UIEventP0 u_EventClickAttr { get; private set; }

		protected UIEventHandleP0 u_EventClickAttrHandle { get; private set; }

		public UIEventP0 u_EventClickClose { get; private set; }

		protected UIEventHandleP0 u_EventClickCloseHandle { get; private set; }

		public UIEventP0 u_EventClickSpecific { get; private set; }

		protected UIEventHandleP0 u_EventClickSpecificHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleDetailsPopupBase)(this)).u_ComBattleDetailsPopupUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComBattleDetailsPopupUIAnimationAdapter")));
			((BattleDetailsPopupBase)(this)).u_ComCloseBGUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCloseBGUIButton")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_TabsVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComSlot_TabsVGameToggleGroup")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_TabsYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_TabsYIUIMatchUIElementSlot")));
			((BattleDetailsPopupBase)(this)).u_ComPnl_SpecificRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_SpecificRectTransform")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_StyleCardYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_StyleCardYIUIPrefabSlot")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Skill_1YIUIPrefabSlot")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Skill_2YIUIPrefabSlot")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_3YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Skill_3YIUIPrefabSlot")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_4YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Skill_4YIUIPrefabSlot")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_5YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Skill_5YIUIPrefabSlot")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_6YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Skill_6YIUIPrefabSlot")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_7YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Skill_7YIUIPrefabSlot")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_8YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Skill_8YIUIPrefabSlot")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_BuffYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_BuffYIUIMatchUIElementSlot")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_ListYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_ListYIUIMatchUIElementSlot")));
			((BattleDetailsPopupBase)(this)).u_ComBtn_ClickFeatureUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ClickFeatureUIButton")));
			((BattleDetailsPopupBase)(this)).u_ComBtn_Close_FeatureTipUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_Close_FeatureTipUIButton")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_CoreBoxYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_CoreBoxYIUIPrefabSlot")));
			((BattleDetailsPopupBase)(this)).u_ComPnl_AttrRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_AttrRectTransform")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_NameYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_NameYIUIPrefabSlot")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_HealthYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_HealthYIUIPrefabSlot")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_ValueYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_ValueYIUIPrefabSlot")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_ResistYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_ResistYIUIPrefabSlot")));
			((BattleDetailsPopupBase)(this)).u_ComPanel_EmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_EmptyRectTransform")));
			((BattleDetailsPopupBase)(this)).u_ComBtn_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CloseUIButton")));
			((BattleDetailsPopupBase)(this)).u_ComSlot_InBattle_SwitchTabGroupYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_InBattle_SwitchTabGroupYIUIPrefabSlot")));
			((BattleDetailsPopupBase)(this)).u_EventClickAttr = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickAttr")));
			((BattleDetailsPopupBase)(this)).u_EventClickAttrHandle = (UIEventHandleP0)(((UIEventP0)(((BattleDetailsPopupBase)(this)).u_EventClickAttr)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAttrAction))));
			((BattleDetailsPopupBase)(this)).u_EventClickClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickClose")));
			((BattleDetailsPopupBase)(this)).u_EventClickCloseHandle = (UIEventHandleP0)(((UIEventP0)(((BattleDetailsPopupBase)(this)).u_EventClickClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCloseAction))));
			((BattleDetailsPopupBase)(this)).u_EventClickSpecific = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickSpecific")));
			((BattleDetailsPopupBase)(this)).u_EventClickSpecificHandle = (UIEventHandleP0)(((UIEventP0)(((BattleDetailsPopupBase)(this)).u_EventClickSpecific)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickSpecificAction))));
			((BattleDetailsPopupBase)(this)).u_UIPopup_TeamFeatures = (Popup_TeamFeatures)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Popup_TeamFeatures>((string)("Popup_TeamFeatures")));
			((BattleDetailsPopupBase)(this)).u_UIItem_StyleCardSmall_2 = (Item_StyleCardSmall_2)(YIUIFactory.InstantiateResetToFullScreen<Item_StyleCardSmall_2>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_StyleCardYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_StyleCardSmall_2"), (UIBase)(((BattleDetailsPopupBase)(this)).u_UIItem_StyleCardSmall_2));
			((BattleDetailsPopupBase)(this)).u_ComSlot_StyleCardYIUIPrefabSlot.rumTimeChildUIBase = ((BattleDetailsPopupBase)(this)).u_UIItem_StyleCardSmall_2;
			((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_1 = (Item_SkillBar_Skill)(YIUIFactory.InstantiateResetToFullScreen<Item_SkillBar_Skill>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_SkillBar_Skill_1"), (UIBase)(((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_1));
			((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_1YIUIPrefabSlot.rumTimeChildUIBase = ((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_1;
			((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_2 = (Item_SkillBar_Skill)(YIUIFactory.InstantiateResetToFullScreen<Item_SkillBar_Skill>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_SkillBar_Skill_2"), (UIBase)(((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_2));
			((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_2YIUIPrefabSlot.rumTimeChildUIBase = ((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_2;
			((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_3 = (Item_SkillBar_Skill)(YIUIFactory.InstantiateResetToFullScreen<Item_SkillBar_Skill>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_3YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_SkillBar_Skill_3"), (UIBase)(((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_3));
			((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_3YIUIPrefabSlot.rumTimeChildUIBase = ((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_3;
			((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_4 = (Item_SkillBar_Skill)(YIUIFactory.InstantiateResetToFullScreen<Item_SkillBar_Skill>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_4YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_SkillBar_Skill_4"), (UIBase)(((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_4));
			((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_4YIUIPrefabSlot.rumTimeChildUIBase = ((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_4;
			((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_5 = (Item_SkillBar_Skill)(YIUIFactory.InstantiateResetToFullScreen<Item_SkillBar_Skill>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_5YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_SkillBar_Skill_5"), (UIBase)(((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_5));
			((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_5YIUIPrefabSlot.rumTimeChildUIBase = ((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_5;
			((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_6 = (Item_SkillBar_Skill)(YIUIFactory.InstantiateResetToFullScreen<Item_SkillBar_Skill>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_6YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_SkillBar_Skill_6"), (UIBase)(((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_6));
			((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_6YIUIPrefabSlot.rumTimeChildUIBase = ((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_6;
			((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_7 = (Item_SkillBar_Skill)(YIUIFactory.InstantiateResetToFullScreen<Item_SkillBar_Skill>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_7YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_SkillBar_Skill_7"), (UIBase)(((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_7));
			((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_7YIUIPrefabSlot.rumTimeChildUIBase = ((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_7;
			((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_8 = (Item_SkillBar_Skill)(YIUIFactory.InstantiateResetToFullScreen<Item_SkillBar_Skill>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_8YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_SkillBar_Skill_8"), (UIBase)(((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_8));
			((BattleDetailsPopupBase)(this)).u_ComSlot_Skill_8YIUIPrefabSlot.rumTimeChildUIBase = ((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_8;
			((BattleDetailsPopupBase)(this)).u_UIItem_Corebox_Inbattle = (Item_Corebox_Inbattle)(YIUIFactory.InstantiateResetToFullScreen<Item_Corebox_Inbattle>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_CoreBoxYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Corebox_Inbattle"), (UIBase)(((BattleDetailsPopupBase)(this)).u_UIItem_Corebox_Inbattle));
			((BattleDetailsPopupBase)(this)).u_ComSlot_CoreBoxYIUIPrefabSlot.rumTimeChildUIBase = ((BattleDetailsPopupBase)(this)).u_UIItem_Corebox_Inbattle;
			((BattleDetailsPopupBase)(this)).u_UIBattleDetailNameGroup = (BattleDetailNameGroup)(YIUIFactory.InstantiateResetToFullScreen<BattleDetailNameGroup>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_NameYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBattleDetailNameGroup"), (UIBase)(((BattleDetailsPopupBase)(this)).u_UIBattleDetailNameGroup));
			((BattleDetailsPopupBase)(this)).u_ComSlot_NameYIUIPrefabSlot.rumTimeChildUIBase = ((BattleDetailsPopupBase)(this)).u_UIBattleDetailNameGroup;
			((BattleDetailsPopupBase)(this)).u_UIBattleDetailHealthGroup = (BattleDetailHealthGroup)(YIUIFactory.InstantiateResetToFullScreen<BattleDetailHealthGroup>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_HealthYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBattleDetailHealthGroup"), (UIBase)(((BattleDetailsPopupBase)(this)).u_UIBattleDetailHealthGroup));
			((BattleDetailsPopupBase)(this)).u_ComSlot_HealthYIUIPrefabSlot.rumTimeChildUIBase = ((BattleDetailsPopupBase)(this)).u_UIBattleDetailHealthGroup;
			((BattleDetailsPopupBase)(this)).u_UIBattleDetailValueGroup = (BattleDetailValueGroup)(YIUIFactory.InstantiateResetToFullScreen<BattleDetailValueGroup>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_ValueYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBattleDetailValueGroup"), (UIBase)(((BattleDetailsPopupBase)(this)).u_UIBattleDetailValueGroup));
			((BattleDetailsPopupBase)(this)).u_ComSlot_ValueYIUIPrefabSlot.rumTimeChildUIBase = ((BattleDetailsPopupBase)(this)).u_UIBattleDetailValueGroup;
			((BattleDetailsPopupBase)(this)).u_UIBattleDetailResistGroup = (BattleDetailResistGroup)(YIUIFactory.InstantiateResetToFullScreen<BattleDetailResistGroup>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_ResistYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBattleDetailResistGroup"), (UIBase)(((BattleDetailsPopupBase)(this)).u_UIBattleDetailResistGroup));
			((BattleDetailsPopupBase)(this)).u_ComSlot_ResistYIUIPrefabSlot.rumTimeChildUIBase = ((BattleDetailsPopupBase)(this)).u_UIBattleDetailResistGroup;
			((BattleDetailsPopupBase)(this)).u_UIItem_InBattle_SideTabGroup = (Item_InBattle_SideTabGroup)(YIUIFactory.Instantiate<Item_InBattle_SideTabGroup>((RectTransform)(((BattleDetailsPopupBase)(this)).u_ComSlot_InBattle_SwitchTabGroupYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_InBattle_SideTabGroup"), (UIBase)(((BattleDetailsPopupBase)(this)).u_UIItem_InBattle_SideTabGroup));
			((BattleDetailsPopupBase)(this)).u_ComSlot_InBattle_SwitchTabGroupYIUIPrefabSlot.rumTimeChildUIBase = ((BattleDetailsPopupBase)(this)).u_UIItem_InBattle_SideTabGroup;
			((BattleDetailsPopupBase)(this)).Item_SkillBar_SkillList = (List<Item_SkillBar_Skill>)(new List<Item_SkillBar_Skill>(8)
			{
				((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_1,
				((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_2,
				((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_3,
				((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_4,
				((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_5,
				((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_6,
				((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_7,
				((BattleDetailsPopupBase)(this)).u_UIItem_SkillBar_Skill_8
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((BattleDetailsPopupBase)(this)).u_EventClickAttr)).Remove((UIEventHandleP0)(((BattleDetailsPopupBase)(this)).u_EventClickAttrHandle));
			((UIEventP0)(((BattleDetailsPopupBase)(this)).u_EventClickClose)).Remove((UIEventHandleP0)(((BattleDetailsPopupBase)(this)).u_EventClickCloseHandle));
			((UIEventP0)(((BattleDetailsPopupBase)(this)).u_EventClickSpecific)).Remove((UIEventHandleP0)(((BattleDetailsPopupBase)(this)).u_EventClickSpecificHandle));
		}

		protected virtual void OnEventClickAttrAction()
		{
		}

		protected virtual void OnEventClickCloseAction()
		{
		}

		protected virtual void OnEventClickSpecificAction()
		{
		}
	}
}
