using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDRogueGraph
{
	public int rowOffset;

	public int id => TDBaseTable<TDRogueGraphTable, TDRogueGraph, int>.GetInstance().GetInt(rowOffset, 0);

	public int graphId => TDBaseTable<TDRogueGraphTable, TDRogueGraph, int>.GetInstance().GetInt(rowOffset, 1);

	public int nodeIndex => TDBaseTable<TDRogueGraphTable, TDRogueGraph, int>.GetInstance().GetInt(rowOffset, 2);

	public int nodeId => TDBaseTable<TDRogueGraphTable, TDRogueGraph, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> preNodeList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueGraphTable, TDRogueGraph, int>.GetInstance().GetVString(rowOffset, 4));

	public List<int> nextNodeList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueGraphTable, TDRogueGraph, int>.GetInstance().GetVString(rowOffset, 5));

	public int nodeSort => TDBaseTable<TDRogueGraphTable, TDRogueGraph, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDRogueGraph left, TDRogueGraph right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueGraph left, TDRogueGraph right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueGraph? left, TDRogueGraph? right)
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

	public static bool operator !=(TDRogueGraph? left, TDRogueGraph? right)
	{
		return !(left == right);
	}
}
