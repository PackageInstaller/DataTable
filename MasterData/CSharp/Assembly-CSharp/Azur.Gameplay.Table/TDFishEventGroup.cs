namespace Azur.Gameplay.Table;

public struct TDFishEventGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDFishEventGroupTable, TDFishEventGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public int teamId => TDBaseTable<TDFishEventGroupTable, TDFishEventGroup, int>.GetInstance().GetInt(rowOffset, 1);

	public int salvagingId => TDBaseTable<TDFishEventGroupTable, TDFishEventGroup, int>.GetInstance().GetInt(rowOffset, 2);

	public int weight => TDBaseTable<TDFishEventGroupTable, TDFishEventGroup, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDFishEventGroup left, TDFishEventGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFishEventGroup left, TDFishEventGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFishEventGroup? left, TDFishEventGroup? right)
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

	public static bool operator !=(TDFishEventGroup? left, TDFishEventGroup? right)
	{
		return !(left == right);
	}
}
