namespace Azur.Gameplay.Table;

public struct TDRogueGatherGraph
{
	public int rowOffset;

	public int id => TDBaseTable<TDRogueGatherGraphTable, TDRogueGatherGraph, int>.GetInstance().GetInt(rowOffset, 0);

	public int graphgather => TDBaseTable<TDRogueGatherGraphTable, TDRogueGatherGraph, int>.GetInstance().GetInt(rowOffset, 1);

	public int weight => TDBaseTable<TDRogueGatherGraphTable, TDRogueGatherGraph, int>.GetInstance().GetInt(rowOffset, 2);

	public int graphid => TDBaseTable<TDRogueGatherGraphTable, TDRogueGatherGraph, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDRogueGatherGraph left, TDRogueGatherGraph right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueGatherGraph left, TDRogueGatherGraph right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueGatherGraph? left, TDRogueGatherGraph? right)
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

	public static bool operator !=(TDRogueGatherGraph? left, TDRogueGatherGraph? right)
	{
		return !(left == right);
	}
}
