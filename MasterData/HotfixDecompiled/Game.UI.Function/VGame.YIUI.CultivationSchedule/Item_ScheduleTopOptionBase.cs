namespace VGame.YIUI.CultivationSchedule
{
	public abstract class Item_ScheduleTopOptionBase : BaseComponent
	{
		public enum EOptionStyle
		{
			直播,
			训练,
			外出休息,
			约会,
			直播外援
		}

		public const string PkgName = "CultivationSchedule";

		public const string ResName = "Item_ScheduleTopOption";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/New/Item_ScheduleTopOption.prefab";

		public YIUIMatchUIElementSlot u_ComSlot_Head_SmallYIUIMatchUIElementSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_Pressure { get; private set; }

		public TextMeshProUGUI u_ComTxt_RewardPreview { get; private set; }

		public TextMeshProUGUI u_ComTxt_Desc { get; private set; }

		public TextMeshProUGUI u_ComTxt_LivePersonCount { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_SelectRectTransform { get; private set; }

		public UIStateBinder u_ComScheduleTypeStateBinder { get; private set; }

		public RectTransform u_ComImg_DisableMaskRectTransform { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public Image u_ComImg_LiveSupport { get; private set; }

		public RectTransform u_ComPanel_FreeRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_FreeTextMeshProUGUI { get; private set; }

		public RectTransform u_ComPressureRectTransform { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter_Select { get; private set; }

		public Image u_ComU_Free_HeadImage { get; private set; }

		public UIAnimationAdapter u_ComPanel_FreeUIAnimationAdapter { get; private set; }

		public Tips_NotAchieved u_UITips_NotAchieved { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ScheduleTopOptionBase)(this)).u_ComSlot_Head_SmallYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_Head_SmallYIUIMatchUIElementSlot")));
			((Item_ScheduleTopOptionBase)(this)).u_ComTxt_Pressure = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Pressure")));
			((Item_ScheduleTopOptionBase)(this)).u_ComTxt_RewardPreview = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RewardPreview")));
			((Item_ScheduleTopOptionBase)(this)).u_ComTxt_Desc = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Desc")));
			((Item_ScheduleTopOptionBase)(this)).u_ComTxt_LivePersonCount = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LivePersonCount")));
			((Item_ScheduleTopOptionBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_ScheduleTopOptionBase)(this)).u_ComImg_SelectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_SelectRectTransform")));
			((Item_ScheduleTopOptionBase)(this)).u_ComScheduleTypeStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComScheduleTypeStateBinder")));
			((Item_ScheduleTopOptionBase)(this)).u_ComImg_DisableMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_DisableMaskRectTransform")));
			((Item_ScheduleTopOptionBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
			((Item_ScheduleTopOptionBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_ScheduleTopOptionBase)(this)).u_ComImg_LiveSupport = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_LiveSupport")));
			((Item_ScheduleTopOptionBase)(this)).u_ComPanel_FreeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_FreeRectTransform")));
			((Item_ScheduleTopOptionBase)(this)).u_ComTxt_FreeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_FreeTextMeshProUGUI")));
			((Item_ScheduleTopOptionBase)(this)).u_ComPressureRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPressureRectTransform")));
			((Item_ScheduleTopOptionBase)(this)).u_ComUIAnimationAdapter_Select = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter_Select")));
			((Item_ScheduleTopOptionBase)(this)).u_ComU_Free_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComU_Free_HeadImage")));
			((Item_ScheduleTopOptionBase)(this)).u_ComPanel_FreeUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComPanel_FreeUIAnimationAdapter")));
			((Item_ScheduleTopOptionBase)(this)).u_UITips_NotAchieved = (Tips_NotAchieved)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Tips_NotAchieved>((string)("Tips_NotAchieved")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateOptionStyle(EOptionStyle stateEnum)
		{
			((UIStateBinder)(((Item_ScheduleTopOptionBase)(this)).u_ComScheduleTypeStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
