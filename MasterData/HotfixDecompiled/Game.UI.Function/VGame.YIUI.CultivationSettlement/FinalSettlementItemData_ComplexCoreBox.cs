namespace VGame.YIUI.CultivationSettlement
{
	public class FinalSettlementItemData_ComplexCoreBox : FinalSettlementItemData
	{
		public List<int> CoreBoxIDs;

		public FinalSettlementItemData_ComplexCoreBox(List<int> coreBoxIDs)
		{
			Title = "解锁芯盒";
			Type = (EFinalSettlementItemDataType)3;
			CoreBoxIDs = new List<int>(coreBoxIDs);
		}
	}
}
