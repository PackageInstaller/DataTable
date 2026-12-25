using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class WorldMapTypeHelper
{
	private static Dictionary<WorldMapType, OperationalActivityType> _0024BWA;

	static WorldMapTypeHelper()
	{
		_0024BWA = new Dictionary<WorldMapType, OperationalActivityType>();
		_0024BWA.Add(WorldMapType.WorldMapType_XianJian, OperationalActivityType.OperationalActivityType_XianJian);
		_0024BWA.Add(WorldMapType.WorldMapType_StrangeMaze, OperationalActivityType.OperationalActivityType_StrangeMaze);
		_0024BWA.Add(WorldMapType.WorldMapType_BaoQingTian, OperationalActivityType.OperationalActivityType_BaoQingTian);
	}

	public static OperationalActivityType _0024pNb(this WorldMapType p1)
	{
		if (_0024BWA.TryGetValue(p1, out var value))
		{
			return value;
		}
		return OperationalActivityType.OperationalActivityType_None;
	}

	public static bool _0024PNb(this WorldMapType p1)
	{
		if (p1 != WorldMapType.WorldMapType_Normal && p1 != WorldMapType.WorldMapType_Ghostdom)
		{
			return p1 == WorldMapType.WorldMapType_NewNormal;
		}
		return true;
	}
}
