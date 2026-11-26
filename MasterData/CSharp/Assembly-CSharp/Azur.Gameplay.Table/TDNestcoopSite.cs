namespace Azur.Gameplay.Table;

public struct TDNestcoopSite
{
	public int rowOffset;

	public int id => TDBaseTable<TDNestcoopSiteTable, TDNestcoopSite, int>.GetInstance().GetInt(rowOffset, 0);

	public int area_id => TDBaseTable<TDNestcoopSiteTable, TDNestcoopSite, int>.GetInstance().GetInt(rowOffset, 1);

	public int worldmapScene => TDBaseTable<TDNestcoopSiteTable, TDNestcoopSite, int>.GetInstance().GetInt(rowOffset, 2);

	public int worldmapId => TDBaseTable<TDNestcoopSiteTable, TDNestcoopSite, int>.GetInstance().GetInt(rowOffset, 3);

	public int refreshWeight => TDBaseTable<TDNestcoopSiteTable, TDNestcoopSite, int>.GetInstance().GetInt(rowOffset, 4);

	public int poolID => TDBaseTable<TDNestcoopSiteTable, TDNestcoopSite, int>.GetInstance().GetInt(rowOffset, 5);

	public int isVisible => TDBaseTable<TDNestcoopSiteTable, TDNestcoopSite, int>.GetInstance().GetInt(rowOffset, 6);

	public int defaultTime => TDBaseTable<TDNestcoopSiteTable, TDNestcoopSite, int>.GetInstance().GetInt(rowOffset, 7);

	public int timePassAvailable => TDBaseTable<TDNestcoopSiteTable, TDNestcoopSite, int>.GetInstance().GetInt(rowOffset, 8);

	public int mapId => TDBaseTable<TDNestcoopSiteTable, TDNestcoopSite, int>.GetInstance().GetInt(rowOffset, 9);

	public static bool operator ==(TDNestcoopSite left, TDNestcoopSite right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDNestcoopSite left, TDNestcoopSite right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDNestcoopSite? left, TDNestcoopSite? right)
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

	public static bool operator !=(TDNestcoopSite? left, TDNestcoopSite? right)
	{
		return !(left == right);
	}
}
