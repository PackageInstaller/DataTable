using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDBattleFormation
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattleFormationTable, TDBattleFormation, int>.GetInstance().GetInt(rowOffset, 0);

	public string name => TDBaseTable<TDBattleFormationTable, TDBattleFormation, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString nameVStr => TDBaseTable<TDBattleFormationTable, TDBattleFormation, int>.GetInstance().GetVString(rowOffset, 1);

	public int tag => TDBaseTable<TDBattleFormationTable, TDBattleFormation, int>.GetInstance().GetInt(rowOffset, 2);

	public static bool operator ==(TDBattleFormation left, TDBattleFormation right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattleFormation left, TDBattleFormation right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattleFormation? left, TDBattleFormation? right)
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

	public static bool operator !=(TDBattleFormation? left, TDBattleFormation? right)
	{
		return !(left == right);
	}
}
