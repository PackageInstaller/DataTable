using System;
using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public class ChallengeTargetGroupHandler
{
	private enum EChallengeStatus
	{
		None,
		Running,
		Fail,
		Success
	}

	private struct ChallengeEntry
	{
		public int id;

		public int nextId;

		public int lastId;

		public int group;

		public List<int> condition;

		public int conditionCompleteNum;

		public List<int> conditionCompleteObjIds;

		public string desc;

		public EChallengeStatus status;

		public int itemId;

		public int condId;

		public int index;
	}

	internal Action changed;

	internal Action beforeRelease;

	private Dictionary<int, ChallengeEntry> m_ChallengeDict = new Dictionary<int, ChallengeEntry>();

	private Dictionary<int, int> m_CondIdToChallengeIdDict = new Dictionary<int, int>();

	private int m_IdGenerator;

	private List<ChallengeItem> m_ChallengeItems = new List<ChallengeItem>(10);

	public Action OnReset { get; private set; }

	public Action OnRestart { get; private set; }

	public List<ChallengeItem> GetAllItem()
	{
		return m_ChallengeItems;
	}

	internal void ResetForReuse()
	{
		changed = null;
		beforeRelease = null;
		Clear();
		m_IdGenerator = 0;
	}

	public void Clear()
	{
		beforeRelease?.Invoke();
		for (int num = m_ChallengeItems.Count - 1; num >= 0; num--)
		{
			ClassManager.Free(m_ChallengeItems.get_Item(num));
		}
		m_ChallengeItems.Clear();
		foreach (ChallengeEntry value in m_ChallengeDict.Values)
		{
			if (value.condId != 0)
			{
				AzurWorld.ConditionMgr.Free(value.condId);
			}
		}
		m_ChallengeDict.Clear();
		m_CondIdToChallengeIdDict.Clear();
		OnReset = null;
		OnRestart = null;
		I18NManager.UnregisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChangeEvent);
		changed?.Invoke();
	}

	public void Init(int groupId, bool checkMap = false)
	{
		I18NManager.UnregisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChangeEvent);
		I18NManager.RegisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChangeEvent);
		LoadConfig(groupId);
		ActivateHeadChallenges(checkMap);
	}

	public void RefreshSubordinateChallengeStatus(int status, bool overrideStatus)
	{
		List<ChallengeEntry> list = AzurCollectionPool<List<ChallengeEntry>, ChallengeEntry>.Get();
		foreach (ChallengeEntry value in m_ChallengeDict.Values)
		{
			if (value.group == 1)
			{
				list.Add(value);
			}
		}
		list.Sort((ChallengeEntry a, ChallengeEntry b) => a.id.CompareTo(b.id));
		for (int num = 0; num < list.Count; num++)
		{
			ChallengeEntry challengeEntry = list.get_Item(num);
			if (overrideStatus)
			{
				challengeEntry.status = (CheckServerSuccess(status, num) ? EChallengeStatus.Success : EChallengeStatus.Fail);
			}
			else
			{
				challengeEntry.status = ((!CheckServerSuccess(status, num)) ? EChallengeStatus.Running : EChallengeStatus.Success);
			}
			UpdateChallengeItemUI(challengeEntry);
			AzurWorld.ConditionMgr.Free(challengeEntry.condId);
			challengeEntry.condId = 0;
			list.set_Item(num, challengeEntry);
		}
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			m_ChallengeDict.set_Item(list.get_Item(num2).id, list.get_Item(num2));
		}
		list.Clear();
		AzurCollectionPool<List<ChallengeEntry>, ChallengeEntry>.Release(list);
		RefreshUI();
	}

	private bool CheckServerSuccess(int status, int index)
	{
		return (status & (1 << index)) != 0;
	}

	private void OnLanguageChangeEvent(EI18NEvent evt, object param)
	{
		if (evt == EI18NEvent.ChangeLanguage)
		{
			RefreshRunningChallenges();
		}
	}

	private bool LoadConfig(int groupId)
	{
		IReadOnlyList<int> challengeKeyList = TDCommonChallengeTable.GetChallengeKeyList(groupId);
		if (challengeKeyList == null)
		{
			MJLog.LogError("策划配置的挑战目标组在CommonChallenge里找不到,组id:{0}", groupId, ELogModule.ChallengeTarget);
			return false;
		}
		for (int i = 0; i < challengeKeyList.Count; i++)
		{
			TDCommonChallenge data = TDBaseTable<TDCommonChallengeTable, TDCommonChallenge, int>.GetData(challengeKeyList.get_Item(i));
			if (!(data == null))
			{
				ChallengeEntry value = new ChallengeEntry
				{
					id = data.id,
					lastId = data.frontChallenge,
					condition = data.challengeCondition.SafeGetDataSlient(0),
					desc = data.desc,
					group = data.type,
					status = EChallengeStatus.None
				};
				m_ChallengeDict.Add(data.id, value);
			}
		}
		BuildNextIdLinks();
		return true;
	}

	private void BuildNextIdLinks()
	{
		List<ChallengeEntry> list = AzurCollectionPool<List<ChallengeEntry>, ChallengeEntry>.Get();
		foreach (ChallengeEntry value in m_ChallengeDict.Values)
		{
			if (value.lastId != 0)
			{
				if (!m_ChallengeDict.ContainsKey(value.lastId))
				{
					MJLog.LogError("配置CommonChallenge的id没数据 id：{0}", value.lastId, ELogModule.ChallengeTarget);
					continue;
				}
				ChallengeEntry item = m_ChallengeDict.get_Item(value.lastId);
				item.nextId = value.id;
				list.Add(item);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			m_ChallengeDict.set_Item(list.get_Item(i).id, list.get_Item(i));
		}
		list.Clear();
		AzurCollectionPool<List<ChallengeEntry>, ChallengeEntry>.Release(list);
	}

	private void ActivateHeadChallenges(bool checkMap)
	{
		List<ChallengeEntry> list = AzurCollectionPool<List<ChallengeEntry>, ChallengeEntry>.Get();
		foreach (ChallengeEntry value in m_ChallengeDict.Values)
		{
			if (value.lastId == 0)
			{
				list.Add(value);
			}
		}
		list.Sort((ChallengeEntry a, ChallengeEntry b) => a.id.CompareTo(b.id));
		HashSet<int> worldMapIds = new HashSet<int>(TDWorldmapTable.GetWorldMapsByCityId(AzurWorld.Instance.CurWorldId));
		for (int num = 0; num < list.Count; num++)
		{
			int num2 = (checkMap ? GetNextChallengeId(list.get_Item(num).id, worldMapIds) : list.get_Item(num).id);
			if (num2 > 0)
			{
				ActivateChallenge(num2, num);
			}
		}
		AzurCollectionPool<List<ChallengeEntry>, ChallengeEntry>.Release(list);
		RefreshUI();
	}

	private int GetNextChallengeId(int id, HashSet<int> worldMapIds)
	{
		if (!m_ChallengeDict.TryGetValue(id, out var value))
		{
			return -1;
		}
		int num = 0;
		while (FastCheckComplete(value, worldMapIds) && num < 100)
		{
			value = m_ChallengeDict.get_Item(value.nextId);
			if (value.id == 0)
			{
				break;
			}
			num++;
		}
		return value.id;
	}

	private bool FastCheckComplete(ChallengeEntry value, HashSet<int> worldMapIds)
	{
		if (value.condition.get_Item(0) != 2500)
		{
			return false;
		}
		int num = value.condition.get_Item(3);
		if (num != 0)
		{
			if (worldMapIds.Contains(num) && AzurWorld.service.map.IsObjectComplete(num))
			{
				worldMapIds.Remove(num);
				return true;
			}
			return false;
		}
		int num2 = value.condition.get_Item(1);
		int num3 = value.condition.get_Item(4);
		if (num2 == 0)
		{
			return false;
		}
		foreach (TDWorldmap item in TDWorldmapTable.GetAllDataBySpawnerId(AzurWorld.Instance.CurWorldId, num2))
		{
			if (worldMapIds.Contains(item.id) && AzurWorld.service.map.IsObjectComplete(item.id))
			{
				worldMapIds.Remove(item.id);
				num3--;
				value.conditionCompleteNum++;
				ref List<int> conditionCompleteObjIds = ref value.conditionCompleteObjIds;
				if (conditionCompleteObjIds == null)
				{
					conditionCompleteObjIds = new List<int>();
				}
				value.conditionCompleteObjIds.Add(item.id);
				if (num3 < 1)
				{
					return true;
				}
				m_ChallengeDict.set_Item(value.id, value);
			}
		}
		return false;
	}

	private void ActivateChallenge(int id, int index)
	{
		if (!m_ChallengeDict.TryGetValue(id, out var value))
		{
			return;
		}
		int num = (value.condId = CreateCondition(value.condition, value.desc));
		value.status = EChallengeStatus.Running;
		value.index = index;
		IWorldCond cond = AzurWorld.ConditionMgr.GetCond(num);
		List<int> list = new List<int>();
		int spawnerId = 0;
		if (cond.GetCondType() == ECondType.WorldObjChangerNum)
		{
			List<int> condList = cond.GetCondList();
			int num2 = condList.get_Item(3);
			spawnerId = condList.get_Item(1);
			if (num2 != 0)
			{
				list.Add(num2);
			}
		}
		value.itemId = AddItem(new ChallengeItemDungeonInitData
		{
			itemType = EChallengeTargetItemType.Dungeon,
			Content = cond.ShowMsg(),
			index = index,
			itemGroup = (EItemGroup)value.group,
			worldMapIdList = list,
			spawnerId = spawnerId
		});
		m_ChallengeDict.set_Item(id, value);
		m_CondIdToChallengeIdDict.set_Item(num, id);
		if (value.conditionCompleteObjIds != null && value.conditionCompleteObjIds.Count > 0 && cond is WorldObjChangerNumCond worldObjChangerNumCond)
		{
			worldObjChangerNumCond.SetVariable(value.conditionCompleteObjIds);
		}
	}

	private void RefreshRunningChallenges()
	{
		List<ChallengeEntry> list = AzurCollectionPool<List<ChallengeEntry>, ChallengeEntry>.Get();
		foreach (ChallengeEntry value in m_ChallengeDict.Values)
		{
			if (value.status == EChallengeStatus.Running)
			{
				ChallengeEntry item = CheckAndRefreshEntry(value);
				list.Add(item);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			m_ChallengeDict.set_Item(list.get_Item(i).id, list.get_Item(i));
		}
		list.Clear();
		AzurCollectionPool<List<ChallengeEntry>, ChallengeEntry>.Release(list);
		ActivateNextChallenges();
		RefreshUI();
	}

	private ChallengeEntry CheckAndRefreshEntry(ChallengeEntry entry)
	{
		IWorldCond cond = AzurWorld.ConditionMgr.GetCond(entry.condId);
		if (cond != null)
		{
			if (TDBaseTable<TDCommonChallengeTable, TDCommonChallenge, int>.GetData(entry.id).isSatisfy == 0)
			{
				entry.status = ((!cond.CheckCond()) ? EChallengeStatus.Running : EChallengeStatus.Success);
			}
			else
			{
				entry.status = ((!cond.CheckCond()) ? EChallengeStatus.Running : EChallengeStatus.Fail);
			}
		}
		UpdateChallengeItemUI(entry);
		return entry;
	}

	private void ActivateNextChallenges()
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		foreach (ChallengeEntry value2 in m_ChallengeDict.Values)
		{
			if (value2.lastId != 0 && value2.status == EChallengeStatus.None && m_ChallengeDict.TryGetValue(value2.lastId, out var value) && (value.status == EChallengeStatus.Success || value.status == EChallengeStatus.Fail))
			{
				list.Add(value2.id);
			}
		}
		if (list.Count > 0)
		{
			RefreshTargetUI();
		}
		for (int i = 0; i < list.Count; i++)
		{
			ChallengeEntry challengeEntry = m_ChallengeDict.get_Item(list.get_Item(i));
			ChallengeEntry challengeEntry2 = m_ChallengeDict.get_Item(challengeEntry.lastId);
			RemoveItem(challengeEntry2.itemId);
			ActivateChallenge(challengeEntry.id, challengeEntry2.index);
		}
		list.Clear();
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	private void UpdateChallengeItemUI(ChallengeEntry entry)
	{
		IWorldCond cond = AzurWorld.ConditionMgr.GetCond(entry.condId);
		ChallengeItemDungeonUpdateData challengeItemDungeonUpdateData = PoolManager.Instance.FastGet<ChallengeItemDungeonUpdateData>();
		challengeItemDungeonUpdateData.Id = entry.itemId;
		challengeItemDungeonUpdateData.challengeState = Lens.Gameplay.Modules.Azur.EChallengeStatus.Running;
		if (cond != null)
		{
			challengeItemDungeonUpdateData.Content = cond.ShowMsg();
		}
		if (entry.status == EChallengeStatus.Success)
		{
			challengeItemDungeonUpdateData.challengeState = Lens.Gameplay.Modules.Azur.EChallengeStatus.Success;
		}
		if (entry.status == EChallengeStatus.Fail)
		{
			challengeItemDungeonUpdateData.challengeState = Lens.Gameplay.Modules.Azur.EChallengeStatus.Fail;
		}
		UpdateItemData(challengeItemDungeonUpdateData);
		challengeItemDungeonUpdateData.OnReset();
		PoolManager.Instance.FastRecycle(challengeItemDungeonUpdateData);
	}

	public bool GetChallenge()
	{
		return m_ChallengeItems.Count > 0;
	}

	public void SetResetAction(Action action)
	{
		OnReset = action;
		RefreshUI();
	}

	public void SetReStartAction(Action action)
	{
		OnRestart = action;
		RefreshUI();
	}

	public int GetProgressById(int id)
	{
		if (!(FindItem(id) is ChallengeItemCounter challengeItemCounter))
		{
			return -1;
		}
		return challengeItemCounter.CurrentNum;
	}

	private int AddItem(ChallengeItemDungeonInitData initData)
	{
		ChallengeItemDungeon challengeItemDungeon = ClassManager.Get<ChallengeItemDungeon>();
		m_IdGenerator++;
		challengeItemDungeon.Id = m_IdGenerator;
		challengeItemDungeon.Type = initData.itemType;
		challengeItemDungeon.Init(initData);
		m_ChallengeItems.Add(challengeItemDungeon);
		return challengeItemDungeon.Id;
	}

	private void RemoveItem(int itemId)
	{
		int num = -1;
		for (int num2 = m_ChallengeItems.Count - 1; num2 >= 0; num2--)
		{
			if (m_ChallengeItems.get_Item(num2).Id == itemId)
			{
				num = num2;
				break;
			}
		}
		if (num >= 0)
		{
			beforeRelease?.Invoke();
			ClassManager.Free(m_ChallengeItems.get_Item(num));
			m_ChallengeItems.RemoveAt(num);
		}
	}

	private void UpdateItemData(IChallengeItemUpdateData data)
	{
		FindItem(data.Id)?.RefreshData(data);
	}

	private ChallengeItem FindItem(int id)
	{
		foreach (ChallengeItem challengeItem in m_ChallengeItems)
		{
			if (challengeItem.Id == id)
			{
				return challengeItem;
			}
		}
		return null;
	}

	private void RefreshUI()
	{
		RefreshTargetUI();
	}

	private void RefreshTargetUI()
	{
		changed?.Invoke();
	}

	private int CreateCondition(List<int> condition, string langKey)
	{
		return AzurWorld.ConditionMgr.CreateCond(condition, langKey, ConditionCallback);
	}

	private void ConditionCallback(int id)
	{
		if (m_CondIdToChallengeIdDict.TryGetValue(id, out var value) && m_ChallengeDict.TryGetValue(value, out var value2) && value2.status == EChallengeStatus.Running)
		{
			RefreshRunningChallenges();
		}
	}
}
