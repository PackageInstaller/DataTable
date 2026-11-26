namespace Azur.Gameplay.Table;

public struct TDTemplateHero
{
	public int rowOffset;

	public int id => TDBaseTable<TDTemplateHeroTable, TDTemplateHero, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDTemplateHeroTable, TDTemplateHero, int>.GetInstance().GetInt(rowOffset, 1);

	public int level => TDBaseTable<TDTemplateHeroTable, TDTemplateHero, int>.GetInstance().GetInt(rowOffset, 2);

	public int baseAttribute => TDBaseTable<TDTemplateHeroTable, TDTemplateHero, int>.GetInstance().GetInt(rowOffset, 3);

	public int ascension => TDBaseTable<TDTemplateHeroTable, TDTemplateHero, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDTemplateHero left, TDTemplateHero right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTemplateHero left, TDTemplateHero right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTemplateHero? left, TDTemplateHero? right)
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

	public static bool operator !=(TDTemplateHero? left, TDTemplateHero? right)
	{
		return !(left == right);
	}
}
