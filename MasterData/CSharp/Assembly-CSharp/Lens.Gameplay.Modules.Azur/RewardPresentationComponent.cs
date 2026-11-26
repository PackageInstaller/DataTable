using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units;
using Azur.Gameplay.World.DropItems;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.World;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class RewardPresentationComponent : AzurUnitComponent
{
	private const float UPDATE_INTERVAL = 0.0625f;

	private float m_RewardSpawnDuration = -1f;

	private int m_RewardSpawnCurveId = -1;

	private RewardSpawnCurveSetting m_RewardSpawnCurveSetting;

	private bool m_IsCurveDirty;

	private AnimationCurve m_RewardSpawnCurve;

	private RewardPresentationState m_State;

	private Vector3 m_DropPosition;

	private List<DropItemData> m_DropItemDataList;

	private List<int> m_ShowUiDropIndexList;

	private int m_NextDropItemIndex;

	private int m_NextShowUiDropItemIndexIndex;

	private int m_NextShowUiDropItemIndex = -1;

	private float m_SpawnStartTime;

	private float m_SpawnEndTime;

	private HashSet<int> m_NotCreatedDropIndexSet;

	private HashSet<int> m_NotFlyReadyDropIndexSet;

	private Dictionary<int, DropItem> m_DropItemDict;

	private int m_TimerId = -1;

	public const string REWARD_SPAWN_CURVE_SETTING_FILE_PATH = "Config/World/Reward/RewardSpawnCurveSetting.asset";

	public Action onRewardControlOver { get; set; }

	public float rewardSpawnDuration => m_RewardSpawnDuration;

	public int rewardCurveId => m_RewardSpawnCurveId;

	public RewardSpawnCurveSetting rewardSpawnCurveSetting
	{
		get
		{
			if (m_RewardSpawnCurveSetting == null)
			{
				AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<RewardSpawnCurveSetting>("Config/World/Reward/RewardSpawnCurveSetting.asset", EAssetOperationModule.World);
				m_RewardSpawnCurveSetting = assetOperation.GetAsset<RewardSpawnCurveSetting>();
				assetOperation.Dispose();
			}
			return m_RewardSpawnCurveSetting;
		}
	}

	public AnimationCurve rewardSpawnCurve
	{
		get
		{
			if (!m_IsCurveDirty)
			{
				return m_RewardSpawnCurve;
			}
			m_IsCurveDirty = false;
			if (rewardSpawnCurveSetting.curveDict.TryGetValue(m_RewardSpawnCurveId, out var value))
			{
				m_RewardSpawnCurve = value;
			}
			else
			{
				m_RewardSpawnCurve = null;
			}
			return m_RewardSpawnCurve;
		}
	}

	public void SetRewardSpawnDuration(float duration)
	{
		m_RewardSpawnDuration = duration;
	}

	public void UpdateRewardCurveId(int newCurveId)
	{
		if (m_RewardSpawnCurveId != newCurveId)
		{
			m_RewardSpawnCurveId = newCurveId;
			m_IsCurveDirty = true;
		}
	}

	protected override void OnCreate()
	{
		m_RewardSpawnDuration = -1f;
		m_RewardSpawnCurveId = -1;
		m_IsCurveDirty = false;
		m_State = RewardPresentationState.Default;
		m_TimerId = -1;
	}

	protected override void OnDispose()
	{
		m_RewardSpawnCurveSetting = null;
		m_RewardSpawnCurve = null;
		ClearItemDatas();
		ClearTimer();
	}

	public void DropReward(Vector3 bornPosition, Rewards rewards, int dropSourceType = 0, int dropSourceToolType = 0, float height = 0f, int src = 0, uint[] dropIds = null, bool ignoreRewardUI = false)
	{
		if (m_RewardSpawnDuration <= 0f)
		{
			AzurWorld.DropItemMgr.DropReward(bornPosition, rewards, dropSourceType, dropSourceToolType, height, src, dropIds, ignoreRewardUI);
			onRewardControlOver();
			return;
		}
		if (m_State != RewardPresentationState.Default)
		{
			MJLog.LogError("不允许同一掉落组件同时进行两个有爆出时长的掉落", ELogModule.World);
			return;
		}
		m_State = RewardPresentationState.Spawning;
		m_DropPosition = bornPosition;
		CreateItemDatas(rewards, dropSourceType, dropSourceToolType, height, src, dropIds, ignoreRewardUI);
		if (m_DropItemDataList.Count == 0)
		{
			onRewardControlOver();
			return;
		}
		m_NextDropItemIndex = 0;
		m_NextShowUiDropItemIndexIndex = 0;
		m_NextShowUiDropItemIndex = ((m_ShowUiDropIndexList.Count > 0) ? m_ShowUiDropIndexList.get_Item(0) : (-1));
		m_SpawnStartTime = TimeManager.globalTime;
		m_SpawnEndTime = m_SpawnStartTime + m_RewardSpawnDuration;
		m_TimerId = TimerMgr.instance.Repeat(UpdateCb, 0.0625f);
	}

	private void CreateItemDatas(Rewards rewards, int dropSourceType = 0, int dropSourceToolType = 0, float height = 0f, int src = 0, uint[] dropIds = null, bool ignoreRewardUI = false)
	{
		if (m_DropItemDataList != null)
		{
			m_DropItemDataList.Clear();
		}
		else
		{
			m_DropItemDataList = AzurCollectionPool<List<DropItemData>, DropItemData>.Get();
		}
		if (m_ShowUiDropIndexList != null)
		{
			m_ShowUiDropIndexList.Clear();
		}
		else
		{
			m_ShowUiDropIndexList = AzurCollectionPool<List<int>, int>.Get();
		}
		if (m_NotCreatedDropIndexSet != null)
		{
			m_NotCreatedDropIndexSet.Clear();
		}
		else
		{
			m_NotCreatedDropIndexSet = AzurCollectionPool<HashSet<int>, int>.Get();
		}
		if (m_NotFlyReadyDropIndexSet != null)
		{
			m_NotFlyReadyDropIndexSet.Clear();
		}
		else
		{
			m_NotFlyReadyDropIndexSet = AzurCollectionPool<HashSet<int>, int>.Get();
		}
		if (m_DropItemDict != null)
		{
			m_DropItemDict.Clear();
		}
		else
		{
			m_DropItemDict = AzurCollectionPool<Dictionary<int, DropItem>, KeyValuePair<int, DropItem>>.Get();
		}
		int num = 0;
		for (int i = 0; i < rewards.rewards.Count; i++)
		{
			DropItemData dropItemData = AzurWorld.DropItemMgr.GetDropItemData(rewards.rewards.get_Item(i), height, dropIds);
			dropItemData.dropSourceType = (EDropSourceType)dropSourceType;
			dropItemData.dropSourceToolType = (EDropSourceToolType)dropSourceToolType;
			dropItemData.src = src;
			dropItemData.ignoreRewardUI = ignoreRewardUI;
			if (dropItemData.dropItemType != EDropItemPoolEnum.HomeExp && dropItemData.dropItemType != EDropItemPoolEnum.ElementDust)
			{
				m_ShowUiDropIndexList.Add(num);
				int num2 = Mathf.Max(Mathf.Min(dropItemData.itemNum, dropItemData.splitNum), 1);
				for (int j = 0; j < num2; j++)
				{
					m_DropItemDataList.Add(dropItemData);
					m_NotCreatedDropIndexSet.Add(num);
					num++;
				}
			}
		}
	}

	private void UpdateCb(float deltaTime)
	{
		if (m_State == RewardPresentationState.Spawning)
		{
			Update_Spawning();
		}
	}

	private void Update_Spawning()
	{
		float globalTime = TimeManager.globalTime;
		int count = m_DropItemDataList.Count;
		int num;
		if (globalTime >= m_SpawnEndTime)
		{
			if (m_NotCreatedDropIndexSet.Count == 0)
			{
				SwitchToWaiting();
			}
			num = count;
		}
		else
		{
			float num2 = Mathf.InverseLerp(m_SpawnStartTime, m_SpawnEndTime, globalTime);
			if (rewardSpawnCurve != null)
			{
				num2 = rewardSpawnCurve.Evaluate(num2);
			}
			num = Mathf.FloorToInt(Mathf.Lerp(0f, count, num2));
		}
		for (int i = m_NextDropItemIndex; i < num; i++)
		{
			int itemIndex = i;
			if (i == m_NextShowUiDropItemIndex)
			{
				AzurWorld.DropItemMgr.GetDropItemAsync(m_DropPosition, m_DropItemDataList.get_Item(i), spawnCallback, AzurWorld.DropItemMgr.DoOneRewardDropEnd);
				m_NextShowUiDropItemIndexIndex++;
				m_NextShowUiDropItemIndex = ((m_NextShowUiDropItemIndexIndex < m_ShowUiDropIndexList.Count) ? m_ShowUiDropIndexList.get_Item(m_NextShowUiDropItemIndexIndex) : (-1));
			}
			else
			{
				AzurWorld.DropItemMgr.GetDropItemAsync(m_DropPosition, m_DropItemDataList.get_Item(i), spawnCallback);
			}
			void spawnCallback(uint instanceId, GameObject go)
			{
				OnDropItemCreated(itemIndex, instanceId, go);
			}
		}
		m_NextDropItemIndex = num;
	}

	private void OnDropItemCreated(int itemIndex, uint instanceId, GameObject go)
	{
		m_NotCreatedDropIndexSet.Remove(itemIndex);
		m_NotFlyReadyDropIndexSet.Add(itemIndex);
		DropItem component = go.GetComponent<DropItem>();
		component.LockFollow(() =>
		{
			OnItemFlyReady(itemIndex);
		});
		component.onItemReleased = () =>
		{
			OnItemReleased(itemIndex);
		};
		m_DropItemDict.Add(itemIndex, component);
	}

	private void OnItemFlyReady(int itemIndex)
	{
		m_NotFlyReadyDropIndexSet.Remove(itemIndex);
		if (m_State == RewardPresentationState.Waiting && m_NotFlyReadyDropIndexSet.Count == 0)
		{
			SwitchToFlying();
		}
	}

	private void OnItemReleased(int itemIndex)
	{
		m_NotFlyReadyDropIndexSet.Remove(itemIndex);
		m_DropItemDict.Remove(itemIndex);
		if (m_State == RewardPresentationState.Waiting && m_NotFlyReadyDropIndexSet.Count == 0)
		{
			SwitchToFlying();
		}
	}

	private void SwitchToWaiting()
	{
		m_State = RewardPresentationState.Waiting;
		if (m_NotFlyReadyDropIndexSet.Count == 0)
		{
			SwitchToFlying();
		}
	}

	private void SwitchToFlying()
	{
		m_State = RewardPresentationState.Flying;
		if (m_DropItemDict != null)
		{
			foreach (DropItem value in m_DropItemDict.Values)
			{
				value.UnLockFollow();
			}
		}
		onRewardControlOver?.Invoke();
	}

	private void ClearItemDatas()
	{
		if (m_DropItemDataList != null)
		{
			AzurCollectionPool<List<DropItemData>, DropItemData>.Release(m_DropItemDataList);
			m_DropItemDataList = null;
		}
		if (m_ShowUiDropIndexList != null)
		{
			AzurCollectionPool<List<int>, int>.Release(m_ShowUiDropIndexList);
			m_ShowUiDropIndexList = null;
		}
		if (m_NotCreatedDropIndexSet != null)
		{
			AzurCollectionPool<HashSet<int>, int>.Release(m_NotCreatedDropIndexSet);
		}
		if (m_NotFlyReadyDropIndexSet != null)
		{
			AzurCollectionPool<HashSet<int>, int>.Release(m_NotFlyReadyDropIndexSet);
		}
		if (m_DropItemDict != null)
		{
			SwitchToFlying();
			AzurCollectionPool<Dictionary<int, DropItem>, KeyValuePair<int, DropItem>>.Release(m_DropItemDict);
			m_DropItemDict = null;
		}
	}

	private void ClearTimer()
	{
		if (m_TimerId > 0)
		{
			TimerMgr.instance.Stop(m_TimerId);
		}
	}
}
