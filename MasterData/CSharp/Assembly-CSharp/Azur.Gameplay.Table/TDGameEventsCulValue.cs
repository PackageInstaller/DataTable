namespace Azur.Gameplay.Table;

public struct TDGameEventsCulValue
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulValueTable, TDGameEventsCulValue, int>.GetInstance().GetInt(rowOffset, 0);

	public int systemId => TDBaseTable<TDGameEventsCulValueTable, TDGameEventsCulValue, int>.GetInstance().GetInt(rowOffset, 1);

	public int defaultvalue => TDBaseTable<TDGameEventsCulValueTable, TDGameEventsCulValue, int>.GetInstance().GetInt(rowOffset, 2);

	public static bool operator ==(TDGameEventsCulValue left, TDGameEventsCulValue right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulValue left, TDGameEventsCulValue right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulValue? left, TDGameEventsCulValue? right)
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

	public static bool operator !=(TDGameEventsCulValue? left, TDGameEventsCulValue? right)
	{
		return !(left == right);
	}
}
