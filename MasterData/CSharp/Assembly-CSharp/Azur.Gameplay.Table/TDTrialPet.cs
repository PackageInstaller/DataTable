using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDTrialPet
{
	public int rowOffset;

	public int id => TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetInstance().GetInt(rowOffset, 0);

	public string name => TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString nameVStr => TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetInstance().GetVString(rowOffset, 1);

	public int trialPet => TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetInstance().GetInt(rowOffset, 2);

	public int trialPetLevel => TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetInstance().GetInt(rowOffset, 3);

	public List<List<int>> trialPetDna => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetInstance().GetVString(rowOffset, 4));

	public int trialPethobby => TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetInstance().GetInt(rowOffset, 5);

	public List<int> trialPetLearning => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetInstance().GetVString(rowOffset, 6));

	public static bool operator ==(TDTrialPet left, TDTrialPet right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTrialPet left, TDTrialPet right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTrialPet? left, TDTrialPet? right)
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

	public static bool operator !=(TDTrialPet? left, TDTrialPet? right)
	{
		return !(left == right);
	}
}
