namespace VGame.YIUI.CalendarInterface
{
	public abstract class CalendarItemBase : BaseComponent
	{
		public enum Eu_ComCalendarItemUIStateBinder
		{
			normal,
			Passed
		}

		public enum Eu_ComSelectedUIStateBinder
		{
			rest,
			knockout,
			birthday,
			girlGroup,
			girlGroupRest,
			GirlGroupFestival
		}

		public const string PkgName = "CalendarInterface";

		public const string ResName = "CalendarItem";

		public const string ResLoadPath = "VGameUI/CalendarInterface/Prefabs/DependentRes/Item/CalendarItem.prefab";

		public UIStateBinder u_ComCalendarItemUIStateBinder { get; private set; }

		public LayoutElement u_ComCalendarItemLayoutElement { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComPointLineRectTransform { get; private set; }

		public TextMeshProUGUI u_ComMonthTxtNumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComMonthTxtNum_EnTextMeshProUGUI { get; private set; }

		public RectTransform u_ComCardRectTransform { get; private set; }

		public UIStateBinder u_ComSelectedUIStateBinder { get; private set; }

		public CanvasGroup u_ComCardCanvasGroup { get; private set; }

		public LayoutElement u_ComCardLayoutElement { get; private set; }

		public LayoutElement u_ComLSideMark_TodayLayoutElement { get; private set; }

		public CanvasGroup u_ComLSideMark_TodayCanvasGroup { get; private set; }

		public RectTransform u_ComTodayMark_NormalRectTransform { get; private set; }

		public RectTransform u_ComTodayMark_HolidayRectTransform { get; private set; }

		public RectTransform u_ComTodayMark_StoryRectTransform { get; private set; }

		public RectTransform u_ComTodayMark_Holiday_StoryRectTransform { get; private set; }

		public RectTransform u_ComTodayMark_Match_StoryRectTransform { get; private set; }

		public CanvasGroup u_ComRSideMark_MatchDayCanvasGroup { get; private set; }

		public LayoutElement u_ComRSideMark_MatchDayLayoutElement { get; private set; }

		public TextMeshProUGUI u_ComRSideMark_MatchDay_TxtTextMeshProUGUI { get; private set; }

		public LayoutElement u_ComRSideMark_MatchDay_TxtLayoutElement { get; private set; }

		public CanvasGroup u_ComRSideMark_HolidayCanvasGroup { get; private set; }

		public LayoutElement u_ComRSideMark_HolidayLayoutElement { get; private set; }

		public TextMeshProUGUI u_ComRSideMark_Holiday_TxtTextMeshProUGUI { get; private set; }

		public CanvasGroup u_ComRSideMark_Holiday_StoryCanvasGroup { get; private set; }

		public LayoutElement u_ComRSideMark_Holiday_StoryLayoutElement { get; private set; }

		public CanvasRenderer u_ComSpecialScheduleDayTxtCanvasRenderer { get; private set; }

		public TextMeshProUGUI u_ComSpecialScheduleDayTxtTextMeshProUGUI { get; private set; }

		public CanvasGroup u_ComRSideMark_Match_StoryCanvasGroup { get; private set; }

		public LayoutElement u_ComRSideMark_Match_StoryLayoutElement { get; private set; }

		public TextMeshProUGUI u_ComCalendarItemTxtTextMeshProUGUI { get; private set; }

		public LayoutElement u_ComCalendarItemTxtLayoutElement { get; private set; }

		public CanvasGroup u_ComBg_ListCanvasGroup { get; private set; }

		public LayoutElement u_ComBannerLayoutElement { get; private set; }

		public CanvasGroup u_ComBg_Cap_ExpandedCanvasGroup { get; private set; }

		public CanvasGroup u_ComBg_Cap_CollapsedCanvasGroup { get; private set; }

		public CanvasGroup u_ComBg_Cap_Collapsed_StoryCanvasGroup { get; private set; }

		public TextMeshProUGUI u_ComText_LeftDayTextMeshProUGUI { get; private set; }

		public CanvasGroup u_ComText_LeftDayCanvasGroup { get; private set; }

		public CanvasGroup u_ComText_LeftDay_TodayCanvasGroup { get; private set; }

		public TextMeshProUGUI u_ComText_MatchNameTextMeshProUGUI { get; private set; }

		public CanvasGroup u_ComText_MatchNameCanvasGroup { get; private set; }

		public CanvasGroup u_ComImg_Past_MaskCanvasGroup { get; private set; }

		public CanvasGroup u_ComImg_Past_Mask_StoryCanvasGroup { get; private set; }

		public Image u_ComIcon_weatherImage { get; private set; }

		public CanvasGroup u_ComEliminateCanvasGroup { get; private set; }

		public CanvasGroup u_ComListCanvasGroup { get; private set; }

		public RectTransform u_ComIcon_LockRectTransform { get; private set; }

		public Item_CalendarICondition u_UIItem_CalendarICondition_0 { get; private set; }

		public Item_CalendarICondition u_UIItem_CalendarICondition_1 { get; private set; }

		public Item_CalendarICondition u_UIItem_CalendarICondition_2 { get; private set; }

		public List<Item_CalendarICondition> Item_CalendarIConditionList { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CalendarItemBase)(this)).u_ComCalendarItemUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCalendarItemUIStateBinder")));
			((CalendarItemBase)(this)).u_ComCalendarItemLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComCalendarItemLayoutElement")));
			((CalendarItemBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((CalendarItemBase)(this)).u_ComPointLineRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPointLineRectTransform")));
			((CalendarItemBase)(this)).u_ComMonthTxtNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMonthTxtNumTextMeshProUGUI")));
			((CalendarItemBase)(this)).u_ComMonthTxtNum_EnTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMonthTxtNum_EnTextMeshProUGUI")));
			((CalendarItemBase)(this)).u_ComCardRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCardRectTransform")));
			((CalendarItemBase)(this)).u_ComSelectedUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSelectedUIStateBinder")));
			((CalendarItemBase)(this)).u_ComCardCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComCardCanvasGroup")));
			((CalendarItemBase)(this)).u_ComCardLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComCardLayoutElement")));
			((CalendarItemBase)(this)).u_ComLSideMark_TodayLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComLSideMark_TodayLayoutElement")));
			((CalendarItemBase)(this)).u_ComLSideMark_TodayCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComLSideMark_TodayCanvasGroup")));
			((CalendarItemBase)(this)).u_ComTodayMark_NormalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTodayMark_NormalRectTransform")));
			((CalendarItemBase)(this)).u_ComTodayMark_HolidayRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTodayMark_HolidayRectTransform")));
			((CalendarItemBase)(this)).u_ComTodayMark_StoryRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTodayMark_StoryRectTransform")));
			((CalendarItemBase)(this)).u_ComTodayMark_Holiday_StoryRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTodayMark_Holiday_StoryRectTransform")));
			((CalendarItemBase)(this)).u_ComTodayMark_Match_StoryRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTodayMark_Match_StoryRectTransform")));
			((CalendarItemBase)(this)).u_ComRSideMark_MatchDayCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComRSideMark_MatchDayCanvasGroup")));
			((CalendarItemBase)(this)).u_ComRSideMark_MatchDayLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComRSideMark_MatchDayLayoutElement")));
			((CalendarItemBase)(this)).u_ComRSideMark_MatchDay_TxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComRSideMark_MatchDay_TxtTextMeshProUGUI")));
			((CalendarItemBase)(this)).u_ComRSideMark_MatchDay_TxtLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComRSideMark_MatchDay_TxtLayoutElement")));
			((CalendarItemBase)(this)).u_ComRSideMark_HolidayCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComRSideMark_HolidayCanvasGroup")));
			((CalendarItemBase)(this)).u_ComRSideMark_HolidayLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComRSideMark_HolidayLayoutElement")));
			((CalendarItemBase)(this)).u_ComRSideMark_Holiday_TxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComRSideMark_Holiday_TxtTextMeshProUGUI")));
			((CalendarItemBase)(this)).u_ComRSideMark_Holiday_StoryCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComRSideMark_Holiday_StoryCanvasGroup")));
			((CalendarItemBase)(this)).u_ComRSideMark_Holiday_StoryLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComRSideMark_Holiday_StoryLayoutElement")));
			((CalendarItemBase)(this)).u_ComSpecialScheduleDayTxtCanvasRenderer = (CanvasRenderer)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasRenderer>((string)("u_ComSpecialScheduleDayTxtCanvasRenderer")));
			((CalendarItemBase)(this)).u_ComSpecialScheduleDayTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComSpecialScheduleDayTxtTextMeshProUGUI")));
			((CalendarItemBase)(this)).u_ComRSideMark_Match_StoryCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComRSideMark_Match_StoryCanvasGroup")));
			((CalendarItemBase)(this)).u_ComRSideMark_Match_StoryLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComRSideMark_Match_StoryLayoutElement")));
			((CalendarItemBase)(this)).u_ComCalendarItemTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCalendarItemTxtTextMeshProUGUI")));
			((CalendarItemBase)(this)).u_ComCalendarItemTxtLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComCalendarItemTxtLayoutElement")));
			((CalendarItemBase)(this)).u_ComBg_ListCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComBg_ListCanvasGroup")));
			((CalendarItemBase)(this)).u_ComBannerLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComBannerLayoutElement")));
			((CalendarItemBase)(this)).u_ComBg_Cap_ExpandedCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComBg_Cap_ExpandedCanvasGroup")));
			((CalendarItemBase)(this)).u_ComBg_Cap_CollapsedCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComBg_Cap_CollapsedCanvasGroup")));
			((CalendarItemBase)(this)).u_ComBg_Cap_Collapsed_StoryCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComBg_Cap_Collapsed_StoryCanvasGroup")));
			((CalendarItemBase)(this)).u_ComText_LeftDayTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_LeftDayTextMeshProUGUI")));
			((CalendarItemBase)(this)).u_ComText_LeftDayCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComText_LeftDayCanvasGroup")));
			((CalendarItemBase)(this)).u_ComText_LeftDay_TodayCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComText_LeftDay_TodayCanvasGroup")));
			((CalendarItemBase)(this)).u_ComText_MatchNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_MatchNameTextMeshProUGUI")));
			((CalendarItemBase)(this)).u_ComText_MatchNameCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComText_MatchNameCanvasGroup")));
			((CalendarItemBase)(this)).u_ComImg_Past_MaskCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComImg_Past_MaskCanvasGroup")));
			((CalendarItemBase)(this)).u_ComImg_Past_Mask_StoryCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComImg_Past_Mask_StoryCanvasGroup")));
			((CalendarItemBase)(this)).u_ComIcon_weatherImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_weatherImage")));
			((CalendarItemBase)(this)).u_ComEliminateCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComEliminateCanvasGroup")));
			((CalendarItemBase)(this)).u_ComListCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComListCanvasGroup")));
			((CalendarItemBase)(this)).u_ComIcon_LockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_LockRectTransform")));
			((CalendarItemBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((CalendarItemBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((CalendarItemBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
			((CalendarItemBase)(this)).u_UIItem_CalendarICondition_0 = (Item_CalendarICondition)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CalendarICondition>((string)("Item_CalendarICondition_0")));
			((CalendarItemBase)(this)).u_UIItem_CalendarICondition_1 = (Item_CalendarICondition)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CalendarICondition>((string)("Item_CalendarICondition_1")));
			((CalendarItemBase)(this)).u_UIItem_CalendarICondition_2 = (Item_CalendarICondition)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CalendarICondition>((string)("Item_CalendarICondition_2")));
			((CalendarItemBase)(this)).Item_CalendarIConditionList = (List<Item_CalendarICondition>)(new List<Item_CalendarICondition>(3)
			{
				((CalendarItemBase)(this)).u_UIItem_CalendarICondition_0,
				((CalendarItemBase)(this)).u_UIItem_CalendarICondition_1,
				((CalendarItemBase)(this)).u_UIItem_CalendarICondition_2
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CalendarItemBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((CalendarItemBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStateu_ComCalendarItemUIStateBinder(Eu_ComCalendarItemUIStateBinder stateEnum)
		{
			((UIStateBinder)(((CalendarItemBase)(this)).u_ComCalendarItemUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateu_ComSelectedUIStateBinder(Eu_ComSelectedUIStateBinder stateEnum)
		{
			((UIStateBinder)(((CalendarItemBase)(this)).u_ComSelectedUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
