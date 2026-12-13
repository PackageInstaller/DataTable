using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class WorldMapTypeHelper
{
	private static Dictionary<WorldMapType, OperationalActivityType> _0024gwA;

	static WorldMapTypeHelper()
	{
		_0024gwA = new Dictionary<WorldMapType, OperationalActivityType>();
		_0024gwA.Add(WorldMapType.WorldMapType_XianJian, OperationalActivityType.OperationalActivityType_XianJian);
		_0024gwA.Add(WorldMapType.WorldMapType_StrangeMaze, OperationalActivityType.OperationalActivityType_StrangeMaze);
		_0024gwA.Add(WorldMapType.WorldMapType_BaoQingTian, OperationalActivityType.OperationalActivityType_BaoQingTian);
	}

	public static OperationalActivityType _0024jnb(this WorldMapType _1)
	{
		if (_0024gwA.TryGetValue(_1, out var value))
		{
			return value;
		}
		return OperationalActivityType.OperationalActivityType_None;
	}

	public static bool _0024Jnb(this WorldMapType _1)
	{
		if (_1 != WorldMapType.WorldMapType_Normal && _1 != WorldMapType.WorldMapType_Ghostdom)
		{
			return _1 == WorldMapType.WorldMapType_NewNormal;
		}
		return true;
	}
}
