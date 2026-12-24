namespace VGame.YIUI.Settings
{
	public abstract class SettingsViewItemBase : BaseComponent
	{
		public const string PkgName = "Settings";

		public const string ResName = "SettingsViewItem";

		public const string ResLoadPath = "VGameUI/Settings/Prefabs/Item/SettingsViewItem.prefab";

		public YIUIPrefabSlot u_ComSlot_ViewBtnYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_InfoTextMeshProUGUI { get; private set; }

		public ViewBtnItem u_UIBtn_View { get; private set; }

		public ViewBtnItem u_UISlot_ViewBtn { get; private set; }

		protected sealed override void UIBind()
		{
			((SettingsViewItemBase)(this)).u_ComSlot_ViewBtnYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_ViewBtnYIUIPrefabSlot")));
			((SettingsViewItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_InfoTextMeshProUGUI")));
			((SettingsViewItemBase)(this)).u_UIBtn_View = (ViewBtnItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<ViewBtnItem>((string)("Btn_View")));
			((SettingsViewItemBase)(this)).u_UISlot_ViewBtn = (ViewBtnItem)(YIUIFactory.InstantiateResetToFullScreen<ViewBtnItem>((RectTransform)(((SettingsViewItemBase)(this)).u_ComSlot_ViewBtnYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UISlot_ViewBtn"), (UIBase)(((SettingsViewItemBase)(this)).u_UISlot_ViewBtn));
			((SettingsViewItemBase)(this)).u_ComSlot_ViewBtnYIUIPrefabSlot.rumTimeChildUIBase = ((SettingsViewItemBase)(this)).u_UISlot_ViewBtn;
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
