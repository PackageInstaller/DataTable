using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Unity.Mathematics;

namespace Azur.Gameplay.Table;

public struct TDWorldEnemyGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> enemyList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public List<int> enemyAI => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetVString(rowOffset, 2));

	public List<int> worldFsm => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetVString(rowOffset, 3));

	public int enemyGroupAI => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 4);

	public int appearCondition => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 5);

	public int displayCount => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 6);

	public int fillDisplayType => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 7);

	public int settleType => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 8);

	public int noEscape => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 9);

	public int canRiding => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 10);

	public int changeableBattleRadius => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 11);

	public int enterBattleRange => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 12);

	public int battleRadius => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 13);

	public int battleStartTimeline => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 14);

	public string battleEndTimeline => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetVString(rowOffset, 15).value;

	public VString battleEndTimelineVStr => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetVString(rowOffset, 15);

	public int battleFsmType => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 16);

	public int timeLimit => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 17);

	public List<int> worldPropertyList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetVString(rowOffset, 18));

	public bool canForceKill => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetBool(rowOffset, 19);

	public List<int> defaultMoveTypeList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetVString(rowOffset, 20));

	public int groupType => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 21);

	public int domainRange => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 22);

	public int campType => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 23);

	public int deathBorthpos => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 24);

	public int enemyGroupType => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 25);

	public int maxInstanceLimit => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 26);

	public List<string> battleInBgmEvent => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetVString(rowOffset, 27));

	public List<string> battleOutBgmEvent => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetVString(rowOffset, 28));

	public bool slotTemplateGuid => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetBool(rowOffset, 29);

	public int slotNum => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 30);

	public int disableAutoHeal => TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance().GetInt(rowOffset, 31);

	public List<int> GetEnemyList()
	{
		return enemyList;
	}

	public bool GetIsStaticRadius()
	{
		return true;
	}

	public List<int> GetEnemyAIList()
	{
		return enemyAI;
	}

	public int GetEnemyAI(int index)
	{
		List<int> enemyAIList = GetEnemyAIList();
		if (index < enemyAIList.Count)
		{
			return enemyAIList.get_Item(index);
		}
		return 0;
	}

	public int? GetWorldFsmId(int index)
	{
		if (worldFsm.Count == 1)
		{
			return worldFsm.get_Item(0);
		}
		if (worldFsm.Count <= index)
		{
			return null;
		}
		return worldFsm.get_Item(index);
	}

	public int GetSafeWorldFsmId(int index)
	{
		if (worldFsm == null && worldFsm.Count < 1)
		{
			return 0;
		}
		int index2 = math.clamp(index, 0, worldFsm.Count - 1);
		return worldFsm.get_Item(index2);
	}

	public int GetSafeWorldAIId(int index)
	{
		List<int> enemyAIList = GetEnemyAIList();
		if (enemyAIList == null && enemyAIList.Count < 1)
		{
			return 0;
		}
		int index2 = math.clamp(index, 0, enemyAIList.Count - 1);
		return enemyAIList.get_Item(index2);
	}

	public List<int> GetWorldPropertyList()
	{
		return worldPropertyList;
	}

	public int GetWorldPropertyByIndex(int index)
	{
		List<int> list = GetWorldPropertyList();
		if (index < list.Count)
		{
			return list.get_Item(index);
		}
		return 0;
	}

	public List<int> GetDefaultMoveTypeList()
	{
		return defaultMoveTypeList;
	}

	public int GetDefaultMoveType(int index)
	{
		List<int> list = GetDefaultMoveTypeList();
		if (index < list.Count)
		{
			return list.get_Item(index);
		}
		return 0;
	}

	public void GetBattleCutInBgmEvents(ref List<string> bgmEvents)
	{
		if (battleInBgmEvent == null)
		{
			return;
		}
		foreach (string item in battleInBgmEvent)
		{
			bgmEvents.Add(item);
		}
	}

	public void GetBattleCutOutBgmEvents(ref List<string> bgmEvents)
	{
		if (battleOutBgmEvent == null)
		{
			return;
		}
		foreach (string item in battleOutBgmEvent)
		{
			bgmEvents.Add(item);
		}
	}

	public static bool operator ==(TDWorldEnemyGroup left, TDWorldEnemyGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldEnemyGroup left, TDWorldEnemyGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldEnemyGroup? left, TDWorldEnemyGroup? right)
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

	public static bool operator !=(TDWorldEnemyGroup? left, TDWorldEnemyGroup? right)
	{
		return !(left == right);
	}
}
