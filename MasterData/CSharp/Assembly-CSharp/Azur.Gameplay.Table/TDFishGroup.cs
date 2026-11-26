namespace Azur.Gameplay.Table;

public struct TDFishGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDFishGroupTable, TDFishGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public int fishGroup => TDBaseTable<TDFishGroupTable, TDFishGroup, int>.GetInstance().GetInt(rowOffset, 1);

	public int fishId => TDBaseTable<TDFishGroupTable, TDFishGroup, int>.GetInstance().GetInt(rowOffset, 2);

	public int weight => TDBaseTable<TDFishGroupTable, TDFishGroup, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDFishGroup left, TDFishGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFishGroup left, TDFishGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFishGroup? left, TDFishGroup? right)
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

	public static bool operator !=(TDFishGroup? left, TDFishGroup? right)
	{
		return !(left == right);
	}
}
