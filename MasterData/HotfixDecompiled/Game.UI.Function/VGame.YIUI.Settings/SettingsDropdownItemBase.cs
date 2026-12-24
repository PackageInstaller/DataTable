namespace VGame.YIUI.Settings
{
	public abstract class SettingsDropdownItemBase : BaseComponent
	{
		public const string PkgName = "Settings";

		public const string ResName = "SettingsDropdownItem";

		public const string ResLoadPath = "VGameUI/Settings/Prefabs/Item/SettingsDropdownItem.prefab";

		public YIUIPrefabSlot u_ComSlot_DropdownYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_InfoTextMeshProUGUI { get; private set; }

		public Item_DropdownMenu_dark u_UISlot_Dropdown { get; private set; }

		protected sealed override void UIBind()
		{
			((SettingsDropdownItemBase)(this)).u_ComSlot_DropdownYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_DropdownYIUIPrefabSlot")));
			((SettingsDropdownItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_InfoTextMeshProUGUI")));
			((SettingsDropdownItemBase)(this)).u_UISlot_Dropdown = (Item_DropdownMenu_dark)(YIUIFactory.InstantiateResetToFullScreen<Item_DropdownMenu_dark>((RectTransform)(((SettingsDropdownItemBase)(this)).u_ComSlot_DropdownYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UISlot_Dropdown"), (UIBase)(((SettingsDropdownItemBase)(this)).u_UISlot_Dropdown));
			((SettingsDropdownItemBase)(this)).u_ComSlot_DropdownYIUIPrefabSlot.rumTimeChildUIBase = ((SettingsDropdownItemBase)(this)).u_UISlot_Dropdown;
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
