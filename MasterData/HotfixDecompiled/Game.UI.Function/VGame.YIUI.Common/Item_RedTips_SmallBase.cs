namespace VGame.YIUI.Common
{
	public abstract class Item_RedTips_SmallBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_RedTips_Small";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_RedTips_Small.prefab";

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_RedTips_SmallBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
