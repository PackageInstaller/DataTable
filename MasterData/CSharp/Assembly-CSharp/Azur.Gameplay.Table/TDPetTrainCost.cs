using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDPetTrainCost
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetTrainCostTable, TDPetTrainCost, int>.GetInstance().GetInt(rowOffset, 0);

	public string recommendAttributeCost => TDBaseTable<TDPetTrainCostTable, TDPetTrainCost, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString recommendAttributeCostVStr => TDBaseTable<TDPetTrainCostTable, TDPetTrainCost, int>.GetInstance().GetVString(rowOffset, 1);

	public string notRecommendAttributeCost => TDBaseTable<TDPetTrainCostTable, TDPetTrainCost, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString notRecommendAttributeCostVStr => TDBaseTable<TDPetTrainCostTable, TDPetTrainCost, int>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDPetTrainCost left, TDPetTrainCost right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetTrainCost left, TDPetTrainCost right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetTrainCost? left, TDPetTrainCost? right)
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

	public static bool operator !=(TDPetTrainCost? left, TDPetTrainCost? right)
	{
		return !(left == right);
	}
}
