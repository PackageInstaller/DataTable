using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDKiboArea
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboAreaTable, TDKiboArea, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> enemyGroups => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboAreaTable, TDKiboArea, int>.GetInstance().GetVString(rowOffset, 1));

	public float radius => TDBaseTable<TDKiboAreaTable, TDKiboArea, int>.GetInstance().GetFloat(rowOffset, 2);

	public int initEnemyCount => TDBaseTable<TDKiboAreaTable, TDKiboArea, int>.GetInstance().GetInt(rowOffset, 3);

	public int miniEnemyCount => TDBaseTable<TDKiboAreaTable, TDKiboArea, int>.GetInstance().GetInt(rowOffset, 4);

	public int relienishEnemyCount => TDBaseTable<TDKiboAreaTable, TDKiboArea, int>.GetInstance().GetInt(rowOffset, 5);

	public int kiboNumLimit => TDBaseTable<TDKiboAreaTable, TDKiboArea, int>.GetInstance().GetInt(rowOffset, 6);

	public int spawnerID => TDBaseTable<TDKiboAreaTable, TDKiboArea, int>.GetInstance().GetInt(rowOffset, 7);

	public static bool operator ==(TDKiboArea left, TDKiboArea right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboArea left, TDKiboArea right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboArea? left, TDKiboArea? right)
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

	public static bool operator !=(TDKiboArea? left, TDKiboArea? right)
	{
		return !(left == right);
	}
}
