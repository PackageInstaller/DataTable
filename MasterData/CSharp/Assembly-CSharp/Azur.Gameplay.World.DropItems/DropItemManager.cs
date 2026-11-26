using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Asset.GO;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Perf;
using Gameplay.UI.Manager.Reward;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.World;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.World.DropItems;

public class DropItemManager : BasePlay
{
	private Transform m_DropItemRoot;

	private Transform m_NormalRoot;

	private EnemyElementData m_CacheEnemyElement;

	private GOLoader m_Loader;

	private CommonPool<DropItemHandler> m_HandlePool;

	private static readonly Dictionary<DataConst.ResType, EDropItemPoolEnum> s_ResDropMap = new Dictionary<DataConst.ResType, EDropItemPoolEnum>
	{
		{
			DataConst.ResType.petEgg,
			EDropItemPoolEnum.Custom
		},
		{
			DataConst.ResType.pet,
			EDropItemPoolEnum.Crystal
		}
	};

	private const string ROOT_PATH = "Program/DropItem/pre_dropItemNode.prefab";

	private const string PREFAB_ITEM_PATH = "Program/DropItem/";

	private const int DROP_CACHE_SIZE = 10;

	private static readonly Dictionary<EDropItemPoolEnum, string> s_PrefabItemPath = new Dictionary<EDropItemPoolEnum, string>
	{
		{
			EDropItemPoolEnum.Normal,
			"pre_dropItem"
		},
		{
			EDropItemPoolEnum.Normal_N,
			"pre_dropItem_N"
		},
		{
			EDropItemPoolEnum.Normal_R,
			"pre_dropItem_R"
		},
		{
			EDropItemPoolEnum.Normal_SR,
			"pre_dropItem_SR"
		},
		{
			EDropItemPoolEnum.Normal_SSR,
			"pre_dropItem_SSR"
		},
		{
			EDropItemPoolEnum.Crystal,
			"pre_dropItem_Crystal"
		},
		{
			EDropItemPoolEnum.HomeExp,
			"pre_dropItem_HomeExp"
		},
		{
			EDropItemPoolEnum.ElementDust,
			"pre_dropItem_ElementDust"
		}
	};

	protected override void OnCreate()
	{
		if (!m_DropItemRoot)
		{
			bool flag = RuntimePerf.memoryLevel <= MemoryLevel.Low;
			m_Loader = PrefabManager.Instance.GetLoader("DropItemManager");
			m_Loader.UpdateSetting(GOLoaderSetting.Get(flag ? 4 : 10, 30, 10, 0, 60f));
			m_Loader.SpawnAsync("Program/DropItem/pre_dropItemNode.prefab", OnRootInstanceComplete, null, defaultActive: true, EAssetOperationModule.UI);
			m_HandlePool = CommonPool<DropItemHandler>.CreateInstance(new PoolSetting
			{
				maxCacheCount = 20
			});
			ListenNetMsg(CSProtoIDType.CSProtoFightReward, OnFightReward);
			ListenNetMsg(CSProtoIDType.CSProtoWorldObjInteract, OnWorldObjInteract);
		}
	}

	protected override void OnDispose()
	{
		m_CacheEnemyElement.isCached = false;
		m_Loader.Dispose();
		m_Loader = null;
		m_HandlePool = null;
		m_DropItemRoot = null;
		CancelNetMsg(CSProtoIDType.CSProtoFightReward, OnFightReward);
		CancelNetMsg(CSProtoIDType.CSProtoWorldObjInteract, OnWorldObjInteract);
	}

	public void DropRewardPrefab(Vector3 bornPosition, Rewards rewards, int dropSourceType = 0, int dropSourceToolType = 0, float height = 0f, int src = 0, uint[] dropIds = null, bool ignoreRewardUI = false)
	{
		List<DropItemData> itemDatas = AzurCollectionPool<List<DropItemData>, DropItemData>.Get();
		GetDropItems(rewards, height, ref itemDatas, dropIds);
		foreach (DropItemData item in itemDatas)
		{
			item.dropSourceType = (EDropSourceType)dropSourceType;
			item.dropSourceToolType = (EDropSourceToolType)dropSourceToolType;
			item.src = src;
			item.ignoreRewardUI = ignoreRewardUI;
			EDropItemPoolEnum dropItemType = item.dropItemType;
			if (dropItemType != EDropItemPoolEnum.HomeExp && dropItemType != EDropItemPoolEnum.Custom)
			{
				DropOnePrefab(bornPosition, item);
			}
		}
	}

