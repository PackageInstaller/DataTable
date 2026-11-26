namespace Azur.Gameplay.Table;

public struct TDPetDnagrade
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetDnagradeTable, TDPetDnagrade, int>.GetInstance().GetInt(rowOffset, 0);

	public int grade1 => TDBaseTable<TDPetDnagradeTable, TDPetDnagrade, int>.GetInstance().GetInt(rowOffset, 1);

	public int grade2 => TDBaseTable<TDPetDnagradeTable, TDPetDnagrade, int>.GetInstance().GetInt(rowOffset, 2);

	public int grade3 => TDBaseTable<TDPetDnagradeTable, TDPetDnagrade, int>.GetInstance().GetInt(rowOffset, 3);

	public int grade4 => TDBaseTable<TDPetDnagradeTable, TDPetDnagrade, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDPetDnagrade left, TDPetDnagrade right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetDnagrade left, TDPetDnagrade right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetDnagrade? left, TDPetDnagrade? right)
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

	public static bool operator !=(TDPetDnagrade? left, TDPetDnagrade? right)
	{
		return !(left == right);
	}
}
