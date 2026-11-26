namespace Azur.Gameplay.Table;

public struct TDOptionDataDisplay
{
	public int rowOffset;

	public int id => TDBaseTable<TDOptionDataDisplayTable, TDOptionDataDisplay, int>.GetInstance().GetInt(rowOffset, 0);

	public int horizontalPixels => TDBaseTable<TDOptionDataDisplayTable, TDOptionDataDisplay, int>.GetInstance().GetInt(rowOffset, 1);

	public int verticalPixels => TDBaseTable<TDOptionDataDisplayTable, TDOptionDataDisplay, int>.GetInstance().GetInt(rowOffset, 2);

	public int displayType => TDBaseTable<TDOptionDataDisplayTable, TDOptionDataDisplay, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDOptionDataDisplay left, TDOptionDataDisplay right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDOptionDataDisplay left, TDOptionDataDisplay right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDOptionDataDisplay? left, TDOptionDataDisplay? right)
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

	public static bool operator !=(TDOptionDataDisplay? left, TDOptionDataDisplay? right)
	{
		return !(left == right);
	}
}
