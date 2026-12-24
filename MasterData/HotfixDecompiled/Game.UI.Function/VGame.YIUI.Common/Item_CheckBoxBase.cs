namespace VGame.YIUI.Common
{
	public abstract class Item_CheckBoxBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_CheckBox";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CheckBox.prefab";

		public Toggle u_ComBackgroundToggle { get; private set; }

		public TextMeshProUGUI u_ComTextTMPTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CheckBoxBase)(this)).u_ComBackgroundToggle = (Toggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Toggle>((string)("u_ComBackgroundToggle")));
			((Item_CheckBoxBase)(this)).u_ComTextTMPTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTextTMPTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
