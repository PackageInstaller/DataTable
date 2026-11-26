using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDCommonConditionOpenpage
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonConditionOpenpageTable, TDCommonConditionOpenpage, int>.GetInstance().GetInt(rowOffset, 0);

	public string prefeb => TDBaseTable<TDCommonConditionOpenpageTable, TDCommonConditionOpenpage, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString prefebVStr => TDBaseTable<TDCommonConditionOpenpageTable, TDCommonConditionOpenpage, int>.GetInstance().GetVString(rowOffset, 1);

	public string condition => TDBaseTable<TDCommonConditionOpenpageTable, TDCommonConditionOpenpage, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString conditionVStr => TDBaseTable<TDCommonConditionOpenpageTable, TDCommonConditionOpenpage, int>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDCommonConditionOpenpage left, TDCommonConditionOpenpage right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonConditionOpenpage left, TDCommonConditionOpenpage right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonConditionOpenpage? left, TDCommonConditionOpenpage? right)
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

	public static bool operator !=(TDCommonConditionOpenpage? left, TDCommonConditionOpenpage? right)
	{
		return !(left == right);
	}
}
