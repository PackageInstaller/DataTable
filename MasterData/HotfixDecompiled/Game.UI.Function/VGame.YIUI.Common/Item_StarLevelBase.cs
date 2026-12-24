namespace VGame.YIUI.Common
{
	public abstract class Item_StarLevelBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_StarLevel";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_StarLevel.prefab";

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_StarLevelBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
