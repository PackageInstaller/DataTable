namespace Azur.Gameplay.Table;

public struct TDCommonExclusiveItem
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonExclusiveItemTable, TDCommonExclusiveItem, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDCommonExclusiveItemTable, TDCommonExclusiveItem, int>.GetInstance().GetInt(rowOffset, 1);

	public int itemId => TDBaseTable<TDCommonExclusiveItemTable, TDCommonExclusiveItem, int>.GetInstance().GetInt(rowOffset, 2);

	public int groupid => TDBaseTable<TDCommonExclusiveItemTable, TDCommonExclusiveItem, int>.GetInstance().GetInt(rowOffset, 3);

	public int priority => TDBaseTable<TDCommonExclusiveItemTable, TDCommonExclusiveItem, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDCommonExclusiveItem left, TDCommonExclusiveItem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonExclusiveItem left, TDCommonExclusiveItem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonExclusiveItem? left, TDCommonExclusiveItem? right)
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

	public static bool operator !=(TDCommonExclusiveItem? left, TDCommonExclusiveItem? right)
	{
		return !(left == right);
	}
}
