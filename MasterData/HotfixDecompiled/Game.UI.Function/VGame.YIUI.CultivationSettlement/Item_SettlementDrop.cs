namespace VGame.YIUI.CultivationSettlement
{
	public sealed class Item_SettlementDrop : Item_SettlementDropBase
	{
		public void SetData(ItemData data)
		{
			((Item_CommonItem_1_Big)(((Item_SettlementDropBase)(this)).u_UIItem_CommonItem_1_Big)).SetCommissionReward((((ItemData)(data)).ItemID), ((int)((ItemData)(data)).Count));
		}
	}
}
