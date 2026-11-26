namespace Azur.Gameplay.Table;

public struct TDWorldBattleDegrade
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldBattleDegradeTable, TDWorldBattleDegrade, int>.GetInstance().GetInt(rowOffset, 0);

	public int degradeParam => TDBaseTable<TDWorldBattleDegradeTable, TDWorldBattleDegrade, int>.GetInstance().GetInt(rowOffset, 1);

	public static bool operator ==(TDWorldBattleDegrade left, TDWorldBattleDegrade right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldBattleDegrade left, TDWorldBattleDegrade right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldBattleDegrade? left, TDWorldBattleDegrade? right)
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

	public static bool operator !=(TDWorldBattleDegrade? left, TDWorldBattleDegrade? right)
	{
		return !(left == right);
	}
}
