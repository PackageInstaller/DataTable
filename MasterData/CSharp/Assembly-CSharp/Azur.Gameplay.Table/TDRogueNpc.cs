using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDRogueNpc
{
	public int rowOffset;

	public int id => TDBaseTable<TDRogueNpcTable, TDRogueNpc, int>.GetInstance().GetInt(rowOffset, 0);

	public int unitId => TDBaseTable<TDRogueNpcTable, TDRogueNpc, int>.GetInstance().GetInt(rowOffset, 1);

	public int npctype => TDBaseTable<TDRogueNpcTable, TDRogueNpc, int>.GetInstance().GetInt(rowOffset, 2);

	public List<int> eventGroup => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueNpcTable, TDRogueNpc, int>.GetInstance().GetVString(rowOffset, 3));

	public List<List<int>> eventGroupNew => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDRogueNpcTable, TDRogueNpc, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDRogueNpc left, TDRogueNpc right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueNpc left, TDRogueNpc right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueNpc? left, TDRogueNpc? right)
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

	public static bool operator !=(TDRogueNpc? left, TDRogueNpc? right)
	{
		return !(left == right);
	}
}
