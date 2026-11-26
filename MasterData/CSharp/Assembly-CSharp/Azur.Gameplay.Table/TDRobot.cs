using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDRobot
{
	public int rowOffset;

	public int id => TDBaseTable<TDRobotTable, TDRobot, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDRobotTable, TDRobot, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> lv => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRobotTable, TDRobot, int>.GetInstance().GetVString(rowOffset, 2));

	public int combat => TDBaseTable<TDRobotTable, TDRobot, int>.GetInstance().GetInt(rowOffset, 3);

	public int robotlv => TDBaseTable<TDRobotTable, TDRobot, int>.GetInstance().GetInt(rowOffset, 4);

	public List<int> heroid => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRobotTable, TDRobot, int>.GetInstance().GetVString(rowOffset, 5));

	public int stageid => TDBaseTable<TDRobotTable, TDRobot, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDRobot left, TDRobot right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRobot left, TDRobot right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRobot? left, TDRobot? right)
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

	public static bool operator !=(TDRobot? left, TDRobot? right)
	{
		return !(left == right);
	}
}
