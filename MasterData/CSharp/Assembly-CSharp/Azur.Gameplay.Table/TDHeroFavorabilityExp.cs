using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHeroFavorabilityExp
{
	public int rowOffset;

	public int favorabilityLevel => TDBaseTable<TDHeroFavorabilityExpTable, TDHeroFavorabilityExp, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("hero_favorability_exp", TDBaseTable<TDHeroFavorabilityExpTable, TDHeroFavorabilityExp, int>.GetInstance().GetVString(rowOffset, 1));

	public int favorabilityExp => TDBaseTable<TDHeroFavorabilityExpTable, TDHeroFavorabilityExp, int>.GetInstance().GetInt(rowOffset, 2);

	public static bool operator ==(TDHeroFavorabilityExp left, TDHeroFavorabilityExp right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHeroFavorabilityExp left, TDHeroFavorabilityExp right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHeroFavorabilityExp? left, TDHeroFavorabilityExp? right)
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

	public static bool operator !=(TDHeroFavorabilityExp? left, TDHeroFavorabilityExp? right)
	{
		return !(left == right);
	}
}
