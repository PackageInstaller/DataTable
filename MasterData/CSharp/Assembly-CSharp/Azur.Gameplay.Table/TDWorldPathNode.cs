using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDWorldPathNode
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldPathNodeTable, TDWorldPathNode, int>.GetInstance().GetInt(rowOffset, 0);

	public int sceneId => TDBaseTable<TDWorldPathNodeTable, TDWorldPathNode, int>.GetInstance().GetInt(rowOffset, 1);

	public string pathNode => TDBaseTable<TDWorldPathNodeTable, TDWorldPathNode, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString pathNodeVStr => TDBaseTable<TDWorldPathNodeTable, TDWorldPathNode, int>.GetInstance().GetVString(rowOffset, 2);

	public string pathJumpNode => TDBaseTable<TDWorldPathNodeTable, TDWorldPathNode, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString pathJumpNodeVStr => TDBaseTable<TDWorldPathNodeTable, TDWorldPathNode, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDWorldPathNode left, TDWorldPathNode right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldPathNode left, TDWorldPathNode right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldPathNode? left, TDWorldPathNode? right)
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

	public static bool operator !=(TDWorldPathNode? left, TDWorldPathNode? right)
	{
		return !(left == right);
	}
}
