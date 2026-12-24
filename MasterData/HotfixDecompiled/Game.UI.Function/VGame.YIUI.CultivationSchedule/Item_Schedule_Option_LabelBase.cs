namespace VGame.YIUI.CultivationSchedule
{
	public abstract class Item_Schedule_Option_LabelBase : BaseComponent
	{
		public const string PkgName = "CultivationSchedule";

		public const string ResName = "Item_Schedule_Option_Label";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/New/Item_Schedule_Option_Label.prefab";

		public UIStateBinder u_ComLabelStyleStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Schedule_Option_LabelBase)(this)).u_ComLabelStyleStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComLabelStyleStateBinder")));
			((Item_Schedule_Option_LabelBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
