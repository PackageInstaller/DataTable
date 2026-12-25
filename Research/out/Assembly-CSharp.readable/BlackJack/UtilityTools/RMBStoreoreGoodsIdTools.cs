namespace BlackJack.UtilityTools;

public class RMBStoreoreGoodsIdTools
{
	public static int GetRealGoodsId(string p1)
	{
		string[] array = p1.Split('_');
		if (array.Length != 2)
		{
			return 0;
		}
		if (int.TryParse(array[1], out var result))
		{
			return result;
		}
		return 0;
	}

	public static int GetStoreTypeId(string p1)
	{
		string[] array = p1.Split('_');
		if (array.Length != 2)
		{
			return 0;
		}
		if (int.TryParse(array[0], out var result))
		{
			return result;
		}
		return 0;
	}

	public static string GetGoodsId(int p1, int p2)
	{
		return $"{p1}_{p2}";
	}
}
