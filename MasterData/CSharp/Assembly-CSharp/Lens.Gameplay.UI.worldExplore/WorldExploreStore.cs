using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.worldExplore.ServerData;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI.worldExplore;

public class WorldExploreStore : BaseStore
{
	private static readonly Dictionary<int, int> s_trackedNewSproutValleySightMissions = new Dictionary<int, int>
	{
		[1004001] = 400296,
		[1004002] = 400310,
		[1004003] = 400314,
		[1004004] = 400305,
		[1004005] = 400339,
		[1004006] = 400300
	};

	private const int FlyUnlockSystemId = 3;

	private const int DefaultFlyUnlockLevel = 1;

	private const int LockedFlyUnlockLevel = int.MaxValue;

	private readonly Dictionary<int, ExplorationMapInfoData> m_exploreInfo = new Dictionary<int, ExplorationMapInfoData>();

	private readonly Dictionary<int, ExplorationMissionInfoData> m_missionInfo = new Dictionary<int, ExplorationMissionInfoData>();

	private readonly Dictionary<int, int> m_curSceneLevel = new Dictionary<int, int>();

	private readonly HashSet<int> m_missionCompleteMap = new HashSet<int>();

	private readonly ServerExplorationSync m_syncCache = new ServerExplorationSync();

	private bool m_hasInitSync;

