namespace Azur.Gameplay.Table;

public struct TDPetAttrlevel
{
	public int rowOffset;

	public int lv => TDBaseTable<TDPetAttrlevelTable, TDPetAttrlevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int exp => TDBaseTable<TDPetAttrlevelTable, TDPetAttrlevel, int>.GetInstance().GetInt(rowOffset, 1);

	public static bool operator ==(TDPetAttrlevel left, TDPetAttrlevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetAttrlevel left, TDPetAttrlevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetAttrlevel? left, TDPetAttrlevel? right)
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

	public static bool operator !=(TDPetAttrlevel? left, TDPetAttrlevel? right)
	{
		return !(left == right);
	}
}
