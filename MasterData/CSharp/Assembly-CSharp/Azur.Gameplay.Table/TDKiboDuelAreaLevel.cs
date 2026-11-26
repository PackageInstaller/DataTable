using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDKiboDuelAreaLevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboDuelAreaLevelTable, TDKiboDuelAreaLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int areaType => TDBaseTable<TDKiboDuelAreaLevelTable, TDKiboDuelAreaLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel_area_level", TDBaseTable<TDKiboDuelAreaLevelTable, TDKiboDuelAreaLevel, int>.GetInstance().GetVString(rowOffset, 2));

	public int level => TDBaseTable<TDKiboDuelAreaLevelTable, TDKiboDuelAreaLevel, int>.GetInstance().GetInt(rowOffset, 3);

	public string[] level_num => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelAreaLevelTable, TDKiboDuelAreaLevel, int>.GetInstance().GetVString(rowOffset, 4));

	public int exp => TDBaseTable<TDKiboDuelAreaLevelTable, TDKiboDuelAreaLevel, int>.GetInstance().GetInt(rowOffset, 5);

	public LangString kiboDuelDecs => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel_area_level", TDBaseTable<TDKiboDuelAreaLevelTable, TDKiboDuelAreaLevel, int>.GetInstance().GetVString(rowOffset, 6));

	public List<int> kiboDuelSkill => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelAreaLevelTable, TDKiboDuelAreaLevel, int>.GetInstance().GetVString(rowOffset, 7));

	public string reward => TDBaseTable<TDKiboDuelAreaLevelTable, TDKiboDuelAreaLevel, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString rewardVStr => TDBaseTable<TDKiboDuelAreaLevelTable, TDKiboDuelAreaLevel, int>.GetInstance().GetVString(rowOffset, 8);

	public int taskId => TDBaseTable<TDKiboDuelAreaLevelTable, TDKiboDuelAreaLevel, int>.GetInstance().GetInt(rowOffset, 9);

	public static bool operator ==(TDKiboDuelAreaLevel left, TDKiboDuelAreaLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuelAreaLevel left, TDKiboDuelAreaLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuelAreaLevel? left, TDKiboDuelAreaLevel? right)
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

	public static bool operator !=(TDKiboDuelAreaLevel? left, TDKiboDuelAreaLevel? right)
	{
		return !(left == right);
	}
}
