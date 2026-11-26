namespace Azur.Gameplay.Table;

public struct TDNestcoopPool
{
	public int rowOffset;

	public int id => TDBaseTable<TDNestcoopPoolTable, TDNestcoopPool, int>.GetInstance().GetInt(rowOffset, 0);

	public int poolID => TDBaseTable<TDNestcoopPoolTable, TDNestcoopPool, int>.GetInstance().GetInt(rowOffset, 1);

	public int enemyID => TDBaseTable<TDNestcoopPoolTable, TDNestcoopPool, int>.GetInstance().GetInt(rowOffset, 2);

	public int starTier => TDBaseTable<TDNestcoopPoolTable, TDNestcoopPool, int>.GetInstance().GetInt(rowOffset, 3);

	public int inPool => TDBaseTable<TDNestcoopPoolTable, TDNestcoopPool, int>.GetInstance().GetInt(rowOffset, 4);

	public int weight => TDBaseTable<TDNestcoopPoolTable, TDNestcoopPool, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDNestcoopPool left, TDNestcoopPool right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDNestcoopPool left, TDNestcoopPool right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDNestcoopPool? left, TDNestcoopPool? right)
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

	public static bool operator !=(TDNestcoopPool? left, TDNestcoopPool? right)
	{
		return !(left == right);
	}
}
