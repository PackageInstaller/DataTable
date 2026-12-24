namespace VGame.YIUI.Common
{
	public abstract class Item_DateInfoBoardBase : BaseComponent
	{
		public enum EBtnStates
		{
			Active,
			InActive,
			Insufficient
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_DateInfoBoard";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item_DateInfoBoard.prefab";

		public UIAnimationAdapter u_ComExtraInfoAnimationAdapter { get; private set; }

		public RectTransform u_ComContainer_SpecialDateRectTransform { get; private set; }

		public Image u_ComImg_HeadImage { get; private set; }

		public TextMeshProUGUI u_ComText_SpecialDateTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_MonthsTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_DaysTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNode_NoWeatherRectTransform { get; private set; }

		public Image u_ComImg_DaytimeImage { get; private set; }

		public Image u_ComImg_MorningImage { get; private set; }

		public Image u_ComImg_NighttimeImage { get; private set; }

		public Image u_ComImg_EveningImage { get; private set; }

		public RectTransform u_ComNode_WeatherRectTransform { get; private set; }

		public Image u_ComImg_WeatherImage { get; private set; }

		public TextMeshProUGUI u_ComText_MatchNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_CompletedIntelligenceCount { get; private set; }

		public RectTransform u_ComPnl_CultivationDay { get; private set; }

		public TextMeshProUGUI u_ComText_RemainCultivationDays { get; private set; }

		public TextMeshProUGUI u_ComText_LeftDayOtherFontTextMeshProUGUI { get; private set; }

		public RectTransform u_ComPnl_MatchDay { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_CultivationConditionItemYIUIMatchUIElementSlot { get; private set; }

		public RectTransform u_ComNewIntelligenceTipsImgRectTransform { get; private set; }

		public RectTransform u_ComBtn_ExtraInfoRectTransform { get; private set; }

		public UIButton u_ComBtn_ExtraInfoUIButton { get; private set; }

		public UIStateBinder u_ComBtnStates { get; private set; }

		public UIEventP0 u_EventClickAction { get; private set; }

		protected UIEventHandleP0 u_EventClickActionHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_DateInfoBoardBase)(this)).u_ComExtraInfoAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComExtraInfoAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((Item_DateInfoBoardBase)(this)).u_ComExtraInfoAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((Item_DateInfoBoardBase)(this)).u_ComContainer_SpecialDateRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_SpecialDateRectTransform")));
			((Item_DateInfoBoardBase)(this)).u_ComImg_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_HeadImage")));
			((Item_DateInfoBoardBase)(this)).u_ComText_SpecialDateTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_SpecialDateTextMeshProUGUI")));
			((Item_DateInfoBoardBase)(this)).u_ComText_MonthsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_MonthsTextMeshProUGUI")));
			((Item_DateInfoBoardBase)(this)).u_ComText_DaysTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_DaysTextMeshProUGUI")));
			((Item_DateInfoBoardBase)(this)).u_ComNode_NoWeatherRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_NoWeatherRectTransform")));
			((Item_DateInfoBoardBase)(this)).u_ComImg_DaytimeImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_DaytimeImage")));
			((Item_DateInfoBoardBase)(this)).u_ComImg_MorningImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_MorningImage")));
			((Item_DateInfoBoardBase)(this)).u_ComImg_NighttimeImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_NighttimeImage")));
			((Item_DateInfoBoardBase)(this)).u_ComImg_EveningImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_EveningImage")));
			((Item_DateInfoBoardBase)(this)).u_ComNode_WeatherRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_WeatherRectTransform")));
			((Item_DateInfoBoardBase)(this)).u_ComImg_WeatherImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_WeatherImage")));
			((Item_DateInfoBoardBase)(this)).u_ComText_MatchNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_MatchNameTextMeshProUGUI")));
			((Item_DateInfoBoardBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((Item_DateInfoBoardBase)(this)).u_ComText_CompletedIntelligenceCount = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_CompletedIntelligenceCount")));
			((Item_DateInfoBoardBase)(this)).u_ComPnl_CultivationDay = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_CultivationDay")));
			((Item_DateInfoBoardBase)(this)).u_ComText_RemainCultivationDays = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_RemainCultivationDays")));
			((Item_DateInfoBoardBase)(this)).u_ComText_LeftDayOtherFontTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_LeftDayOtherFontTextMeshProUGUI")));
			((Item_DateInfoBoardBase)(this)).u_ComPnl_MatchDay = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_MatchDay")));
			((Item_DateInfoBoardBase)(this)).u_ComSlot_CultivationConditionItemYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_CultivationConditionItemYIUIMatchUIElementSlot")));
			((Item_DateInfoBoardBase)(this)).u_ComNewIntelligenceTipsImgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNewIntelligenceTipsImgRectTransform")));
			((Item_DateInfoBoardBase)(this)).u_ComBtn_ExtraInfoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_ExtraInfoRectTransform")));
			((Item_DateInfoBoardBase)(this)).u_ComBtn_ExtraInfoUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ExtraInfoUIButton")));
			((Item_DateInfoBoardBase)(this)).u_ComBtnStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtnStates")));
			((Item_DateInfoBoardBase)(this)).u_EventClickAction = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickAction")));
			((Item_DateInfoBoardBase)(this)).u_EventClickActionHandle = (UIEventHandleP0)(((UIEventP0)(((Item_DateInfoBoardBase)(this)).u_EventClickAction)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickActionAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_DateInfoBoardBase)(this)).u_EventClickAction)).Remove((UIEventHandleP0)(((Item_DateInfoBoardBase)(this)).u_EventClickActionHandle));
		}

		protected virtual void OnEventClickActionAction()
		{
		}

		public virtual void ApplyStateBtnStates(EBtnStates stateEnum)
		{
			((UIStateBinder)(((Item_DateInfoBoardBase)(this)).u_ComBtnStates)).ApplyState(((int)stateEnum));
		}
	}
}
