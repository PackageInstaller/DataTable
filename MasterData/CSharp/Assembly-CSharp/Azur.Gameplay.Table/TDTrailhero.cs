namespace Azur.Gameplay.Table;

public struct TDTrailhero
{
	public int rowOffset;

	public int id => TDBaseTable<TDTrailheroTable, TDTrailhero, int>.GetInstance().GetInt(rowOffset, 0);

	public int trailHero => TDBaseTable<TDTrailheroTable, TDTrailhero, int>.GetInstance().GetInt(rowOffset, 1);

	public int trailHeroLevel => TDBaseTable<TDTrailheroTable, TDTrailhero, int>.GetInstance().GetInt(rowOffset, 2);

	public int trailHeroSkillLevel => TDBaseTable<TDTrailheroTable, TDTrailhero, int>.GetInstance().GetInt(rowOffset, 3);

	public int trailHeroBreak => TDBaseTable<TDTrailheroTable, TDTrailhero, int>.GetInstance().GetInt(rowOffset, 4);

	public int trailSoulEssence => TDBaseTable<TDTrailheroTable, TDTrailhero, int>.GetInstance().GetInt(rowOffset, 5);

	public int trailSoulEssenceLevel => TDBaseTable<TDTrailheroTable, TDTrailhero, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDTrailhero left, TDTrailhero right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTrailhero left, TDTrailhero right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTrailhero? left, TDTrailhero? right)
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

	public static bool operator !=(TDTrailhero? left, TDTrailhero? right)
	{
		return !(left == right);
	}
}
