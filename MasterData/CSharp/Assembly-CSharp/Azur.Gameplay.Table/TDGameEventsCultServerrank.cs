namespace Azur.Gameplay.Table;

public struct TDGameEventsCultServerrank
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCultServerrankTable, TDGameEventsCultServerrank, int>.GetInstance().GetInt(rowOffset, 0);

	public int gameeventid => TDBaseTable<TDGameEventsCultServerrankTable, TDGameEventsCultServerrank, int>.GetInstance().GetInt(rowOffset, 1);

	public int needscore => TDBaseTable<TDGameEventsCultServerrankTable, TDGameEventsCultServerrank, int>.GetInstance().GetInt(rowOffset, 2);

	public int predictpercent => TDBaseTable<TDGameEventsCultServerrankTable, TDGameEventsCultServerrank, int>.GetInstance().GetInt(rowOffset, 3);

	public int isrank => TDBaseTable<TDGameEventsCultServerrankTable, TDGameEventsCultServerrank, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDGameEventsCultServerrank left, TDGameEventsCultServerrank right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCultServerrank left, TDGameEventsCultServerrank right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCultServerrank? left, TDGameEventsCultServerrank? right)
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

	public static bool operator !=(TDGameEventsCultServerrank? left, TDGameEventsCultServerrank? right)
	{
		return !(left == right);
	}
}
