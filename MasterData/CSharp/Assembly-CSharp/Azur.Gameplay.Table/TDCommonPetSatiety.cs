using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDCommonPetSatiety
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonPetSatietyTable, TDCommonPetSatiety, int>.GetInstance().GetInt(rowOffset, 0);

	public Dictionary<int, int> satiety => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDCommonPetSatietyTable, TDCommonPetSatiety, int>.GetInstance().GetVString(rowOffset, 1));

	public int move_speed_sp => TDBaseTable<TDCommonPetSatietyTable, TDCommonPetSatiety, int>.GetInstance().GetInt(rowOffset, 2);

	public int fast_move_speed_mp => TDBaseTable<TDCommonPetSatietyTable, TDCommonPetSatiety, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDCommonPetSatiety left, TDCommonPetSatiety right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonPetSatiety left, TDCommonPetSatiety right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonPetSatiety? left, TDCommonPetSatiety? right)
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

	public static bool operator !=(TDCommonPetSatiety? left, TDCommonPetSatiety? right)
	{
		return !(left == right);
	}
}
