namespace VGame.YIUI.PVPTreasureChest
{
	public abstract class Item_CommonItem_NumBase : BaseComponent
	{
		public const string PkgName = "PVPTreasureChest";

		public const string ResName = "Item_CommonItem_Num";

		public const string ResLoadPath = "VGameUI/PVPTreasureChest/Prefabs/DependentRes/Item_CommonItem_Num.prefab";

		public TextMeshProUGUI u_ComTxt_RangeTextMeshProUGUI { get; private set; }

		public Item_CommonItem_1 u_UIItem_CommonItem_1 { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CommonItem_NumBase)(this)).u_ComTxt_RangeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RangeTextMeshProUGUI")));
			((Item_CommonItem_NumBase)(this)).u_UIItem_CommonItem_1 = (Item_CommonItem_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonItem_1>((string)("Item_CommonItem_1")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
