using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Cysharp.Threading.Tasks;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class AchievementStore : BaseStore
{
	private sealed class FirstLevelGroupData
	{
		public int id;

		public int order;

		public List<int> smallGroups = new List<int>();
	}

	private const string LuaEventRefreshAchievementList = "refreshAchievementList";

	private const string LuaEventRefreshTrackAchieve = "refreshTrackAchieve";

	private const string LuaEventGetAchievementPointReward = "getAchievementPointReward";

	private const int MainCityHudTypeAchievement = 2;

	private readonly List<int> m_popupList = new List<int>();

	private readonly List<FirstLevelGroupData> m_firstLevelGroups = new List<FirstLevelGroupData>();

	private readonly Dictionary<int, List<int>> m_groupAchievementIds = new Dictionary<int, List<int>>();

	private readonly Dictionary<int, int> m_smallToBigGroupMap = new Dictionary<int, int>();

	private readonly Dictionary<int, int> m_achievementVersionCache = new Dictionary<int, int>();

	private Dictionary<int, AchievementItemData> m_achievementList;

	private Dictionary<int, bool> m_achievementGroupRewardList;

	private Dictionary<int, long> m_achiFinishMap;

	private int m_lastAchievementAwardPoint;

	public void RspSyncAchievementInfo(SCAchievementSync data)
	{
		if (data == null)
		{
			return;
		}
		if (data.groups != null)
		{
			for (int i = 0; i < data.groups.Count; i++)
			{
				AchievementGroup achievementGroup = data.groups.get_Item(i);
				if (achievementGroup != null)
				{
					int id = (int)achievementGroup.id;
					if (id > 0)
					{
						m_achievementGroupRewardList.set_Item(id, achievementGroup.isReward);
					}
				}
			}
		}
		if (data.achievements != null)
		{
			for (int j = 0; j < data.achievements.Count; j++)
			{
				Achievement achievement = data.achievements.get_Item(j);
				if (achievement != null)
				{
					RspSyncAchievementItem(achievement);
				}
			}
		}
		m_lastAchievementAwardPoint = (int)data.lastAchievementAwardPoint;
		CallLuaEvent("refreshAchievementList");
	}

	public void RspSyncAchievementTip(SCAchievementFinishNotice data)
	{
		if (data == null)
		{
			return;
		}
		int id = (int)data.id;
		if (id > 0)
		{
			if (GetAchieveTrackID() == id)
			{
				PlayerPrefsUtility.SetInt(GetTrackPrefKey(), 0);
				CallLuaEvent("refreshTrackAchieve");
				VarList varList = VarList.Get();
				varList.AddInt(2);
				EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.EndCurrTrace, varList);
				string data2 = TDWordsTable.Get("notice_achievement_track_complete");
				AzurWorld.FlymsgManager.ShowNormalMsg(data2);
			}
			if (TDBaseTable<TDAchievementTable, TDAchievement, int>.GetData(id).gcId)
			{
				Singleton<AchievementManager>.Instance.UnlockAchievement(id).Forget();
			}
			AzurWorld.FlymsgManager.Enqueue("achievement_flyMsg", id);
			TaskUILogicModule taskUILogicModule = AzurWorld.TaskMgr?.GetTaskUIModule();
			if (taskUILogicModule != null && taskUILogicModule.RefreshModuleTask())
			{
				AzurWorld.TaskMgr.Dispatch(ETaskEvent.RefreshUITask);
			}
		}
	}

	public void RspCollectAchievementReward(Rewards data)
	{
		ShowCommonRewardsSafe(data);
	}

	public void Req_collectAchievementGroupReward(int guid, Action<object> callback)
	{
		Req_collectAchievementReward(guid, callback);
	}

	public void Req_collectAchievementReward(int guid, Action<object> callback)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (uint)guid;
		NetManager.SendMessage(CSProtoIDType.CSProtoAchievementReward, cSUint, (int errorCode, object rspData) =>
		{
			if (callback != null && errorCode == 0)
			{
				Rewards rewards = rspData as Rewards;
				callback(new AchievementGroupRewardRspData
				{
					rewards = rewards?.rewards,
					src = (int)(rewards?.src ?? 0)
				});
			}
		});
	}

	public void Req_clientBehaviourRecord(int key, int[] args, Action callback)
	{
		CSClientBehaviourRecord cSClientBehaviourRecord = ProtoFactory.Get<CSClientBehaviourRecord>();
		cSClientBehaviourRecord.key = (uint)key;
		if (args != null && args.Length != 0)
		{
			cSClientBehaviourRecord.args = new uint[args.Length];
			for (int i = 0; i < args.Length; i++)
			{
				cSClientBehaviourRecord.args[i] = (uint)Math.Max(0, args[i]);
			}
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoClientBehaviourRecord, cSClientBehaviourRecord, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				callback?.Invoke();
			}
		});
	}

	public void Req_getAchievementPointRewaed(int configId, Action callback)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (uint)configId;
		NetManager.SendMessage(CSProtoIDType.CSProtoGetAchievementPointReward, cSUint, (int errorCode, object rspData) =>
		{
			if (callback != null && errorCode == 0)
			{
				callback();
			}
			else
			{
				DataUtil.OnHandleShowRewardWithShowType(errorCode, rspData, 3);
				CallLuaEvent("getAchievementPointReward");
			}
		});
	}

	private static void ShowCommonRewardsSafe(Rewards rewards)
	{
		if (rewards != null && rewards.rewards != null && rewards.rewards.Count != 0)
		{
			List<WorldRewardData> list = new List<WorldRewardData>();
			WorldHelper.GetRewardData(rewards, list);
			if (list.Count > 0)
			{
				WorldAdapter.ShowCommonRewards(list, (int)rewards.src);
			}
		}
	}

	public void RspSyncAchievementItem(Achievement data)
	{
		if (data == null)
		{
			return;
		}
		if (data.subAchIds != null && data.subAchFiniTimes != null)
		{
			int num = Math.Min(data.subAchIds.Length, data.subAchFiniTimes.Length);
			for (int i = 0; i < num; i++)
			{
				int num2 = (int)data.subAchIds[i];
				long value = (long)data.subAchFiniTimes[i];
				if (num2 > 0)
				{
					m_achiFinishMap.set_Item(num2, value);
				}
			}
		}
		int id = (int)data.id;
		int achievementId = (int)data.achievementId;
		AchievementItemData achievementItem = GetAchievementItem(id, isCreate: true);
		if (achievementItem != null)
		{
			achievementItem.guid = id;
			achievementItem.achievementId = achievementId;
			achievementItem.isReward = data.isReward;
			achievementItem.count = ConvertUIntArrayToIntArray(data.counts);
			achievementItem.finishTime = (long)data.finishTime;
			achievementItem.subAchIds = ConvertUIntArrayToIntArray(data.subAchIds);
			achievementItem.subAchFiniTimes = ConvertULongArrayToLongArray(data.subAchFiniTimes);
			if (achievementId > 0)
			{
				achievementItem.groupId = TDBaseTable<TDAchievementTable, TDAchievement, int>.GetData(achievementId).groupId;
				achievementItem.version = GetAchievementVersion(achievementId);
			}
			else
			{
				achievementItem.groupId = 0;
				achievementItem.version = 1;
			}
			if (achievementItem.finishTime != 0L && id > 0)
			{
				m_achiFinishMap.set_Item(id, achievementItem.finishTime);
			}
		}
	}

	private static int[] ConvertUIntArrayToIntArray(uint[] source)
	{
		if (source == null || source.Length == 0)
		{
			return null;
		}
		int[] array = new int[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			array[i] = (int)source[i];
		}
		return array;
	}

	private static long[] ConvertULongArrayToLongArray(ulong[] source)
	{
		if (source == null || source.Length == 0)
		{
			return null;
		}
		long[] array = new long[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			array[i] = (long)source[i];
		}
		return array;
	}

	public void Init()
	{
		Initialize();
	}

	public Dictionary<string, object> State()
	{
		return new Dictionary<string, object>();
	}

	public int GetAchieveTrackID()
	{
		return PlayerPrefsUtility.GetInt(GetTrackPrefKey());
	}

	public bool GetIsTrack()
	{
		return GetAchieveTrackID() != 0;
	}

	public AchievementIndexData GetAchieveIndexbyId(int id)
	{
		AchievementIndexData achievementIndexData = new AchievementIndexData
		{
			firstIndex = 1,
			secondIndex = 1
		};
		if (id <= 0)
		{
			return achievementIndexData;
		}
		int groupId = TDBaseTable<TDAchievementTable, TDAchievement, int>.GetData(id).groupId;
		for (int i = 0; i < m_firstLevelGroups.Count; i++)
		{
			FirstLevelGroupData firstLevelGroupData = m_firstLevelGroups.get_Item(i);
			for (int j = 0; j < firstLevelGroupData.smallGroups.Count; j++)
			{
				if (firstLevelGroupData.smallGroups.get_Item(j) == groupId)
				{
					achievementIndexData.firstIndex = i + 1;
					achievementIndexData.secondIndex = j + 1;
					return achievementIndexData;
				}
			}
		}
		return achievementIndexData;
	}

	public AchievementItemData GetAchievementItem(int achievementId, bool isCreate = false)
	{
		if (m_achievementList.TryGetValue(achievementId, out var value))
		{
			return value;
		}
		if (!isCreate)
		{
			return null;
		}
		value = new AchievementItemData
		{
			achievementId = achievementId
		};
		m_achievementList.set_Item(achievementId, value);
		return value;
	}

	public List<KeyValuePair<int, AchievementItemData>> GetAchievementListByGroupId(int groupId)
	{
		List<KeyValuePair<int, AchievementItemData>> list = new List<KeyValuePair<int, AchievementItemData>>();
		foreach (KeyValuePair<int, AchievementItemData> achievement in m_achievementList)
		{
			AchievementItemData value = achievement.Value;
			if (value != null && value.groupId == groupId)
			{
				list.Add(new KeyValuePair<int, AchievementItemData>(value.achievementId, value));
			}
		}
		return list;
	}

	public int GetTrophyByQuality(int quality)
	{
		int num = 0;
		foreach (KeyValuePair<int, long> item in m_achiFinishMap)
		{
			int key = item.Key;
			if (key > 0 && TDBaseTable<TDAchievementTable, TDAchievement, int>.GetData(key).achiLevel == quality)
			{
				num++;
			}
		}
		return num;
	}

	public List<KeyValuePair<int, long>> GetFinishMap()
	{
		return new List<KeyValuePair<int, long>>(m_achiFinishMap);
	}

	public long GetFinishTime(int achieveID)
	{
		if (!m_achiFinishMap.TryGetValue(achieveID, out var value))
		{
			return 0L;
		}
		return value;
	}

	public int GetBigGroupByID(int achieveID)
	{
		if (achieveID <= 0)
		{
			return 0;
		}
		TDAchievement data = TDBaseTable<TDAchievementTable, TDAchievement, int>.GetData(achieveID);
		if (!m_smallToBigGroupMap.TryGetValue(data.groupId, out var value))
		{
			return 0;
		}
		return value;
	}

	public int GetCurAllPointValueByBigGroup(int bigGroupID)
	{
		int num = 0;
		foreach (KeyValuePair<int, TDAchievement> item in TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance())
		{
			TDAchievement value = item.Value;
			if (GetBigGroupByID(value.id) == bigGroupID && GetIsAchievementCompleted(value.id))
			{
				num += value.achPoint;
			}
		}
		return num;
	}

	public int GetCurAllPointValue()
	{
		int num = 0;
		for (int i = 0; i < m_firstLevelGroups.Count; i++)
		{
			num += GetCurAllPointValueByBigGroup(m_firstLevelGroups.get_Item(i).id);
		}
		return num;
	}

	public List<KeyValuePair<int, AchievementItemData>> GetAchievementList()
	{
		return new List<KeyValuePair<int, AchievementItemData>>(m_achievementList);
	}

	public int GetLastAchievementAwardPoint()
	{
		return m_lastAchievementAwardPoint;
	}

	public bool GetIsAchievementRewardCollect(int groupId)
	{
		bool value;
		return m_achievementGroupRewardList.TryGetValue(groupId, out value) & value;
	}

	public int GetFinishCountOfGroup(int groupId)
	{
		List<KeyValuePair<int, AchievementItemData>> achievementListByGroupId = GetAchievementListByGroupId(groupId);
		int num = 0;
		for (int i = 0; i < achievementListByGroupId.Count; i++)
		{
			AchievementItemData value = achievementListByGroupId.get_Item(i).Value;
			if (value != null)
			{
				num = ((!GetIsAchievementCompleted(value.achievementId)) ? (num + (value.version - 1)) : (num + value.version));
			}
		}
		return num;
	}

	public bool GetIsAchievementCompleted(int achievementId)
	{
		if (m_achiFinishMap.TryGetValue(achievementId, out var value))
		{
			return value != 0;
		}
		return false;
	}

	public List<KeyValuePair<int, int>> GetEachLevelFinishNum()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, AchievementItemData> achievement in m_achievementList)
		{
			AchievementItemData value = achievement.Value;
			if (value == null || value.achievementId <= 0)
			{
				continue;
			}
			int achiLevel = TDBaseTable<TDAchievementTable, TDAchievement, int>.GetData(value.achievementId).achiLevel;
			if (value.version > 1)
			{
				for (int i = 1; i <= value.version - 1; i++)
				{
					int key = achiLevel - i;
					if (dictionary.TryGetValue(key, out var value2))
					{
						dictionary.set_Item(key, value2 + 1);
					}
					else
					{
						dictionary.set_Item(key, 1);
					}
				}
			}
			if (GetIsAchievementCompleted(value.achievementId))
			{
				if (dictionary.TryGetValue(achiLevel, out var value3))
				{
					dictionary.set_Item(achiLevel, value3 + 1);
				}
				else
				{
					dictionary.set_Item(achiLevel, 1);
				}
			}
		}
		return new List<KeyValuePair<int, int>>(dictionary);
	}

	public List<int> GetAllUnfinishedAchievementIds()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TDAchievement> item in TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance())
		{
			TDAchievement value = item.Value;
			if (!GetIsAchievementCompleted(value.id))
			{
				list.Add(value.id);
			}
		}
		list.Sort((int a, int b) =>
		{
			TDAchievement data = TDBaseTable<TDAchievementTable, TDAchievement, int>.GetData(a);
			TDAchievement data2 = TDBaseTable<TDAchievementTable, TDAchievement, int>.GetData(b);
			int num = data.groupId.CompareTo(data2.groupId);
			return (num == 0) ? a.CompareTo(b) : num;
		});
		return list;
	}

	private int GetAchievementVersion(int id)
	{
		if (id <= 0)
		{
			return 1;
		}
		if (m_achievementVersionCache.TryGetValue(id, out var value))
		{
			return value;
		}
		TDAchievement data = TDBaseTable<TDAchievementTable, TDAchievement, int>.GetData(id);
		int groupId = data.groupId;
		value = 1;
		if (data.firstAchi != 0 && data.firstAchi != id)
		{
			TDAchievement data2 = TDBaseTable<TDAchievementTable, TDAchievement, int>.GetData(data.firstAchi);
			int num = (m_groupAchievementIds.TryGetValue(groupId, out var value2) ? value2.Count : 0);
			for (int i = 1; i <= num; i++)
			{
				value++;
				if (data2.nextAchi == id || data2.nextAchi == 0)
				{
					break;
				}
				data2 = TDBaseTable<TDAchievementTable, TDAchievement, int>.GetData(data2.nextAchi);
			}
		}
		m_achievementVersionCache.set_Item(id, value);
		return value;
	}

	public static AchievementStore GetStore()
	{
		return StoreManager.GetStore<AchievementStore>();
	}

	public override void Initialize()
	{
		if (m_achievementList == null)
		{
			m_achievementList = new Dictionary<int, AchievementItemData>();
		}
		if (m_achievementGroupRewardList == null)
		{
			m_achievementGroupRewardList = new Dictionary<int, bool>();
		}
		if (m_achiFinishMap == null)
		{
			m_achiFinishMap = new Dictionary<int, long>();
		}
		BuildAchievementGroupCache();
		BuildAchievementVersionCache();
	}

	public override void Clear()
	{
		m_popupList.Clear();
		m_achievementList?.Clear();
		m_achievementGroupRewardList?.Clear();
		m_achiFinishMap?.Clear();
		m_lastAchievementAwardPoint = 0;
	}

	public void RemoveFirstPopup()
	{
		if (m_popupList.Count != 0)
		{
			m_popupList.RemoveAt(0);
		}
	}

	public void SetAchieveTrackId(int id)
	{
		PlayerPrefsUtility.SetInt(GetTrackPrefKey(), id);
		CallLuaEvent("refreshTrackAchieve");
		RefreshTaskUI(isShow: true);
	}

	public void ClearAchieveTrack()
	{
		PlayerPrefsUtility.SetInt(GetTrackPrefKey(), 0);
		CallLuaEvent("refreshTrackAchieve");
		RefreshTaskUI(isShow: false);
	}

	public void RefreshTaskUI(bool isShow)
	{
		VarList varList = VarList.Get();
		varList.AddInt(2);
		varList.AddBool(isShow);
		EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.ChangeTaskHud, varList);
	}

	private string GetTrackPrefKey()
	{
		long num = AzurWorld.playerMgr?.myPlayerId ?? 0;
		return $"AchieveTrack{num}";
	}

	private void BuildAchievementGroupCache()
	{
		if (m_firstLevelGroups.Count > 0)
		{
			return;
		}
		foreach (KeyValuePair<int, TDAchievementGroup> item in TDBaseTable<TDAchievementGroupTable, TDAchievementGroup, int>.GetInstance())
		{
			TDAchievementGroup value = item.Value;
			if (value.achiType == 1)
			{
				m_firstLevelGroups.Add(new FirstLevelGroupData
				{
					id = value.id,
					order = value.achiOrder
				});
			}
		}
		m_firstLevelGroups.Sort((FirstLevelGroupData a, FirstLevelGroupData b) => a.order.CompareTo(b.order));
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (KeyValuePair<int, TDAchievementGroup> item2 in TDBaseTable<TDAchievementGroupTable, TDAchievementGroup, int>.GetInstance())
		{
			TDAchievementGroup value2 = item2.Value;
			if (value2.achiType == 2)
			{
				if (!dictionary.TryGetValue(value2.achiGroupId, out var value3))
				{
					value3 = new List<int>();
					dictionary.set_Item(value2.achiGroupId, value3);
				}
				value3.Add(value2.id);
				m_smallToBigGroupMap.set_Item(value2.id, value2.achiGroupId);
			}
		}
		for (int num = 0; num < m_firstLevelGroups.Count; num++)
		{
			FirstLevelGroupData firstLevelGroupData = m_firstLevelGroups.get_Item(num);
			if (dictionary.TryGetValue(firstLevelGroupData.id, out var value4))
			{
				firstLevelGroupData.smallGroups.AddRange(value4);
			}
		}
	}

	private void BuildAchievementVersionCache()
	{
		if (m_groupAchievementIds.Count > 0)
		{
			return;
		}
		foreach (KeyValuePair<int, TDAchievement> item in TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance())
		{
			TDAchievement value = item.Value;
			if (!m_groupAchievementIds.TryGetValue(value.groupId, out var value2))
			{
				value2 = new List<int>();
				m_groupAchievementIds.set_Item(value.groupId, value2);
			}
			value2.Add(value.id);
		}
	}

	internal void CallLuaEvent(string eventName)
	{
		if (!string.IsNullOrEmpty(eventName))
		{
			DispatchCSharpEvent(eventName);
		}
	}

	private void DispatchCSharpEvent(string eventName)
	{
		EventAdapter<EAchievementEvent> instance = EventAdapter<EAchievementEvent>.instance;
		if (instance != null)
		{
			switch (eventName)
			{
			case "refreshAchievementList":
				instance.DispatchEvent(EAchievementEvent.RefreshAchievementList);
				break;
			case "refreshTrackAchieve":
				instance.DispatchEvent(EAchievementEvent.RefreshTrackAchieve);
				break;
			case "getAchievementPointReward":
				instance.DispatchEvent(EAchievementEvent.GetAchievementPointReward);
				break;
			}
		}
	}
}
