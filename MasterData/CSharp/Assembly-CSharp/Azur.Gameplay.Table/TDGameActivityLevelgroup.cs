using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameActivityLevelgroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameActivityLevelgroupTable, TDGameActivityLevelgroup, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_activity_levelgroup", TDBaseTable<TDGameActivityLevelgroupTable, TDGameActivityLevelgroup, int>.GetInstance().GetVString(rowOffset, 1));

	public int showpet => TDBaseTable<TDGameActivityLevelgroupTable, TDGameActivityLevelgroup, int>.GetInstance().GetInt(rowOffset, 2);

	public float xmove => TDBaseTable<TDGameActivityLevelgroupTable, TDGameActivityLevelgroup, int>.GetInstance().GetFloat(rowOffset, 3);

	public float yturn => TDBaseTable<TDGameActivityLevelgroupTable, TDGameActivityLevelgroup, int>.GetInstance().GetFloat(rowOffset, 4);

	public List<List<string>> difficultybadge => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDGameActivityLevelgroupTable, TDGameActivityLevelgroup, int>.GetInstance().GetVString(rowOffset, 5));

	public int sortId => TDBaseTable<TDGameActivityLevelgroupTable, TDGameActivityLevelgroup, int>.GetInstance().GetInt(rowOffset, 6);

	public LangString introduce => Singleton<TableMgr>.Instance.GetLangStr("game_activity_levelgroup", TDBaseTable<TDGameActivityLevelgroupTable, TDGameActivityLevelgroup, int>.GetInstance().GetVString(rowOffset, 7));

	public List<int> rewardshow => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameActivityLevelgroupTable, TDGameActivityLevelgroup, int>.GetInstance().GetVString(rowOffset, 8));

	public static bool operator ==(TDGameActivityLevelgroup left, TDGameActivityLevelgroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameActivityLevelgroup left, TDGameActivityLevelgroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameActivityLevelgroup? left, TDGameActivityLevelgroup? right)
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

	public static bool operator !=(TDGameActivityLevelgroup? left, TDGameActivityLevelgroup? right)
	{
		return !(left == right);
	}
}
