using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDRobotBattle
{
	public int rowOffset;

	public int id => TDBaseTable<TDRobotBattleTable, TDRobotBattle, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> herolv => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRobotBattleTable, TDRobotBattle, int>.GetInstance().GetVString(rowOffset, 1));

	public int rank => TDBaseTable<TDRobotBattleTable, TDRobotBattle, int>.GetInstance().GetInt(rowOffset, 2);

	public int star => TDBaseTable<TDRobotBattleTable, TDRobotBattle, int>.GetInstance().GetInt(rowOffset, 3);

	public int weaponid => TDBaseTable<TDRobotBattleTable, TDRobotBattle, int>.GetInstance().GetInt(rowOffset, 4);

	public int weaponlv => TDBaseTable<TDRobotBattleTable, TDRobotBattle, int>.GetInstance().GetInt(rowOffset, 5);

	public int weaponad => TDBaseTable<TDRobotBattleTable, TDRobotBattle, int>.GetInstance().GetInt(rowOffset, 6);

	public int soldierid => TDBaseTable<TDRobotBattleTable, TDRobotBattle, int>.GetInstance().GetInt(rowOffset, 7);

	public List<int> soldierlv => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRobotBattleTable, TDRobotBattle, int>.GetInstance().GetVString(rowOffset, 8));

	public List<int> device => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRobotBattleTable, TDRobotBattle, int>.GetInstance().GetVString(rowOffset, 9));

	public static bool operator ==(TDRobotBattle left, TDRobotBattle right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRobotBattle left, TDRobotBattle right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRobotBattle? left, TDRobotBattle? right)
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

	public static bool operator !=(TDRobotBattle? left, TDRobotBattle? right)
	{
		return !(left == right);
	}
}
