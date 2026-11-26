using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHeroFavorabilityGiftType
{
	public int rowOffset;

	public int id => TDBaseTable<TDHeroFavorabilityGiftTypeTable, TDHeroFavorabilityGiftType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("hero_favorability_gift_type", TDBaseTable<TDHeroFavorabilityGiftTypeTable, TDHeroFavorabilityGiftType, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("hero_favorability_gift_type", TDBaseTable<TDHeroFavorabilityGiftTypeTable, TDHeroFavorabilityGiftType, int>.GetInstance().GetVString(rowOffset, 2));

	public int show => TDBaseTable<TDHeroFavorabilityGiftTypeTable, TDHeroFavorabilityGiftType, int>.GetInstance().GetInt(rowOffset, 3);

	public int commonTab => TDBaseTable<TDHeroFavorabilityGiftTypeTable, TDHeroFavorabilityGiftType, int>.GetInstance().GetInt(rowOffset, 4);

	public int systemId => TDBaseTable<TDHeroFavorabilityGiftTypeTable, TDHeroFavorabilityGiftType, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDHeroFavorabilityGiftType left, TDHeroFavorabilityGiftType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHeroFavorabilityGiftType left, TDHeroFavorabilityGiftType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHeroFavorabilityGiftType? left, TDHeroFavorabilityGiftType? right)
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

	public static bool operator !=(TDHeroFavorabilityGiftType? left, TDHeroFavorabilityGiftType? right)
	{
		return !(left == right);
	}
}
