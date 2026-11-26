using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDCommonWorldRepair
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonWorldRepairTable, TDCommonWorldRepair, int>.GetInstance().GetInt(rowOffset, 0);

	public string reward => TDBaseTable<TDCommonWorldRepairTable, TDCommonWorldRepair, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString rewardVStr => TDBaseTable<TDCommonWorldRepairTable, TDCommonWorldRepair, int>.GetInstance().GetVString(rowOffset, 1);

	public int cityId => TDBaseTable<TDCommonWorldRepairTable, TDCommonWorldRepair, int>.GetInstance().GetInt(rowOffset, 2);

	public int worldmapId => TDBaseTable<TDCommonWorldRepairTable, TDCommonWorldRepair, int>.GetInstance().GetInt(rowOffset, 3);

	public string cost => TDBaseTable<TDCommonWorldRepairTable, TDCommonWorldRepair, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString costVStr => TDBaseTable<TDCommonWorldRepairTable, TDCommonWorldRepair, int>.GetInstance().GetVString(rowOffset, 4);

	public static bool operator ==(TDCommonWorldRepair left, TDCommonWorldRepair right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonWorldRepair left, TDCommonWorldRepair right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonWorldRepair? left, TDCommonWorldRepair? right)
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

	public static bool operator !=(TDCommonWorldRepair? left, TDCommonWorldRepair? right)
	{
		return !(left == right);
	}
}
