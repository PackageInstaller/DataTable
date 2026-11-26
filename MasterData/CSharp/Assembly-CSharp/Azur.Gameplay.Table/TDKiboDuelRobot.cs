using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDKiboDuelRobot
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboDuelRobotTable, TDKiboDuelRobot, int>.GetInstance().GetInt(rowOffset, 0);

	public int level => TDBaseTable<TDKiboDuelRobotTable, TDKiboDuelRobot, int>.GetInstance().GetInt(rowOffset, 1);

	public int worldSpawnerId => TDBaseTable<TDKiboDuelRobotTable, TDKiboDuelRobot, int>.GetInstance().GetInt(rowOffset, 2);

	public string[] npcIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelRobotTable, TDKiboDuelRobot, int>.GetInstance().GetVString(rowOffset, 3));

	public List<string> npcSummonAction => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDKiboDuelRobotTable, TDKiboDuelRobot, int>.GetInstance().GetVString(rowOffset, 4));

	public List<int> enemy => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelRobotTable, TDKiboDuelRobot, int>.GetInstance().GetVString(rowOffset, 5));

	public int unitpropertyId => TDBaseTable<TDKiboDuelRobotTable, TDKiboDuelRobot, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDKiboDuelRobot left, TDKiboDuelRobot right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuelRobot left, TDKiboDuelRobot right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuelRobot? left, TDKiboDuelRobot? right)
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

	public static bool operator !=(TDKiboDuelRobot? left, TDKiboDuelRobot? right)
	{
		return !(left == right);
	}
}
