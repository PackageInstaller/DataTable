namespace Azur.Gameplay.Table;

public struct TDPetCatchFactor
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 0);

	public int level => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 1);

	public int enemyHpA => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 2);

	public int enemyHpB => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 3);

	public int enemyHpC => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 4);

	public int enemyHpD => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 5);

	public int enemyHpE => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 6);

	public int enemyHpF => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 7);

	public int enemyHpG => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 8);

	public int enemyHpH => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 9);

	public int enemyHpI => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 10);

	public int enemyHpJ => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 11);

	public int foodParam => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 12);

	public int cardA => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 13);

	public int cardB => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 14);

	public int cardC => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 15);

	public int cardD => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 16);

	public int cardE => TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance().GetInt(rowOffset, 17);

	public static bool operator ==(TDPetCatchFactor left, TDPetCatchFactor right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetCatchFactor left, TDPetCatchFactor right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetCatchFactor? left, TDPetCatchFactor? right)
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

	public static bool operator !=(TDPetCatchFactor? left, TDPetCatchFactor? right)
	{
		return !(left == right);
	}
}
