namespace VGame.YIUI.CultivationNightHealing
{
	public abstract class Item_NightScheduleTopOptionBase : BaseComponent
	{
		public enum EOptionStyle
		{
			情绪管理,
			实战训练,
			全员大会
		}

		public const string PkgName = "CultivationNightHealing";

		public const string ResName = "Item_NightScheduleTopOption";

		public const string ResLoadPath = "VGameUI/CultivationNightHealing/Prefabs/Item/Item_NightScheduleTopOption.prefab";

		public UIStateBinder u_ComOptionStyle { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComPanel_FreeRectTransform { get; private set; }

		public UIAnimationAdapter u_ComPanel_FreeUIAnimationAdapter { get; private set; }

		public Image u_ComU_Free_HeadImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_FreeTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_SelectRectTransform { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter_Select { get; private set; }

		public Image u_ComImg_LiveSupport { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_LivePersonCount { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_Head_SmallYIUIMatchUIElementSlot { get; private set; }

		public RectTransform u_ComDifficultyRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_Diffcult { get; private set; }

		public TextMeshProUGUI u_ComTxt_RewardPreview { get; private set; }

		public TextMeshProUGUI u_ComTxt_Desc { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		public RectTransform u_ComImg_DisableMaskRectTransform { get; private set; }

		public YIUIPrefabSlot u_ComSlot_TipsYIUIPrefabSlot { get; private set; }

		public Item_PressureValue u_UIItem_PressureValue { get; private set; }

		public Tips_NotAchieved u_UITips_NotAchieved { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_NightScheduleTopOptionBase)(this)).u_ComOptionStyle = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComOptionStyle")));
			((Item_NightScheduleTopOptionBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_NightScheduleTopOptionBase)(this)).u_ComPanel_FreeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_FreeRectTransform")));
			((Item_NightScheduleTopOptionBase)(this)).u_ComPanel_FreeUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComPanel_FreeUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = ((Item_NightScheduleTopOptionBase)(this)).u_ComPanel_FreeUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((Item_NightScheduleTopOptionBase)(this)).u_ComU_Free_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComU_Free_HeadImage")));
			((Item_NightScheduleTopOptionBase)(this)).u_ComTxt_FreeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_FreeTextMeshProUGUI")));
			((Item_NightScheduleTopOptionBase)(this)).u_ComImg_SelectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_SelectRectTransform")));
			((Item_NightScheduleTopOptionBase)(this)).u_ComUIAnimationAdapter_Select = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter_Select")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array2[ExprUtility.Multiply((-1691519837), (0))] = ((Item_NightScheduleTopOptionBase)(this)).u_ComUIAnimationAdapter_Select;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((Item_NightScheduleTopOptionBase)(this)).u_ComImg_LiveSupport = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_LiveSupport")));
			((Item_NightScheduleTopOptionBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_NightScheduleTopOptionBase)(this)).u_ComTxt_LivePersonCount = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LivePersonCount")));
			((Item_NightScheduleTopOptionBase)(this)).u_ComSlot_Head_SmallYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_Head_SmallYIUIMatchUIElementSlot")));
			((Item_NightScheduleTopOptionBase)(this)).u_ComDifficultyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDifficultyRectTransform")));
			((Item_NightScheduleTopOptionBase)(this)).u_ComTxt_Diffcult = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Diffcult")));
			((Item_NightScheduleTopOptionBase)(this)).u_ComTxt_RewardPreview = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RewardPreview")));
			((Item_NightScheduleTopOptionBase)(this)).u_ComTxt_Desc = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Desc")));
			((Item_NightScheduleTopOptionBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
			((Item_NightScheduleTopOptionBase)(this)).u_ComImg_DisableMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_DisableMaskRectTransform")));
			((Item_NightScheduleTopOptionBase)(this)).u_ComSlot_TipsYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_TipsYIUIPrefabSlot")));
			((Item_NightScheduleTopOptionBase)(this)).u_UIItem_PressureValue = (Item_PressureValue)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_PressureValue>((string)("Item_PressureValue")));
			((Item_NightScheduleTopOptionBase)(this)).u_UITips_NotAchieved = (Tips_NotAchieved)(YIUIFactory.InstantiateResetToFullScreen<Tips_NotAchieved>((RectTransform)(((Item_NightScheduleTopOptionBase)(this)).u_ComSlot_TipsYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UITips_NotAchieved"), (UIBase)(((Item_NightScheduleTopOptionBase)(this)).u_UITips_NotAchieved));
			((Item_NightScheduleTopOptionBase)(this)).u_ComSlot_TipsYIUIPrefabSlot.rumTimeChildUIBase = ((Item_NightScheduleTopOptionBase)(this)).u_UITips_NotAchieved;
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateOptionStyle(EOptionStyle stateEnum)
		{
			((UIStateBinder)(((Item_NightScheduleTopOptionBase)(this)).u_ComOptionStyle)).ApplyState(((int)stateEnum));
		}
	}
}
