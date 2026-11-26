using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI.Utility;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Unity.Mathematics;

namespace Lens.Gameplay.Managers.DungeonEntrust;

public class DungeonEntrustManager : BasePlay<EDungeonEntrustEvents>
{
	private Dictionary<int, string> m_entranceTabIdToRedName;

	private Dictionary<string, int> m_tadRedNameToTabId;

	private Dictionary<int, string> m_entranceIdToRedName;

	private Dictionary<string, int> m_entranceRedNameToId;

	private Dictionary<int, string> m_systemIdToRedName;

	private Dictionary<int, string> m_mainStoryGroupToRedName;

	private Dictionary<string, int> m_mainStoryGroupRedNameToId;

	private Dictionary<int, string> m_mainStoryGroupTabToRedName;

	private Dictionary<string, int> m_mainStoryGroupTabRedNameToId;

	private Dictionary<int, string> m_mainStoryGroupToUnLockRedName;

	private Dictionary<string, int> m_mainStoryGroupUnLockRedNameToId;

	private Dictionary<int, string> m_introductoryTrainingGroupToRedName;

	private Dictionary<string, int> m_IntroductoryTrainingRedNameToGroup;

	private Dictionary<int, string> m_introductoryTrainingGroupTabToRedName;

	private Dictionary<string, int> m_IntroductoryTrainingRedNameToGroupTab;

	public const string mainStoryEntrustChapterUnlockRedName = "MainStoryEntrustChapterUnlockRedName";

	private Dictionary<int, List<int>> m_tabIdToCondList;

	private Dictionary<int, int> m_condIdToTabId;

	private bool m_hasInitRedDot;

	private const string MATERIAL_TYPE_KEY_FORMAT = "DungeonMaterialDefaultSelect{0}{1}";

	private const string MATERIAL_TAG_RED_DOT_KEY_FORMAT = "DungeonMaterialRedDot_{0}";

	private const string MATERIAL_TYPE_RED_DOT_KEY_FORMAT = "DungeonMaterialTypeRed_{0}";

	private const string MATERIAL_RED_DOT_KEY_FORMAT = "DungeonMaterialRed_{0}";

	private const string MATERIAL_TYPE_CHECKED_KEY_FORMAT = "DungeonMaterialTypeChecked_{0}_{1}";

	private const string MATERIAL_CHECKED_KEY_FORMAT = "DungeonMaterialChecked_{0}_{1}";

	private const int STAR_BIT_LEN = 3;

	private Dictionary<int, Dictionary<int, List<int>>> m_dungeonMaterials;

	private Dictionary<int, int> m_dungeonMaterialIdToTagDict;

	private Dictionary<int, string> m_matTypeKey;

	private Dictionary<int, int> m_matTypeDefaultSelect;

	private Dictionary<int, string> m_dungeonMatTagRedDotKey;

	private Dictionary<int, string> m_dungeonMatTypeRedDotKey;

	private Dictionary<int, string> m_dungeonMaterialRedDotKey;

	private Dictionary<string, int> m_redDotNameToDungeonMatTagId;

	private Dictionary<string, int> m_redDotNameToDungeonMatTypeId;

	private Dictionary<string, int> m_redDotNameToDungeonMatId;

	private Dictionary<int, string> m_dungeonMaterialTypeCheckedKey;

	private Dictionary<int, string> m_dungeonMaterialCheckedKey;

	private Dictionary<int, bool> m_checkedDungeonMaterialType;

	private Dictionary<int, bool> m_checkedDungeonMaterial;

	private Dictionary<int, int> m_hiddenDungeonMaterialTagIds;

	private Dictionary<int, int> m_hiddenDungeonMaterialTypeIds;

	private Dictionary<int, int> m_hiddenDungeonMaterialIds;

	private Dictionary<int, int> m_lockedDungeonMaterialTagIds;

	private Dictionary<int, int> m_lockedDungeonMaterialTypeIds;

	private Dictionary<int, int> m_lockedDungeonMaterialIds;

	private Dictionary<int, int> m_showCondToDungeonMatTagId;

	private Dictionary<int, int> m_showCondToDungeonMatTypeId;

	private Dictionary<int, int> m_showCondToDungeonMatId;

	private Dictionary<int, int> m_unlockCondIdToDungeonMatTagId;

	private Dictionary<int, int> m_unlockCondIdToDungeonMatTypeId;

	private Dictionary<int, int> m_unlockCondIdToDungeonMatlId;

	public const string weeklyBossEntrustChapterUnlockRedName = "WeeklyBossEntrustChapterUnlockRedName";

	public Dictionary<int, List<int>> m_weeklyDatas = new Dictionary<int, List<int>>();

	private Dictionary<int, List<int>> m_weekly_tabIdToCondList;

	private Dictionary<int, int> m_weekly_condIdToTabId;

	private Dictionary<int, string> m_weekly_TabIdToRedName;

	private Dictionary<string, int> m_weekly_tadRedNameToTabId;

	private int m_lastSelectWeeklyId = -1;

	private Dictionary<int, int> m_lastSelectWeeklyDifficultyIds = new Dictionary<int, int>();

	public DungeonEntrustStore store { get; private set; }

	protected override void OnCreate()
	{
		store = StoreManager.GetStore<DungeonEntrustStore>();
		_InitAllEntranceRedDot();
		_TryInitDungeonMaterial();
		EventAdapter<ESystemUnlockEvent>.instance.RegisterEvent(ESystemUnlockEvent.InitSystem, _OnSystemUnlockInit);
		EventAdapter<ESystemUnlockEvent>.instance.RegisterEvent(ESystemUnlockEvent.SystemUnlockGuideEvent, _OnSystemUnlock);
		EventAdapter<EMultiTeamEvents>.instance.RegisterEvent(EMultiTeamEvents.MultiLimitChange, OnMultiLimitChanged);
		EntrustTaskNewStore entrustTaskNewStore = StoreManager.GetStore<EntrustTaskNewStore>();
		if (entrustTaskNewStore != null)
		{
			entrustTaskNewStore.OnEntrustRewardRefresh += _OnEntrustRewardRefresh;
			entrustTaskNewStore.OnIntroductoryTrainingRefresh += _OnIntroductoryTrainingRefresh;
		}
	}

	protected override void OnDispose()
	{
		_UnregisterAllEntranceRedDot();
		m_entranceTabIdToRedName = null;
		m_tadRedNameToTabId = null;
		m_entranceIdToRedName = null;
		m_entranceRedNameToId = null;
		m_systemIdToRedName = null;
		m_mainStoryGroupToRedName = null;
		m_mainStoryGroupRedNameToId = null;
		m_mainStoryGroupTabToRedName = null;
		m_mainStoryGroupTabRedNameToId = null;
		m_mainStoryGroupUnLockRedNameToId = null;
		m_mainStoryGroupToUnLockRedName = null;
		m_introductoryTrainingGroupToRedName = null;
		m_IntroductoryTrainingRedNameToGroup = null;
		m_introductoryTrainingGroupTabToRedName = null;
		m_IntroductoryTrainingRedNameToGroupTab = null;
		m_tabIdToCondList = null;
		m_hasInitRedDot = false;
		_ReleaseDungeonMaterial();
		EventAdapter<ESystemUnlockEvent>.instance.UnregisterEvent(ESystemUnlockEvent.InitSystem, _OnSystemUnlockInit);
		EventAdapter<ESystemUnlockEvent>.instance.UnregisterEvent(ESystemUnlockEvent.SystemUnlockGuideEvent, _OnSystemUnlock);
		EventAdapter<EMultiTeamEvents>.instance.UnregisterEvent(EMultiTeamEvents.MultiLimitChange, OnMultiLimitChanged);
		EntrustTaskNewStore entrustTaskNewStore = StoreManager.GetStore<EntrustTaskNewStore>();
		if (entrustTaskNewStore != null)
		{
			entrustTaskNewStore.OnEntrustRewardRefresh -= _OnEntrustRewardRefresh;
			entrustTaskNewStore.OnIntroductoryTrainingRefresh -= _OnIntroductoryTrainingRefresh;
		}
	}

	public void OnDungeonEntrustInfoSync(int groupId)
	{
		_RefreshMainStoryGroupRedDot(groupId);
		_RefreshMainStoryUnlockRedDot(groupId);
		Dispatch(EDungeonEntrustEvents.MainEntrustInfoUpdate);
	}

	private void _RefreshMainStoryGroupRedDot(int groupId)
	{
		if (AzurWorld.RedDotMgr != null && m_hasInitRedDot)
		{
			string mainStoryEntranceRedName = GetMainStoryEntranceRedName(groupId);
			AzurWorld.RedDotMgr.MarkDirty(mainStoryEntranceRedName);
		}
	}

	private void _RefreshAllMainStoryGroupRedDot()
	{
		if (AzurWorld.RedDotMgr == null || !m_hasInitRedDot)
		{
			return;
		}
		List<int> list = TDDungeonEntrustRewardTable.TryGetMainStoryGroupIdList();
		if (list == null)
		{
			return;
		}
		foreach (int item in list)
		{
			string mainStoryEntranceRedName = GetMainStoryEntranceRedName(item);
			AzurWorld.RedDotMgr.MarkDirty(mainStoryEntranceRedName);
		}
	}

	public void RefreshAllMainStoryUnlockRedDot()
	{
		if (AzurWorld.RedDotMgr != null && m_hasInitRedDot)
		{
			int dungeonGroupNum = TDDungeonEntrustTable.GetDungeonGroupNum();
			for (int i = 0; i < dungeonGroupNum; i++)
			{
				string mainStoryChapterUnlockRedName = GetMainStoryChapterUnlockRedName(i + 1);
				AzurWorld.RedDotMgr.MarkDirty(mainStoryChapterUnlockRedName);
			}
		}
	}

	private void _RefreshMainStoryUnlockRedDot(int groupId)
	{
		if (AzurWorld.RedDotMgr != null && m_hasInitRedDot)
		{
			string mainStoryChapterUnlockRedName = GetMainStoryChapterUnlockRedName(groupId);
			AzurWorld.RedDotMgr.MarkDirty(mainStoryChapterUnlockRedName);
		}
	}

