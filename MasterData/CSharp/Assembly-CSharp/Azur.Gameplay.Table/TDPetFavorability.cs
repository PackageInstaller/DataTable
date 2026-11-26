using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetFavorability
{
	public int rowOffset;

	public int level => TDBaseTable<TDPetFavorabilityTable, TDPetFavorability, int>.GetInstance().GetInt(rowOffset, 0);

	public int exp => TDBaseTable<TDPetFavorabilityTable, TDPetFavorability, int>.GetInstance().GetInt(rowOffset, 1);

	public int levelEffect => TDBaseTable<TDPetFavorabilityTable, TDPetFavorability, int>.GetInstance().GetInt(rowOffset, 2);

	public string levelEffectHero => TDBaseTable<TDPetFavorabilityTable, TDPetFavorability, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString levelEffectHeroVStr => TDBaseTable<TDPetFavorabilityTable, TDPetFavorability, int>.GetInstance().GetVString(rowOffset, 3);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("pet_favorability", TDBaseTable<TDPetFavorabilityTable, TDPetFavorability, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDPetFavorability left, TDPetFavorability right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetFavorability left, TDPetFavorability right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetFavorability? left, TDPetFavorability? right)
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

	public static bool operator !=(TDPetFavorability? left, TDPetFavorability? right)
	{
		return !(left == right);
	}
}
