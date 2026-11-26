using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDWorldMonsterActionMap
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldMonsterActionMapTable, TDWorldMonsterActionMap, int>.GetInstance().GetInt(rowOffset, 0);

	public int unitId => TDBaseTable<TDWorldMonsterActionMapTable, TDWorldMonsterActionMap, int>.GetInstance().GetInt(rowOffset, 1);

	public string stateEnum => TDBaseTable<TDWorldMonsterActionMapTable, TDWorldMonsterActionMap, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString stateEnumVStr => TDBaseTable<TDWorldMonsterActionMapTable, TDWorldMonsterActionMap, int>.GetInstance().GetVString(rowOffset, 2);

	public int worldActId => TDBaseTable<TDWorldMonsterActionMapTable, TDWorldMonsterActionMap, int>.GetInstance().GetInt(rowOffset, 3);

	public int openRootMotion => TDBaseTable<TDWorldMonsterActionMapTable, TDWorldMonsterActionMap, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDWorldMonsterActionMap left, TDWorldMonsterActionMap right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldMonsterActionMap left, TDWorldMonsterActionMap right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldMonsterActionMap? left, TDWorldMonsterActionMap? right)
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

	public static bool operator !=(TDWorldMonsterActionMap? left, TDWorldMonsterActionMap? right)
	{
		return !(left == right);
	}
}
