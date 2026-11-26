namespace Azur.Gameplay.Table;

public struct TDHomeExchangeOrderType
{
	public int rowOffset;

	public int orderTypeID => TDBaseTable<TDHomeExchangeOrderTypeTable, TDHomeExchangeOrderType, int>.GetInstance().GetInt(rowOffset, 0);

	public int orderTime => TDBaseTable<TDHomeExchangeOrderTypeTable, TDHomeExchangeOrderType, int>.GetInstance().GetInt(rowOffset, 1);

	public int orderPeriod => TDBaseTable<TDHomeExchangeOrderTypeTable, TDHomeExchangeOrderType, int>.GetInstance().GetInt(rowOffset, 2);

	public int orderLevel => TDBaseTable<TDHomeExchangeOrderTypeTable, TDHomeExchangeOrderType, int>.GetInstance().GetInt(rowOffset, 3);

	public int orderNum => TDBaseTable<TDHomeExchangeOrderTypeTable, TDHomeExchangeOrderType, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDHomeExchangeOrderType left, TDHomeExchangeOrderType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeExchangeOrderType left, TDHomeExchangeOrderType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeExchangeOrderType? left, TDHomeExchangeOrderType? right)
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

	public static bool operator !=(TDHomeExchangeOrderType? left, TDHomeExchangeOrderType? right)
	{
		return !(left == right);
	}
}