	private void _RefreshAllIntroductoryTrainingRedDot()
	{
		if (AzurWorld.RedDotMgr == null || !m_hasInitRedDot)
		{
			return;
		}
		foreach (KeyValuePair<int, TDTrainTaskGroup> item in TDBaseTable<TDTrainTaskGroupTable, TDTrainTaskGroup, int>.GetInstance())
		{
			TDTrainTaskGroup value = item.Value;
			if (value != null)
			{
				string introductoryTrainingGroupRedName = GetIntroductoryTrainingGroupRedName(value.groupId);
				AzurWorld.RedDotMgr.MarkDirty(introductoryTrainingGroupRedName);
			}
		}
	}

	public bool IsCurrentChallengeEquipmentDungeon()
	{
		if (store == null)
		{
			return false;
		}
		EDungeonEntrustChallengeType curChallengeType = store.GetCurChallengeType();
		int curChallengeId = store.GetCurChallengeId();
		string text = string.Empty;
		switch (curChallengeType)
		{
		case EDungeonEntrustChallengeType.MainEntrust:
			text = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(curChallengeId).starRewardShow1;
			break;
		case EDungeonEntrustChallengeType.SingleMaterial:
		case EDungeonEntrustChallengeType.MultiMaterial:
			text = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(curChallengeId).starRewardShow1;
			break;
		case EDungeonEntrustChallengeType.SingleWeeklyBoss:
		case EDungeonEntrustChallengeType.MultiWeeklyBoss:
			text = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(curChallengeId).starRewardShow1;
			break;
		case EDungeonEntrustChallengeType.MultiCrisiscrusade:
			text = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(curChallengeId).starRewardShow1;
			break;
		}
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		List<RangeRewardData> list = DataUtil.ParseRangeRewardConfig(text);
		for (int i = 0; i < list.Count; i++)
		{
			RangeRewardData rangeRewardData = list.get_Item(i);
			if (rangeRewardData.itemType == 15 || rangeRewardData.itemType == 33)
			{
				return true;
			}
		}
		return false;
	}

	public int GetLastCompleteDungeonEntrustId()
	{
		return store?.GetLastCompleteDungeonEntrustId() ?? 0;
	}

	public int GetDungeonEntrustStarNum(int dungeonEntrustId)
	{
		return store?.GetDungeonEntrustStarNum(dungeonEntrustId) ?? 0;
	}

	public int GetMainStoryCurrentStarByGroup(int dungeonEntrustGroup)
	{
		int num = 0;
		List<int> dungeonListByGroupId = TDDungeonEntrustTable.GetDungeonListByGroupId(dungeonEntrustGroup);
		if (dungeonListByGroupId == null || dungeonListByGroupId.Count == 0)
		{
			return num;
		}
		foreach (int item in dungeonListByGroupId)
		{
			num += GetDungeonEntrustStarNum(item);
		}
		return num;
	}

	public int GetMainStoryEntrustTotalStarNum(int groupId)
	{
		return GetMainStoryCurrentStarByGroup(groupId);
	}

	private bool CheckEntrustRewardReceived(int id)
	{
		if (StoreManager.GetStore<EntrustTaskNewStore>().EntrustReward.TryGetValue(id, out var value))
		{
			return value.RewardTime > 0;
		}
		return false;
	}

	private void GetCanReceiveRewardIdList(int type, int groupId, int totalStar, List<int> result)
	{
		if (result == null)
		{
			return;
		}
		result.Clear();
		foreach (TDDungeonEntrustReward item in TDDungeonEntrustRewardTable.GetInfoByTypeAndGroup(type, groupId))
		{
			if (item.starNum <= totalStar && !CheckEntrustRewardReceived(item.id))
			{
				result.Add(item.id);
			}
		}
	}

	public void GetMainStoryEntrustCanReceiveRewardIdList(int groupId, List<int> result)
	{
		if (result != null)
		{
			result.Clear();
			int mainStoryEntrustTotalStarNum = GetMainStoryEntrustTotalStarNum(groupId);
			GetCanReceiveRewardIdList(1, groupId, mainStoryEntrustTotalStarNum, result);
		}
	}

	public void GetIntroductoryTrainingCanReceiveRewardIdList(int groupId, List<int> result)
	{
		if (result != null)
		{
			result.Clear();
			int introductoryTrainingPassLevelByGroup = StoreManager.GetStore<EntrustTaskNewStore>().GetIntroductoryTrainingPassLevelByGroup(groupId);
			GetCanReceiveRewardIdList(3, groupId, introductoryTrainingPassLevelByGroup, result);
		}
	}

	public List<uint> GetMainEntrustStarCompleteList(int dungeonId)
	{
		InstanceInfo dungeonInstanceInfo = AzurWorld.DungeonMgr.GetDungeonInstanceInfo(dungeonId);
		if (dungeonInstanceInfo == null)
		{
			return null;
		}
		List<uint> list = new List<uint>(3);
		uint num = dungeonInstanceInfo.insStar;
		if ((float)num > math.pow(2f, 3f) - 1f)
		{
			return null;
		}
		for (int i = 0; i < 3; i++)
		{
			list.Add(num % 2);
			num /= 2;
		}
		return list;
	}

	public int GetMultiCampaignStarInfo(int dungeonId)
	{
		return store?.GetMultiCampaignStarInfo(dungeonId) ?? 0;
	}

	public int PharseStarCount(int starInfo)
	{
		int num = 0;
		while (starInfo > 0)
		{
			num += starInfo & 1;
			starInfo >>= 1;
		}
		return num;
	}

