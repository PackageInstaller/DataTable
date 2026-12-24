namespace VGame.YIUI.CalendarInterface
{
	public abstract class ScheduleRulesGroupBase : BaseComponent
	{
		public const string PkgName = "CalendarInterface";

		public const string ResName = "ScheduleRulesGroup";

		public const string ResLoadPath = "VGameUI/CalendarInterface/Prefabs/DependentRes/Item/ScheduleRulesGroup.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((ScheduleRulesGroupBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((ScheduleRulesGroupBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
