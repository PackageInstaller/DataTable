using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWorldAreaLevelCollect
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldAreaLevelCollectTable, TDWorldAreaLevelCollect, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("world_area_level_collect", TDBaseTable<TDWorldAreaLevelCollectTable, TDWorldAreaLevelCollect, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString areaName => Singleton<TableMgr>.Instance.GetLangStr("world_area_level_collect", TDBaseTable<TDWorldAreaLevelCollectTable, TDWorldAreaLevelCollect, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDWorldAreaLevelCollect left, TDWorldAreaLevelCollect right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldAreaLevelCollect left, TDWorldAreaLevelCollect right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldAreaLevelCollect? left, TDWorldAreaLevelCollect? right)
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

	public static bool operator !=(TDWorldAreaLevelCollect? left, TDWorldAreaLevelCollect? right)
	{
		return !(left == right);
	}
}