	private void _InitAllEntranceRedDot()
	{
		if (AzurWorld.RedDotMgr == null || m_hasInitRedDot)
		{
			return;
		}
		m_hasInitRedDot = true;
		RedDotNode parent = AzurWorld.RedDotMgr.RegistRedDot("DungeonEntrustEntrance", _CheckEntranceRootRedDot);
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.Check(173))
		{
			m_systemIdToRedName = new Dictionary<int, string> { [173] = "DungeonEntrustEntrance" };
		}
		foreach (KeyValuePair<int, TDDungeonEntrustToggle> item in TDBaseTable<TDDungeonEntrustToggleTable, TDDungeonEntrustToggle, int>.GetInstance())
		{
			string tabRedDotName = GetTabRedDotName(item.Key);
			RedDotNode parent2 = AzurWorld.RedDotMgr.RegistRedDot(tabRedDotName, parent, _CheckEntranceTabRedDot);
			int count = item.Value.dungeonEntrustType.Count;
			for (int i = 0; i < count; i++)
			{
				string entranceRedDotName = GetEntranceRedDotName(item.Value.dungeonEntrustType.get_Item(i));
				AzurWorld.RedDotMgr.RegistRedDot(entranceRedDotName, parent2, _CheckEntranceRedDot);
			}
		}
		RedDotNode parent3 = AzurWorld.RedDotMgr.RegistRedDot("MainStoryChapterUnlock");
		RedDotNode parent4 = AzurWorld.RedDotMgr.RegistRedDot("MainStoryEntrustChapterUnlockRedName", parent3, _CheckMainStoryEntrustChapterUnlockRedDot);
		string entranceRedDotName2 = GetEntranceRedDotName(9);
		RedDotNode redDot = AzurWorld.RedDotMgr.GetRedDot(entranceRedDotName2);
		AzurWorld.RedDotMgr.RegistRedDot("DungeonEntrustAbbys", redDot, _CheckAbbysRedDot);
		string entranceRedDotName3 = GetEntranceRedDotName(1);
		if (!string.IsNullOrEmpty(entranceRedDotName3))
		{
			RedDotNode redDot2 = AzurWorld.RedDotMgr.GetRedDot(entranceRedDotName3);
			if (redDot2 != null)
			{
				bool flag = TDDungeonEntrustTypeTable.CheckShowStarReward(1);
				List<int> list = TDDungeonEntrustRewardTable.TryGetMainStoryGroupIdList();
				if (list != null)
				{
					foreach (int item2 in list)
					{
						string mainStoryEntranceTabRedName = GetMainStoryEntranceTabRedName(item2);
						RedDotNode parent5 = AzurWorld.RedDotMgr.RegistRedDot(mainStoryEntranceTabRedName, redDot2);
						if (flag)
						{
							string mainStoryEntranceRedName = GetMainStoryEntranceRedName(item2);
							AzurWorld.RedDotMgr.RegistRedDot(mainStoryEntranceRedName, parent5, _CheckMainStoryGroupRedDot);
						}
					}
				}
				int dungeonGroupNum = TDDungeonEntrustTable.GetDungeonGroupNum();
				for (int j = 0; j < dungeonGroupNum; j++)
				{
					string mainStoryChapterUnlockRedName = GetMainStoryChapterUnlockRedName(j + 1);
					AzurWorld.RedDotMgr.RegistRedDot(mainStoryChapterUnlockRedName, parent4, _CheckMainStoryChapterUnlockRedDot);
				}
			}
		}
		if (TDDungeonEntrustTypeTable.CheckShowStarReward(3))
		{
			RedDotNode redDot3 = AzurWorld.RedDotMgr.GetRedDot(GetEntranceRedDotName(3));
			if (redDot3 != null)
			{
				foreach (KeyValuePair<int, TDTrainTaskGroup> item3 in TDBaseTable<TDTrainTaskGroupTable, TDTrainTaskGroup, int>.GetInstance())
				{
					TDTrainTaskGroup value = item3.Value;
					if (value != null)
					{
						int systemId = ((value.groupId == 3) ? 1010 : 0);
						RedDotNode parent6 = AzurWorld.RedDotMgr.RegistRedDot(GetIntroductoryTrainingGroupTabRedName(value.groupId), redDot3, null, isRefresh: false, systemId);
						AzurWorld.RedDotMgr.RegistRedDot(GetIntroductoryTrainingGroupRedName(value.groupId), parent6, _CheckIntroductoryTrainingRewardRedDot);
					}
				}
			}
		}
		RedDotNode redDot4 = AzurWorld.RedDotMgr.GetRedDot(GetEntranceRedDotName(13));
		AzurWorld.RedDotMgr.RegistRedDot("KiboDuelAreaLevelReward_Entrust", redDot4, AzurWorld.KiboArenaSystemMgr.CheckRedDotAreaLevelReward);
		string entranceRedDotName4 = GetEntranceRedDotName(10);
		RedDotNode redDot5 = AzurWorld.RedDotMgr.GetRedDot(entranceRedDotName4);
		AzurWorld.RedDotMgr.RegistRedDot("DungeonEntrustCrisisCrusade", redDot5, _CheckTowerSurpriseDungeon);
		AzurWorld.RedDotMgr.MarkDirty("DungeonEntrustCrisisCrusade");
	}

	private void _UnregisterAllEntranceRedDot()
	{
		List<int> list = TDDungeonEntrustRewardTable.TryGetMainStoryGroupIdList();
		if (list != null)
		{
			foreach (int item in list)
			{
				string mainStoryEntranceTabRedName = GetMainStoryEntranceTabRedName(item);
				AzurWorld.RedDotMgr.UnRegistRedDot(mainStoryEntranceTabRedName);
				string mainStoryEntranceRedName = GetMainStoryEntranceRedName(item);
				AzurWorld.RedDotMgr.UnRegistRedDot(mainStoryEntranceRedName);
			}
		}
		foreach (KeyValuePair<int, TDDungeonEntrustToggle> item2 in TDBaseTable<TDDungeonEntrustToggleTable, TDDungeonEntrustToggle, int>.GetInstance())
		{
			int count = item2.Value.dungeonEntrustType.Count;
			for (int i = 0; i < count; i++)
			{
				AzurWorld.RedDotMgr.UnRegistRedDot(GetEntranceRedDotName(item2.Value.dungeonEntrustType.get_Item(i)));
			}
			AzurWorld.RedDotMgr.UnRegistRedDot(GetTabRedDotName(item2.Key));
		}
		AzurWorld.RedDotMgr.UnRegistRedDot("DungeonEntrustEntrance");
		AzurWorld.RedDotMgr.UnRegistRedDot("KiboDuelAreaLevelReward_Entrust");
	}

	public string GetTabRedDotName(int tabId)
	{
		if (m_entranceTabIdToRedName == null)
		{
			m_entranceTabIdToRedName = new Dictionary<int, string>();
		}
		if (m_tadRedNameToTabId == null)
		{
			m_tadRedNameToTabId = new Dictionary<string, int>();
		}
		if (!m_entranceTabIdToRedName.TryGetValue(tabId, out var value))
		{
			value = string.Format("{0}_Tab_{1}", "DungeonEntrustEntrance", tabId);
			m_tadRedNameToTabId.set_Item(value, tabId);
			m_entranceTabIdToRedName.set_Item(tabId, value);
		}
		return value;
	}

	public string GetEntranceRedDotName(int typeId)
	{
		if (m_entranceIdToRedName == null)
		{
			m_entranceIdToRedName = new Dictionary<int, string>();
		}
		if (m_entranceRedNameToId == null)
		{
			m_entranceRedNameToId = new Dictionary<string, int>();
		}
		if (!m_entranceIdToRedName.TryGetValue(typeId, out var value))
		{
			value = string.Format("{0}_Entrance_{1}", "DungeonEntrustEntrance", typeId);
			m_entranceRedNameToId.set_Item(value, typeId);
			m_entranceIdToRedName.set_Item(typeId, value);
		}
		return value;
	}

	public string GetMainStoryChapterUnlockRedName(int groupId)
	{
		if (m_mainStoryGroupToUnLockRedName == null)
		{
			m_mainStoryGroupToUnLockRedName = new Dictionary<int, string>();
		}
		if (m_mainStoryGroupUnLockRedNameToId == null)
		{
			m_mainStoryGroupUnLockRedNameToId = new Dictionary<string, int>();
		}
		if (!m_mainStoryGroupToUnLockRedName.TryGetValue(groupId, out var value))
		{
			value = string.Format("{0}_Chapter{1}", "MainStoryChapterUnlock", groupId);
			m_mainStoryGroupUnLockRedNameToId.set_Item(value, groupId);
			m_mainStoryGroupToUnLockRedName.set_Item(groupId, value);
		}
		return value;
	}

	public string GetMainStoryEntranceRedName(int groupId)
	{
		if (m_mainStoryGroupToRedName == null)
		{
			m_mainStoryGroupToRedName = new Dictionary<int, string>();
		}
		if (m_mainStoryGroupRedNameToId == null)
		{
			m_mainStoryGroupRedNameToId = new Dictionary<string, int>();
		}
		if (!m_mainStoryGroupToRedName.TryGetValue(groupId, out var value))
		{
			value = string.Format("{0}_MainStoryGroup_{1}", "DungeonEntrustEntrance", groupId);
			m_mainStoryGroupRedNameToId.TryAdd(value, groupId);
			m_mainStoryGroupToRedName.TryAdd(groupId, value);
		}
		return value;
	}

	public string GetMainStoryEntranceTabRedName(int groupId)
	{
		if (m_mainStoryGroupTabToRedName == null)
		{
			m_mainStoryGroupTabToRedName = new Dictionary<int, string>();
		}
		if (m_mainStoryGroupTabRedNameToId == null)
		{
			m_mainStoryGroupTabRedNameToId = new Dictionary<string, int>();
		}
		if (!m_mainStoryGroupTabToRedName.TryGetValue(groupId, out var value))
		{
			value = string.Format("{0}_MainStoryGroupTab_{1}", "DungeonEntrustEntrance", groupId);
			m_mainStoryGroupTabRedNameToId.TryAdd(value, groupId);
			m_mainStoryGroupTabToRedName.TryAdd(groupId, value);
		}
		return value;
	}

	public string GetIntroductoryTrainingGroupRedName(int group)
	{
		if (m_introductoryTrainingGroupToRedName == null)
		{
			m_introductoryTrainingGroupToRedName = new Dictionary<int, string>();
		}
		if (m_IntroductoryTrainingRedNameToGroup == null)
		{
			m_IntroductoryTrainingRedNameToGroup = new Dictionary<string, int>();
		}
		if (!m_introductoryTrainingGroupToRedName.TryGetValue(group, out var value))
		{
			value = string.Format("{0}_IntroductoryTrainingGroup_{1}", "DungeonEntrustEntrance", group);
			m_introductoryTrainingGroupToRedName.Add(group, value);
			m_IntroductoryTrainingRedNameToGroup.Add(value, group);
		}
		return value;
	}

	public string GetIntroductoryTrainingGroupTabRedName(int group)
	{
		if (m_introductoryTrainingGroupTabToRedName == null)
		{
			m_introductoryTrainingGroupTabToRedName = new Dictionary<int, string>();
		}
		if (m_IntroductoryTrainingRedNameToGroupTab == null)
		{
			m_IntroductoryTrainingRedNameToGroupTab = new Dictionary<string, int>();
		}
		if (!m_introductoryTrainingGroupTabToRedName.TryGetValue(group, out var value))
		{
			value = string.Format("{0}_IntroductoryTrainingGroupTab_{1}", "DungeonEntrustEntrance", group);
			m_introductoryTrainingGroupTabToRedName.Add(group, value);
			m_IntroductoryTrainingRedNameToGroupTab.Add(value, group);
		}
		return value;
	}

	private bool _CheckEntranceRootRedDot(RedDotNode node)
	{
		return AzurWorld.IntegrateMgr.SystemUnlockModule.Check(173);
	}

	private bool _CheckEntranceTabRedDot(RedDotNode node)
	{
		if (!m_tadRedNameToTabId.TryGetValue(node.name, out var value))
		{
			return false;
		}
		TDDungeonEntrustToggle data = TDBaseTable<TDDungeonEntrustToggleTable, TDDungeonEntrustToggle, int>.GetData(value);
		if (data == null)
		{
			return false;
		}
		bool result = true;
		int count = data.showCondition.Count;
		for (int i = 0; i < count; i++)
		{
			List<int> cond = data.showCondition.get_Item(i);
			if (!AzurWorld.ConditionMgr.CheckCond(cond))
			{
				_OnTabConditionLock(cond, value);
				result = false;
			}
		}
		return result;
	}

	private void _OnTabConditionLock(List<int> cond, int tabId)
	{
		int num = AzurWorld.ConditionMgr.CreateCond(cond, _OnCondChange);
		if (m_tabIdToCondList == null)
		{
			m_tabIdToCondList = new Dictionary<int, List<int>>();
		}
		if (!m_tabIdToCondList.TryGetValue(tabId, out var value))
		{
			value = new List<int>();
			m_tabIdToCondList.set_Item(tabId, value);
		}
		value.Add(num);
		if (m_condIdToTabId == null)
		{
			m_condIdToTabId = new Dictionary<int, int>();
		}
		m_condIdToTabId.set_Item(num, tabId);
	}

	private bool _CheckEntranceRedDot(RedDotNode node)
	{
		if (!m_entranceRedNameToId.TryGetValue(node.name, out var value))
		{
			return false;
		}
		TDDungeonEntrustType data = TDBaseTable<TDDungeonEntrustTypeTable, TDDungeonEntrustType, int>.GetData(value);
		if (data == null)
		{
			return false;
		}
		bool flag = AzurWorld.IntegrateMgr.SystemUnlockModule.Check(data.systemUnLockId);
		if (!flag)
		{
			if (m_systemIdToRedName == null)
			{
				m_systemIdToRedName = new Dictionary<int, string>();
			}
			m_systemIdToRedName.set_Item(data.systemUnLockId, GetEntranceRedDotName(data.id));
		}
		if (flag)
		{
			return node.childCount > 0;
		}
		return false;
	}

	private bool _CheckMainStoryGroupRedDot(RedDotNode node)
	{
		if (m_mainStoryGroupRedNameToId.TryGetValue(node.name, out var value))
		{
			List<int> list = new List<int>();
			AzurWorld.DungeonEntrustManager.GetMainStoryEntrustCanReceiveRewardIdList(value, list);
			if (list != null)
			{
				return list.Count > 0;
			}
			return false;
		}
		return false;
	}

	private bool _CheckAbbysRedDot(RedDotNode node)
	{
		return AzurWorld.RedDotMgr.GetRedDotState("Abbys");
	}

	private bool _CheckMainStoryEntrustChapterUnlockRedDot(RedDotNode node)
	{
		string entranceRedDotName = GetEntranceRedDotName(1);
		return !AzurWorld.RedDotMgr.GetRedDotState(entranceRedDotName);
	}

	private bool _CheckMainStoryChapterUnlockRedDot(RedDotNode node)
	{
		if (m_mainStoryGroupUnLockRedNameToId.TryGetValue(node.name, out var value))
		{
			if (_GetLocalMainStoryGroupUnlock(value) > 0)
			{
				return false;
			}
			List<int> dungeonListByGroupId = TDDungeonEntrustTable.GetDungeonListByGroupId(value);
			if (dungeonListByGroupId == null)
			{
				return false;
			}
			foreach (int item in dungeonListByGroupId)
			{
				if (GetDungeonEntrustStarNum(item) > 0)
				{
					SetLocalMainStoryGroupUnlock(value);
					return false;
				}
			}
			TDDungeonEntrustGroup data = TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>.GetData(value);
			if (data != null)
			{
				foreach (List<int> item2 in data.unlock)
				{
					if (!AzurWorld.ConditionMgr.CheckCond(item2))
					{
						return false;
					}
				}
				foreach (List<int> item3 in data.taskShow)
				{
					if (!AzurWorld.ConditionMgr.CheckCond(item3))
					{
						return false;
					}
				}
				return true;
			}
		}
		return false;
	}

	private bool _CheckIntroductoryTrainingRewardRedDot(RedDotNode node)
	{
		if (m_IntroductoryTrainingRedNameToGroup.TryGetValue(node.name, out var value))
		{
			List<int> list = ListPool2<int>.Get();
			GetIntroductoryTrainingCanReceiveRewardIdList(value, list);
			bool result = list != null && list.Count > 0;
			ListPool2<int>.Release(list);
			return result;
		}
		return false;
	}

	private bool _CheckTowerSurpriseDungeon(RedDotNode node)
	{
		foreach (int item in MultiTeamManager.GetLimiteEntrust())
		{
			int num = LuaShitManager.L_MultiDungeonStore.DoFunc<int, int>("getLevelIdByDungeonId", item);
			if (AzurWorld.RedDotMgr.HaveNew($"EntrustMultiTaskDifficulty_{num}"))
			{
				return true;
			}
		}
		return false;
	}

	private void _OnSystemUnlockInit(ESystemUnlockEvent id, VarList args)
	{
		if (!m_hasInitRedDot)
		{
			return;
		}
		Dictionary<string, int> entranceRedNameToId = m_entranceRedNameToId;
		if (entranceRedNameToId == null || entranceRedNameToId.Count <= 0)
		{
			return;
		}
		foreach (string key in m_entranceRedNameToId.Keys)
		{
			AzurWorld.RedDotMgr.MarkDirty(key);
		}
		AzurWorld.RedDotMgr.MarkDirty("DungeonEntrustEntrance");
	}

	private void _OnSystemUnlock(ESystemUnlockEvent id, VarList args)
	{
		if (args != null && args.count > 0)
		{
			int num = args.GetInt(0);
			if (num == 1734)
			{
				AzurWorld.RedDotMgr.MarkDirty("DungeonMaterialEntrance");
			}
			if (m_systemIdToRedName != null && m_systemIdToRedName.TryGetValue(num, out var value) && AzurWorld.IntegrateMgr.SystemUnlockModule.Check(num))
			{
				AzurWorld.RedDotMgr.MarkDirty(value);
				m_systemIdToRedName.Remove(num);
			}
		}
	}

	private void _OnCondChange(int condId)
	{
		if (AzurWorld.ConditionMgr.GetCond(condId).CheckCond() && m_condIdToTabId.Remove(condId, out var value) && m_tabIdToCondList.TryGetValue(value, out var value2) && value2.Contains(condId))
		{
			value2.Remove(condId);
			m_condIdToTabId.Remove(condId);
			AzurWorld.ConditionMgr.Free(condId);
			if (value2.Count <= 0)
			{
				m_tabIdToCondList.Remove(value);
				AzurWorld.RedDotMgr.MarkDirty(GetTabRedDotName(value));
			}
		}
	}

	private void _OnEntrustRewardRefresh(object pram = null)
	{
		_RefreshAllMainStoryGroupRedDot();
		_RefreshAllIntroductoryTrainingRedDot();
		AzurWorld.RedDotMgr.MarkDirty("MainStoryEntrustChapterUnlockRedName");
	}

	private void _OnIntroductoryTrainingRefresh(object pram = null)
	{
		_RefreshAllIntroductoryTrainingRedDot();
	}

	private void OnMultiLimitChanged(EMultiTeamEvents eventType, VarList args)
	{
		bool flag = args.GetBool(0);
		int num = LuaTableExtension.DoFunc<int, int>(t1: args.GetInt(1), tab: LuaShitManager.L_MultiDungeonStore, key: "getLevelIdByDungeonId");
		string k = $"EntrustMultiTaskDifficulty_{num}";
		if (flag)
		{
			AzurWorld.RedDotMgr.MarkNew(k);
		}
		else
		{
			AzurWorld.RedDotMgr.ClearNew(k);
		}
		string entranceRedDotName = GetEntranceRedDotName(10);
		AzurWorld.RedDotMgr.MarkDirty(entranceRedDotName);
		AzurWorld.RedDotMgr.MarkDirty(GetTabRedDotName(1));
		AzurWorld.RedDotMgr.MarkDirty("DungeonEntrustCrisisCrusade");
	}

	public void SetLocalMainStoryGroupUnlock(int groupId)
	{
		GameUtil.SetLocalValue(string.Format("{0}_chapter_{1}", "MainStoryChapterUnlock", groupId), 1);
	}

	private int _GetLocalMainStoryGroupUnlock(int groupId)
	{
		return GameUtil.GetLocalIntVal(string.Format("{0}_chapter_{1}", "MainStoryChapterUnlock", groupId));
	}

	public void JumpToMainEntrust(int dungeonEntrustGroupId, int dungeonEntrustId)
	{
		if (dungeonEntrustId > 0 || dungeonEntrustGroupId > 0)
		{
			PageMainEntrustParam pageMainEntrustParam = ClassManager.Get<PageMainEntrustParam>();
			pageMainEntrustParam.OnReset();
			pageMainEntrustParam.chekcGuid = true;
			pageMainEntrustParam.groupId = dungeonEntrustGroupId;
			pageMainEntrustParam.dungeonEntrustId = dungeonEntrustId;
			PageMainEntrust page = UIManager.GetPage<PageMainEntrust>("pageMainEntrust");
			if (page != null)
			{
				page.SetOptions(pageMainEntrustParam);
			}
			else
			{
				UIManager.Open<PageMainEntrust>(pageMainEntrustParam);
			}
		}
	}

	public void UpdateLoading(float ratio)
	{
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.LoadRatioUpdate, VarList.Get().AddFloat(ratio));
	}

	public EntrustTaskNewStore GetEntrustStore()
	{
		return StoreManager.GetStore<EntrustTaskNewStore>();
	}

	public void rsp_DungeonMultiCampaignInfoSync(object data)
	{
		store.rsp_DungeonMultiCampaignInfoSync(data);
		InitWeeklyBossData();
		Dispatch(EDungeonEntrustEvents.DungeonMultiCampagionUpdate);
	}

	public void TryTriggerDungeonWin(CampaignInfo info)
	{
		DoTryTrigger(info.dungeonId, info.status == CampaignStatusType.CstWin);
	}

	public void TryTriggerDungeonWin(MultiCampaignInfo info, bool isFirstWinTransition)
	{
		if (info != null && info.status == MultiCampaignStatus.McstWin && isFirstWinTransition)
		{
			TDDungeonEntrust dataByDungeonId = TDDungeonEntrustTable.GetDataByDungeonId((int)info.dungeonId);
			if (!(dataByDungeonId == null) && dataByDungeonId.dungeonId > 0)
			{
				DoTryTrigger(info.dungeonId, isWin: true);
			}
		}
	}

	public void DoTryTrigger(uint dungeonId, bool isWin)
	{
		if (isWin)
		{
			TDDungeonEntrust dataByDungeonId = TDDungeonEntrustTable.GetDataByDungeonId((int)dungeonId);
			if (dataByDungeonId != null && dataByDungeonId.dungeonId > 0)
			{
				Dispatch(EDungeonEntrustEvents.DungeonFirstWin, VarList.Get().AddUint(dungeonId));
			}
		}
	}

	private string GetTriggerSaveKey(uint dungeonId)
	{
		return "TriggerDungeonWin" + AzurWorld.playerMgr.myPlayerId + "_" + dungeonId;
	}

	public List<uint> GetMultiCampaignStarList(int dungeonId)
	{
		int num = AzurWorld.DungeonEntrustManager.GetMultiCampaignStarInfo(dungeonId);
		if ((float)num > math.pow(2f, 3f) - 1f)
		{
			return null;
		}
		List<uint> list = new List<uint>(3);
		for (int i = 0; i < 3; i++)
		{
			list.Add((uint)(num % 2));
			num /= 2;
		}
		return list;
	}

	private void _TryInitDungeonMaterial()
	{
		if (m_dungeonMaterials != null)
		{
			return;
		}
		RedDotNode parent = AzurWorld.RedDotMgr.RegistRedDot("DungeonMaterialEntrance", _CheckDungeonMaterialEntranceRedDot);
		m_dungeonMaterials = new Dictionary<int, Dictionary<int, List<int>>>();
		m_dungeonMaterialIdToTagDict = new Dictionary<int, int>();
		foreach (KeyValuePair<int, TDDungeonMaterial> item in TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance())
		{
			TDDungeonMaterialType data = TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetData(item.Value.type);
			if (data == null)
			{
				continue;
			}
			TDDungeonMaterialTag data2 = TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetData(data.tagId);
			if (!(data2 == null))
			{
				int id = item.Value.id;
				if (!m_dungeonMaterialIdToTagDict.TryGetValue(id, out var _))
				{
					m_dungeonMaterialIdToTagDict.Add(id, data.tagId);
				}
				if (!m_dungeonMaterials.TryGetValue(data2.id, out var value2))
				{
					value2 = new Dictionary<int, List<int>>();
					m_dungeonMaterials.Add(data2.id, value2);
					_CheckDungeonMaterialCondition(data2.id, EDungeonMaterialConditionType.TagShow);
					_CheckDungeonMaterialCondition(data2.id, EDungeonMaterialConditionType.TagUnlock);
					AzurWorld.RedDotMgr.RegistRedDot(GetDungeonMaterialTagRedDotKey(data2.id), parent, _CheckDungeonMaterialTagRedDot);
				}
				RedDotNode redDot = AzurWorld.RedDotMgr.GetRedDot(GetDungeonMaterialTagRedDotKey(data2.id));
				if (!value2.TryGetValue(data.id, out var value3))
				{
					value3 = new List<int>();
					value2.Add(data.id, value3);
					_CheckDungeonMaterialCondition(data.id, EDungeonMaterialConditionType.TypeShow);
					_CheckDungeonMaterialCondition(data.id, EDungeonMaterialConditionType.TypeUnlock);
					AzurWorld.RedDotMgr.RegistRedDot(GetDungeonMaterialTypeRedDotKey(data.id), redDot, _CheckDungeonMaterialTypeRedDot);
				}
				value3.Add(item.Key);
				_CheckDungeonMaterialCondition(item.Key, EDungeonMaterialConditionType.DiffShow);
				_CheckDungeonMaterialCondition(item.Key, EDungeonMaterialConditionType.DiffUnlock);
				RedDotNode redDot2 = AzurWorld.RedDotMgr.GetRedDot(GetDungeonMaterialTypeRedDotKey(data.id));
				AzurWorld.RedDotMgr.RegistRedDot(GetDungeonMaterialRedDotKey(item.Key), redDot2, _CheckDungeonMaterialRedDot);
			}
		}
	}

	private void _ReleaseDungeonMaterial()
	{
		_UnregisterDungeonMaterialRedDot();
		_ReleaseCondition();
		m_dungeonMaterials = null;
		m_dungeonMaterialIdToTagDict = null;
		m_matTypeKey = null;
		m_matTypeDefaultSelect = null;
		m_checkedDungeonMaterialType = null;
		m_checkedDungeonMaterial = null;
		m_dungeonMaterialTypeCheckedKey = null;
		m_dungeonMaterialCheckedKey = null;
	}

	public Dictionary<int, List<int>> GetDungeonMaterialTypeInfo(int tagId)
	{
		_TryInitDungeonMaterial();
		return m_dungeonMaterials.GetValueOrDefault(tagId);
	}

	public int GetDungeonMaterialTagByDungeonMaterialId(int dungeonMaterialId)
	{
		_TryInitDungeonMaterial();
		return m_dungeonMaterialIdToTagDict.GetValueOrDefault(dungeonMaterialId);
	}

	public List<int> GetDungeonMaterialList(int tagId, int typeId)
	{
		_TryInitDungeonMaterial();
		return GetDungeonMaterialTypeInfo(tagId)?.GetValueOrDefault(typeId);
	}

	public DungeonMaterialInfo GetDungeonMaterialInfo(int dungeonMaterialId)
	{
		return store.GetServerMaterialInfo(dungeonMaterialId);
	}

	public int GetDungeonMaterialStarNum(int dungeonMaterialId)
	{
		return store.GetDungeonMaterialStarNum(dungeonMaterialId);
	}

	public bool IsDungeonMaterialFirstRewardFree(int dungeonMaterialId)
	{
		TDDungeonMaterial data = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(dungeonMaterialId);
		if (data == null)
		{
			return false;
		}
		return IsDungeonFirstRewardFree(data.dungeonId);
	}

	public bool IsDungeonMaterialFirstRewardFree(int dungeonMaterialId, StaminaBoxSystemType staminaBoxSystemType)
	{
		TDDungeonMaterial data = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(dungeonMaterialId);
		if (data == null)
		{
			return false;
		}
		return IsDungeonFirstRewardFree(data.dungeonId, staminaBoxSystemType);
	}

	public bool IsDungeonFirstRewardFree(int dungeonId)
	{
		return IsDungeonFirstRewardFree(dungeonId, StaminaBoxSystemType.SbstCampaign);
	}

	public bool IsDungeonFirstRewardFree(int dungeonId, StaminaBoxSystemType staminaBoxSystemType)
	{
		int idToType = TDStaminaChestDropTable.GetIdToType((int)staminaBoxSystemType, dungeonId);
		if (idToType == 0)
		{
			return false;
		}
		TDStaminaChestDrop data = TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetData(idToType);
		if (data == null || (data.firstclear != 1 && data.firstclear != 2))
		{
			return false;
		}
		InstanceInfo dungeonInstanceInfo = AzurWorld.DungeonMgr.GetDungeonInstanceInfo(dungeonId);
		if (dungeonInstanceInfo != null)
		{
			return !dungeonInstanceInfo.firstReward;
		}
		return true;
	}

	public List<uint> DungeonStarCompleteList(int dungeonId)
	{
		DungeonMaterialInfo serverMaterialInfo = store.GetServerMaterialInfo(dungeonId);
		if (serverMaterialInfo == null)
		{
			return null;
		}
		List<uint> list = new List<uint>(3);
		uint num = serverMaterialInfo.materialStar;
		if ((float)num > math.pow(2f, 3f) - 1f)
		{
			return null;
		}
		for (int i = 0; i < 3; i++)
		{
			list.Add(num % 2);
			num /= 2;
		}
		return list;
	}

	public bool CheckTaskSucess(int dungeonId, int index)
	{
		int multiCampaignStarInfo = AzurWorld.DungeonEntrustManager.GetMultiCampaignStarInfo(dungeonId);
		int num = 1 << index;
		return (multiCampaignStarInfo & num) != 0;
	}

	public int GetDungeonMaterialPassTimes(int dungeonMaterialId)
	{
		return (int)(store.GetServerMaterialInfo(dungeonMaterialId)?.successCount ?? 0);
	}

	public int GetMatTypeDefaultSelect(int dungeonMaterialTypeId)
	{
		_TryInitDungeonMaterial();
		if (m_matTypeDefaultSelect == null)
		{
			m_matTypeDefaultSelect = new Dictionary<int, int>();
		}
		if (!m_matTypeDefaultSelect.TryGetValue(dungeonMaterialTypeId, out var value))
		{
			value = PlayerPrefsUtility.GetInt(_GetDungeonMaterialTypeDefaultSelectKey(dungeonMaterialTypeId));
		}
		if (!_IsValidMatTypeDefaultSelect(dungeonMaterialTypeId, value))
		{
			value = _GetMaxUnlockDungeonMaterialId(dungeonMaterialTypeId);
			PlayerPrefsUtility.SetInt(_GetDungeonMaterialTypeDefaultSelectKey(dungeonMaterialTypeId), value);
		}
		m_matTypeDefaultSelect.set_Item(dungeonMaterialTypeId, value);
		return value;
	}

	public void SetMatTypeDefaultSelect(int dungeonMaterialTypeId, int dungeonMaterialId, bool write = true)
	{
		if (_IsValidMatTypeDefaultSelect(dungeonMaterialTypeId, dungeonMaterialId))
		{
			if (m_matTypeDefaultSelect == null)
			{
				m_matTypeDefaultSelect = new Dictionary<int, int>();
			}
			m_matTypeDefaultSelect.set_Item(dungeonMaterialTypeId, dungeonMaterialId);
			if (write)
			{
				PlayerPrefsUtility.SetInt(_GetDungeonMaterialTypeDefaultSelectKey(dungeonMaterialTypeId), dungeonMaterialId);
			}
		}
	}

	private bool _IsValidMatTypeDefaultSelect(int dungeonMaterialTypeId, int dungeonMaterialId)
	{
		if (dungeonMaterialId <= 0)
		{
			return false;
		}
		TDDungeonMaterial data = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(dungeonMaterialId);
		if (data != null && data.type == dungeonMaterialTypeId)
		{
			return IsDungeonMaterialDiffUnlock(dungeonMaterialId);
		}
		return false;
	}

	private int _GetMaxUnlockDungeonMaterialId(int dungeonMaterialTypeId)
	{
		TDDungeonMaterialType data = TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetData(dungeonMaterialTypeId);
		if (data == null)
		{
			return 0;
		}
		List<int> dungeonMaterialList = GetDungeonMaterialList(data.tagId, dungeonMaterialTypeId);
		if (dungeonMaterialList == null || dungeonMaterialList.Count <= 0)
		{
			return 0;
		}
		int num = int.MinValue;
		int result = 0;
		foreach (int item in dungeonMaterialList)
		{
			TDDungeonMaterial data2 = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(item);
			if (!(data2 == null) && data2.diff > num && IsDungeonMaterialDiffUnlock(item))
			{
				num = data2.diff;
				result = item;
			}
		}
		return result;
	}

	private string _GetDungeonMaterialTypeDefaultSelectKey(int dungeonMaterialTypeId)
	{
		if (m_matTypeKey == null)
		{
			m_matTypeKey = new Dictionary<int, string>();
		}
		if (!m_matTypeKey.TryGetValue(dungeonMaterialTypeId, out var value))
		{
			value = StringTool.Format("DungeonMaterialDefaultSelect{0}{1}", (long)(AzurWorld.playerMgr?.myPlayerId ?? 0), dungeonMaterialTypeId);
			m_matTypeKey.Add(dungeonMaterialTypeId, value);
		}
		return value;
	}

	public bool IsDungeonMaterialCondComplete(int id, EDungeonMaterialConditionType conditionType)
	{
		return !_GetMatIdToCondId(conditionType).ContainsKey(id);
	}

	public bool IsDungeonMaterialTagUnlock(int dungeonMaterialId)
	{
		if (AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(dungeonMaterialId, EDungeonMaterialConditionType.TagShow))
		{
			return AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(dungeonMaterialId, EDungeonMaterialConditionType.TagUnlock);
		}
		return false;
	}

	public bool IsDungeonMaterialTypeUnlock(int dungeonMaterialId)
	{
		if (AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(dungeonMaterialId, EDungeonMaterialConditionType.TypeShow))
		{
			return AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(dungeonMaterialId, EDungeonMaterialConditionType.TypeUnlock);
		}
		return false;
	}

	public bool IsDungeonMaterialDiffUnlock(int dungeonMaterialId)
	{
		if (AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(dungeonMaterialId, EDungeonMaterialConditionType.DiffShow))
		{
			return AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(dungeonMaterialId, EDungeonMaterialConditionType.DiffUnlock);
		}
		return false;
	}

	public void ShowDungeonMaterialConditionMsg(int id, EDungeonMaterialConditionType conditionType)
	{
		Dictionary<int, int> dictionary = _GetMatIdToCondId(conditionType);
		if (dictionary != null && dictionary.Count > 0 && dictionary.TryGetValue(id, out var value))
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", AzurWorld.ConditionMgr.GetCond(value)?.ShowMsg());
		}
	}

	private bool _CheckDungeonMaterialCondition(int id, EDungeonMaterialConditionType conditionType)
	{
		List<List<int>> list = conditionType switch
		{
			EDungeonMaterialConditionType.TagShow => TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetData(id).showCondition, 
			EDungeonMaterialConditionType.TagUnlock => TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetData(id).unlock, 
			EDungeonMaterialConditionType.TypeShow => TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetData(id).showCondition, 
			EDungeonMaterialConditionType.TypeUnlock => TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetData(id).unlock, 
			EDungeonMaterialConditionType.DiffShow => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(id).showCondition, 
			EDungeonMaterialConditionType.DiffUnlock => TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(id).unlock, 
		};
		if (list != null && list.Count > 0)
		{
			return _CheckCondition(id, list, conditionType);
		}
		return false;
	}

	private bool _CheckCondition(int id, List<List<int>> condition, EDungeonMaterialConditionType conditionType)
	{
		for (int i = 0; i < condition.Count; i++)
		{
			if (!AzurWorld.ConditionMgr.CheckCond(condition.get_Item(i)))
			{
				_OnDungeonMaterialLocked(id, condition.get_Item(i), conditionType);
				return false;
			}
		}
		return true;
	}

	private void _OnDungeonMaterialLocked(int id, List<int> condition, EDungeonMaterialConditionType conditionType)
	{
		int num = AzurWorld.ConditionMgr.CreateCond(condition, (int condId) =>
		{
			_OnDungeonMaterialCondChange(condId, conditionType);
		});
		_GetMatIdToCondId(conditionType).Add(id, num);
		_GetCondIdToMatId(conditionType).Add(num, id);
	}

	private Dictionary<int, int> _GetMatIdToCondId(EDungeonMaterialConditionType conditionType)
	{
		return conditionType switch
		{
			EDungeonMaterialConditionType.TagShow => m_hiddenDungeonMaterialTagIds ?? (m_hiddenDungeonMaterialTagIds = new Dictionary<int, int>()), 
			EDungeonMaterialConditionType.TagUnlock => m_lockedDungeonMaterialTagIds ?? (m_lockedDungeonMaterialTagIds = new Dictionary<int, int>()), 
			EDungeonMaterialConditionType.TypeShow => m_hiddenDungeonMaterialTypeIds ?? (m_hiddenDungeonMaterialTypeIds = new Dictionary<int, int>()), 
			EDungeonMaterialConditionType.TypeUnlock => m_lockedDungeonMaterialTypeIds ?? (m_lockedDungeonMaterialTypeIds = new Dictionary<int, int>()), 
			EDungeonMaterialConditionType.DiffShow => m_hiddenDungeonMaterialIds ?? (m_hiddenDungeonMaterialIds = new Dictionary<int, int>()), 
			EDungeonMaterialConditionType.DiffUnlock => m_lockedDungeonMaterialIds ?? (m_lockedDungeonMaterialIds = new Dictionary<int, int>()), 
		};
	}

	private Dictionary<int, int> _GetCondIdToMatId(EDungeonMaterialConditionType conditionType)
	{
		return conditionType switch
		{
			EDungeonMaterialConditionType.TagShow => m_showCondToDungeonMatTagId ?? (m_showCondToDungeonMatTagId = new Dictionary<int, int>()), 
			EDungeonMaterialConditionType.TagUnlock => m_unlockCondIdToDungeonMatTagId ?? (m_unlockCondIdToDungeonMatTagId = new Dictionary<int, int>()), 
			EDungeonMaterialConditionType.TypeShow => m_showCondToDungeonMatTypeId ?? (m_showCondToDungeonMatTypeId = new Dictionary<int, int>()), 
			EDungeonMaterialConditionType.TypeUnlock => m_unlockCondIdToDungeonMatTypeId ?? (m_unlockCondIdToDungeonMatTypeId = new Dictionary<int, int>()), 
			EDungeonMaterialConditionType.DiffShow => m_showCondToDungeonMatId ?? (m_showCondToDungeonMatId = new Dictionary<int, int>()), 
			EDungeonMaterialConditionType.DiffUnlock => m_unlockCondIdToDungeonMatlId ?? (m_unlockCondIdToDungeonMatlId = new Dictionary<int, int>()), 
		};
	}

	private void _ReleaseCondition()
	{
		Dictionary<int, int> showCondToDungeonMatTagId = m_showCondToDungeonMatTagId;
		if (showCondToDungeonMatTagId != null && showCondToDungeonMatTagId.Count > 0)
		{
			foreach (int key in m_showCondToDungeonMatTagId.Keys)
			{
				AzurWorld.ConditionMgr.Free(key);
			}
		}
		showCondToDungeonMatTagId = m_unlockCondIdToDungeonMatTagId;
		if (showCondToDungeonMatTagId != null && showCondToDungeonMatTagId.Count > 0)
		{
			foreach (int key2 in m_unlockCondIdToDungeonMatTagId.Keys)
			{
				AzurWorld.ConditionMgr.Free(key2);
			}
		}
		showCondToDungeonMatTagId = m_showCondToDungeonMatTypeId;
		if (showCondToDungeonMatTagId != null && showCondToDungeonMatTagId.Count > 0)
		{
			foreach (int key3 in m_showCondToDungeonMatTypeId.Keys)
			{
				AzurWorld.ConditionMgr.Free(key3);
			}
		}
		showCondToDungeonMatTagId = m_unlockCondIdToDungeonMatTypeId;
		if (showCondToDungeonMatTagId != null && showCondToDungeonMatTagId.Count > 0)
		{
			foreach (int key4 in m_unlockCondIdToDungeonMatTypeId.Keys)
			{
				AzurWorld.ConditionMgr.Free(key4);
			}
		}
		showCondToDungeonMatTagId = m_showCondToDungeonMatId;
		if (showCondToDungeonMatTagId != null && showCondToDungeonMatTagId.Count > 0)
		{
			foreach (int key5 in m_showCondToDungeonMatId.Keys)
			{
				AzurWorld.ConditionMgr.Free(key5);
			}
		}
		showCondToDungeonMatTagId = m_unlockCondIdToDungeonMatlId;
		if (showCondToDungeonMatTagId != null && showCondToDungeonMatTagId.Count > 0)
		{
			foreach (int key6 in m_unlockCondIdToDungeonMatlId.Keys)
			{
				AzurWorld.ConditionMgr.Free(key6);
			}
		}
		m_hiddenDungeonMaterialTagIds = null;
		m_hiddenDungeonMaterialTypeIds = null;
		m_hiddenDungeonMaterialIds = null;
		m_lockedDungeonMaterialTagIds = null;
		m_lockedDungeonMaterialTypeIds = null;
		m_lockedDungeonMaterialIds = null;
		m_showCondToDungeonMatTagId = null;
		m_showCondToDungeonMatTypeId = null;
		m_showCondToDungeonMatId = null;
		m_unlockCondIdToDungeonMatTagId = null;
		m_unlockCondIdToDungeonMatTypeId = null;
		m_unlockCondIdToDungeonMatlId = null;
	}

	private void _UnregisterDungeonMaterialRedDot()
	{
		foreach (string value in m_dungeonMatTagRedDotKey.Values)
		{
			AzurWorld.RedDotMgr.UnRegistRedDot(value);
		}
		m_dungeonMatTagRedDotKey = null;
		m_redDotNameToDungeonMatTagId = null;
		foreach (string value2 in m_dungeonMatTypeRedDotKey.Values)
		{
			AzurWorld.RedDotMgr.UnRegistRedDot(value2);
		}
		m_dungeonMatTypeRedDotKey = null;
		m_redDotNameToDungeonMatTypeId = null;
		foreach (string value3 in m_dungeonMaterialRedDotKey.Values)
		{
			AzurWorld.RedDotMgr.UnRegistRedDot(value3);
		}
		m_dungeonMaterialRedDotKey = null;
		m_redDotNameToDungeonMatId = null;
		AzurWorld.RedDotMgr.UnRegistRedDot("DungeonMaterialEntrance");
	}

	private bool _CheckDungeonMaterialEntranceRedDot(RedDotNode redDotNode)
	{
		return AzurWorld.IntegrateMgr.SystemUnlockModule.Check(1734);
	}

	public string GetDungeonMaterialTagRedDotKey(int tagId)
	{
		if (m_dungeonMatTagRedDotKey == null)
		{
			m_dungeonMatTagRedDotKey = new Dictionary<int, string>();
		}
		if (m_redDotNameToDungeonMatTagId == null)
		{
			m_redDotNameToDungeonMatTagId = new Dictionary<string, int>();
		}
		if (!m_dungeonMatTagRedDotKey.TryGetValue(tagId, out var value))
		{
			value = StringTool.Format("DungeonMaterialRedDot_{0}", tagId);
			m_dungeonMatTagRedDotKey.Add(tagId, value);
			m_redDotNameToDungeonMatTagId.Add(value, tagId);
		}
		return value;
	}

	private bool _CheckDungeonMaterialTagRedDot(RedDotNode redDotNode)
	{
		if (!m_redDotNameToDungeonMatTagId.TryGetValue(redDotNode.name, out var value))
		{
			return false;
		}
		if (IsDungeonMaterialCondComplete(value, EDungeonMaterialConditionType.TagShow))
		{
			return IsDungeonMaterialCondComplete(value, EDungeonMaterialConditionType.TagUnlock);
		}
		return false;
	}

	public void OnCheckDungeonMaterialType(int typeId)
	{
		if (IsDungeonMaterialCondComplete(typeId, EDungeonMaterialConditionType.TypeShow) && IsDungeonMaterialCondComplete(typeId, EDungeonMaterialConditionType.TypeUnlock) && !_HasCheckedDungeonMaterialType(typeId))
		{
			m_checkedDungeonMaterialType.set_Item(typeId, true);
			PlayerPrefsUtility.SetBool(_GetDungeonMaterialTypeCheckedKey(typeId), state: true);
			AzurWorld.RedDotMgr.MarkDirty(GetDungeonMaterialTypeRedDotKey(typeId));
			DispatchEvent(EDungeonEntrustEvents.DungeonMaterialCheck);
		}
	}

	public string GetDungeonMaterialTypeRedDotKey(int dungeonMaterialTypeId)
	{
		if (m_dungeonMatTypeRedDotKey == null)
		{
			m_dungeonMatTypeRedDotKey = new Dictionary<int, string>();
		}
		if (m_redDotNameToDungeonMatTypeId == null)
		{
			m_redDotNameToDungeonMatTypeId = new Dictionary<string, int>();
		}
		if (!m_dungeonMatTypeRedDotKey.TryGetValue(dungeonMaterialTypeId, out var value))
		{
			value = StringTool.Format("DungeonMaterialTypeRed_{0}", dungeonMaterialTypeId);
			m_dungeonMatTypeRedDotKey.Add(dungeonMaterialTypeId, value);
			m_redDotNameToDungeonMatTypeId.Add(value, dungeonMaterialTypeId);
		}
		return value;
	}

	private bool _CheckDungeonMaterialTypeRedDot(RedDotNode node)
	{
		if (!m_redDotNameToDungeonMatTypeId.TryGetValue(node.name, out var value))
		{
			return false;
		}
		if (!IsDungeonMaterialCondComplete(value, EDungeonMaterialConditionType.TypeShow))
		{
			return false;
		}
		if (!IsDungeonMaterialCondComplete(value, EDungeonMaterialConditionType.TypeUnlock))
		{
			return false;
		}
		if (!_HasCheckedDungeonMaterialType(value))
		{
			return true;
		}
		int childCount = node.childCount;
		for (int i = 0; i < childCount; i++)
		{
			if (node.children.get_Item(i).state)
			{
				return true;
			}
		}
		return false;
	}

	private bool _HasCheckedDungeonMaterialType(int dungeonMaterialTypeId)
	{
		if (m_checkedDungeonMaterialType == null)
		{
			m_checkedDungeonMaterialType = new Dictionary<int, bool>();
		}
		if (!m_checkedDungeonMaterialType.ContainsKey(dungeonMaterialTypeId))
		{
			string key = _GetDungeonMaterialTypeCheckedKey(dungeonMaterialTypeId);
			m_checkedDungeonMaterialType.Add(dungeonMaterialTypeId, PlayerPrefsUtility.GetBool(key));
		}
		return m_checkedDungeonMaterialType.get_Item(dungeonMaterialTypeId);
	}

	private string _GetDungeonMaterialTypeCheckedKey(int dungeonMaterialTypeId)
	{
		if (m_dungeonMaterialTypeCheckedKey == null)
		{
			m_dungeonMaterialTypeCheckedKey = new Dictionary<int, string>();
		}
		if (!m_dungeonMaterialTypeCheckedKey.TryGetValue(dungeonMaterialTypeId, out var value))
		{
			value = StringTool.Format("DungeonMaterialTypeChecked_{0}_{1}", (long)(AzurWorld.playerMgr?.myPlayerId ?? 0), dungeonMaterialTypeId);
			m_dungeonMaterialTypeCheckedKey.Add(dungeonMaterialTypeId, value);
		}
		return value;
	}

	public void OnCheckDungeonMaterial(int dungeonMaterialId)
	{
		if (IsDungeonMaterialCondComplete(dungeonMaterialId, EDungeonMaterialConditionType.DiffShow) && IsDungeonMaterialCondComplete(dungeonMaterialId, EDungeonMaterialConditionType.DiffUnlock) && !_HasCheckedDungeonMaterial(dungeonMaterialId))
		{
			m_checkedDungeonMaterial.set_Item(dungeonMaterialId, true);
			PlayerPrefsUtility.SetBool(_GetDungeonMaterialCheckedKey(dungeonMaterialId), state: true);
			AzurWorld.RedDotMgr.RefreshRedDot(GetDungeonMaterialRedDotKey(dungeonMaterialId));
			DispatchEvent(EDungeonEntrustEvents.DungeonMaterialCheck);
		}
	}

	public string GetDungeonMaterialRedDotKey(int dungeonMaterialId)
	{
		if (m_dungeonMaterialRedDotKey == null)
		{
			m_dungeonMaterialRedDotKey = new Dictionary<int, string>();
		}
		if (m_redDotNameToDungeonMatId == null)
		{
			m_redDotNameToDungeonMatId = new Dictionary<string, int>();
		}
		if (!m_dungeonMaterialRedDotKey.TryGetValue(dungeonMaterialId, out var value))
		{
			value = StringTool.Format("DungeonMaterialRed_{0}", dungeonMaterialId);
			m_dungeonMaterialRedDotKey.Add(dungeonMaterialId, value);
			m_redDotNameToDungeonMatId.Add(value, dungeonMaterialId);
		}
		return value;
	}

	private bool _CheckDungeonMaterialRedDot(RedDotNode node)
	{
		if (!m_redDotNameToDungeonMatId.TryGetValue(node.name, out var value))
		{
			return false;
		}
		if (IsDungeonMaterialCondComplete(value, EDungeonMaterialConditionType.DiffShow) && IsDungeonMaterialCondComplete(value, EDungeonMaterialConditionType.DiffUnlock))
		{
			return !_HasCheckedDungeonMaterial(value);
		}
		return false;
	}

	private bool _HasCheckedDungeonMaterial(int dungeonMaterialId)
	{
		if (m_checkedDungeonMaterial == null)
		{
			m_checkedDungeonMaterial = new Dictionary<int, bool>();
		}
		if (!m_checkedDungeonMaterial.ContainsKey(dungeonMaterialId))
		{
			string key = _GetDungeonMaterialCheckedKey(dungeonMaterialId);
			m_checkedDungeonMaterial.Add(dungeonMaterialId, PlayerPrefsUtility.GetBool(key));
		}
		return m_checkedDungeonMaterial.get_Item(dungeonMaterialId);
	}

	private string _GetDungeonMaterialCheckedKey(int dungeonMaterialId)
	{
		if (m_dungeonMaterialCheckedKey == null)
		{
			m_dungeonMaterialCheckedKey = new Dictionary<int, string>();
		}
		if (!m_dungeonMaterialCheckedKey.TryGetValue(dungeonMaterialId, out var value))
		{
			value = StringTool.Format("DungeonMaterialChecked_{0}_{1}", (long)(AzurWorld.playerMgr?.myPlayerId ?? 0), dungeonMaterialId);
			m_dungeonMaterialCheckedKey.Add(dungeonMaterialId, value);
		}
		return value;
	}

	private void _OnDungeonMaterialCondChange(int condId, EDungeonMaterialConditionType conditionType)
	{
		if (condId <= 0)
		{
			return;
		}
		Dictionary<int, int> dictionary = _GetCondIdToMatId(conditionType);
		AzurWorld.ConditionMgr.Free(condId);
		if (!dictionary.Remove(condId, out var value))
		{
			return;
		}
		_GetMatIdToCondId(conditionType)?.Remove(value);
		if (_CheckDungeonMaterialCondition(value, conditionType))
		{
			DispatchEvent(conditionType switch
			{
				EDungeonMaterialConditionType.TagShow => EDungeonEntrustEvents.DungeonMaterialTagShow, 
				EDungeonMaterialConditionType.TagUnlock => EDungeonEntrustEvents.DungeonMaterialTagUnlock, 
				EDungeonMaterialConditionType.TypeShow => EDungeonEntrustEvents.DungeonMaterialTypeShow, 
				EDungeonMaterialConditionType.TypeUnlock => EDungeonEntrustEvents.DungeonMaterialTypeUnlock, 
				EDungeonMaterialConditionType.DiffShow => EDungeonEntrustEvents.DungeonMaterialDiffShow, 
				EDungeonMaterialConditionType.DiffUnlock => EDungeonEntrustEvents.DungeonMaterialDiffUnlock, 
			}, VarList.Get().AddInt(value));
			string text;
			switch (conditionType)
			{
			case EDungeonMaterialConditionType.TagShow:
			case EDungeonMaterialConditionType.TagUnlock:
				text = GetDungeonMaterialTagRedDotKey(value);
				break;
			case EDungeonMaterialConditionType.TypeShow:
			case EDungeonMaterialConditionType.TypeUnlock:
				text = GetDungeonMaterialTypeRedDotKey(value);
				break;
			case EDungeonMaterialConditionType.DiffShow:
			case EDungeonMaterialConditionType.DiffUnlock:
				text = GetDungeonMaterialRedDotKey(value);
				break;
			default:
				throw new SwitchExpressionException(conditionType);
			}
			string id = text;
			AzurWorld.RedDotMgr.MarkDirty(id);
		}
	}

	public int GetLastVisitWeeklyBossId()
	{
		return m_lastSelectWeeklyId;
	}

	public void SetLastVisitWeeklyBossId(int weeklyBossId)
	{
		m_lastSelectWeeklyId = weeklyBossId;
	}

	public int GetLastVisitWeeklyDifficultyId(int weeklyBossId)
	{
		if (m_lastSelectWeeklyDifficultyIds.TryGetValue(weeklyBossId, out var value))
		{
			return value;
		}
		return -1;
	}

	public void SetLastVisitWeeklyDifficultyId(int groupId, int weeklyBossId)
	{
		m_lastSelectWeeklyDifficultyIds.set_Item(groupId, weeklyBossId);
	}

	private void InitWeeklyBossData()
	{
		if (m_weeklyDatas.Count != 0)
		{
			return;
		}
		foreach (KeyValuePair<int, TDDungeonWeekly> item in TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance())
		{
			int dungeongroup = item.Value.dungeongroup;
			if (m_weeklyDatas.ContainsKey(dungeongroup))
			{
				m_weeklyDatas.get_Item(dungeongroup).Add(item.Value.id);
				continue;
			}
			m_weeklyDatas.set_Item(dungeongroup, new List<int>(new int[1] { item.Value.id }));
		}
		RedDotNode parent = AzurWorld.RedDotMgr.RegistRedDot("WeeklyBossEntrustChapterUnlockRedName", null, _CheckEntranceReddot);
		foreach (KeyValuePair<int, List<int>> weeklyData in m_weeklyDatas)
		{
			string id = string.Format("{0}_{1}", "WeeklyBossDifficultyUnlock", weeklyData.Key);
			RedDotNode parent2 = AzurWorld.RedDotMgr.RegistRedDot(id, parent);
			foreach (int item2 in weeklyData.Value)
			{
				string weeklyRedDotName = GetWeeklyRedDotName(item2);
				AzurWorld.RedDotMgr.RegistRedDot(weeklyRedDotName, parent2, _CheckWeeklyBossRedDot, isRefresh: true);
			}
		}
	}

	public bool _CheckWeeklyBossRedDot(RedDotNode node)
	{
		if (m_weekly_tadRedNameToTabId.TryGetValue(node.name, out var value))
		{
			List<List<int>> unlockCondition = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(value).GetUnlockCondition();
			for (int i = 0; i < unlockCondition.Count; i++)
			{
				List<int> cond = unlockCondition.get_Item(i);
				if (!AzurWorld.ConditionMgr.CheckCond(unlockCondition.get_Item(i)))
				{
					_OnWeeklyConditionLock(cond, value);
					return false;
				}
			}
			if (AzurWorld.RedDotMgr.HaveNew(GetWeeklyRedDotName(value)))
			{
				return false;
			}
		}
		return true;
	}

	private void _OnWeeklyConditionLock(List<int> cond, int tabId)
	{
		int num = AzurWorld.ConditionMgr.CreateCond(cond, _OnWeeklyCondChange);
		if (m_weekly_tabIdToCondList == null)
		{
			m_weekly_tabIdToCondList = new Dictionary<int, List<int>>();
		}
		if (!m_weekly_tabIdToCondList.TryGetValue(tabId, out var value))
		{
			value = new List<int>();
			m_weekly_tabIdToCondList.set_Item(tabId, value);
		}
		value.Add(num);
		if (m_weekly_condIdToTabId == null)
		{
			m_weekly_condIdToTabId = new Dictionary<int, int>();
		}
		m_weekly_condIdToTabId.set_Item(num, tabId);
	}

	private void _OnWeeklyCondChange(int condId)
	{
		if (AzurWorld.ConditionMgr.GetCond(condId).CheckCond() && m_weekly_condIdToTabId.Remove(condId, out var value) && m_weekly_tabIdToCondList.TryGetValue(value, out var value2) && value2.Contains(condId))
		{
			value2.Remove(condId);
			m_weekly_condIdToTabId.Remove(condId);
			AzurWorld.ConditionMgr.Free(condId);
			if (value2.Count <= 0)
			{
				m_weekly_tabIdToCondList.Remove(value);
				AzurWorld.RedDotMgr.MarkDirty(GetWeeklyRedDotName(value));
			}
		}
	}

	public string GetWeeklyRedDotName(int tabId)
	{
		TDDungeonWeekly data = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(tabId);
		if (m_weekly_TabIdToRedName == null)
		{
			m_weekly_TabIdToRedName = new Dictionary<int, string>();
		}
		if (m_weekly_tadRedNameToTabId == null)
		{
			m_weekly_tadRedNameToTabId = new Dictionary<string, int>();
		}
		if (!m_weekly_TabIdToRedName.TryGetValue(tabId, out var value))
		{
			value = string.Format("{0}_{1}_{2}", "WeeklyBossDifficultyUnlock", data.dungeongroup, data.difficulty);
			m_weekly_tadRedNameToTabId.set_Item(value, tabId);
			m_weekly_TabIdToRedName.set_Item(tabId, value);
		}
		return value;
	}

	public bool GetWeeklyBossUnlocked(int dungeonGroupId)
	{
		if (dungeonGroupId == 1)
		{
			return true;
		}
		if (m_weeklyDatas.TryGetValue(dungeonGroupId, out var value))
		{
			foreach (int item in value)
			{
				if (GetWeeklyBossUnlockedByTabId(item, out var _))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool GetWeeklyBossUnlockedByTabId(int tabId)
	{
		List<List<int>> unlockCondition = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(tabId).GetUnlockCondition();
		for (int i = 0; i < unlockCondition.Count; i++)
		{
			if (!AzurWorld.ConditionMgr.CheckCond(unlockCondition.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	public int GetWeeklyBossDefaultDifficulty(int dungeonGroupId)
	{
		int num = -1;
		if (m_weeklyDatas.ContainsKey(dungeonGroupId))
		{
			foreach (int item in m_weeklyDatas.get_Item(dungeonGroupId))
			{
				if (!GetWeeklyBossUnlockedByTabId(item))
				{
					return (num >= 0) ? num : 0;
				}
				if (num < m_weeklyDatas.get_Item(dungeonGroupId).Count - 1)
				{
					num++;
				}
			}
		}
		if (num >= 0)
		{
			return num;
		}
		return 0;
	}

	public int GetWeeklyBossDifficulty(int groupId, int diffLevel)
	{
		foreach (KeyValuePair<int, TDDungeonWeekly> item in TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetInstance())
		{
			if (item.Value.dungeongroup == groupId && item.Value.difficulty == diffLevel)
			{
				int key = item.Key;
				return m_weeklyDatas.get_Item(groupId).IndexOf(key);
			}
		}
		return 0;
	}

	public bool GetWeeklyBossUnlockedByTabId(int tabId, out List<int> condList)
	{
		condList = null;
		List<List<int>> unlockCondition = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(tabId).GetUnlockCondition();
		for (int i = 0; i < unlockCondition.Count; i++)
		{
			if (!AzurWorld.ConditionMgr.CheckCond(unlockCondition.get_Item(i)))
			{
				condList = unlockCondition.get_Item(i);
				return false;
			}
		}
		return true;
	}

	private bool _CheckEntranceReddot(RedDotNode node)
	{
		TDDungeonEntrustType data = TDBaseTable<TDDungeonEntrustTypeTable, TDDungeonEntrustType, int>.GetData(6);
		bool flag = AzurWorld.IntegrateMgr.SystemUnlockModule.Check(data.systemUnLockId);
		if (!flag)
		{
			if (m_systemIdToRedName == null)
			{
				m_systemIdToRedName = new Dictionary<int, string>();
			}
			m_systemIdToRedName.set_Item(data.systemUnLockId, "WeeklyBossEntrustChapterUnlockRedName");
		}
		if (flag)
		{
			return node.childCount > 0;
		}
		return false;
	}

	public void _OnStartPreCheck(int tabId, Action confirmCallback, Action closeCallback = null)
	{
		if (!(TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(tabId) == null))
		{
			if (GetItemNum(10, 104) <= 0)
			{
				PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
				pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_comfirm_dungeon_weekly_time_limit");
				pageCommonTipParams.confirmCallback = confirmCallback;
				pageCommonTipParams.cancelCallback = closeCallback;
				pageCommonTipParams.closeCallback = closeCallback;
				GameUtil.ShowCommonTip(pageCommonTipParams);
			}
			else
			{
				confirmCallback();
			}
		}
	}

	public int GetItemNum(int resType, int id)
	{
		return LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", resType, id);
	}

	public string IntToRoman(int number)
	{
		if (number < 1 || number > 3999)
		{
			throw new ArgumentOutOfRangeException("number", "难度数字必须在 1 到 3999 之间。");
		}
		(int, string)[] array = new (int, string)[13]
		{
			(1000, "M"),
			(900, "CM"),
			(500, "D"),
			(400, "CD"),
			(100, "C"),
			(90, "XC"),
			(50, "L"),
			(40, "XL"),
			(10, "X"),
			(9, "IX"),
			(5, "V"),
			(4, "IV"),
			(1, "I")
		};
		StringBuilder stringBuilder = new StringBuilder();
		(int, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			var (num, value) = array2[i];
			while (number >= num)
			{
				stringBuilder.Append(value);
				number -= num;
			}
			if (number == 0)
			{
				break;
			}
		}
		return stringBuilder.ToString();
	}
}
