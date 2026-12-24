namespace VGame.YIUI.CalendarInterface
{
	public abstract class Item_ScheduleRulesBase : BaseComponent
	{
		public const string PkgName = "CalendarInterface";

		public const string ResName = "Item_ScheduleRules";

		public const string ResLoadPath = "VGameUI/CalendarInterface/Prefabs/DependentRes/Item/Item_ScheduleRules.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ScheduleRulesBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_ScheduleRulesBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