	public void DropReward(Vector3 bornPosition, Rewards rewards, int dropSourceType = 0, int dropSourceToolType = 0, float height = 0f, int src = 0, uint[] dropIds = null, bool ignoreRewardUI = false)
	{
		List<DropItemData> itemDatas = AzurCollectionPool<List<DropItemData>, DropItemData>.Get();
		GetDropItems(rewards, height, ref itemDatas, dropIds);
		foreach (DropItemData item in itemDatas)
		{
			item.dropSourceType = (EDropSourceType)dropSourceType;
			item.dropSourceToolType = (EDropSourceToolType)dropSourceToolType;
			item.src = src;
			item.ignoreRewardUI = ignoreRewardUI;
			EDropItemPoolEnum dropItemType = item.dropItemType;
			if (dropItemType != EDropItemPoolEnum.HomeExp && dropItemType != EDropItemPoolEnum.Custom)
			{
				DropOnePrefab(bornPosition, item);
			}
		}
		AzurCollectionPool<List<DropItemData>, DropItemData>.Release(itemDatas);
	}

	public void DropElementDustReward(Vector3 bornPosition, Rewards rewards, int level = 0)
	{
		List<DropItemData> itemDatas = AzurCollectionPool<List<DropItemData>, DropItemData>.Get();
		GetDropItems(rewards, 0f, ref itemDatas);
		IReadOnlyList<int> readOnlyList = TDGameExtend.listVal(TDGameTable.GetData("ENEMY_LEVEL_DROP_SPLIT"));
		IReadOnlyList<int> readOnlyList2 = TDGameExtend.listVal(TDGameTable.GetData("ENEMY_LEVEL_STEP"));
		int num = 5;
		if (readOnlyList != null && readOnlyList2 != null)
		{
			num = readOnlyList.get_Item(0);
			for (int i = 0; i < readOnlyList2.Count; i++)
			{
				if (level <= readOnlyList2.get_Item(i))
				{
					num = readOnlyList.get_Item(i);
					break;
				}
			}
		}
		int[] array = new int[itemDatas.Count];
		int num2 = 0;
		while (num > 0)
		{
			array[num2]++;
			num2 = ((num2 != itemDatas.Count - 1) ? (num2 + 1) : 0);
			num--;
		}
		for (int j = 0; j < itemDatas.Count; j++)
		{
			DropItemData dropItemData = itemDatas.get_Item(j);
			dropItemData.dropSourceType = EDropSourceType.InteractNormal;
			dropItemData.dropSourceToolType = EDropSourceToolType.ToolNormal;
			dropItemData.dropItemType = EDropItemPoolEnum.ElementDust;
			dropItemData.splitNum = ((array[j] < dropItemData.itemNum) ? array[j] : dropItemData.itemNum);
			TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(dropItemData.itemId);
			if (data != null)
			{
				float floatVal = TDGameTable.GetData("ENEMY_LEVEL_DROP_HEIGHT").floatVal;
				DropOneElementDustPrefab(bornPosition + Vector3.up * floatVal, dropItemData, data.dropPrefab);
			}
		}
	}

	public void TryDropElementDustReward()
	{
		if (m_CacheEnemyElement.isCached)
		{
			DropElementDustReward(m_CacheEnemyElement.position, m_CacheEnemyElement.rewards, m_CacheEnemyElement.level);
			m_CacheEnemyElement.isCached = false;
		}
	}

	public void RecycleHandle(DropItemHandler handler)
	{
		handler.Dispose();
		m_HandlePool.Recycle(handler);
	}

	private void OnFightReward(int msgid, object protodata)
	{
		if (!(protodata is SCFightReward sCFightReward))
		{
			return;
		}
		AliveEntity aliveEntity = EntityManager.GetAliveEntityByUUID(sCFightReward.objId)?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		if (sCFightReward.elementRewards != null)
		{
			m_CacheEnemyElement.isCached = false;
			if (AzurWorld.PetCatchManagerMgr.IsPlayerInPetCatchState())
			{
				m_CacheEnemyElement.isCached = true;
				m_CacheEnemyElement.level = aliveEntity.data.level;
				m_CacheEnemyElement.position = aliveEntity.transform.position;
				m_CacheEnemyElement.rewards = sCFightReward.elementRewards;
			}
			else
			{
				DropElementDustReward(aliveEntity.transform.position, sCFightReward.elementRewards, aliveEntity.data.level);
			}
		}
		if (aliveEntity is MonsterEntity { data: not null } monsterEntity && monsterEntity.data.BelongGroup != null)
		{
			int objID = monsterEntity.data.BelongGroup.ObjID;
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(objID);
			if (worldMapUnit != null && worldMapUnit.ObjectType == EWorldObjectType.ChestEnemies)
			{
				Rewards rewards = new Rewards();
				rewards.rewards.AddRange(sCFightReward.rewards.rewards);
				DropReward(aliveEntity.transform.position, rewards, 0, 0, 0f, (int)rewards.src, null, ignoreRewardUI: true);
			}
		}
	}

