namespace Azur.Gameplay.Table;

public struct TDBattleInfoDefault
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattleInfoDefaultTable, TDBattleInfoDefault, int>.GetInstance().GetInt(rowOffset, 0);

	public int attrDefault => TDBaseTable<TDBattleInfoDefaultTable, TDBattleInfoDefault, int>.GetInstance().GetInt(rowOffset, 1);

	public static bool operator ==(TDBattleInfoDefault left, TDBattleInfoDefault right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattleInfoDefault left, TDBattleInfoDefault right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattleInfoDefault? left, TDBattleInfoDefault? right)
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

	public static bool operator !=(TDBattleInfoDefault? left, TDBattleInfoDefault? right)
	{
		return !(left == right);
	}
}
