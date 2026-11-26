using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDAccessorySmelt
{
	public int rowOffset;

	public int decompose_upperlimit_1 => TDBaseTable<TDAccessorySmeltTable, TDAccessorySmelt, int>.GetInstance().GetInt(rowOffset, 0);

	public int decompose_upperlimit_2 => TDBaseTable<TDAccessorySmeltTable, TDAccessorySmelt, int>.GetInstance().GetInt(rowOffset, 1);

	public string decompose_item_1 => TDBaseTable<TDAccessorySmeltTable, TDAccessorySmelt, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString decompose_item_1VStr => TDBaseTable<TDAccessorySmeltTable, TDAccessorySmelt, int>.GetInstance().GetVString(rowOffset, 2);

	public string decompose_item_2 => TDBaseTable<TDAccessorySmeltTable, TDAccessorySmelt, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString decompose_item_2VStr => TDBaseTable<TDAccessorySmeltTable, TDAccessorySmelt, int>.GetInstance().GetVString(rowOffset, 3);

	public int decompose_building_group => TDBaseTable<TDAccessorySmeltTable, TDAccessorySmelt, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDAccessorySmelt left, TDAccessorySmelt right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessorySmelt left, TDAccessorySmelt right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessorySmelt? left, TDAccessorySmelt? right)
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

	public static bool operator !=(TDAccessorySmelt? left, TDAccessorySmelt? right)
	{
		return !(left == right);
	}
}
