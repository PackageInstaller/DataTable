using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDGuideCondition
{
	public int rowOffset;

	public int id => TDBaseTable<TDGuideConditionTable, TDGuideCondition, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDGuideConditionTable, TDGuideCondition, int>.GetInstance().GetInt(rowOffset, 1);

	public string paramType => TDBaseTable<TDGuideConditionTable, TDGuideCondition, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString paramTypeVStr => TDBaseTable<TDGuideConditionTable, TDGuideCondition, int>.GetInstance().GetVString(rowOffset, 2);

	public string param => TDBaseTable<TDGuideConditionTable, TDGuideCondition, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString paramVStr => TDBaseTable<TDGuideConditionTable, TDGuideCondition, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDGuideCondition left, TDGuideCondition right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGuideCondition left, TDGuideCondition right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGuideCondition? left, TDGuideCondition? right)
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

	public static bool operator !=(TDGuideCondition? left, TDGuideCondition? right)
	{
		return !(left == right);
	}
}
