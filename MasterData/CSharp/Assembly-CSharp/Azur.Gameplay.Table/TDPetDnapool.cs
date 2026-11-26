namespace Azur.Gameplay.Table;

public struct TDPetDnapool
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetDnapoolTable, TDPetDnapool, int>.GetInstance().GetInt(rowOffset, 0);

	public int dnaGroup => TDBaseTable<TDPetDnapoolTable, TDPetDnapool, int>.GetInstance().GetInt(rowOffset, 1);

	public int dna => TDBaseTable<TDPetDnapoolTable, TDPetDnapool, int>.GetInstance().GetInt(rowOffset, 2);

	public int talentDnaType => TDBaseTable<TDPetDnapoolTable, TDPetDnapool, int>.GetInstance().GetInt(rowOffset, 3);

	public int weight => TDBaseTable<TDPetDnapoolTable, TDPetDnapool, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDPetDnapool left, TDPetDnapool right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetDnapool left, TDPetDnapool right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetDnapool? left, TDPetDnapool? right)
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

	public static bool operator !=(TDPetDnapool? left, TDPetDnapool? right)
	{
		return !(left == right);
	}
}
