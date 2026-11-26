namespace Azur.Gameplay.Table;

public struct TDTriggerenevt
{
	public int rowOffset;

	public int id => TDBaseTable<TDTriggerenevtTable, TDTriggerenevt, int>.GetInstance().GetInt(rowOffset, 0);

	public static bool operator ==(TDTriggerenevt left, TDTriggerenevt right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTriggerenevt left, TDTriggerenevt right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTriggerenevt? left, TDTriggerenevt? right)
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

	public static bool operator !=(TDTriggerenevt? left, TDTriggerenevt? right)
	{
		return !(left == right);
	}
}
