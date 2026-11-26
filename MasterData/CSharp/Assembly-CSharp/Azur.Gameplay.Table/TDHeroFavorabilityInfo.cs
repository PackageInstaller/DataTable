using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHeroFavorabilityInfo
{
	public int rowOffset;

	public int id => TDBaseTable<TDHeroFavorabilityInfoTable, TDHeroFavorabilityInfo, int>.GetInstance().GetInt(rowOffset, 0);

	public int heroId => TDBaseTable<TDHeroFavorabilityInfoTable, TDHeroFavorabilityInfo, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("hero_favorability_info", TDBaseTable<TDHeroFavorabilityInfoTable, TDHeroFavorabilityInfo, int>.GetInstance().GetVString(rowOffset, 2));

	public int favorabilityLevel => TDBaseTable<TDHeroFavorabilityInfoTable, TDHeroFavorabilityInfo, int>.GetInstance().GetInt(rowOffset, 3);

	public List<LangString> info => Singleton<TableMgr>.Instance.GetListLangStr("hero_favorability_info", TDBaseTable<TDHeroFavorabilityInfoTable, TDHeroFavorabilityInfo, int>.GetInstance().GetVString(rowOffset, 4));

	public string levelUpAttribute => TDBaseTable<TDHeroFavorabilityInfoTable, TDHeroFavorabilityInfo, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString levelUpAttributeVStr => TDBaseTable<TDHeroFavorabilityInfoTable, TDHeroFavorabilityInfo, int>.GetInstance().GetVString(rowOffset, 5);

	public string reward => TDBaseTable<TDHeroFavorabilityInfoTable, TDHeroFavorabilityInfo, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString rewardVStr => TDBaseTable<TDHeroFavorabilityInfoTable, TDHeroFavorabilityInfo, int>.GetInstance().GetVString(rowOffset, 6);

	public static bool operator ==(TDHeroFavorabilityInfo left, TDHeroFavorabilityInfo right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHeroFavorabilityInfo left, TDHeroFavorabilityInfo right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHeroFavorabilityInfo? left, TDHeroFavorabilityInfo? right)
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

	public static bool operator !=(TDHeroFavorabilityInfo? left, TDHeroFavorabilityInfo? right)
	{
		return !(left == right);
	}
}
