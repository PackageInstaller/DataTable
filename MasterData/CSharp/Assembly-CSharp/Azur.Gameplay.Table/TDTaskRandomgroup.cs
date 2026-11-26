using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDTaskRandomgroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDTaskRandomgroupTable, TDTaskRandomgroup, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDTaskRandomgroupTable, TDTaskRandomgroup, int>.GetInstance().GetInt(rowOffset, 1);

	public int cityId => TDBaseTable<TDTaskRandomgroupTable, TDTaskRandomgroup, int>.GetInstance().GetInt(rowOffset, 2);

	public List<float> position => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDTaskRandomgroupTable, TDTaskRandomgroup, int>.GetInstance().GetVString(rowOffset, 3));

	public int checkarea => TDBaseTable<TDTaskRandomgroupTable, TDTaskRandomgroup, int>.GetInstance().GetInt(rowOffset, 4);

	public List<List<int>> randomnum => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDTaskRandomgroupTable, TDTaskRandomgroup, int>.GetInstance().GetVString(rowOffset, 5));

	public int taskid => TDBaseTable<TDTaskRandomgroupTable, TDTaskRandomgroup, int>.GetInstance().GetInt(rowOffset, 6);

	public int taskrandom => TDBaseTable<TDTaskRandomgroupTable, TDTaskRandomgroup, int>.GetInstance().GetInt(rowOffset, 7);

	public static bool operator ==(TDTaskRandomgroup left, TDTaskRandomgroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTaskRandomgroup left, TDTaskRandomgroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTaskRandomgroup? left, TDTaskRandomgroup? right)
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

	public static bool operator !=(TDTaskRandomgroup? left, TDTaskRandomgroup? right)
	{
		return !(left == right);
	}
}
