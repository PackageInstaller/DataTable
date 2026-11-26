namespace Azur.Gameplay.Table;

public struct TDBattleHitAnim
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetInstance().GetInt(rowOffset, 0);

	public int hitStartFrame => TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetInstance().GetInt(rowOffset, 1);

	public int hitHStartFrame => TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetInstance().GetInt(rowOffset, 2);

	public int hitAirStartFrame => TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetInstance().GetInt(rowOffset, 3);

	public int hitHAirStartFrame => TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetInstance().GetInt(rowOffset, 4);

	public int hitWaterStartFrame => TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetInstance().GetInt(rowOffset, 5);

	public int hitHWaterStartFrame => TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetInstance().GetInt(rowOffset, 6);

	public int breakStartFrame => TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetInstance().GetInt(rowOffset, 7);

	public int breakAirStartFrame => TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetInstance().GetInt(rowOffset, 8);

	public int breakWaterStartFrame => TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetInstance().GetInt(rowOffset, 9);

	public int breakLoopToStartFrame => TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetInstance().GetInt(rowOffset, 10);

	public int breakAirLoopToStartFrame => TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetInstance().GetInt(rowOffset, 11);

	public int breakWaterLoopToStartFrame => TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetInstance().GetInt(rowOffset, 12);

	public static bool operator ==(TDBattleHitAnim left, TDBattleHitAnim right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattleHitAnim left, TDBattleHitAnim right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattleHitAnim? left, TDBattleHitAnim? right)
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

	public static bool operator !=(TDBattleHitAnim? left, TDBattleHitAnim? right)
	{
		return !(left == right);
	}
}
