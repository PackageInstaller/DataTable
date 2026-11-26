using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWorldCollecting
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetInstance().GetInt(rowOffset, 1);

	public int itemType => TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetInstance().GetInt(rowOffset, 2);

	public int itemId => TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetInstance().GetInt(rowOffset, 3);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("world_collecting", TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetInstance().GetVString(rowOffset, 4));

	public List<int> spawnerId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDWorldCollecting left, TDWorldCollecting right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldCollecting left, TDWorldCollecting right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldCollecting? left, TDWorldCollecting? right)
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

	public static bool operator !=(TDWorldCollecting? left, TDWorldCollecting? right)
	{
		return !(left == right);
	}
}
