using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDRewardType
{
	public int rowOffset;

	public int id => TDBaseTable<TDRewardTypeTable, TDRewardType, int>.GetInstance().GetInt(rowOffset, 0);

	public string tableName => TDBaseTable<TDRewardTypeTable, TDRewardType, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString tableNameVStr => TDBaseTable<TDRewardTypeTable, TDRewardType, int>.GetInstance().GetVString(rowOffset, 1);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("reward_type", TDBaseTable<TDRewardTypeTable, TDRewardType, int>.GetInstance().GetVString(rowOffset, 2));

	public List<string> reviewModeClear_tishen => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDRewardTypeTable, TDRewardType, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDRewardType left, TDRewardType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRewardType left, TDRewardType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRewardType? left, TDRewardType? right)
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

	public static bool operator !=(TDRewardType? left, TDRewardType? right)
	{
		return !(left == right);
	}
}
