using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDRogueGraphNode
{
	public int rowOffset;

	public int nodeId => TDBaseTable<TDRogueGraphNodeTable, TDRogueGraphNode, int>.GetInstance().GetInt(rowOffset, 0);

	public int nodeType => TDBaseTable<TDRogueGraphNodeTable, TDRogueGraphNode, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> contentIdList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueGraphNodeTable, TDRogueGraphNode, int>.GetInstance().GetVString(rowOffset, 2));

	public List<int> contentWeightList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueGraphNodeTable, TDRogueGraphNode, int>.GetInstance().GetVString(rowOffset, 3));

	public int nodeSubType => TDBaseTable<TDRogueGraphNodeTable, TDRogueGraphNode, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDRogueGraphNode left, TDRogueGraphNode right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueGraphNode left, TDRogueGraphNode right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueGraphNode? left, TDRogueGraphNode? right)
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

	public static bool operator !=(TDRogueGraphNode? left, TDRogueGraphNode? right)
	{
		return !(left == right);
	}
}
