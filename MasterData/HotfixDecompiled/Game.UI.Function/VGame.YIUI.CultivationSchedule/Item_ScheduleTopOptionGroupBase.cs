namespace VGame.YIUI.CultivationSchedule
{
	public abstract class Item_ScheduleTopOptionGroupBase : BaseComponent
	{
		public const string PkgName = "CultivationSchedule";

		public const string ResName = "Item_ScheduleTopOptionGroup";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/New/Item_ScheduleTopOptionGroup.prefab";

		public YIUIMatchUIElementSlot u_ComSlot_ScheduleList1_OptionYIUIMatchUIElementSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ScheduleTopOptionGroupBase)(this)).u_ComSlot_ScheduleList1_OptionYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_ScheduleList1_OptionYIUIMatchUIElementSlot")));
			((Item_ScheduleTopOptionGroupBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_ScheduleTopOptionGroupBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
