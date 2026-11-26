using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHeroFavorabilityType
{
	public int rowOffset;

	public int id => TDBaseTable<TDHeroFavorabilityTypeTable, TDHeroFavorabilityType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("hero_favorability_type", TDBaseTable<TDHeroFavorabilityTypeTable, TDHeroFavorabilityType, int>.GetInstance().GetVString(rowOffset, 1));

	public int show => TDBaseTable<TDHeroFavorabilityTypeTable, TDHeroFavorabilityType, int>.GetInstance().GetInt(rowOffset, 2);

	public int systemId => TDBaseTable<TDHeroFavorabilityTypeTable, TDHeroFavorabilityType, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDHeroFavorabilityType left, TDHeroFavorabilityType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHeroFavorabilityType left, TDHeroFavorabilityType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHeroFavorabilityType? left, TDHeroFavorabilityType? right)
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

	public static bool operator !=(TDHeroFavorabilityType? left, TDHeroFavorabilityType? right)
	{
		return !(left == right);
	}
}
