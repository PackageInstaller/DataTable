using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeTechnology
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString objName => Singleton<TableMgr>.Instance.GetLangStr("home_technology", TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetInstance().GetVString(rowOffset, 1));

	public int level => TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetInstance().GetInt(rowOffset, 2);

	public int type => TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetInstance().GetInt(rowOffset, 3);

	public int point => TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetInstance().GetInt(rowOffset, 4);

	public List<List<int>> unlockCondi1 => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> newTechnologyProduct => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString effectDescription => Singleton<TableMgr>.Instance.GetLangStr("home_technology", TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetInstance().GetVString(rowOffset, 7));

	public List<List<int>> buffCondition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetInstance().GetVString(rowOffset, 8));

	public int buffConditionLogic => TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetInstance().GetInt(rowOffset, 9);

	public List<List<int>> buffParams => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetInstance().GetVString(rowOffset, 10));

	public List<int> buffId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetInstance().GetVString(rowOffset, 11));

	public static bool operator ==(TDHomeTechnology left, TDHomeTechnology right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeTechnology left, TDHomeTechnology right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeTechnology? left, TDHomeTechnology? right)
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

	public static bool operator !=(TDHomeTechnology? left, TDHomeTechnology? right)
	{
		return !(left == right);
	}
}
