using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetTrain
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetTrainTable, TDPetTrain, int>.GetInstance().GetInt(rowOffset, 0);

	public int petrare => TDBaseTable<TDPetTrainTable, TDPetTrain, int>.GetInstance().GetInt(rowOffset, 1);

	public int starsoulgroupid => TDBaseTable<TDPetTrainTable, TDPetTrain, int>.GetInstance().GetInt(rowOffset, 2);

	public List<int> weight => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTrainTable, TDPetTrain, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDPetTrain left, TDPetTrain right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetTrain left, TDPetTrain right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetTrain? left, TDPetTrain? right)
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

	public static bool operator !=(TDPetTrain? left, TDPetTrain? right)
	{
		return !(left == right);
	}
}
