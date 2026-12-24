namespace VGame.YIUI.CultivationSettlement
{
	public abstract class Item_SettlementDropBase : BaseComponent
	{
		public const string PkgName = "CultivationSettlement";

		public const string ResName = "Item_SettlementDrop";

		public const string ResLoadPath = "VGameUI/CultivationSettlement/Prefabs/DependentRes/Item_SettlementDrop.prefab";

		public Item_CommonItem_1_Big u_UIItem_CommonItem_1_Big { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SettlementDropBase)(this)).u_UIItem_CommonItem_1_Big = (Item_CommonItem_1_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonItem_1_Big>((string)("Item_CommonItem_1_Big")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
