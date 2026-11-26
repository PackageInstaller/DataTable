using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.Timeline;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public static class PetDuelSettlementTimelineHelper
{
	private static TimelineModule s_Timeline;

	private static readonly HashSet<EntityHandle> s_HiddenEntities = new HashSet<EntityHandle>();

	private static bool s_PreloadPending;

	private static ulong s_LoadedHeroGuid;

	private const string InitStateName = "Detail";

	public static void PreloadSettlementTimeline(Action onLoaded = null)
	{
		if (s_Timeline != null && !s_PreloadPending && s_Timeline.IsInitialized && s_LoadedHeroGuid != 0L && s_LoadedHeroGuid == GetActualDuelHeroGuid())
		{
			HideDuelEntities();
			onLoaded?.Invoke();
			return;
		}
		Dispose();
		HideDuelEntities();
		if (!TryInitTimeline(GetActualDuelHeroGuid(), onLoaded))
		{
			onLoaded?.Invoke();
		}
		else
		{
			s_PreloadPending = true;
		}
	}

	public static void PlaySettlementTimeline(Action onLoaded = null)
	{
		if (s_Timeline != null && !s_PreloadPending && s_Timeline.IsInitialized && s_LoadedHeroGuid != 0L && s_LoadedHeroGuid == GetActualDuelHeroGuid())
		{
			HideDuelEntities();
			onLoaded?.Invoke();
		}
		else
		{
			Dispose();
			HideDuelEntities();
			TryInitTimeline(GetActualDuelHeroGuid(), onLoaded);
		}
	}

	public static void SetVisible(bool visible)
	{
		if (visible)
		{
			s_Timeline?.SetVisible(visible: true);
			s_Timeline?.ForcePlay("Detail");
		}
		else
		{
			s_Timeline?.SetVisible(visible: false);
		}
	}

	private static void HideDuelEntities()
	{
		EntityManager.Walk_Unsafe((EntityHandle entityHandle) =>
		{
			HideEntity(entityHandle);
			return false;
		});
	}

	private static void HideEntity(EntityHandle entityHandle)
	{
		if (entityHandle != null && entityHandle.IsValid())
		{
			AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
			if (entity != null && s_HiddenEntities.Add(entityHandle))
			{
				entity.SetActive(active: false, EntityVisibleData.EEntityVisibleSourceType.PetDuelSettlement);
			}
		}
	}

	public static bool TryGetSettleRootPosition(out Vector3 position)
	{
		position = Vector3.zero;
		EntityHandle entityHandle = AzurWorld.KiboDuelSystemMgr?.GetMyPlayerControllingEntity() ?? AzurWorld.KiboDuelArenaMgr?.GetMyPlayerControllingEntity();
		if (entityHandle != null && entityHandle.IsValid())
		{
			Entity entity = entityHandle.entity;
			if (entity?.transform != null)
			{
				position = entity.transform.position;
				return true;
			}
		}
		KiboDuelSceneData kiboDuelSceneData = AzurWorld.KiboDuelArenaMgr?.GetMapData();
		if (kiboDuelSceneData != null)
		{
			Vector3 endPos = kiboDuelSceneData.GetEndPos(KiboDuelDefine.SelfCamp);
			if (endPos != Vector3.zero)
			{
				position = endPos;
				return true;
			}
		}
		return false;
	}

	private static ulong GetActualDuelHeroGuid()
	{
		EntityHandle entityHandle = AzurWorld.KiboDuelSystemMgr?.GetMyPlayerControllingEntity() ?? AzurWorld.KiboDuelArenaMgr?.GetMyPlayerControllingEntity();
		if (entityHandle != null && entityHandle.IsValid())
		{
			AliveData data = entityHandle.GetData<AliveData>();
			if (data != null && data.UUID != 0L)
			{
				return data.UUID;
			}
		}
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		if (store != null)
		{
			if (store.curHeroGuid != 0L)
			{
				return store.curHeroGuid;
			}
			if (store.curPetDuelHeroGuid != 0L)
			{
				return store.curPetDuelHeroGuid;
			}
		}
		return AzurWorld.heroMgr.GetDefaultHeroGuid();
	}

	private static bool TryInitTimeline(ulong guid, Action onAllLoaded)
	{
		if (guid == 0L)
		{
			return false;
		}
		HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(guid);
		if (hero == null)
		{
			return false;
		}
		int configId = hero.configId;
		int sex = (int)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex;
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(guid, configId));
		if (data.clothingid == 0)
		{
			return false;
		}
		string[] uiperform = data.uiperform;
		string text = ((uiperform != null) ? uiperform[0] : null);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		bool flag = TryGetSettleRootPosition(out var position);
		s_Timeline = new TimelineModule();
		s_Timeline.InitTimeline(new InitLoadParams
		{
			StateConfigPath = "UI/Hero/timeline_hero_stateMachine.asset",
			TimelinePath = text,
			InitState = "Detail",
			MainActor = new ActorLoadSpec
			{
				AssetType = EAssetType.Actor,
				HeroConfigId = configId,
				HeroGuid = guid,
				Sex = sex
			}
		}, OnLoadCompleted);
		if (flag)
		{
			s_Timeline.SetRootPosition(position);
		}
		s_LoadedHeroGuid = guid;
		return true;
		void OnLoadCompleted()
		{
			s_PreloadPending = false;
			onAllLoaded?.Invoke();
		}
	}

	public static void Dispose()
	{
		s_PreloadPending = false;
		s_LoadedHeroGuid = 0uL;
		foreach (EntityHandle s_HiddenEntity in s_HiddenEntities)
		{
			s_HiddenEntity.GetEntity<AliveEntity>()?.SetActive(active: true, EntityVisibleData.EEntityVisibleSourceType.PetDuelSettlement);
		}
		s_HiddenEntities.Clear();
		if (s_Timeline != null)
		{
			s_Timeline.Destroy();
			s_Timeline = null;
		}
	}
}
