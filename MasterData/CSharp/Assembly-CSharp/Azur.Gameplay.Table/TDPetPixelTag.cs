namespace Azur.Gameplay.Table;

public struct TDPetPixelTag
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetPixelTagTable, TDPetPixelTag, int>.GetInstance().GetInt(rowOffset, 0);

	public int tagPos => TDBaseTable<TDPetPixelTagTable, TDPetPixelTag, int>.GetInstance().GetInt(rowOffset, 1);

	public int tagPriority => TDBaseTable<TDPetPixelTagTable, TDPetPixelTag, int>.GetInstance().GetInt(rowOffset, 2);

	public static bool operator ==(TDPetPixelTag left, TDPetPixelTag right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetPixelTag left, TDPetPixelTag right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetPixelTag? left, TDPetPixelTag? right)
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

	public static bool operator !=(TDPetPixelTag? left, TDPetPixelTag? right)
	{
		return !(left == right);
	}
}
