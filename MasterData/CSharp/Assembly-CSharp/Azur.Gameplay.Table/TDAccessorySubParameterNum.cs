namespace Azur.Gameplay.Table;

public struct TDAccessorySubParameterNum
{
	public int rowOffset;

	public int id => TDBaseTable<TDAccessorySubParameterNumTable, TDAccessorySubParameterNum, int>.GetInstance().GetInt(rowOffset, 0);

	public int rarity => TDBaseTable<TDAccessorySubParameterNumTable, TDAccessorySubParameterNum, int>.GetInstance().GetInt(rowOffset, 1);

	public static bool operator ==(TDAccessorySubParameterNum left, TDAccessorySubParameterNum right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessorySubParameterNum left, TDAccessorySubParameterNum right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessorySubParameterNum? left, TDAccessorySubParameterNum? right)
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

	public static bool operator !=(TDAccessorySubParameterNum? left, TDAccessorySubParameterNum? right)
	{
		return !(left == right);
	}
}
