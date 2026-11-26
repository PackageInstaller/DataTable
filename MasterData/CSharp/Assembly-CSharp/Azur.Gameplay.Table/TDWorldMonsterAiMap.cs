using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDWorldMonsterAiMap
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldMonsterAiMapTable, TDWorldMonsterAiMap, int>.GetInstance().GetInt(rowOffset, 0);

	public int unitId => TDBaseTable<TDWorldMonsterAiMapTable, TDWorldMonsterAiMap, int>.GetInstance().GetInt(rowOffset, 1);

	public string stateEnum => TDBaseTable<TDWorldMonsterAiMapTable, TDWorldMonsterAiMap, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString stateEnumVStr => TDBaseTable<TDWorldMonsterAiMapTable, TDWorldMonsterAiMap, int>.GetInstance().GetVString(rowOffset, 2);

	public int behavTreeId => TDBaseTable<TDWorldMonsterAiMapTable, TDWorldMonsterAiMap, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDWorldMonsterAiMap left, TDWorldMonsterAiMap right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldMonsterAiMap left, TDWorldMonsterAiMap right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldMonsterAiMap? left, TDWorldMonsterAiMap? right)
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

	public static bool operator !=(TDWorldMonsterAiMap? left, TDWorldMonsterAiMap? right)
	{
		return !(left == right);
	}
}
