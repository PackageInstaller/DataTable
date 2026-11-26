using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDEnemyPack
{
	public int rowOffset;

	public int id => TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetInt(rowOffset, 0);

	public int enemyId => TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetInt(rowOffset, 1);

	public int eCampType => TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetInt(rowOffset, 2);

	public int levelPolicy => TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetInt(rowOffset, 3);

	public int levelParameter => TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetInt(rowOffset, 4);

	public Dictionary<int, int> levelAreaParameter => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetVString(rowOffset, 5));

	public int templateID => TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetInt(rowOffset, 6);

	public int slotTag => TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetInt(rowOffset, 7);

	public List<int> dropId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetVString(rowOffset, 8));

	public List<List<int>> levelStepDrop => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetVString(rowOffset, 9));

	public int uncatchableType => TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetInt(rowOffset, 10);

	public int refreshLimitType => TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetInt(rowOffset, 11);

	public int levelpressureType => TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetInt(rowOffset, 12);

	public int specialCreateType => TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetInt(rowOffset, 13);

	public List<int> bornElement => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetVString(rowOffset, 14));

	public int propertyId => TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetInt(rowOffset, 15);

	public List<int> fixPropertySkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetVString(rowOffset, 16));

	public int randPropertySkillCount => TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetInt(rowOffset, 17);

	public Dictionary<int, int> randPropertySkillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetVString(rowOffset, 18));

	public int worldDifDrop => TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetInt(rowOffset, 19);

	public int enableDynamicToughness => TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetInt(rowOffset, 20);

	public Dictionary<int, int> nmax => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetVString(rowOffset, 21));

	public List<int> resetPolicy => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetVString(rowOffset, 22));

	public bool logDynamicToughness => TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance().GetBool(rowOffset, 23);

	public static bool operator ==(TDEnemyPack left, TDEnemyPack right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDEnemyPack left, TDEnemyPack right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDEnemyPack? left, TDEnemyPack? right)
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

	public static bool operator !=(TDEnemyPack? left, TDEnemyPack? right)
	{
		return !(left == right);
	}
}
