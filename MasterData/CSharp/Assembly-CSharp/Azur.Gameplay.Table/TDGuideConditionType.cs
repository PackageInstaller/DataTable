namespace Azur.Gameplay.Table;

public struct TDGuideConditionType
{
	public int rowOffset;

	public int id => TDBaseTable<TDGuideConditionTypeTable, TDGuideConditionType, int>.GetInstance().GetInt(rowOffset, 0);

	public bool isMoment => TDBaseTable<TDGuideConditionTypeTable, TDGuideConditionType, int>.GetInstance().GetBool(rowOffset, 1);

	public static bool operator ==(TDGuideConditionType left, TDGuideConditionType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGuideConditionType left, TDGuideConditionType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGuideConditionType? left, TDGuideConditionType? right)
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

	public static bool operator !=(TDGuideConditionType? left, TDGuideConditionType? right)
	{
		return !(left == right);
	}
}