	private void OnWorldObjInteract(int msgid, object protodata)
	{
		if (!(protodata is SCWorldMapObjInteract { objs: { } objs }))
		{
			return;
		}
		for (int i = 0; i < objs.Count; i++)
		{
			SCWorldMapObjInteract.WorldMapObjInteract worldMapObjInteract = objs.get_Item(i);
			OnGetReward(worldMapObjInteract.rewards, (int)worldMapObjInteract.interactType);
		}
		for (int j = 0; j < objs.Count; j++)
		{
			SCWorldMapObjInteract.WorldMapObjInteract worldMapObjInteract2 = objs.get_Item(j);
			if (worldMapObjInteract2.rewards != null && worldMapObjInteract2.rewards != null)
			{
				DropRewardPrefab(worldMapObjInteract2.pos.ToClientPos(), worldMapObjInteract2.rewards, (int)worldMapObjInteract2.interactType, worldMapObjInteract2.toolType, 0f, dropIds: worldMapObjInteract2.dropIds, src: (int)worldMapObjInteract2.rewards.src);
			}
		}
	}

	private void OnGetReward(Rewards rewards, int interactType)
	{
		if (rewards == null)
		{
			return;
		}
		Rewards rewards2 = null;
		if (rewards.rewards != null && rewards.rewards.Count > 0)
		{
			for (int num = rewards.rewards.Count - 1; num >= 0; num--)
			{
				Protocal.Cs.CommonItem commonItem = rewards.rewards.get_Item(num);
				if (commonItem.itemtype == 14 || commonItem.itemtype == 5)
				{
					if (rewards2 == null)
					{
						rewards2 = ProtoFactory.Get<Rewards>();
						rewards2.src = rewards.src;
					}
					rewards2.rewards.Add(rewards.rewards.get_Item(num));
					rewards.rewards.RemoveAt(num);
				}
			}
		}
		if (rewards2 != null)
		{
			AzurWorld.RewardManager.ShowReward(rewards2, isOne: false, new InteractType
			{
				interactSourcetype = interactType
			});
			ProtoFactory.Recycle(rewards2);
		}
	}

	private void OnRootInstanceComplete(uint instanceId, GameObject root)
	{
		m_DropItemRoot = root.transform;
		AzurWorld.Instance.SetGameObjectAttachToNode(root, "[Node-Cache]");
		m_DropItemRoot.Reset();
		m_NormalRoot = m_DropItemRoot.Find("dropItemRoot");
		m_NormalRoot.position = Vector3.zero;
	}

	private void GetElementDustAsync(Vector3 bornPosition, DropItemData data, string particleName, Action<DropItemData> collectCallback = null)
	{
		DropItemHandler dropItemHandler = m_HandlePool.Get();
		dropItemHandler.Init(data, bornPosition, collectCallback, m_NormalRoot, FreeDropItem, particleName);
		if (!s_PrefabItemPath.TryGetValue(data.dropItemType, out var value))
		{
			value = data.dropItemType.ToString();
		}
		string assetPath = "Program/DropItem/" + value + ".prefab";
		m_Loader.SpawnAsync(assetPath, dropItemHandler.OnGet, m_NormalRoot, defaultActive: true, EAssetOperationModule.UI);
	}

	public void GetDropItemAsync(Vector3 bornPosition, DropItemData data, Action<uint, GameObject> spawnCallback = null, Action<DropItemData> collectCallback = null)
	{
		DropItemHandler dropItemHandler = m_HandlePool.Get();
		dropItemHandler.Init(data, bornPosition, collectCallback, m_NormalRoot, FreeDropItem);
		if (!s_PrefabItemPath.TryGetValue(data.dropItemType, out var value))
		{
			value = data.dropItemType.ToString();
		}
		string assetPath = "Program/DropItem/" + value + ".prefab";
		m_Loader.SpawnAsync(assetPath, (Action<uint, GameObject>)Delegate.Combine(new Action<uint, GameObject>(dropItemHandler.OnGet), spawnCallback), m_NormalRoot, defaultActive: true, EAssetOperationModule.UI);
	}

	private void FreeDropItem(GameObject go)
	{
		if (go.TryGetComponent<DropItem>(out var component))
		{
			component.Reset2Cache();
			component.cacheFlag = true;
			m_Loader.Recycle(component.gameObject);
		}
	}

	private void DropOneElementDustPrefab(Vector3 bornPosition, DropItemData data, string particleNma)
	{
		int splitNum = data.splitNum;
		if (splitNum > 1)
		{
			for (int i = 0; i < splitNum - 1; i++)
			{
				GetElementDustAsync(bornPosition, data, particleNma);
			}
		}
		GetElementDustAsync(bornPosition, data, particleNma, DoOneRewardDropEnd);
	}

