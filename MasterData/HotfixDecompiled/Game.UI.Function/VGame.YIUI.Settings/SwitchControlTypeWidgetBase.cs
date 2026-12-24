namespace VGame.YIUI.Settings
{
	public abstract class SwitchControlTypeWidgetBase : BaseComponent
	{
		public const string PkgName = "Settings";

		public const string ResName = "SwitchControlTypeWidget";

		public const string ResLoadPath = "VGameUI/Settings/Prefabs/Item/SwitchControlTypeWidget.prefab";

		public YIUIPrefabSlot u_ComSlot_SliderYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_DropDownYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_SwitchYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Switch_1YIUIPrefabSlot { get; private set; }

		public UIStateBinder u_ComCompoenttypeswitch { get; private set; }

		public YIUIPrefabSlot u_ComSlot_LoginYIUIPrefabSlot { get; private set; }

		protected sealed override void UIBind()
		{
			((SwitchControlTypeWidgetBase)(this)).u_ComSlot_SliderYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_SliderYIUIPrefabSlot")));
			((SwitchControlTypeWidgetBase)(this)).u_ComSlot_DropDownYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_DropDownYIUIPrefabSlot")));
			((SwitchControlTypeWidgetBase)(this)).u_ComSlot_SwitchYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_SwitchYIUIPrefabSlot")));
			((SwitchControlTypeWidgetBase)(this)).u_ComSlot_Switch_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Switch_1YIUIPrefabSlot")));
			((SwitchControlTypeWidgetBase)(this)).u_ComCompoenttypeswitch = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCompoenttypeswitch")));
			((SwitchControlTypeWidgetBase)(this)).u_ComSlot_LoginYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_LoginYIUIPrefabSlot")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
