using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDHeroLevel
{
	public int rowOffset;

	public int lv => TDBaseTable<TDHeroLevelTable, TDHeroLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int exp => TDBaseTable<TDHeroLevelTable, TDHeroLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public string condition => TDBaseTable<TDHeroLevelTable, TDHeroLevel, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString conditionVStr => TDBaseTable<TDHeroLevelTable, TDHeroLevel, int>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDHeroLevel left, TDHeroLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHeroLevel left, TDHeroLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHeroLevel? left, TDHeroLevel? right)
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

	public static bool operator !=(TDHeroLevel? left, TDHeroLevel? right)
	{
		return !(left == right);
	}
}
