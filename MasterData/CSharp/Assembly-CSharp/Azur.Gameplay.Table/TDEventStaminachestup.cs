using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDEventStaminachestup
{
	public int rowOffset;

	public int id => TDBaseTable<TDEventStaminachestupTable, TDEventStaminachestup, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDEventStaminachestupTable, TDEventStaminachestup, int>.GetInstance().GetInt(rowOffset, 1);

	public int dungeonID => TDBaseTable<TDEventStaminachestupTable, TDEventStaminachestup, int>.GetInstance().GetInt(rowOffset, 2);

	public int dropUp => TDBaseTable<TDEventStaminachestupTable, TDEventStaminachestup, int>.GetInstance().GetInt(rowOffset, 3);

	public List<List<int>> rewardDisplayUp => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDEventStaminachestupTable, TDEventStaminachestup, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDEventStaminachestup left, TDEventStaminachestup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDEventStaminachestup left, TDEventStaminachestup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDEventStaminachestup? left, TDEventStaminachestup? right)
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

	public static bool operator !=(TDEventStaminachestup? left, TDEventStaminachestup? right)
	{
		return !(left == right);
	}
}
