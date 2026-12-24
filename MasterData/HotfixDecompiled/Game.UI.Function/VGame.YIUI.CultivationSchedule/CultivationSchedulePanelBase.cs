namespace VGame.YIUI.CultivationSchedule
{
	public abstract class CultivationSchedulePanelBase : BasePanel
	{
		public enum ETabSelect
		{
			tab_1,
			tab_2,
			tab_3
		}

		public enum ESkillLock
		{
			Lock,
			Unlock
		}

		public enum ECoreBoxLock
		{
			Lock,
			Unlock
		}

		public const string PkgName = "CultivationSchedule";

		public const string ResName = "CultivationSchedulePanel";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/CultivationSchedulePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)36;

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(1);

		public Animator u_ComCultivationSchedulePanelAnimator { get; private set; }

		public UIAnimationAdapter u_ComCultivationSchedulePanelUIAnimationAdapter { get; private set; }

		public YIUIPrefabSlot u_ComHeaderCompSlotYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComAllViewParentRectTransform { get; private set; }

		public RectTransform u_ComUI_CultivationScheduleRectTransform { get; private set; }

		public RectTransform u_ComMaskDetailRectTransform { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_HeadGroupYIUIMatchUIElementSlot { get; private set; }

		public HorizontalLayoutGroup u_ComSlot_HeadGroupHorizontalLayoutGroup { get; private set; }

		public TextMeshProUGUI u_ComText_CharacterNameTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_PressureBarYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComContainer_StatusesRectTransform { get; private set; }

		public ScrollRect u_ComThreeViewScrollRect { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public RectTransform u_ComOverViewRectTransform { get; private set; }

		public YIUIPrefabSlot u_ComSlot_RatingBoardYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_ScheduleTipYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComSkillRectTransform { get; private set; }

		public YIUIPrefabSlot u_ComSlotYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComCoreBoxRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_Title300616TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Title300618TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTotalLogicTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Title300619TextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_CharaHeadYIUIMatchUIElementSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_Title300620TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Title300621TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTotalPerceptionTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Title300622TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueCellInfoTextMeshProUGUI { get; private set; }

		public RectTransform u_ComTipsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public RectTransform u_ComTempRectTransform { get; private set; }

		public UIStateBinder u_ComPanel_TabUIStateBinder { get; private set; }

		public UIStateBinder u_ComSkillLock { get; private set; }

		public RectTransform u_ComSkillRedPointRectTransform { get; private set; }

		public UIAnimationAdapter u_ComSkillRedPointUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComCoreBoxLock { get; private set; }

		public RectTransform u_ComCoreBoxRedPointRectTransform { get; private set; }

		public UIAnimationAdapter u_ComCoreBoxRedPointUIAnimationAdapter { get; private set; }

		public RectTransform u_ComImg_SelectLineRectTransform { get; private set; }

		public RectTransform u_ComAllPopupViewParentRectTransform { get; private set; }

		public CultivationHeaderComp u_UICultivationHeaderComp { get; private set; }

		public Item_PressureBar u_UIItem_PressureBar { get; private set; }

		public Item_CultiveRating_Board u_UIItem_CultiveRating_Board { get; private set; }

		public CultivationScheduleTip u_UICultivationScheduleTip { get; private set; }

		public StyleViewComponent u_UIStyleViewComponent { get; private set; }

		public UIEventP1<int> u_EventScheduleTabChange { get; private set; }

		protected UIEventHandleP1<int> u_EventScheduleTabChangeHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationSchedulePanelBase)(this)).u_ComCultivationSchedulePanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationSchedulePanelAnimator")));
			((CultivationSchedulePanelBase)(this)).u_ComCultivationSchedulePanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationSchedulePanelUIAnimationAdapter")));
			((CultivationSchedulePanelBase)(this)).u_ComHeaderCompSlotYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComHeaderCompSlotYIUIPrefabSlot")));
			((CultivationSchedulePanelBase)(this)).u_ComAllViewParentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComAllViewParentRectTransform")));
			((CultivationSchedulePanelBase)(this)).u_ComUI_CultivationScheduleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUI_CultivationScheduleRectTransform")));
			((CultivationSchedulePanelBase)(this)).u_ComMaskDetailRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMaskDetailRectTransform")));
			((CultivationSchedulePanelBase)(this)).u_ComSlot_HeadGroupYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_HeadGroupYIUIMatchUIElementSlot")));
			((CultivationSchedulePanelBase)(this)).u_ComSlot_HeadGroupHorizontalLayoutGroup = (HorizontalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<HorizontalLayoutGroup>((string)("u_ComSlot_HeadGroupHorizontalLayoutGroup")));
			((CultivationSchedulePanelBase)(this)).u_ComText_CharacterNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_CharacterNameTextMeshProUGUI")));
			((CultivationSchedulePanelBase)(this)).u_ComSlot_PressureBarYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_PressureBarYIUIPrefabSlot")));
			((CultivationSchedulePanelBase)(this)).u_ComContainer_StatusesRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_StatusesRectTransform")));
			((CultivationSchedulePanelBase)(this)).u_ComThreeViewScrollRect = (ScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ScrollRect>((string)("u_ComThreeViewScrollRect")));
			((CultivationSchedulePanelBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((CultivationSchedulePanelBase)(this)).u_ComOverViewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComOverViewRectTransform")));
			((CultivationSchedulePanelBase)(this)).u_ComSlot_RatingBoardYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_RatingBoardYIUIPrefabSlot")));
			((CultivationSchedulePanelBase)(this)).u_ComSlot_ScheduleTipYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_ScheduleTipYIUIPrefabSlot")));
			((CultivationSchedulePanelBase)(this)).u_ComSkillRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSkillRectTransform")));
			((CultivationSchedulePanelBase)(this)).u_ComSlotYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlotYIUIPrefabSlot")));
			((CultivationSchedulePanelBase)(this)).u_ComCoreBoxRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCoreBoxRectTransform")));
			((CultivationSchedulePanelBase)(this)).u_ComTxt_Title300616TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Title300616TextMeshProUGUI")));
			((CultivationSchedulePanelBase)(this)).u_ComTxt_Title300618TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Title300618TextMeshProUGUI")));
			((CultivationSchedulePanelBase)(this)).u_ComTxt_ValueTotalLogicTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTotalLogicTextMeshProUGUI")));
			((CultivationSchedulePanelBase)(this)).u_ComTxt_Title300619TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Title300619TextMeshProUGUI")));
			((CultivationSchedulePanelBase)(this)).u_ComSlot_CharaHeadYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_CharaHeadYIUIMatchUIElementSlot")));
			((CultivationSchedulePanelBase)(this)).u_ComTxt_Title300620TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Title300620TextMeshProUGUI")));
			((CultivationSchedulePanelBase)(this)).u_ComTxt_Title300621TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Title300621TextMeshProUGUI")));
			((CultivationSchedulePanelBase)(this)).u_ComTxt_ValueTotalPerceptionTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTotalPerceptionTextMeshProUGUI")));
			((CultivationSchedulePanelBase)(this)).u_ComTxt_Title300622TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Title300622TextMeshProUGUI")));
			((CultivationSchedulePanelBase)(this)).u_ComTxt_ValueCellInfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueCellInfoTextMeshProUGUI")));
			((CultivationSchedulePanelBase)(this)).u_ComTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTipsRectTransform")));
			((CultivationSchedulePanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((CultivationSchedulePanelBase)(this)).u_ComTempRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTempRectTransform")));
			((CultivationSchedulePanelBase)(this)).u_ComPanel_TabUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComPanel_TabUIStateBinder")));
			((CultivationSchedulePanelBase)(this)).u_ComSkillLock = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSkillLock")));
			((CultivationSchedulePanelBase)(this)).u_ComSkillRedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSkillRedPointRectTransform")));
			((CultivationSchedulePanelBase)(this)).u_ComSkillRedPointUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComSkillRedPointUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((CultivationSchedulePanelBase)(this)).u_ComSkillRedPointUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((CultivationSchedulePanelBase)(this)).u_ComCoreBoxLock = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCoreBoxLock")));
			((CultivationSchedulePanelBase)(this)).u_ComCoreBoxRedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCoreBoxRedPointRectTransform")));
			((CultivationSchedulePanelBase)(this)).u_ComCoreBoxRedPointUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCoreBoxRedPointUIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[1];
			array2[0] = ((CultivationSchedulePanelBase)(this)).u_ComCoreBoxRedPointUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((CultivationSchedulePanelBase)(this)).u_ComImg_SelectLineRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_SelectLineRectTransform")));
			((CultivationSchedulePanelBase)(this)).u_ComAllPopupViewParentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComAllPopupViewParentRectTransform")));
			((CultivationSchedulePanelBase)(this)).u_EventScheduleTabChange = (UIEventP1<int>)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP1<int>>((string)("u_EventScheduleTabChange")));
			((CultivationSchedulePanelBase)(this)).u_EventScheduleTabChangeHandle = (UIEventHandleP1<int>)(((UIEventP1<int>)(((CultivationSchedulePanelBase)(this)).u_EventScheduleTabChange)).Add((UIEventDelegate<int>)(new UIEventDelegate<int>(OnEventScheduleTabChangeAction))));
			((CultivationSchedulePanelBase)(this)).u_UICultivationHeaderComp = (CultivationHeaderComp)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationHeaderComp>((string)("CultivationHeaderComp")));
			((CultivationSchedulePanelBase)(this)).u_UIItem_PressureBar = (Item_PressureBar)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_PressureBar>((string)("Item_PressureBar")));
			((CultivationSchedulePanelBase)(this)).u_UIItem_CultiveRating_Board = (Item_CultiveRating_Board)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CultiveRating_Board>((string)("Item_CultiveRating_Board")));
			((CultivationSchedulePanelBase)(this)).u_UICultivationScheduleTip = (CultivationScheduleTip)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationScheduleTip>((string)("CultivationScheduleTip")));
			((CultivationSchedulePanelBase)(this)).u_UIStyleViewComponent = (StyleViewComponent)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<StyleViewComponent>((string)("StyleViewComponent")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP1<int>)(((CultivationSchedulePanelBase)(this)).u_EventScheduleTabChange)).Remove((UIEventHandleP1<int>)(((CultivationSchedulePanelBase)(this)).u_EventScheduleTabChangeHandle));
		}

		protected virtual void OnEventScheduleTabChangeAction(int p1)
		{
		}

		public virtual void ApplyStateTabSelect(ETabSelect stateEnum)
		{
			((UIStateBinder)(((CultivationSchedulePanelBase)(this)).u_ComPanel_TabUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateSkillLock(ESkillLock stateEnum)
		{
			((UIStateBinder)(((CultivationSchedulePanelBase)(this)).u_ComSkillLock)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateCoreBoxLock(ECoreBoxLock stateEnum)
		{
			((UIStateBinder)(((CultivationSchedulePanelBase)(this)).u_ComCoreBoxLock)).ApplyState(((int)stateEnum));
		}
	}
}
