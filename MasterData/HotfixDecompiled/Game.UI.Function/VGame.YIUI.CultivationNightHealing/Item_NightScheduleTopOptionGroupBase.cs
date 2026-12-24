namespace VGame.YIUI.CultivationNightHealing
{
	public abstract class Item_NightScheduleTopOptionGroupBase : BaseComponent
	{
		public const string PkgName = "CultivationNightHealing";

		public const string ResName = "Item_NightScheduleTopOptionGroup";

		public const string ResLoadPath = "VGameUI/CultivationNightHealing/Prefabs/Item/Item_NightScheduleTopOptionGroup.prefab";

		public YIUIMatchUIElementSlot u_ComSlot_ScheduleList1_OptionYIUIMatchUIElementSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_NightScheduleTopOptionGroupBase)(this)).u_ComSlot_ScheduleList1_OptionYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_ScheduleList1_OptionYIUIMatchUIElementSlot")));
			((Item_NightScheduleTopOptionGroupBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_NightScheduleTopOptionGroupBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
