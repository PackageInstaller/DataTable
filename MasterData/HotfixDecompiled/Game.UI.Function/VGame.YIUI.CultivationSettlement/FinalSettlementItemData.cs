namespace VGame.YIUI.CultivationSettlement
{
	public abstract class FinalSettlementItemData
	{
		public string Title;

		public EFinalSettlementItemDataType Type;

		public int TypeInt => (int)Type;
	}
}
