namespace Azur.Gameplay.Table;

public struct TDHomeBuff
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeBuffTable, TDHomeBuff, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDHomeBuffTable, TDHomeBuff, int>.GetInstance().GetInt(rowOffset, 1);

	public int algorithmType => TDBaseTable<TDHomeBuffTable, TDHomeBuff, int>.GetInstance().GetInt(rowOffset, 2);

	public int isTechnologyBuff => TDBaseTable<TDHomeBuffTable, TDHomeBuff, int>.GetInstance().GetInt(rowOffset, 3);

	public int isPetBuff => TDBaseTable<TDHomeBuffTable, TDHomeBuff, int>.GetInstance().GetInt(rowOffset, 4);

	public int isWorldBuff => TDBaseTable<TDHomeBuffTable, TDHomeBuff, int>.GetInstance().GetInt(rowOffset, 5);

	public int isIconographyBuff => TDBaseTable<TDHomeBuffTable, TDHomeBuff, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDHomeBuff left, TDHomeBuff right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeBuff left, TDHomeBuff right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeBuff? left, TDHomeBuff? right)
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

	public static bool operator !=(TDHomeBuff? left, TDHomeBuff? right)
	{
		return !(left == right);
	}
}
