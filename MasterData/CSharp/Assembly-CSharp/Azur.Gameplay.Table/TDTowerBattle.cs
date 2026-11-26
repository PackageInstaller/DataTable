using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDTowerBattle
{
	public int rowOffset;

	public int id => TDBaseTable<TDTowerBattleTable, TDTowerBattle, int>.GetInstance().GetInt(rowOffset, 0);

	public int towerId => TDBaseTable<TDTowerBattleTable, TDTowerBattle, int>.GetInstance().GetInt(rowOffset, 1);

	public int order => TDBaseTable<TDTowerBattleTable, TDTowerBattle, int>.GetInstance().GetInt(rowOffset, 2);

	public int battleId => TDBaseTable<TDTowerBattleTable, TDTowerBattle, int>.GetInstance().GetInt(rowOffset, 3);

	public LangString levelName => Singleton<TableMgr>.Instance.GetLangStr("tower_battle", TDBaseTable<TDTowerBattleTable, TDTowerBattle, int>.GetInstance().GetVString(rowOffset, 4));

	public List<int> enemyId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDTowerBattleTable, TDTowerBattle, int>.GetInstance().GetVString(rowOffset, 5));

	public string reward => TDBaseTable<TDTowerBattleTable, TDTowerBattle, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString rewardVStr => TDBaseTable<TDTowerBattleTable, TDTowerBattle, int>.GetInstance().GetVString(rowOffset, 6);

	public int scoreReward => TDBaseTable<TDTowerBattleTable, TDTowerBattle, int>.GetInstance().GetInt(rowOffset, 7);

	public static bool operator ==(TDTowerBattle left, TDTowerBattle right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTowerBattle left, TDTowerBattle right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTowerBattle? left, TDTowerBattle? right)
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

	public static bool operator !=(TDTowerBattle? left, TDTowerBattle? right)
	{
		return !(left == right);
	}
}
