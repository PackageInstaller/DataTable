using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameActivityLevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameActivityLevelTable, TDGameActivityLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int activityid => TDBaseTable<TDGameActivityLevelTable, TDGameActivityLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public int groupid => TDBaseTable<TDGameActivityLevelTable, TDGameActivityLevel, int>.GetInstance().GetInt(rowOffset, 2);

	public int difficulty => TDBaseTable<TDGameActivityLevelTable, TDGameActivityLevel, int>.GetInstance().GetInt(rowOffset, 3);

	public int dungeonId => TDBaseTable<TDGameActivityLevelTable, TDGameActivityLevel, int>.GetInstance().GetInt(rowOffset, 4);

	public int level => TDBaseTable<TDGameActivityLevelTable, TDGameActivityLevel, int>.GetInstance().GetInt(rowOffset, 5);

	public LangString dungeonTarget => Singleton<TableMgr>.Instance.GetLangStr("game_activity_level", TDBaseTable<TDGameActivityLevelTable, TDGameActivityLevel, int>.GetInstance().GetVString(rowOffset, 6));

	public List<int> trialrole => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameActivityLevelTable, TDGameActivityLevel, int>.GetInstance().GetVString(rowOffset, 7));

	public int stamina => TDBaseTable<TDGameActivityLevelTable, TDGameActivityLevel, int>.GetInstance().GetInt(rowOffset, 8);

	public string taskUnlock => TDBaseTable<TDGameActivityLevelTable, TDGameActivityLevel, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString taskUnlockVStr => TDBaseTable<TDGameActivityLevelTable, TDGameActivityLevel, int>.GetInstance().GetVString(rowOffset, 9);

	public int starttimenum => TDBaseTable<TDGameActivityLevelTable, TDGameActivityLevel, int>.GetInstance().GetInt(rowOffset, 10);

	public static bool operator ==(TDGameActivityLevel left, TDGameActivityLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameActivityLevel left, TDGameActivityLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameActivityLevel? left, TDGameActivityLevel? right)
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

	public static bool operator !=(TDGameActivityLevel? left, TDGameActivityLevel? right)
	{
		return !(left == right);
	}
}
