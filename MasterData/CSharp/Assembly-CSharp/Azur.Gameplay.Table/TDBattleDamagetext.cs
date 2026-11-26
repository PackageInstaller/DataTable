namespace Azur.Gameplay.Table;

public struct TDBattleDamagetext
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattleDamagetextTable, TDBattleDamagetext, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDBattleDamagetextTable, TDBattleDamagetext, int>.GetInstance().GetInt(rowOffset, 1);

	public int element => TDBaseTable<TDBattleDamagetextTable, TDBattleDamagetext, int>.GetInstance().GetInt(rowOffset, 2);

	public bool overdrive => TDBaseTable<TDBattleDamagetextTable, TDBattleDamagetext, int>.GetInstance().GetBool(rowOffset, 3);

	public static bool operator ==(TDBattleDamagetext left, TDBattleDamagetext right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattleDamagetext left, TDBattleDamagetext right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattleDamagetext? left, TDBattleDamagetext? right)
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

	public static bool operator !=(TDBattleDamagetext? left, TDBattleDamagetext? right)
	{
		return !(left == right);
	}
}
