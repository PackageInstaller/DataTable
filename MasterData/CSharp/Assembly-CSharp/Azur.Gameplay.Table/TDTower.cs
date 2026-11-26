using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDTower
{
	public int rowOffset;

	public int id => TDBaseTable<TDTowerTable, TDTower, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString towerName => Singleton<TableMgr>.Instance.GetLangStr("tower", TDBaseTable<TDTowerTable, TDTower, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString towerDescription => Singleton<TableMgr>.Instance.GetLangStr("tower", TDBaseTable<TDTowerTable, TDTower, int>.GetInstance().GetVString(rowOffset, 2));

	public List<List<int>> buffGroup => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDTowerTable, TDTower, int>.GetInstance().GetVString(rowOffset, 3));

	public int version => TDBaseTable<TDTowerTable, TDTower, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDTower left, TDTower right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTower left, TDTower right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTower? left, TDTower? right)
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

	public static bool operator !=(TDTower? left, TDTower? right)
	{
		return !(left == right);
	}
}
