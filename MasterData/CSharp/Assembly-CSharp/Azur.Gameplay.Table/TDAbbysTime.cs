using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDAbbysTime
{
	public int rowOffset;

	public int id => TDBaseTable<TDAbbysTimeTable, TDAbbysTime, int>.GetInstance().GetInt(rowOffset, 0);

	public string startTime => TDBaseTable<TDAbbysTimeTable, TDAbbysTime, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString startTimeVStr => TDBaseTable<TDAbbysTimeTable, TDAbbysTime, int>.GetInstance().GetVString(rowOffset, 1);

	public string endTime => TDBaseTable<TDAbbysTimeTable, TDAbbysTime, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString endTimeVStr => TDBaseTable<TDAbbysTimeTable, TDAbbysTime, int>.GetInstance().GetVString(rowOffset, 2);

	public List<int> level => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDAbbysTimeTable, TDAbbysTime, int>.GetInstance().GetVString(rowOffset, 3));

	public int reward => TDBaseTable<TDAbbysTimeTable, TDAbbysTime, int>.GetInstance().GetInt(rowOffset, 4);

	public int buff => TDBaseTable<TDAbbysTimeTable, TDAbbysTime, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDAbbysTime left, TDAbbysTime right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAbbysTime left, TDAbbysTime right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAbbysTime? left, TDAbbysTime? right)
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

	public static bool operator !=(TDAbbysTime? left, TDAbbysTime? right)
	{
		return !(left == right);
	}
}
