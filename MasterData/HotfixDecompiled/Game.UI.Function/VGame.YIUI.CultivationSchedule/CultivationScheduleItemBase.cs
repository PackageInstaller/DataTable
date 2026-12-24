namespace VGame.YIUI.CultivationSchedule
{
	public abstract class CultivationScheduleItemBase : BaseComponent
	{
		public enum Etype
		{
			State0_live,
			State1_training,
			State2_rest,
			State3_date
		}

		public const string PkgName = "CultivationSchedule";

		public const string ResName = "CultivationScheduleItem";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/Items/CultivationScheduleItem.prefab";

		public TextMeshProUGUI u_ComText_NameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComContainer_PressureRectTransform { get; private set; }

		public TextMeshProUGUI u_ComText_ValueTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComReward1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComReward1_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComReward1_2YIUIPrefabSlot { get; private set; }

		public UIStateBinder u_ComType { get; private set; }

		public RectTransform u_ComImg_LineRectTransform { get; private set; }

		public CultivationScheduleReward u_UICultivationScheduleReward_1 { get; private set; }

		public CultivationScheduleReward u_UICultivationScheduleReward_2 { get; private set; }

		public CultivationScheduleReward u_UICultivationScheduleReward_3 { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationScheduleItemBase)(this)).u_ComText_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_NameTextMeshProUGUI")));
			((CultivationScheduleItemBase)(this)).u_ComContainer_PressureRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_PressureRectTransform")));
			((CultivationScheduleItemBase)(this)).u_ComText_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ValueTextMeshProUGUI")));
			((CultivationScheduleItemBase)(this)).u_ComReward1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComReward1YIUIPrefabSlot")));
			((CultivationScheduleItemBase)(this)).u_ComReward1_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComReward1_1YIUIPrefabSlot")));
			((CultivationScheduleItemBase)(this)).u_ComReward1_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComReward1_2YIUIPrefabSlot")));
			((CultivationScheduleItemBase)(this)).u_ComType = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComType")));
			((CultivationScheduleItemBase)(this)).u_ComImg_LineRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_LineRectTransform")));
			((CultivationScheduleItemBase)(this)).u_UICultivationScheduleReward_1 = (CultivationScheduleReward)(YIUIFactory.InstantiateResetToFullScreen<CultivationScheduleReward>((RectTransform)(((CultivationScheduleItemBase)(this)).u_ComReward1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UICultivationScheduleReward_1"), (UIBase)(((CultivationScheduleItemBase)(this)).u_UICultivationScheduleReward_1));
			((CultivationScheduleItemBase)(this)).u_ComReward1YIUIPrefabSlot.rumTimeChildUIBase = ((CultivationScheduleItemBase)(this)).u_UICultivationScheduleReward_1;
			((CultivationScheduleItemBase)(this)).u_UICultivationScheduleReward_2 = (CultivationScheduleReward)(YIUIFactory.InstantiateResetToFullScreen<CultivationScheduleReward>((RectTransform)(((CultivationScheduleItemBase)(this)).u_ComReward1_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UICultivationScheduleReward_2"), (UIBase)(((CultivationScheduleItemBase)(this)).u_UICultivationScheduleReward_2));
			((CultivationScheduleItemBase)(this)).u_ComReward1_1YIUIPrefabSlot.rumTimeChildUIBase = ((CultivationScheduleItemBase)(this)).u_UICultivationScheduleReward_2;
			((CultivationScheduleItemBase)(this)).u_UICultivationScheduleReward_3 = (CultivationScheduleReward)(YIUIFactory.InstantiateResetToFullScreen<CultivationScheduleReward>((RectTransform)(((CultivationScheduleItemBase)(this)).u_ComReward1_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UICultivationScheduleReward_3"), (UIBase)(((CultivationScheduleItemBase)(this)).u_UICultivationScheduleReward_3));
			((CultivationScheduleItemBase)(this)).u_ComReward1_2YIUIPrefabSlot.rumTimeChildUIBase = ((CultivationScheduleItemBase)(this)).u_UICultivationScheduleReward_3;
		}

		protected sealed override void UnUIBind()
		{
		}

		protected virtual void ApplyStatetype(Etype stateEnum)
		{
			((UIStateBinder)(((CultivationScheduleItemBase)(this)).u_ComType)).ApplyState(((int)stateEnum));
		}
	}
}
