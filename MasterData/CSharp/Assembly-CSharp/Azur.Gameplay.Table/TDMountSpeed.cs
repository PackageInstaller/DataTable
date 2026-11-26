namespace Azur.Gameplay.Table;

public struct TDMountSpeed
{
	public int rowOffset;

	public int id => TDBaseTable<TDMountSpeedTable, TDMountSpeed, int>.GetInstance().GetInt(rowOffset, 0);

	public int weight => TDBaseTable<TDMountSpeedTable, TDMountSpeed, int>.GetInstance().GetInt(rowOffset, 1);

	public int min => TDBaseTable<TDMountSpeedTable, TDMountSpeed, int>.GetInstance().GetInt(rowOffset, 2);

	public int max => TDBaseTable<TDMountSpeedTable, TDMountSpeed, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDMountSpeed left, TDMountSpeed right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMountSpeed left, TDMountSpeed right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMountSpeed? left, TDMountSpeed? right)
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

	public static bool operator !=(TDMountSpeed? left, TDMountSpeed? right)
	{
		return !(left == right);
	}
}
