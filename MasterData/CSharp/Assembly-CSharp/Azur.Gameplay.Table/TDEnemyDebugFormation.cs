using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDEnemyDebugFormation
{
	public int rowOffset;

	public int id => TDBaseTable<TDEnemyDebugFormationTable, TDEnemyDebugFormation, int>.GetInstance().GetInt(rowOffset, 0);

	public List<List<int>> monster_list => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDEnemyDebugFormationTable, TDEnemyDebugFormation, int>.GetInstance().GetVString(rowOffset, 1));

	public List<List<int>> formation_list => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDEnemyDebugFormationTable, TDEnemyDebugFormation, int>.GetInstance().GetVString(rowOffset, 2));

	public int wave => TDBaseTable<TDEnemyDebugFormationTable, TDEnemyDebugFormation, int>.GetInstance().GetInt(rowOffset, 3);

	public int sub_wave => TDBaseTable<TDEnemyDebugFormationTable, TDEnemyDebugFormation, int>.GetInstance().GetInt(rowOffset, 4);

	public int wave_time => TDBaseTable<TDEnemyDebugFormationTable, TDEnemyDebugFormation, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDEnemyDebugFormation left, TDEnemyDebugFormation right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDEnemyDebugFormation left, TDEnemyDebugFormation right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDEnemyDebugFormation? left, TDEnemyDebugFormation? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDEnemyDebugFormation? left, TDEnemyDebugFormation? right)
	{
		return !(left == right);
	}
}
