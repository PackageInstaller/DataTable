namespace Azur.Gameplay.Table;

public struct TDRepeatEventActivity
{
	public int rowOffset;

	public int gameEventsId => TDBaseTable<TDRepeatEventActivityTable, TDRepeatEventActivity, int>.GetInstance().GetInt(rowOffset, 0);

	public int chapterGroup => TDBaseTable<TDRepeatEventActivityTable, TDRepeatEventActivity, int>.GetInstance().GetInt(rowOffset, 1);

	public int taskGroup => TDBaseTable<TDRepeatEventActivityTable, TDRepeatEventActivity, int>.GetInstance().GetInt(rowOffset, 2);

	public int artGroup => TDBaseTable<TDRepeatEventActivityTable, TDRepeatEventActivity, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDRepeatEventActivity left, TDRepeatEventActivity right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRepeatEventActivity left, TDRepeatEventActivity right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRepeatEventActivity? left, TDRepeatEventActivity? right)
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

	public static bool operator !=(TDRepeatEventActivity? left, TDRepeatEventActivity? right)
	{
		return !(left == right);
	}
}
