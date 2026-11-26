using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDHomeLevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int exp => TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public int dropId => TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().GetInt(rowOffset, 2);

	public string level_reward => TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString level_rewardVStr => TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().GetVString(rowOffset, 3);

	public int worker_max => TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().GetInt(rowOffset, 4);

	public int dispatch_worker_max => TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().GetInt(rowOffset, 5);

	public int pasture_woker_max => TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().GetInt(rowOffset, 6);

	public int table_food_max => TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().GetInt(rowOffset, 7);

	public int home_task_id => TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().GetInt(rowOffset, 8);

	public string[] level_icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().GetVString(rowOffset, 9));

	public string level_color => TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString level_colorVStr => TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().GetVString(rowOffset, 10);

	public List<int> unlockCropUpgrade => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().GetVString(rowOffset, 11));

	public static bool operator ==(TDHomeLevel left, TDHomeLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeLevel left, TDHomeLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeLevel? left, TDHomeLevel? right)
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

	public static bool operator !=(TDHomeLevel? left, TDHomeLevel? right)
	{
		return !(left == right);
	}
}
