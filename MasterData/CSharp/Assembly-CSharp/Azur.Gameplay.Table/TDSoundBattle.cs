using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDSoundBattle
{
	public int rowOffset;

	public int id => TDBaseTable<TDSoundBattleTable, TDSoundBattle, int>.GetInstance().GetInt(rowOffset, 0);

	public int battleEvent => TDBaseTable<TDSoundBattleTable, TDSoundBattle, int>.GetInstance().GetInt(rowOffset, 1);

	public string sfxName => TDBaseTable<TDSoundBattleTable, TDSoundBattle, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString sfxNameVStr => TDBaseTable<TDSoundBattleTable, TDSoundBattle, int>.GetInstance().GetVString(rowOffset, 2);

	public string sfxName3P => TDBaseTable<TDSoundBattleTable, TDSoundBattle, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString sfxName3PVStr => TDBaseTable<TDSoundBattleTable, TDSoundBattle, int>.GetInstance().GetVString(rowOffset, 3);

	public Dictionary<int, int> sfxConfig => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDSoundBattleTable, TDSoundBattle, int>.GetInstance().GetVString(rowOffset, 4));

	public Dictionary<int, int> GetPetSkillLogicTag()
	{
		return sfxConfig;
	}

	public static bool operator ==(TDSoundBattle left, TDSoundBattle right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSoundBattle left, TDSoundBattle right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSoundBattle? left, TDSoundBattle? right)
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

	public static bool operator !=(TDSoundBattle? left, TDSoundBattle? right)
	{
		return !(left == right);
	}
}
