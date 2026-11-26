namespace Azur.Gameplay.Table;

public struct TDSevenDayTargetGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDSevenDayTargetGroupTable, TDSevenDayTargetGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public int day => TDBaseTable<TDSevenDayTargetGroupTable, TDSevenDayTargetGroup, int>.GetInstance().GetInt(rowOffset, 1);

	public int group => TDBaseTable<TDSevenDayTargetGroupTable, TDSevenDayTargetGroup, int>.GetInstance().GetInt(rowOffset, 2);

	public int event_id => TDBaseTable<TDSevenDayTargetGroupTable, TDSevenDayTargetGroup, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDSevenDayTargetGroup left, TDSevenDayTargetGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSevenDayTargetGroup left, TDSevenDayTargetGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSevenDayTargetGroup? left, TDSevenDayTargetGroup? right)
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

	public static bool operator !=(TDSevenDayTargetGroup? left, TDSevenDayTargetGroup? right)
	{
		return !(left == right);
	}
}
