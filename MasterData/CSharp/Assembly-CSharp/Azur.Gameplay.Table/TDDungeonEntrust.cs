using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDDungeonEntrust
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetInt(rowOffset, 0);

	public string subName => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString subNameVStr => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetVString(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("dungeon_entrust", TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetVString(rowOffset, 2));

	public int groupId => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetInt(rowOffset, 3);

	public int sortId => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetInt(rowOffset, 4);

	public int dungeonId => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetInt(rowOffset, 5);

	public string mainReward => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString mainRewardVStr => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetVString(rowOffset, 6);

	public string rewardShow => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString rewardShowVStr => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetVString(rowOffset, 7);

	public List<int> challengeReward => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetVString(rowOffset, 8));

	public string starRewardShow1 => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString starRewardShow1VStr => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetVString(rowOffset, 9);

	public string starRewardShow2 => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString starRewardShow2VStr => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetVString(rowOffset, 10);

	public string starRewardShow3 => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString starRewardShow3VStr => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetVString(rowOffset, 11);

	public List<List<int>> taskShow => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetVString(rowOffset, 12));

	public List<List<int>> taskUnlock => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetVString(rowOffset, 13));

	public int level => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetInt(rowOffset, 14);

	public LangString dungeonTarget => Singleton<TableMgr>.Instance.GetLangStr("dungeon_entrust", TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetVString(rowOffset, 15));

	public int stamina => TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance().GetInt(rowOffset, 16);

	public static bool operator ==(TDDungeonEntrust left, TDDungeonEntrust right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonEntrust left, TDDungeonEntrust right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonEntrust? left, TDDungeonEntrust? right)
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

	public static bool operator !=(TDDungeonEntrust? left, TDDungeonEntrust? right)
	{
		return !(left == right);
	}
}
