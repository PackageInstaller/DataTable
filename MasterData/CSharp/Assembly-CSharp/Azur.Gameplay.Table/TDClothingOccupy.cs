namespace Azur.Gameplay.Table;

public struct TDClothingOccupy
{
	public int rowOffset;

	public int id => TDBaseTable<TDClothingOccupyTable, TDClothingOccupy, int>.GetInstance().GetInt(rowOffset, 0);

	public int partId => TDBaseTable<TDClothingOccupyTable, TDClothingOccupy, int>.GetInstance().GetInt(rowOffset, 1);

	public static bool operator ==(TDClothingOccupy left, TDClothingOccupy right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDClothingOccupy left, TDClothingOccupy right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDClothingOccupy? left, TDClothingOccupy? right)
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

	public static bool operator !=(TDClothingOccupy? left, TDClothingOccupy? right)
	{
		return !(left == right);
	}
}
