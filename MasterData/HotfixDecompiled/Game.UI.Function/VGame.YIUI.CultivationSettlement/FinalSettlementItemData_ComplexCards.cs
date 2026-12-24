namespace VGame.YIUI.CultivationSettlement
{
	public class FinalSettlementItemData_ComplexCards : FinalSettlementItemData
	{
		public List<ReflectionBriefCardData> Cards;

		public FinalSettlementItemData_ComplexCards(List<ReflectionBriefCardData> cards)
		{
			Title = "解锁心得卡";
			Type = (EFinalSettlementItemDataType)(1);
			Cards = new List<ReflectionBriefCardData>(cards);
		}
	}
}
