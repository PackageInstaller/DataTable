namespace VGame.YIUI.Settings
{
	public abstract class SettingsTitleItemBase : BaseComponent
	{
		public const string PkgName = "Settings";

		public const string ResName = "SettingsTitleItem";

		public const string ResLoadPath = "VGameUI/Settings/Prefabs/Item/SettingsTitleItem.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public HorizontalLayoutGroup u_ComNode_TitleHorizontalLayoutGroup { get; private set; }

		protected sealed override void UIBind()
		{
			((SettingsTitleItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((SettingsTitleItemBase)(this)).u_ComNode_TitleHorizontalLayoutGroup = (HorizontalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<HorizontalLayoutGroup>((string)("u_ComNode_TitleHorizontalLayoutGroup")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
