using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public struct TDPetLevelDecay
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetLevelDecayTable, TDPetLevelDecay, int>.GetInstance().GetInt(rowOffset, 0);

	public int lvDif => TDBaseTable<TDPetLevelDecayTable, TDPetLevelDecay, int>.GetInstance().GetInt(rowOffset, 1);

	public int normalSkillFail => TDBaseTable<TDPetLevelDecayTable, TDPetLevelDecay, int>.GetInstance().GetInt(rowOffset, 2);

	public int normalAttriDown => TDBaseTable<TDPetLevelDecayTable, TDPetLevelDecay, int>.GetInstance().GetInt(rowOffset, 3);

	public int eliteSkillFail => TDBaseTable<TDPetLevelDecayTable, TDPetLevelDecay, int>.GetInstance().GetInt(rowOffset, 4);

	public int eliteAttriDown => TDBaseTable<TDPetLevelDecayTable, TDPetLevelDecay, int>.GetInstance().GetInt(rowOffset, 5);

	public int bossSkillFail => TDBaseTable<TDPetLevelDecayTable, TDPetLevelDecay, int>.GetInstance().GetInt(rowOffset, 6);

	public int bossAttriDown => TDBaseTable<TDPetLevelDecayTable, TDPetLevelDecay, int>.GetInstance().GetInt(rowOffset, 7);

	public int normalCatchDeacy => TDBaseTable<TDPetLevelDecayTable, TDPetLevelDecay, int>.GetInstance().GetInt(rowOffset, 8);

	public int elitelCatchDeacy => TDBaseTable<TDPetLevelDecayTable, TDPetLevelDecay, int>.GetInstance().GetInt(rowOffset, 9);

	public int bossCatchDeacy => TDBaseTable<TDPetLevelDecayTable, TDPetLevelDecay, int>.GetInstance().GetInt(rowOffset, 10);

	public static TDPetLevelDecay? GetPetLevelDecayByLvDif(int lvDif)
	{
		foreach (KeyValuePair<int, TDPetLevelDecay> item in TDBaseTable<TDPetLevelDecayTable, TDPetLevelDecay, int>.GetInstance())
		{
			TDPetLevelDecay value = item.Value;
			if (value.lvDif == lvDif)
			{
				return value;
			}
		}
		return null;
	}

	public static bool operator ==(TDPetLevelDecay left, TDPetLevelDecay right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetLevelDecay left, TDPetLevelDecay right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetLevelDecay? left, TDPetLevelDecay? right)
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

	public static bool operator !=(TDPetLevelDecay? left, TDPetLevelDecay? right)
	{
		return !(left == right);
	}
}
