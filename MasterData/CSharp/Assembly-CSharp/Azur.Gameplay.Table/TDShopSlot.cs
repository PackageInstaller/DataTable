namespace Azur.Gameplay.Table;

public struct TDShopSlot
{
	public int rowOffset;

	public int slotId => TDBaseTable<TDShopSlotTable, TDShopSlot, int>.GetInstance().GetInt(rowOffset, 0);

	public int slotType => TDBaseTable<TDShopSlotTable, TDShopSlot, int>.GetInstance().GetInt(rowOffset, 1);

	public int slotParam => TDBaseTable<TDShopSlotTable, TDShopSlot, int>.GetInstance().GetInt(rowOffset, 2);

	public static bool operator ==(TDShopSlot left, TDShopSlot right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDShopSlot left, TDShopSlot right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDShopSlot? left, TDShopSlot? right)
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

	public static bool operator !=(TDShopSlot? left, TDShopSlot? right)
	{
		return !(left == right);
	}
}
