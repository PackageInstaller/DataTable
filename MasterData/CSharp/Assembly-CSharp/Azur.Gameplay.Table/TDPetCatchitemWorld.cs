using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetCatchitemWorld
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetCatchitemWorldTable, TDPetCatchitemWorld, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDPetCatchitemWorldTable, TDPetCatchitemWorld, int>.GetInstance().GetInt(rowOffset, 1);

	public int worldDifficultyPlus => TDBaseTable<TDPetCatchitemWorldTable, TDPetCatchitemWorld, int>.GetInstance().GetInt(rowOffset, 2);

	public Dictionary<int, int> areaPlus => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetCatchitemWorldTable, TDPetCatchitemWorld, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDPetCatchitemWorld left, TDPetCatchitemWorld right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetCatchitemWorld left, TDPetCatchitemWorld right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetCatchitemWorld? left, TDPetCatchitemWorld? right)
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

	public static bool operator !=(TDPetCatchitemWorld? left, TDPetCatchitemWorld? right)
	{
		return !(left == right);
	}
}
