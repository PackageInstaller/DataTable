using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetSpecialBossProb
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetSpecialBossProbTable, TDPetSpecialBossProb, int>.GetInstance().GetInt(rowOffset, 0);

	public int petid => TDBaseTable<TDPetSpecialBossProbTable, TDPetSpecialBossProb, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("pet_special_boss_prob", TDBaseTable<TDPetSpecialBossProbTable, TDPetSpecialBossProb, int>.GetInstance().GetVString(rowOffset, 2));

	public Dictionary<int, int> petProb => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetSpecialBossProbTable, TDPetSpecialBossProb, int>.GetInstance().GetVString(rowOffset, 3));

	public Dictionary<int, int> petOnceRefreshProb => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetSpecialBossProbTable, TDPetSpecialBossProb, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDPetSpecialBossProb left, TDPetSpecialBossProb right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetSpecialBossProb left, TDPetSpecialBossProb right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetSpecialBossProb? left, TDPetSpecialBossProb? right)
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

	public static bool operator !=(TDPetSpecialBossProb? left, TDPetSpecialBossProb? right)
	{
		return !(left == right);
	}
}
