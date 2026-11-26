using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDCommonTimelimit
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonTimelimitTable, TDCommonTimelimit, int>.GetInstance().GetInt(rowOffset, 0);

	public string startTime => TDBaseTable<TDCommonTimelimitTable, TDCommonTimelimit, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString startTimeVStr => TDBaseTable<TDCommonTimelimitTable, TDCommonTimelimit, int>.GetInstance().GetVString(rowOffset, 1);

	public string endTime => TDBaseTable<TDCommonTimelimitTable, TDCommonTimelimit, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString endTimeVStr => TDBaseTable<TDCommonTimelimitTable, TDCommonTimelimit, int>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDCommonTimelimit left, TDCommonTimelimit right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonTimelimit left, TDCommonTimelimit right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonTimelimit? left, TDCommonTimelimit? right)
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

	public static bool operator !=(TDCommonTimelimit? left, TDCommonTimelimit? right)
	{
		return !(left == right);
	}
}
