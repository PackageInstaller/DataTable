namespace Azur.Gameplay.Table;

public struct TDWorldInstanceDebug
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldInstanceDebugTable, TDWorldInstanceDebug, int>.GetInstance().GetInt(rowOffset, 0);

	public int instanceIdType => TDBaseTable<TDWorldInstanceDebugTable, TDWorldInstanceDebug, int>.GetInstance().GetInt(rowOffset, 1);

	public int instanceId => TDBaseTable<TDWorldInstanceDebugTable, TDWorldInstanceDebug, int>.GetInstance().GetInt(rowOffset, 2);

	public int lOD2SetPassCall => TDBaseTable<TDWorldInstanceDebugTable, TDWorldInstanceDebug, int>.GetInstance().GetInt(rowOffset, 3);

	public int lOD3SetPassCall => TDBaseTable<TDWorldInstanceDebugTable, TDWorldInstanceDebug, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDWorldInstanceDebug left, TDWorldInstanceDebug right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldInstanceDebug left, TDWorldInstanceDebug right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldInstanceDebug? left, TDWorldInstanceDebug? right)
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

	public static bool operator !=(TDWorldInstanceDebug? left, TDWorldInstanceDebug? right)
	{
		return !(left == right);
	}
}
