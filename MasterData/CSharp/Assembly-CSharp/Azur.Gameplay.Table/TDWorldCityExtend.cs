using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public static class TDWorldCityExtend
{
	public static Dictionary<int, int> GetEnterPoints(this TDWorldCity td)
	{
		Dictionary<int, int> enterPoint = td.enterPoint;
		if (enterPoint.Count == 0)
		{
			return null;
		}
		return enterPoint;
	}
}
