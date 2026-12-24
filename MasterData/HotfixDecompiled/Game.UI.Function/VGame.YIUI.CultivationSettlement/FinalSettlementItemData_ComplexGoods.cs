namespace VGame.YIUI.CultivationSettlement
{
	public class FinalSettlementItemData_ComplexGoods : FinalSettlementItemData
	{
		public List<ItemData> Goods;

		public FinalSettlementItemData_ComplexGoods(List<ItemData> goods)
		{
			Title = "获得道具";
			Type = (EFinalSettlementItemDataType)2;
			Goods = new List<ItemData>(goods);
		}
	}
}
