namespace VGame.YIUI.Settings
{
	public abstract class SettingsStwitchItemBase : BaseComponent
	{
		public const string PkgName = "Settings";

		public const string ResName = "SettingsStwitchItem";

		public const string ResLoadPath = "VGameUI/Settings/Prefabs/Item/SettingsStwitchItem.prefab";

		public YIUIPrefabSlot u_ComSlot_SwitchYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_InfoTextMeshProUGUI { get; private set; }

		public SwitchBtnItem u_UIBtn_StateSwitch { get; private set; }

		public SwitchBtnItem u_UISlot_Switch { get; private set; }

		protected sealed override void UIBind()
		{
			((SettingsStwitchItemBase)(this)).u_ComSlot_SwitchYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_SwitchYIUIPrefabSlot")));
			((SettingsStwitchItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_InfoTextMeshProUGUI")));
			((SettingsStwitchItemBase)(this)).u_UIBtn_StateSwitch = (SwitchBtnItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<SwitchBtnItem>((string)("Btn_StateSwitch")));
			((SettingsStwitchItemBase)(this)).u_UISlot_Switch = (SwitchBtnItem)(YIUIFactory.InstantiateResetToFullScreen<SwitchBtnItem>((RectTransform)(((SettingsStwitchItemBase)(this)).u_ComSlot_SwitchYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UISlot_Switch"), (UIBase)(((SettingsStwitchItemBase)(this)).u_UISlot_Switch));
			((SettingsStwitchItemBase)(this)).u_ComSlot_SwitchYIUIPrefabSlot.rumTimeChildUIBase = ((SettingsStwitchItemBase)(this)).u_UISlot_Switch;
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
