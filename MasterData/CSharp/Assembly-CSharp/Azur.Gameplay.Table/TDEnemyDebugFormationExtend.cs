using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public static class TDEnemyDebugFormationExtend
{
	private static Dictionary<int, Dictionary<int, List<List<int>>>> m_monsterDataCache = new Dictionary<int, Dictionary<int, List<List<int>>>>();

	public static List<List<int>> GetMonsterList(this TDEnemyDebugFormation td)
	{
		if (m_monsterDataCache.TryGetValue(td.id, out var value))
		{
			value = new Dictionary<int, List<List<int>>>();
			m_monsterDataCache.set_Item(td.id, value);
		}
		int key = (td.wave << 16) | td.sub_wave;
		if (value.TryGetValue(key, out var value2))
		{
			return value2;
		}
		value.Add(key, td.monster_list);
		return td.monster_list;
	}
}
