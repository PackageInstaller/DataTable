using System;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CSV_GachaItem
{
	public int ID;

	public int poolId;

	public int itemId;

	public int itemNum;

	public int itemStar;

	public int itemLevel;

	public int itemType;

	public int gachaType;

	public int itemRare;

	public int rate;

	public string ToPack()
	{
		return $"{ID}|{poolId}|{itemId}|{itemNum}|{itemStar}|{itemLevel}|{itemType}|{gachaType}|{itemRare}|{rate}";
	}

	public void UnPack(string pack)
	{
		try
		{
			string[] array = pack.Split('|');
			ID = Convert.ToInt32(array[0]);
			poolId = Convert.ToInt32(array[1]);
			itemId = Convert.ToInt32(array[2]);
			itemNum = Convert.ToInt32(array[3]);
			itemStar = Convert.ToInt32(array[4]);
			itemLevel = Convert.ToInt32(array[5]);
			itemType = Convert.ToInt32(array[6]);
			gachaType = Convert.ToInt32(array[7]);
			itemRare = Convert.ToInt32(array[8]);
			rate = Convert.ToInt32(array[9]);
		}
		catch (Exception)
		{
			throw;
		}
	}
}
