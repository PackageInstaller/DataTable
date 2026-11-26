using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class ManagedBattleManger : BasePlay<EPlayerEvent>
{
	private Dictionary<int, bool> m_dic = new Dictionary<int, bool>(100);

	private List<Func<List<int>>> m_func = new List<Func<List<int>>>(5);

	private List<int> m_needShowList = new List<int>();

	private List<int> m_tmp_id_list = new List<int>();

	private const int MAX_STAR = 3;

	private const string AUTO_BATTLE_KEY_PREFIX = "AutoBattle_";

	protected override void OnInit()
	{
		base.OnInit();
		InitData();
		AzurWorld.DungeonEntrustManager.RegisterEvent(EDungeonEntrustEvents.DungeonFirstUnlockStar, OnStarUnlock);
	}

	protected override void OnDispose()
	{
		AzurWorld.DungeonEntrustManager.UnregisterEvent(EDungeonEntrustEvents.DungeonFirstUnlockStar, OnStarUnlock);
		ClearData();
		base.OnDispose();
	}

	private void InitData()
	{
		m_func.Add(GetEntrustIdList);
		m_func.Add(GetMaterialIdList);
		m_func.Add(GetMultiIdList);
		m_func.Add(GetWeeklyIdList);
		m_func.Add(GetGameActRepeatIdList);
		HashSet<int> hashSet = new HashSet<int>();
		foreach (Func<List<int>> item in m_func)
		{
			if (item == null)
			{
				continue;
			}
			List<int> list = item();
			if (list == null)
			{
				continue;
			}
			foreach (int item2 in list)
			{
				hashSet.Add(item2);
			}
		}
		m_dic.Clear();
		foreach (int item3 in hashSet)
		{
			bool dungeonAutoBattleFromStorage = GetDungeonAutoBattleFromStorage(item3);
			m_dic.set_Item(item3, dungeonAutoBattleFromStorage);
		}
	}

	public bool IsUnLockAutoBattle(int dungeon_id)
	{
		return CheckStarRequirement(dungeon_id);
	}

	public bool IsOpenAutoBattle(int dungeon_id)
	{
		if (!CheckStarRequirement(dungeon_id))
		{
			return false;
		}
		return IsAutoBattleDungeon(dungeon_id);
	}

	public void SetDungeonAutoBattle(int dungeon_id, bool open)
	{
		if (m_dic.ContainsKey(dungeon_id))
		{
			m_dic.set_Item(dungeon_id, open);
		}
		SaveDungeonAutoBattleToStorage(dungeon_id, open);
	}

	public void TryOpenMsg(int dungeon_id)
	{
		if (m_needShowList.Contains(dungeon_id))
		{
			AzurWorld.FlymsgManager.Enqueue("managedBattle_flyMag", TDWordsTable.Get("managed_battle_temp_three_star_unlock"));
			m_needShowList.Remove(dungeon_id);
		}
		else
		{
			_ = "id不对" + dungeon_id;
		}
	}

	public void SetShowDungeonId(int dungeon_id)
	{
		if (m_dic.ContainsKey(dungeon_id))
		{
			m_needShowList.TryAdd(dungeon_id);
		}
	}

	private void OnStarUnlock(EDungeonEntrustEvents type, VarList list)
	{
		int num = list.GetInt(0);
		if (m_dic.ContainsKey(num))
		{
			m_needShowList.TryAdd(num);
		}
	}

	private void ClearData()
	{
		m_dic.Clear();
		m_func.Clear();
	}

	private bool IsAutoBattleDungeon(int dungeon_id)
	{
		if (m_dic.ContainsKey(dungeon_id))
		{
			return m_dic.get_Item(dungeon_id);
		}
		return false;
	}

	private bool CheckStarRequirement(int dunegon_id)
	{
		int num = 0;
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dunegon_id);
		if (data != null)
		{
			num = data.dungeonType;
		}
		int num2 = 0;
		if (num == 10)
		{
			GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
			int curChallengeLevelId = store.GetCurChallengeLevelId();
			RepeatEventLevelMode levelModel = store.GetLevelModel(curChallengeLevelId);
			num2 = store.GetLevelStarCountByModel(curChallengeLevelId, levelModel);
		}
		else
		{
			int id = TDDungeonEntrustTable.GetDataByDungeonId(dunegon_id).id;
			if (AzurWorld.DungeonEntrustManager.GetDungeonEntrustStarNum(id) != 0)
			{
				num2 = AzurWorld.DungeonEntrustManager.GetDungeonEntrustStarNum(id);
			}
			else if (AzurWorld.DungeonEntrustManager.GetMultiCampaignStarInfo(dunegon_id) > 0)
			{
				num2 = DecodeValue(AzurWorld.DungeonEntrustManager.GetMultiCampaignStarInfo(dunegon_id));
			}
		}
		return 3 == num2;
	}

	private int DecodeValue(int value)
	{
		int num = 0;
		while (value != 0)
		{
			num += value & 1;
			value >>= 1;
		}
		return num;
	}

	private bool GetDungeonAutoBattleFromStorage(int dungeon_id)
	{
		return PlayerPrefsUtility.GetBool("AutoBattle_" + dungeon_id);
	}

	private void SaveDungeonAutoBattleToStorage(int dungeon_id, bool open)
	{
		PlayerPrefsUtility.SetBool("AutoBattle_" + dungeon_id, open);
	}

	private List<int> GetEntrustIdList()
	{
		m_tmp_id_list.Clear();
		foreach (KeyValuePair<int, TDDungeonEntrust> item in TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetInstance())
		{
			m_tmp_id_list.TryAdd(item.Value.dungeonId);
		}
		return m_tmp_id_list;
	}

	private List<int> GetMaterialIdList()
	{
		m_tmp_id_list.Clear();
		foreach (KeyValuePair<int, TDDungeonMaterial> item in TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance())
		{
			m_tmp_id_list.TryAdd(item.Value.dungeonId);
		}
		return m_tmp_id_list;
	}

	private List<int> GetMultiIdList()
	{
		m_tmp_id_list.Clear();
		foreach (KeyValuePair<int, TDDungeonCrisiscrusade> item in TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance())
		{
			m_tmp_id_list.TryAdd(item.Value.dungeonId);
		}
		return m_tmp_id_list;
	}

	private List<int> GetWeeklyIdList()
	{
		m_tmp_id_list.Clear();
		foreach (KeyValuePair<int, TDDungeonWeekly> item in TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance())
		{
			m_tmp_id_list.TryAdd(item.Value.dungeonId);
		}
		return m_tmp_id_list;
	}

	private List<int> GetGameActRepeatIdList()
	{
		m_tmp_id_list.Clear();
		foreach (KeyValuePair<int, TDRepeatEventLevel> item in TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetInstance())
		{
			m_tmp_id_list.TryAdd(item.Value.normalDungeonId);
		}
		return m_tmp_id_list;
	}
}
