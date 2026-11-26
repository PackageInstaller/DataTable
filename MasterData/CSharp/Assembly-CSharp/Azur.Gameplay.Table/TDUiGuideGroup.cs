namespace Azur.Gameplay.Table;

public struct TDUiGuideGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDUiGuideGroupTable, TDUiGuideGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public int taskId => TDBaseTable<TDUiGuideGroupTable, TDUiGuideGroup, int>.GetInstance().GetInt(rowOffset, 1);

	public static bool operator ==(TDUiGuideGroup left, TDUiGuideGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDUiGuideGroup left, TDUiGuideGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDUiGuideGroup? left, TDUiGuideGroup? right)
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

	public static bool operator !=(TDUiGuideGroup? left, TDUiGuideGroup? right)
	{
		return !(left == right);
	}
}
