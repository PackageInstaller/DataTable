namespace Azur.Gameplay.Table;

public struct TDOptionDataTotalMobile
{
	public int rowOffset;

	public int id => TDBaseTable<TDOptionDataTotalMobileTable, TDOptionDataTotalMobile, int>.GetInstance().GetInt(rowOffset, 0);

	public int level2 => TDBaseTable<TDOptionDataTotalMobileTable, TDOptionDataTotalMobile, int>.GetInstance().GetInt(rowOffset, 1);

	public int level3 => TDBaseTable<TDOptionDataTotalMobileTable, TDOptionDataTotalMobile, int>.GetInstance().GetInt(rowOffset, 2);

	public int level4 => TDBaseTable<TDOptionDataTotalMobileTable, TDOptionDataTotalMobile, int>.GetInstance().GetInt(rowOffset, 3);

	public int level5 => TDBaseTable<TDOptionDataTotalMobileTable, TDOptionDataTotalMobile, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDOptionDataTotalMobile left, TDOptionDataTotalMobile right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDOptionDataTotalMobile left, TDOptionDataTotalMobile right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDOptionDataTotalMobile? left, TDOptionDataTotalMobile? right)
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

	public static bool operator !=(TDOptionDataTotalMobile? left, TDOptionDataTotalMobile? right)
	{
		return !(left == right);
	}
}
