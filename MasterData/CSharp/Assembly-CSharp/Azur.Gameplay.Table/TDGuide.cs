namespace Azur.Gameplay.Table;

public struct TDGuide
{
	public int rowOffset;

	public int id => TDBaseTable<TDGuideTable, TDGuide, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDGuideTable, TDGuide, int>.GetInstance().GetInt(rowOffset, 1);

	public static bool operator ==(TDGuide left, TDGuide right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGuide left, TDGuide right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGuide? left, TDGuide? right)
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

	public static bool operator !=(TDGuide? left, TDGuide? right)
	{
		return !(left == right);
	}
}
