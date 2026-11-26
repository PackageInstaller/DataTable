namespace Azur.Gameplay.Table;

public struct TDGameEventsCulServerrank
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulServerrankTable, TDGameEventsCulServerrank, int>.GetInstance().GetInt(rowOffset, 0);

	public int gameeventid => TDBaseTable<TDGameEventsCulServerrankTable, TDGameEventsCulServerrank, int>.GetInstance().GetInt(rowOffset, 1);

	public int needscore => TDBaseTable<TDGameEventsCulServerrankTable, TDGameEventsCulServerrank, int>.GetInstance().GetInt(rowOffset, 2);

	public int predictpercent => TDBaseTable<TDGameEventsCulServerrankTable, TDGameEventsCulServerrank, int>.GetInstance().GetInt(rowOffset, 3);

	public int isrank => TDBaseTable<TDGameEventsCulServerrankTable, TDGameEventsCulServerrank, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDGameEventsCulServerrank left, TDGameEventsCulServerrank right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulServerrank left, TDGameEventsCulServerrank right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulServerrank? left, TDGameEventsCulServerrank? right)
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

	public static bool operator !=(TDGameEventsCulServerrank? left, TDGameEventsCulServerrank? right)
	{
		return !(left == right);
	}
}
