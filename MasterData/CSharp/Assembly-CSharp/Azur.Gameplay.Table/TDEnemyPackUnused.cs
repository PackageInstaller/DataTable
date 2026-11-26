using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDEnemyPackUnused
{
	public int rowOffset;

	public int id => TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetInt(rowOffset, 0);

	public int enemyId => TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetInt(rowOffset, 1);

	public int eCampType => TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetInt(rowOffset, 2);

	public int levelPolicy => TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetInt(rowOffset, 3);

	public int levelParameter => TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetInt(rowOffset, 4);

	public Dictionary<int, int> levelAreaParameter => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetVString(rowOffset, 5));

	public int templateID => TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetInt(rowOffset, 6);

	public int slotTag => TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetInt(rowOffset, 7);

	public List<int> dropId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetVString(rowOffset, 8));

	public List<List<int>> levelStepDrop => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetVString(rowOffset, 9));

	public int uncatchableType => TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetInt(rowOffset, 10);

	public int levelpressureType => TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetInt(rowOffset, 11);

	public int specialCreateType => TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetInt(rowOffset, 12);

	public List<int> bornElement => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetVString(rowOffset, 13));

	public int propertyId => TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetInt(rowOffset, 14);

	public List<int> fixPropertySkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetVString(rowOffset, 15));

	public int randPropertySkillCount => TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetInt(rowOffset, 16);

	public Dictionary<int, int> randPropertySkillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetVString(rowOffset, 17));

	public int worldDifDrop => TDBaseTable<TDEnemyPackUnusedTable, TDEnemyPackUnused, int>.GetInstance().GetInt(rowOffset, 18);

	public static bool operator ==(TDEnemyPackUnused left, TDEnemyPackUnused right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDEnemyPackUnused left, TDEnemyPackUnused right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDEnemyPackUnused? left, TDEnemyPackUnused? right)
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

	public static bool operator !=(TDEnemyPackUnused? left, TDEnemyPackUnused? right)
	{
		return !(left == right);
	}
}