	public void ReqWorldExploreReward(int mapId, Action callback = null)
	{
		CSUint32 data = new CSUint32
		{
			u32 = (uint)mapId
		};
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldMapExploreReward, data, (int errorCode, object msgData) =>
		{
			if (errorCode != 0)
			{
				callback?.Invoke();
			}
			else
			{
				MarkExploreRewardsClaimed(mapId);
				Dispatch(EWorldExploreStoreEvent.MapExploreReward);
				if (msgData is Rewards { rewards: not null } rewards && rewards.rewards.Count > 0)
				{
					ShowRewards(rewards);
				}
				callback?.Invoke();
			}
		}, isMask: false);
	}

	public void OnExplorationSync(int errorCode, SCExplorationSync data)
	{
		if (errorCode == 0 && data != null)
		{
			RspSyncExploration(data);
		}
	}

	public void RspSyncExploration(SCExplorationSync data)
	{
		m_syncCache.Populate(data);
		if (m_syncCache.IsEmpty)
		{
			return;
		}
		foreach (ExplorationMapInfoData item in m_syncCache.MapInfo)
		{
			ApplyMapInfoSync(item);
		}
		foreach (ExplorationMissionInfoData item2 in m_syncCache.MissionInfo)
		{
			m_missionInfo.set_Item(item2.explorationId, item2);
			s_trackedNewSproutValleySightMissions.TryGetValue(item2.explorationId, out var _);
		}
		if (!m_hasInitSync && (m_syncCache.Login || m_syncCache.MapInfo.Count > 0))
		{
			InitExploreServerData();
			m_hasInitSync = true;
		}
		CheckExploreLvChange(m_syncCache.MapInfo);
		CheckMissionStatusChange(m_syncCache.MissionInfo);
		Dispatch(EWorldExploreStoreEvent.ExplorationSync);
	}

	private void CheckMissionStatusChange(List<ExplorationMissionInfoData> missionInfoList)
	{
		if (!m_hasInitSync || missionInfoList == null || missionInfoList.Count == 0)
		{
			return;
		}
		foreach (ExplorationMissionInfoData missionInfo in missionInfoList)
		{
			if (!m_missionCompleteMap.Contains(missionInfo.explorationId) && missionInfo.complete)
			{
				m_missionCompleteMap.Add(missionInfo.explorationId);
				AzurWorld.FlymsgManager.Enqueue("exploreComplete_flyMsg", missionInfo);
				Dispatch(EWorldExploreStoreEvent.MapExploreMissionComplete, VarList.Get().AddObject(missionInfo));
			}
		}
	}

	private void CheckExploreLvChange(List<ExplorationMapInfoData> exploreInfoList)
	{
		if (!m_hasInitSync || exploreInfoList == null || exploreInfoList.Count == 0)
		{
			return;
		}
		foreach (ExplorationMapInfoData exploreInfo in exploreInfoList)
		{
			bool flag = exploreInfo.mapId == AzurWorld.Instance.CurWorldId;
			if (!m_curSceneLevel.TryGetValue(exploreInfo.mapId, out var value))
			{
				m_curSceneLevel.set_Item(exploreInfo.mapId, exploreInfo.lv);
				if (flag)
				{
					EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.RefreshForbidFlyArea);
				}
				continue;
			}
			if (exploreInfo.lv == value)
			{
				if (flag)
				{
					EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.RefreshForbidFlyArea);
				}
				continue;
			}
			int lockFlyLevel = GetLockFlyLevel(exploreInfo.mapId);
			if (flag || lockFlyLevel == exploreInfo.lv)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.RefreshForbidFlyArea);
			}
			if (lockFlyLevel == exploreInfo.lv)
			{
				AzurWorld.FlymsgManager.Enqueue("exploreFlyUnLock_flyMsg", exploreInfo.mapId);
			}
			m_curSceneLevel.set_Item(exploreInfo.mapId, exploreInfo.lv);
			AzurWorld.FlymsgManager.Enqueue("pageExplorationLevel", exploreInfo);
			Dispatch(EWorldExploreStoreEvent.MapExploreLvUp, VarList.Get().AddObject(exploreInfo));
		}
	}

	private void InitExploreServerData()
	{
		foreach (ExplorationMissionInfoData value in m_missionInfo.Values)
		{
			if (value.complete)
			{
				m_missionCompleteMap.Add(value.explorationId);
			}
		}
		m_curSceneLevel.Clear();
		if (m_exploreInfo.Count == 0)
		{
			foreach (KeyValuePair<int, TDExplore> item in TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance())
			{
				int regionid = item.Value.regionid;
				if (!m_curSceneLevel.ContainsKey(regionid))
				{
					m_curSceneLevel.set_Item(regionid, 0);
				}
			}
			return;
		}
		foreach (ExplorationMapInfoData value2 in m_exploreInfo.Values)
		{
			m_curSceneLevel.set_Item(value2.mapId, value2.lv);
		}
	}

	private void ShowRewards(Rewards rewards)
	{
		List<WorldRewardData> list = new List<WorldRewardData>();
		WorldHelper.GetRewardData(rewards, list);
		if (list.Count != 0)
		{
			WorldAdapter.ShowCommonRewardsWithShowType(list, 3);
		}
	}

	private void ApplyMapInfoSync(ExplorationMapInfoData incoming)
	{
		if (!m_exploreInfo.TryGetValue(incoming.mapId, out var value))
		{
			m_exploreInfo.set_Item(incoming.mapId, incoming);
			return;
		}
		value.lv = incoming.lv;
		value.exp = incoming.exp;
		value.time = incoming.time;
		if (incoming.rewards.Count <= 0)
		{
			return;
		}
		foreach (int reward in incoming.rewards)
		{
			if (!value.rewards.Contains(reward))
			{
				value.rewards.Add(reward);
			}
		}
	}

	private void MarkExploreRewardsClaimed(int mapId)
	{
		if (!m_exploreInfo.TryGetValue(mapId, out var value))
		{
			value = new ExplorationMapInfoData
			{
				mapId = mapId,
				lv = 0,
				exp = 0
			};
			m_exploreInfo.set_Item(mapId, value);
		}
		int num = Math.Max(0, value.lv);
		foreach (TDExploreMapReward item in TDExploreMapRewardTable.GetRewardsByMapId(mapId))
		{
			if (num >= item.exploreLevel && !value.rewards.Contains(item.id))
			{
				value.rewards.Add(item.id);
			}
		}
	}

	public int GetCurExplore(int sceneId)
	{
		if (GetExploreInfo(sceneId).time == 0)
		{
			return 0;
		}
		return 1;
	}

	public ExplorationMapInfoData GetExploreInfo(int sceneId)
	{
		foreach (KeyValuePair<int, ExplorationMapInfoData> item in m_exploreInfo)
		{
			if (item.Value.mapId == sceneId)
			{
				return item.Value;
			}
		}
		return new ExplorationMapInfoData
		{
			mapId = sceneId,
			lv = 0,
			exp = 0,
			time = 0
		};
	}

	public bool IsUnlocked(int sceneId)
	{
		ExplorationMapInfoData exploreInfo = GetExploreInfo(sceneId);
		int lockFlyLevel = GetLockFlyLevel(sceneId);
		return exploreInfo.lv >= lockFlyLevel;
	}

	public int GetLockFlyLevel(int sceneId)
	{
		List<TDExploreMapReward> rewardsByMapId = TDExploreMapRewardTable.GetRewardsByMapId(sceneId);
		if (rewardsByMapId == null || rewardsByMapId.Count == 0)
		{
			return 1;
		}
		foreach (TDExploreMapReward item in rewardsByMapId)
		{
			if (item.systemUnlock == 3)
			{
				return item.exploreLevel;
			}
		}
		return int.MaxValue;
	}

	public ExplorationMissionInfoData GetMissionInfoById(int missionId)
	{
		if (!m_missionInfo.TryGetValue(missionId, out var value))
		{
			return null;
		}
		return value;
	}

	public IReadOnlyDictionary<int, ExplorationMapInfoData> GetExploreAllInfo()
	{
		return m_exploreInfo;
	}

	public IReadOnlyDictionary<int, ExplorationMissionInfoData> GetExploreAllMission()
	{
		return m_missionInfo;
	}

	public bool GetExploreGotId(int id, int sceneId)
	{
		return GetExploreInfo(sceneId).rewards.Contains(id);
	}

	public bool GetExploreHaveRewards(IEnumerable<int> ids, int sceneId)
	{
		if (ids == null)
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>(GetExploreInfo(sceneId).rewards);
		foreach (int id in ids)
		{
			if (!hashSet.Contains(id) && HasRewardConfig(id))
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetExploreCanRewardIds(IEnumerable<int> ids, int sceneId)
	{
		List<int> list = new List<int>();
		if (ids == null)
		{
			return list;
		}
		HashSet<int> hashSet = new HashSet<int>(GetExploreInfo(sceneId).rewards);
		foreach (int id in ids)
		{
			if (!hashSet.Contains(id) && HasRewardConfig(id))
			{
				list.Add(id);
			}
		}
		return list;
	}

	private bool HasRewardConfig(int id)
	{
		TDExploreLevel data = TDBaseTable<TDExploreLevelTable, TDExploreLevel, int>.GetData(id, showErrorTips: false);
		if (data.rowOffset > 0 && !string.IsNullOrEmpty(data.reward))
		{
			return true;
		}
		TDExploreMapReward data2 = TDBaseTable<TDExploreMapRewardTable, TDExploreMapReward, int>.GetData(id, showErrorTips: false);
		if (data2.rowOffset > 0)
		{
			return !string.IsNullOrEmpty(data2.reward);
		}
		return false;
	}

	public static WorldExploreStore GetStore()
	{
		return StoreManager.GetStore<WorldExploreStore>();
	}

	public override void Initialize()
	{
		EventAdapter<EWorldExploreStoreEvent>.GetInstance();
	}

	public override void Clear()
	{
		m_exploreInfo.Clear();
		m_missionInfo.Clear();
		m_curSceneLevel.Clear();
		m_missionCompleteMap.Clear();
		m_hasInitSync = false;
	}

	public void Listen(EWorldExploreStoreEvent eventId, IEventDispatcher<EWorldExploreStoreEvent>.Listener listener)
	{
		EventAdapter<EWorldExploreStoreEvent>.GetInstance().Listen(eventId, listener);
	}

	public void UnListen(EWorldExploreStoreEvent eventId, IEventDispatcher<EWorldExploreStoreEvent>.Listener listener)
	{
		EventAdapter<EWorldExploreStoreEvent>.GetInstance().Cancel(eventId, listener);
	}

	private void Dispatch(EWorldExploreStoreEvent eventId, VarList args = null)
	{
		EventAdapter<EWorldExploreStoreEvent>.GetInstance().Dispatch(eventId, args);
	}
}
