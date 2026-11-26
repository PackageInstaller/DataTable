namespace Azur.Gameplay.Table;

public struct TDAccessoryPetProduct
{
	public int rowOffset;

	public int id => TDBaseTable<TDAccessoryPetProductTable, TDAccessoryPetProduct, int>.GetInstance().GetInt(rowOffset, 0);

	public int adjust1 => TDBaseTable<TDAccessoryPetProductTable, TDAccessoryPetProduct, int>.GetInstance().GetInt(rowOffset, 1);

	public int adjust2 => TDBaseTable<TDAccessoryPetProductTable, TDAccessoryPetProduct, int>.GetInstance().GetInt(rowOffset, 2);

	public int adjust3 => TDBaseTable<TDAccessoryPetProductTable, TDAccessoryPetProduct, int>.GetInstance().GetInt(rowOffset, 3);

	public int adjust4 => TDBaseTable<TDAccessoryPetProductTable, TDAccessoryPetProduct, int>.GetInstance().GetInt(rowOffset, 4);

	public int adjust5 => TDBaseTable<TDAccessoryPetProductTable, TDAccessoryPetProduct, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDAccessoryPetProduct left, TDAccessoryPetProduct right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessoryPetProduct left, TDAccessoryPetProduct right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessoryPetProduct? left, TDAccessoryPetProduct? right)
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

	public static bool operator !=(TDAccessoryPetProduct? left, TDAccessoryPetProduct? right)
	{
		return !(left == right);
	}
}
