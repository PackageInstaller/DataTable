namespace BlackJack.UtilityTools;

public class RMBStoreoreGoodsIdTools
{
	public static int GetRealGoodsId(string _1)
	{
		string[] array = _1.Split('_');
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

	public static int GetStoreTypeId(string _1)
	{
		string[] array = _1.Split('_');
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

	public static string GetGoodsId(int _1, int _1)
	{
		return $"{_1}_{_1}";
	}
}
