using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDExploreMapGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDExploreMapGroupTable, TDExploreMapGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString exploreGroupName => Singleton<TableMgr>.Instance.GetLangStr("explore_map_group", TDBaseTable<TDExploreMapGroupTable, TDExploreMapGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public int mapId => TDBaseTable<TDExploreMapGroupTable, TDExploreMapGroup, int>.GetInstance().GetInt(rowOffset, 2);

	public string reward => TDBaseTable<TDExploreMapGroupTable, TDExploreMapGroup, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString rewardVStr => TDBaseTable<TDExploreMapGroupTable, TDExploreMapGroup, int>.GetInstance().GetVString(rowOffset, 3);

	public int levelMax => TDBaseTable<TDExploreMapGroupTable, TDExploreMapGroup, int>.GetInstance().GetInt(rowOffset, 4);

	public string[] prefabSetting => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDExploreMapGroupTable, TDExploreMapGroup, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString panelDesc => Singleton<TableMgr>.Instance.GetLangStr("explore_map_group", TDBaseTable<TDExploreMapGroupTable, TDExploreMapGroup, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString scanDesc => Singleton<TableMgr>.Instance.GetLangStr("explore_map_group", TDBaseTable<TDExploreMapGroupTable, TDExploreMapGroup, int>.GetInstance().GetVString(rowOffset, 7));

	public List<float> prefabSettingLocation => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDExploreMapGroupTable, TDExploreMapGroup, int>.GetInstance().GetVString(rowOffset, 8));

	public static bool operator ==(TDExploreMapGroup left, TDExploreMapGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDExploreMapGroup left, TDExploreMapGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDExploreMapGroup? left, TDExploreMapGroup? right)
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

	public static bool operator !=(TDExploreMapGroup? left, TDExploreMapGroup? right)
	{
		return !(left == right);
	}
}
