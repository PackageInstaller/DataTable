using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDKiboDuelGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public int chapterID => TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString levelName => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel_group", TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString levelNpc => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel_group", TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString dec => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel_group", TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString levelNum => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel_group", TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> offset => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetInstance().GetVString(rowOffset, 6));

	public List<int> nextLevel => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetInstance().GetVString(rowOffset, 7));

	public int stamina => TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetInstance().GetInt(rowOffset, 8);

	public string unlockCondition => TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString unlockConditionVStr => TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetInstance().GetVString(rowOffset, 9);

	public static bool operator ==(TDKiboDuelGroup left, TDKiboDuelGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuelGroup left, TDKiboDuelGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuelGroup? left, TDKiboDuelGroup? right)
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

	public static bool operator !=(TDKiboDuelGroup? left, TDKiboDuelGroup? right)
	{
		return !(left == right);
	}
}
