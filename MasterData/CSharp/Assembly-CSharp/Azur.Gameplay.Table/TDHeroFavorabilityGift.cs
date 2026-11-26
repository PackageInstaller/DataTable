using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHeroFavorabilityGift
{
	public int rowOffset;

	public int id => TDBaseTable<TDHeroFavorabilityGiftTable, TDHeroFavorabilityGift, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("hero_favorability_gift", TDBaseTable<TDHeroFavorabilityGiftTable, TDHeroFavorabilityGift, int>.GetInstance().GetVString(rowOffset, 1));

	public int normalValue => TDBaseTable<TDHeroFavorabilityGiftTable, TDHeroFavorabilityGift, int>.GetInstance().GetInt(rowOffset, 2);

	public int favourValue => TDBaseTable<TDHeroFavorabilityGiftTable, TDHeroFavorabilityGift, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> favourHero => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroFavorabilityGiftTable, TDHeroFavorabilityGift, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDHeroFavorabilityGift left, TDHeroFavorabilityGift right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHeroFavorabilityGift left, TDHeroFavorabilityGift right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHeroFavorabilityGift? left, TDHeroFavorabilityGift? right)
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

	public static bool operator !=(TDHeroFavorabilityGift? left, TDHeroFavorabilityGift? right)
	{
		return !(left == right);
	}
}