	private void DropOnePrefab(Vector3 bornPosition, DropItemData data)
	{
		int splitNum = data.splitNum;
		if (splitNum > 1)
		{
			for (int i = 0; i < splitNum - 1; i++)
			{
				if (i + 1 < data.itemNum)
				{
					GetDropItemAsync(bornPosition, data);
				}
			}
		}
		GetDropItemAsync(bornPosition, data, null, DoOneRewardDropEnd);
	}

	public void DoOneRewardDropEnd(DropItemData data)
	{
		if (!data.ignoreRewardUI)
		{
			WorldAdapter.DoOneRewardDropEnd(data.guid, data.itemId, data.itemNum, (int)data.itemType, (int)data.dropSourceType, (int)data.dropSourceToolType, data.src);
		}
	}

	private EDropItemPoolEnum GetDropItemType(DataConst.ResType itemType, int quality)
	{
		if (s_ResDropMap.TryGetValue(itemType, out var value))
		{
			return value;
		}
		return (EDropItemPoolEnum)quality;
	}

	private bool GetDropItems(Rewards rewards, float height, ref List<DropItemData> itemDatas, uint[] dropIds = null)
	{
		itemDatas.Clear();
		for (int i = 0; i < rewards.rewards.Count; i++)
		{
			DropItemData dropItemData = new DropItemData();
			dropItemData.time = 0.1f;
			dropItemData.height = height;
			dropItemData.guid = rewards.rewards.get_Item(i).guid;
			dropItemData.itemId = (int)rewards.rewards.get_Item(i).itemid;
			dropItemData.itemNum = (int)rewards.rewards.get_Item(i).itemnum;
			dropItemData.moreItemNum = (int)rewards.rewards.get_Item(i).moreItemnum;
			dropItemData.itemType = (DataConst.ResType)rewards.rewards.get_Item(i).itemtype;
			dropItemData.quality = WorldAdapter.GetItemQuality((int)rewards.rewards.get_Item(i).itemtype, dropItemData.itemId);
			dropItemData.dropItemType = GetDropItemType(dropItemData.itemType, dropItemData.quality);
			dropItemData.itemNum += dropItemData.moreItemNum;
			dropItemData.splitNum = 0;
			if (dropIds != null)
			{
				for (int j = 0; j < dropIds.Length; j++)
				{
					List<int> list = AzurCollectionPool<List<int>, int>.Get();
					TDDropTable.TryGetDropList((int)dropIds[j], list);
					if (list != null)
					{
						for (int k = 0; k < list.Count; k++)
						{
							TDDrop data = TDBaseTable<TDDropTable, TDDrop, int>.GetData(list.get_Item(k));
							if (data.itemId == dropItemData.itemId)
							{
								dropItemData.splitNum += data.splitNum;
							}
						}
					}
					AzurCollectionPool<List<int>, int>.Release(list);
				}
			}
			itemDatas.Add(dropItemData);
		}
		return true;
	}

	public DropItemData GetDropItemData(Protocal.Cs.CommonItem reward, float height = 0f, uint[] dropIds = null)
	{
		DropItemData dropItemData = new DropItemData();
		dropItemData.time = 0.1f;
		dropItemData.height = height;
		dropItemData.guid = reward.guid;
		dropItemData.itemId = (int)reward.itemid;
		dropItemData.itemNum = (int)reward.itemnum;
		dropItemData.moreItemNum = (int)reward.moreItemnum;
		dropItemData.itemType = (DataConst.ResType)reward.itemtype;
		dropItemData.quality = WorldAdapter.GetItemQuality((int)reward.itemtype, dropItemData.itemId);
		dropItemData.dropItemType = GetDropItemType(dropItemData.itemType, dropItemData.quality);
		dropItemData.itemNum += dropItemData.moreItemNum;
		dropItemData.splitNum = 0;
		if (dropIds != null)
		{
			for (int i = 0; i < dropIds.Length; i++)
			{
				List<int> list = AzurCollectionPool<List<int>, int>.Get();
				TDDropTable.TryGetDropList((int)dropIds[i], list);
				if (list != null)
				{
					for (int j = 0; j < list.Count; j++)
					{
						TDDrop data = TDBaseTable<TDDropTable, TDDrop, int>.GetData(list.get_Item(j));
						if (data.itemId == dropItemData.itemId)
						{
							dropItemData.splitNum += data.splitNum;
						}
					}
				}
				AzurCollectionPool<List<int>, int>.Release(list);
			}
		}
		return dropItemData;
	}
}
