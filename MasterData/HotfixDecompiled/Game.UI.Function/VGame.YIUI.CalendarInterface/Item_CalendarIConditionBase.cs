namespace VGame.YIUI.CalendarInterface
{
	public abstract class Item_CalendarIConditionBase : BaseComponent
	{
		public const string PkgName = "CalendarInterface";

		public const string ResName = "Item_CalendarICondition";

		public const string ResLoadPath = "VGameUI/CalendarInterface/Prefabs/DependentRes/Item/Item_CalendarICondition.prefab";

		public UIStateBinder u_ComItem_CalendarIConditionUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComText_ConditionTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CalendarIConditionBase)(this)).u_ComItem_CalendarIConditionUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_CalendarIConditionUIStateBinder")));
			((Item_CalendarIConditionBase)(this)).u_ComText_ConditionTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ConditionTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
