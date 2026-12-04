namespace IQIGame.Onigao.GamePlay;

public class ExchangeItemData
{
	public int itemCid { get; set; }

	public int recycleCount { get; set; }

	public static ExchangeItemData Create(int itemCid, int recycleCount)
	{
		return new ExchangeItemData
		{
			itemCid = itemCid,
			recycleCount = recycleCount
		};
	}
}
