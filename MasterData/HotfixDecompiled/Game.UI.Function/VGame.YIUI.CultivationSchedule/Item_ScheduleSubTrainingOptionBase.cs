namespace VGame.YIUI.CultivationSchedule
{
	public abstract class Item_ScheduleSubTrainingOptionBase : BaseComponent
	{
		public enum EType
		{
			Physical,
			Performance,
			Strategy
		}

		public const string PkgName = "CultivationSchedule";

		public const string ResName = "Item_ScheduleSubTrainingOption";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/New/Item_ScheduleSubTrainingOption.prefab";

		public UIStateBinder u_ComTrainingTypeStateBinder { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public VerticalLayoutGroup u_ComItem_ScheduleSubTrainingOptionVerticalLayoutGroup { get; private set; }

		public RectTransform u_ComImg_SelectFrameRectTransform { get; private set; }

		public RectTransform u_ComPanel_FreeRectTransform { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter_Free { get; private set; }

		public Image u_ComU_Free_HeadImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_FreeTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Pressure { get; private set; }

		public YIUIMatchUIElementSlot u_ComHeadYIUIMatchUIElementSlot { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_List2_Content_1YIUIMatchUIElementSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_LabelYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComImg_DisableMaskRectTransform { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		public Item_Schedule_Option_Label u_UIItem_Schedule_Option_Label { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ScheduleSubTrainingOptionBase)(this)).u_ComTrainingTypeStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTrainingTypeStateBinder")));
			((Item_ScheduleSubTrainingOptionBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_ScheduleSubTrainingOptionBase)(this)).u_ComItem_ScheduleSubTrainingOptionVerticalLayoutGroup = (VerticalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VerticalLayoutGroup>((string)("u_ComItem_ScheduleSubTrainingOptionVerticalLayoutGroup")));
			((Item_ScheduleSubTrainingOptionBase)(this)).u_ComImg_SelectFrameRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_SelectFrameRectTransform")));
			((Item_ScheduleSubTrainingOptionBase)(this)).u_ComPanel_FreeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_FreeRectTransform")));
			((Item_ScheduleSubTrainingOptionBase)(this)).u_ComUIAnimationAdapter_Free = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter_Free")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((Item_ScheduleSubTrainingOptionBase)(this)).u_ComUIAnimationAdapter_Free;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((Item_ScheduleSubTrainingOptionBase)(this)).u_ComU_Free_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComU_Free_HeadImage")));
			((Item_ScheduleSubTrainingOptionBase)(this)).u_ComTxt_FreeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_FreeTextMeshProUGUI")));
			((Item_ScheduleSubTrainingOptionBase)(this)).u_ComTxt_Pressure = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Pressure")));
			((Item_ScheduleSubTrainingOptionBase)(this)).u_ComHeadYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComHeadYIUIMatchUIElementSlot")));
			((Item_ScheduleSubTrainingOptionBase)(this)).u_ComSlot_List2_Content_1YIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_List2_Content_1YIUIMatchUIElementSlot")));
			((Item_ScheduleSubTrainingOptionBase)(this)).u_ComSlot_LabelYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_LabelYIUIPrefabSlot")));
			((Item_ScheduleSubTrainingOptionBase)(this)).u_ComImg_DisableMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_DisableMaskRectTransform")));
			((Item_ScheduleSubTrainingOptionBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
			((Item_ScheduleSubTrainingOptionBase)(this)).u_UIItem_Schedule_Option_Label = (Item_Schedule_Option_Label)(YIUIFactory.InstantiateResetToFullScreen<Item_Schedule_Option_Label>((RectTransform)(((Item_ScheduleSubTrainingOptionBase)(this)).u_ComSlot_LabelYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Schedule_Option_Label"), (UIBase)(((Item_ScheduleSubTrainingOptionBase)(this)).u_UIItem_Schedule_Option_Label));
			((Item_ScheduleSubTrainingOptionBase)(this)).u_ComSlot_LabelYIUIPrefabSlot.rumTimeChildUIBase = ((Item_ScheduleSubTrainingOptionBase)(this)).u_UIItem_Schedule_Option_Label;
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateType(EType stateEnum)
		{
			((UIStateBinder)(((Item_ScheduleSubTrainingOptionBase)(this)).u_ComTrainingTypeStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
