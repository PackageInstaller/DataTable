namespace VGame.YIUI.Settings
{
	public abstract class Item_WarningTipsBase : BaseComponent
	{
		public const string PkgName = "Settings";

		public const string ResName = "Item_WarningTips";

		public const string ResLoadPath = "VGameUI/Settings/Prefabs/Item/Item_WarningTips.prefab";

		public TextMeshProUGUI u_ComTxt_InfoTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_WarningTipsBase)(this)).u_ComTxt_InfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_InfoTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
