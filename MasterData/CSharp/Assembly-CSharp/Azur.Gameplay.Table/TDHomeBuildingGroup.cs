using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeBuildingGroup
{
	public int rowOffset;

	public int groupId => TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetInstance().GetInt(rowOffset, 1);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetInstance().GetVString(rowOffset, 2));

	public string unlockCondi => TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString unlockCondiVStr => TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetInstance().GetVString(rowOffset, 3);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("home_building_group", TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetInstance().GetVString(rowOffset, 4));

	public bool isUpgradable => TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetInstance().GetBool(rowOffset, 5);

	public int seriesId => TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetInstance().GetInt(rowOffset, 6);

	public bool isStorable => TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetInstance().GetBool(rowOffset, 7);

	public int interactPriority => TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetInstance().GetInt(rowOffset, 8);

	public LangString startButtonWord => Singleton<TableMgr>.Instance.GetLangStr("home_building_group", TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetInstance().GetVString(rowOffset, 9));

	public LangString produceTypeTitle => Singleton<TableMgr>.Instance.GetLangStr("home_building_group", TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetInstance().GetVString(rowOffset, 10));

	public string[] interactIconInterface => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetInstance().GetVString(rowOffset, 11));

	public string[] interactIconQuickClaim => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetInstance().GetVString(rowOffset, 12));

	public LangString homeBuffType => Singleton<TableMgr>.Instance.GetLangStr("home_building_group", TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetInstance().GetVString(rowOffset, 13));

	public static bool operator ==(TDHomeBuildingGroup left, TDHomeBuildingGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeBuildingGroup left, TDHomeBuildingGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeBuildingGroup? left, TDHomeBuildingGroup? right)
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

	public static bool operator !=(TDHomeBuildingGroup? left, TDHomeBuildingGroup? right)
	{
		return !(left == right);
	}
}
