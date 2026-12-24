namespace VGame.YIUI.Settings
{
	public abstract class SettingsUnitItemBase : BaseComponent
	{
		public const string PkgName = "Settings";

		public const string ResName = "SettingsUnitItem";

		public const string ResLoadPath = "VGameUI/Settings/Prefabs/Item/SettingsUnitItem.prefab";

		public YIUIPrefabSlot u_ComSlot_TitleYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComSlot_TitleRectTransform { get; private set; }

		public RectTransform u_ComSlot_ContentRectTransform { get; private set; }

		public SettingsTitleItem u_UISettingsTitleItem { get; private set; }

		protected sealed override void UIBind()
		{
			((SettingsUnitItemBase)(this)).u_ComSlot_TitleYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_TitleYIUIPrefabSlot")));
			((SettingsUnitItemBase)(this)).u_ComSlot_TitleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSlot_TitleRectTransform")));
			((SettingsUnitItemBase)(this)).u_ComSlot_ContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSlot_ContentRectTransform")));
			((SettingsUnitItemBase)(this)).u_UISettingsTitleItem = (SettingsTitleItem)(YIUIFactory.InstantiateResetToFullScreen<SettingsTitleItem>((RectTransform)(((SettingsUnitItemBase)(this)).u_ComSlot_TitleYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UISettingsTitleItem"), (UIBase)(((SettingsUnitItemBase)(this)).u_UISettingsTitleItem));
			((SettingsUnitItemBase)(this)).u_ComSlot_TitleYIUIPrefabSlot.rumTimeChildUIBase = ((SettingsUnitItemBase)(this)).u_UISettingsTitleItem;
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
