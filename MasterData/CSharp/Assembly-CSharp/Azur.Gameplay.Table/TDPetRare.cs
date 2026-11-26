namespace Azur.Gameplay.Table;

public struct TDPetRare
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetRareTable, TDPetRare, int>.GetInstance().GetInt(rowOffset, 0);

	public int rareType => TDBaseTable<TDPetRareTable, TDPetRare, int>.GetInstance().GetInt(rowOffset, 1);

	public static bool operator ==(TDPetRare left, TDPetRare right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetRare left, TDPetRare right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetRare? left, TDPetRare? right)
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

	public static bool operator !=(TDPetRare? left, TDPetRare? right)
	{
		return !(left == right);
	}
}
