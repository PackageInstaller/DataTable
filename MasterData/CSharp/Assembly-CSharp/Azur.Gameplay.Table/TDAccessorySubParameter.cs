namespace Azur.Gameplay.Table;

public struct TDAccessorySubParameter
{
	public int rowOffset;

	public int id => TDBaseTable<TDAccessorySubParameterTable, TDAccessorySubParameter, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDAccessorySubParameterTable, TDAccessorySubParameter, int>.GetInstance().GetInt(rowOffset, 1);

	public int sort => TDBaseTable<TDAccessorySubParameterTable, TDAccessorySubParameter, int>.GetInstance().GetInt(rowOffset, 2);

	public int type => TDBaseTable<TDAccessorySubParameterTable, TDAccessorySubParameter, int>.GetInstance().GetInt(rowOffset, 3);

	public int parameter => TDBaseTable<TDAccessorySubParameterTable, TDAccessorySubParameter, int>.GetInstance().GetInt(rowOffset, 4);

	public int minValue => TDBaseTable<TDAccessorySubParameterTable, TDAccessorySubParameter, int>.GetInstance().GetInt(rowOffset, 5);

	public int maxValue => TDBaseTable<TDAccessorySubParameterTable, TDAccessorySubParameter, int>.GetInstance().GetInt(rowOffset, 6);

	public int quality => TDBaseTable<TDAccessorySubParameterTable, TDAccessorySubParameter, int>.GetInstance().GetInt(rowOffset, 7);

	public static bool operator ==(TDAccessorySubParameter left, TDAccessorySubParameter right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessorySubParameter left, TDAccessorySubParameter right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessorySubParameter? left, TDAccessorySubParameter? right)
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

	public static bool operator !=(TDAccessorySubParameter? left, TDAccessorySubParameter? right)
	{
		return !(left == right);
	}
}
