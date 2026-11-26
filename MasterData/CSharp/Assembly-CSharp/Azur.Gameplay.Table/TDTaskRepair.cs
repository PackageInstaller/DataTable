namespace Azur.Gameplay.Table;

public struct TDTaskRepair
{
	public int rowOffset;

	public int id => TDBaseTable<TDTaskRepairTable, TDTaskRepair, int>.GetInstance().GetInt(rowOffset, 0);

	public int borthposid => TDBaseTable<TDTaskRepairTable, TDTaskRepair, int>.GetInstance().GetInt(rowOffset, 1);

	public int returnnewmark => TDBaseTable<TDTaskRepairTable, TDTaskRepair, int>.GetInstance().GetInt(rowOffset, 2);

	public static bool operator ==(TDTaskRepair left, TDTaskRepair right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTaskRepair left, TDTaskRepair right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTaskRepair? left, TDTaskRepair? right)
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

	public static bool operator !=(TDTaskRepair? left, TDTaskRepair? right)
	{
		return !(left == right);
	}
}
