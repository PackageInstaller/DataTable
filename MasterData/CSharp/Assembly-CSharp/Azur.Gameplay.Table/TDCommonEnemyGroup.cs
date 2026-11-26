using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCommonEnemyGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonEnemyGroupTable, TDCommonEnemyGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> teamId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDCommonEnemyGroupTable, TDCommonEnemyGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("common_enemy_group", TDBaseTable<TDCommonEnemyGroupTable, TDCommonEnemyGroup, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDCommonEnemyGroup left, TDCommonEnemyGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonEnemyGroup left, TDCommonEnemyGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonEnemyGroup? left, TDCommonEnemyGroup? right)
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

	public static bool operator !=(TDCommonEnemyGroup? left, TDCommonEnemyGroup? right)
	{
		return !(left == right);
	}
}
