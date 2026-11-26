using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.World.Service.Map;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.Setting;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Map;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.MapManager;

public class MapManager : BasePlay<EMapEvent>
{
	private struct FilterMarkReward
	{
		public int id;

		public int type;

		public int quality;
	}

	private enum TrackKiboRequestMode
	{
		OpenBigMap,
		FocusOpenedMap,
		BigWorldTarget,
		NextNode
	}

	private enum WorldBorthposPointType
	{
		Birth = 1,
		Transfer,
		DisplayPoint
	}

	private sealed class TrackKiboRequestContext
	{
		public int petId;

		public uint ts;

		public TrackKiboRequestMode mode;

		public int currentNodeId;

		public bool catalogSession;
	}

	private sealed class CollectionItemNodeQuery
	{
		public MapManager mapManager;

		public int sceneId;

		public int worldCollectionId;

		public List<TDWorldmap> worldMaps;

		public Action<List<MapNodeBase>> callback;

		private bool m_Finished;

		public void OnQueryFinished(EObjectCompleteQueryResult result)
		{
			if (m_Finished)
			{
				return;
			}
			m_Finished = true;
			List<TDWorldmap> list = worldMaps;
			Action<List<MapNodeBase>> action = callback;
			MapManager mapManager = this.mapManager;
			worldMaps = null;
			callback = null;
			this.mapManager = null;
			try
			{
				if (result == EObjectCompleteQueryResult.Failed)
				{
					action?.Invoke(null);
					return;
				}
				List<MapNodeBase> list2 = mapManager.CreateCollectionItemNodes(sceneId, worldCollectionId, list);
				if (action != null)
				{
					action(list2);
				}
				else
				{
					ReleaseMapNodeList(list2);
				}
			}
			finally
			{
				if (list != null)
				{
					AzurCollectionPool<List<TDWorldmap>, TDWorldmap>.Release(list);
				}
			}
		}
	}

	private bool m_lockMap;

	private bool m_lockInit;

	private bool m_enableMark = true;

	private HashSet<int> m_checkEnemyGroupExist = new HashSet<int>();

	private List<int> fixedEntries = new List<int>();

	private Dictionary<mapSievingType, Func<int, bool, List<MapNodeBase>>> _mapKeyPair = new Dictionary<mapSievingType, Func<int, bool, List<MapNodeBase>>>();

	private readonly Dictionary<int, int> _bossNodeSceneIdCache = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _kiboDuelGroupParamBySpawnerIdCache = new Dictionary<int, int>();

	private bool _kiboDuelGroupParamCacheInitialized;

	private readonly Dictionary<uint, TrackKiboRequestContext> _pendingTrackKiboRequests = new Dictionary<uint, TrackKiboRequestContext>();

	private uint _trackKiboRequestTsSeed;

	private readonly HashSet<mapSievingType> _noMaskNode = new HashSet<mapSievingType>
	{
		mapSievingType.transfer,
		mapSievingType.task,
		mapSievingType.taskNpc,
		mapSievingType.mythicalPet,
		mapSievingType.kiboGroup,
		mapSievingType.boss,
		mapSievingType.subTransfer,
		mapSievingType.monsterBoss,
		mapSievingType.journey,
		mapSievingType.manyKiboAppear
	};

	private readonly Dictionary<mapSievingType, int> _canTelePortNode = new Dictionary<mapSievingType, int>
	{
		{
			mapSievingType.transfer,
			1
		},
		{
			mapSievingType.dungeon,
			1
		},
		{
			mapSievingType.dungeonBoss,
			1
		},
		{
			mapSievingType.entrustTaskNpc,
			1
		},
		{
			mapSievingType.kiboDuelPvp,
			1
		},
		{
			mapSievingType.subTransfer,
			1
		},
		{
			mapSievingType.boss,
			1
		},
		{
			mapSievingType.monsterBoss,
			1
		}
	};

	private readonly HashSet<int> _hiddenMapEffects = new HashSet<int>();

	private bool m_wasRidingMount;

	private static readonly Dictionary<string, int> _mapSandwich = new Dictionary<string, int>
	{
		{ "pageBigMap", 1 },
		{ "pageWorldAreaMap", 2 }
	};

	private Dictionary<int, string> _revMapSandwich;

	private LuaTable _sceneStore = LuaShitManager.GetTable("L_SceneStore");

	private const int KiboHabitatFixedSpawnerObjectType = 50;

	private const int KiboHabitatRandomSpawnerObjectType = 51;

	private LuaTable m_SceneStore = LuaShitManager.GetTable("L_SceneStore");

	private static readonly Dictionary<mapSievingType, Func<MapNodeBase>> SpecialMapNodeCreator = new Dictionary<mapSievingType, Func<MapNodeBase>>
	{
		{
			mapSievingType.transfer,
			() =>
			{
				MapTransferNode mapTransferNode = ClassManager.Get<MapTransferNode>();
				mapTransferNode.type = 2;
				return mapTransferNode;
			}
		},
		{
			mapSievingType.npc,
			() =>
			{
				MapNpcNode mapNpcNode = ClassManager.Get<MapNpcNode>();
				mapNpcNode.type = 3;
				return mapNpcNode;
			}
		},
		{
			mapSievingType.kiboDuel,
			() =>
			{
				MapKiboDuelNode mapKiboDuelNode = ClassManager.Get<MapKiboDuelNode>();
				mapKiboDuelNode.type = 18;
				return mapKiboDuelNode;
			}
		},
		{
			mapSievingType.collection,
			() =>
			{
				MapCollectionNode mapCollectionNode = ClassManager.Get<MapCollectionNode>();
				mapCollectionNode.type = 9;
				return mapCollectionNode;
			}
		},
		{
			mapSievingType.dungeon,
			() =>
			{
				MapDungeonNode mapDungeonNode = ClassManager.Get<MapDungeonNode>();
				mapDungeonNode.type = 10;
				return mapDungeonNode;
			}
		},
		{
			mapSievingType.dynamicDungeon,
			() =>
			{
				MapDynamicDungeonNode mapDynamicDungeonNode = ClassManager.Get<MapDynamicDungeonNode>();
				mapDynamicDungeonNode.type = 12;
				return mapDynamicDungeonNode;
			}
		},
		{
			mapSievingType.boss,
			() =>
			{
				MapBossNode mapBossNode = ClassManager.Get<MapBossNode>();
				mapBossNode.type = 11;
				return mapBossNode;
			}
		},
		{
			mapSievingType.kiboGroup,
			() =>
			{
				MapKiboNode mapKiboNode = ClassManager.Get<MapKiboNode>();
				mapKiboNode.type = 42;
				return mapKiboNode;
			}
		},
		{
			mapSievingType.dungeonBoss,
			() =>
			{
				MapBossNode mapBossNode = ClassManager.Get<MapBossNode>();
				mapBossNode.type = 15;
				return mapBossNode;
			}
		},
		{
			mapSievingType.homeArea,
			() =>
			{
				MapHomeAreaNode mapHomeAreaNode = ClassManager.Get<MapHomeAreaNode>();
				mapHomeAreaNode.type = 17;
				return mapHomeAreaNode;
			}
		},
		{
			mapSievingType.kiboHabitat,
			() =>
			{
				MapKiboHabitatNode mapKiboHabitatNode = ClassManager.Get<MapKiboHabitatNode>();
				mapKiboHabitatNode.type = 20;
				return mapKiboHabitatNode;
			}
		},
		{
			mapSievingType.wildBuffBuild,
			() =>
			{
				MapWildBuffBuildNode mapWildBuffBuildNode = ClassManager.Get<MapWildBuffBuildNode>();
				mapWildBuffBuildNode.type = 21;
				return mapWildBuffBuildNode;
			}
		},
		{
			mapSievingType.explore,
			() =>
			{
				MapExploreNode mapExploreNode = ClassManager.Get<MapExploreNode>();
				mapExploreNode.type = 23;
				return mapExploreNode;
			}
		},
		{
			mapSievingType.challenge,
			() =>
			{
				MapChallengeNode mapChallengeNode = ClassManager.Get<MapChallengeNode>();
				mapChallengeNode.type = 22;
				return mapChallengeNode;
			}
		},
		{
			mapSievingType.eliteBoss,
			() =>
			{
				MapEliteBossNode mapEliteBossNode = ClassManager.Get<MapEliteBossNode>();
				mapEliteBossNode.type = 26;
				return mapEliteBossNode;
			}
		},
		{
			mapSievingType.rebornDoor,
			() =>
			{
				MapRebornDoorNode mapRebornDoorNode = ClassManager.Get<MapRebornDoorNode>();
				mapRebornDoorNode.type = 28;
				return mapRebornDoorNode;
			}
		},
		{
			mapSievingType.task,
			() =>
			{
				MapTaskNode mapTaskNode = ClassManager.Get<MapTaskNode>();
				mapTaskNode.type = 33;
				return mapTaskNode;
			}
		},
		{
			mapSievingType.journey,
			() =>
			{
				MapJourneyNode mapJourneyNode = ClassManager.Get<MapJourneyNode>();
				mapJourneyNode.type = 43;
				return mapJourneyNode;
			}
		},
		{
			mapSievingType.taskNpc,
			() =>
			{
				MapTaskNpcNode mapTaskNpcNode = ClassManager.Get<MapTaskNpcNode>();
				mapTaskNpcNode.type = 34;
				return mapTaskNpcNode;
			}
		},
		{
			mapSievingType.areaBlock,
			() =>
			{
				MapAreaBlockNode mapAreaBlockNode = ClassManager.Get<MapAreaBlockNode>();
				mapAreaBlockNode.type = 36;
				return mapAreaBlockNode;
			}
		},
		{
			mapSievingType.miniAreaBlock,
			() =>
			{
				MapMiniAreaBlockNode mapMiniAreaBlockNode = ClassManager.Get<MapMiniAreaBlockNode>();
				mapMiniAreaBlockNode.type = 37;
				return mapMiniAreaBlockNode;
			}
		},
		{
			mapSievingType.areaMask,
			() =>
			{
				MapAreaMaskNode mapAreaMaskNode = ClassManager.Get<MapAreaMaskNode>();
				mapAreaMaskNode.type = 38;
				return mapAreaMaskNode;
			}
		},
		{
			mapSievingType.areaBoundary,
			() =>
			{
				MapAreaBoundaryNode mapAreaBoundaryNode = ClassManager.Get<MapAreaBoundaryNode>();
				mapAreaBoundaryNode.type = 39;
				return mapAreaBoundaryNode;
			}
		},
		{
			mapSievingType.sceneBorderTransfer,
			() =>
			{
				MapSceneBorderTransferNode mapSceneBorderTransferNode = ClassManager.Get<MapSceneBorderTransferNode>();
				mapSceneBorderTransferNode.type = 16;
				return mapSceneBorderTransferNode;
			}
		},
		{
			mapSievingType.specialPet,
			() =>
			{
				MapSpecialPetNode mapSpecialPetNode = ClassManager.Get<MapSpecialPetNode>();
				mapSpecialPetNode.type = 99;
				return mapSpecialPetNode;
			}
		},
		{
			mapSievingType.homeTrace,
			() =>
			{
				MapHomeTraceNode mapHomeTraceNode = ClassManager.Get<MapHomeTraceNode>();
				mapHomeTraceNode.type = 98;
				return mapHomeTraceNode;
			}
		},
		{
			mapSievingType.entrustTaskNpc,
			() =>
			{
				MapEntrustTaskNode mapEntrustTaskNode = ClassManager.Get<MapEntrustTaskNode>();
				mapEntrustTaskNode.type = 19;
				return mapEntrustTaskNode;
			}
		},
		{
			mapSievingType.mythicalPet,
			() =>
			{
				MapMythicalPetNode mapMythicalPetNode = ClassManager.Get<MapMythicalPetNode>();
				mapMythicalPetNode.type = 97;
				return mapMythicalPetNode;
			}
		},
		{
			mapSievingType.mapCollectionItem,
			() =>
			{
				MapCollectionItemNode mapCollectionItemNode = ClassManager.Get<MapCollectionItemNode>();
				mapCollectionItemNode.type = 100;
				return mapCollectionItemNode;
			}
		},
		{
			mapSievingType.mapFxEffect,
			() =>
			{
				MapFxEffectNode mapFxEffectNode = ClassManager.Get<MapFxEffectNode>();
				mapFxEffectNode.type = 101;
				return mapFxEffectNode;
			}
		},
		{
			mapSievingType.manyKiboAppear,
			() =>
			{
				MapManyKiboAppearNode mapManyKiboAppearNode = ClassManager.Get<MapManyKiboAppearNode>();
				mapManyKiboAppearNode.type = 102;
				return mapManyKiboAppearNode;
			}
		},
		{
			mapSievingType.kiboEgg,
			() =>
			{
				MapKiboEggNode mapKiboEggNode = ClassManager.Get<MapKiboEggNode>();
				mapKiboEggNode.type = 91;
				return mapKiboEggNode;
			}
		},
		{
			mapSievingType.areaLevel,
			() =>
			{
				MapAreaLevelNode mapAreaLevelNode = ClassManager.Get<MapAreaLevelNode>();
				mapAreaLevelNode.type = 40;
				return mapAreaLevelNode;
			}
		},
		{
			mapSievingType.kiboduelGroup,
			() =>
			{
				MapKiboDuelGroupNode mapKiboDuelGroupNode = ClassManager.Get<MapKiboDuelGroupNode>();
				mapKiboDuelGroupNode.type = 5;
				return mapKiboDuelGroupNode;
			}
		},
		{
			mapSievingType.abbys,
			() =>
			{
				MapAbbysNode mapAbbysNode = ClassManager.Get<MapAbbysNode>();
				mapAbbysNode.type = 201;
				return mapAbbysNode;
			}
		},
		{
			mapSievingType.kiboDuelPvp,
			() =>
			{
				MapKiboDuelPvpCenterNode mapKiboDuelPvpCenterNode = ClassManager.Get<MapKiboDuelPvpCenterNode>();
				mapKiboDuelPvpCenterNode.type = 41;
				return mapKiboDuelPvpCenterNode;
			}
		},
		{
			mapSievingType.subTransfer,
			() =>
			{
				MapSubTransferNode mapSubTransferNode = ClassManager.Get<MapSubTransferNode>();
				mapSubTransferNode.type = 44;
				return mapSubTransferNode;
			}
		},
		{
			mapSievingType.monsterBoss,
			() =>
			{
				MapMonsterBossNode mapMonsterBossNode = ClassManager.Get<MapMonsterBossNode>();
				mapMonsterBossNode.type = 96;
				return mapMonsterBossNode;
			}
		},
		{
			mapSievingType.oculus,
			() =>
			{
				MapOculusNode mapOculusNode = ClassManager.Get<MapOculusNode>();
				mapOculusNode.type = 90;
				return mapOculusNode;
			}
		}
	};

	private MapStore m_mapStore => StoreManager.GetStore<MapStore>();

	public MapStore mapStore => StoreManager.GetStore<MapStore>();

	public void getCurNodeTargetTracing()
	{
		m_mapStore.GetCurNodeTargetTracing();
	}

	public MapStore GetMapStore()
	{
		return StoreManager.GetStore<MapStore>();
	}

	public void SetMapEffectVisible(int effectId, bool visible)
	{
		if (effectId > 0)
		{
			if (visible)
			{
				_hiddenMapEffects.Remove(effectId);
			}
			else
			{
				_hiddenMapEffects.Add(effectId);
			}
			if (UIManager.IsPageShowed("pageBigMap"))
			{
				UIManager.GetPage<PageBigMap>("pageBigMap")?.RefreshMapFxEffectNodes();
			}
		}
	}

	public void setMapEffectVisible(int effectId, bool visible)
	{
		SetMapEffectVisible(effectId, visible);
	}

	public bool GetMapEffectVisible(int effectId)
	{
		if (effectId > 0)
		{
			return !_hiddenMapEffects.Contains(effectId);
		}
		return false;
	}

	public bool getMapEffectVisible(int effectId)
	{
		return GetMapEffectVisible(effectId);
	}

	protected override void OnCreate()
	{
		_mapKeyPair.Clear();
		_mapKeyPair.Add(mapSievingType.mapFxEffect, GetAllFxEffectNode);
		_mapKeyPair.Add(mapSievingType.npc, GetAllNpcNode);
		_mapKeyPair.Add(mapSievingType.transfer, GetAllTransferNode);
		_mapKeyPair.Add(mapSievingType.collection, GetAllCollectionNode);
		_mapKeyPair.Add(mapSievingType.task, GetAllTaskNode);
		_mapKeyPair.Add(mapSievingType.taskNpc, GetAllTaskNpcNode);
		_mapKeyPair.Add(mapSievingType.dynamicDungeon, GetAllDynamicDungeonNode);
		_mapKeyPair.Add(mapSievingType.homeArea, GetAllHomeAreaNode);
		_mapKeyPair.Add(mapSievingType.specialPet, GetAllSpecialPetNode);
		_mapKeyPair.Add(mapSievingType.homeTrace, GetAllHomeTraceNode);
		_mapKeyPair.Add(mapSievingType.mythicalPet, GetAllMythicalPetNode);
		_mapKeyPair.Add(mapSievingType.manyKiboAppear, GetAllManyKiboAppearNode);
		_mapKeyPair.Add(mapSievingType.wildBuffBuild, GetAllWildBuffBuildNode);
		_mapKeyPair.Add(mapSievingType.explore, GetCurTrackExploreNode);
		_mapKeyPair.Add(mapSievingType.kiboGroup, GetCurMapTrackKiboNode);
		_mapKeyPair.Add(mapSievingType.abbys, GetAllAbbysNode);
		_mapKeyPair.Add(mapSievingType.subTransfer, GetAllSubTransferNode);
		_mapKeyPair.Add(mapSievingType.kiboduelGroup, GetAllKiboDuelNode);
		base.OnCreate();
		RegisterNetListener();
		Initialize();
	}

	protected override void OnDispose()
	{
		Dispose();
		base.OnDispose();
	}

	private void Initialize()
	{
		MapCollectionTraceFlow.Initialize();
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnKibossEnterMapRange, OnEvent_KibossEnterMapRange);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnKibossExitMapRange, OnEvent_KibossExitMapRange);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.MonsterInEnterBattleRangeChange, OnBossEnterBattleRange);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.ServerDataSync, OnMapObjectServerDataSync);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSpecialMonsterDataRemove, OnEvent_SpecialMonsterDataRemove);
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockUpdated);
		m_wasRidingMount = IsPlayerRidingMount();
		AzurWorld.mountMgr.RegisterEvent(EMountEvent.EMountChangeMount, OnMountChangeMount);
	}

	private new void Dispose()
	{
		MapCollectionTraceFlow.Dispose();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnKibossEnterMapRange, OnEvent_KibossEnterMapRange);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnKibossExitMapRange, OnEvent_KibossExitMapRange);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.MonsterInEnterBattleRangeChange, OnBossEnterBattleRange);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.ServerDataSync, OnMapObjectServerDataSync);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSpecialMonsterDataRemove, OnEvent_SpecialMonsterDataRemove);
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockUpdated);
		AzurWorld.mountMgr.UnregisterEvent(EMountEvent.EMountChangeMount, OnMountChangeMount);
	}

	private static bool IsPlayerRidingMount()
	{
		if (AzurWorld.mountMgr.GetRideMountId() == 0L)
		{
			return MountUtil.IsRidingLocalMount();
		}
		return true;
	}

	private void OnMountChangeMount(EMountEvent id, VarList args)
	{
		bool flag = IsPlayerRidingMount();
		if (m_wasRidingMount && !flag)
		{
			m_mapStore.DisposeBattleExploreTrace();
		}
		m_wasRidingMount = flag;
	}

	private void OnSystemUnlockUpdated(ESystemUnlockEvent id, VarList args)
	{
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshByTypeNodes);
	}

	private void OnPlayableStateChanged(EWorldEvent id, VarList args)
	{
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshByTypeNodes);
	}

	private void OnMapObjectServerDataSync(EWorldObjectEvent id, VarList args)
	{
		int num = ((args != null && args.count > 0) ? args.GetInt(0) : 0);
		if (IsRefreshByTypeNodeObject(num))
		{
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshByTypeNodes);
		}
		if (IsBossOrMonsterBossObject(num))
		{
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshBossNode, VarList.Get() < num);
		}
		bool flag = num > 0 && AzurWorld.service.map.IsObjectActive(num);
		if (num > 0 && !flag)
		{
			if (!m_mapStore.TryHandleTrackedKiboObjectInactive(num) && !m_mapStore.TryHandleTrackedCollectionObjectInactive(num))
			{
				m_mapStore.TryDisposeNodeTargetIfTracingWorldMapId(num);
			}
			m_mapStore.RemoveBattleExploreTraceByWorldMapId(num);
		}
		else if (num > 0)
		{
			m_mapStore.TryHandleTrackedKiboObjectInactive(num);
			m_mapStore.TryRemoveInvalidBattleExploreTraceForWorldMapId(num);
		}
		if (num > 0 && AzurWorld.service.map.IsObjectComplete(num))
		{
			m_mapStore.DisposeExploreNodeTargetByWorldMapId(num);
		}
	}

	private void OnEvent_SpecialMonsterDataRemove(EWorldEvent id, VarList args)
	{
		int num = ((args != null && args.count > 0) ? args.GetInt(0) : 0);
		if (num > 0)
		{
			m_mapStore.TryDisposeNodeTargetIfTracingWorldMapId(num, 99);
			m_mapStore.RemoveBattleExploreTraceByWorldMapId(num);
		}
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshSpecialPetNode);
	}

	private bool IsBossOrMonsterBossObject(int worldMapId)
	{
		if (worldMapId <= 0)
		{
			return false;
		}
		if (_bossNodeSceneIdCache.TryGetValue(worldMapId, out var value))
		{
			return value > 0;
		}
		foreach (KeyValuePair<int, TDWorldFilterMark> item in TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance())
		{
			TDWorldFilterMark value2 = item.Value;
			if (value2.showIf == 0 && value2.worldmapId == worldMapId && (value2.markType == 11 || value2.markType == 96 || value2.markType == 15))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsRefreshByTypeNodeObject(int worldMapId)
	{
		if (worldMapId <= 0)
		{
			return false;
		}
		if (TDWorldmapTable.IsDynamicObject(worldMapId))
		{
			WorldMapObjCfgData dynamicData = AzurWorld.service.map.GetDynamicData(worldMapId);
			if (dynamicData.spawnerId == 0)
			{
				return false;
			}
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(dynamicData.spawnerId);
			if (data == null)
			{
				return false;
			}
			if (data.objectType == 31)
			{
				return true;
			}
			foreach (int item in WorldFilterMarkByTypeMarkTypes.ByTypeSet)
			{
				HashSet<int> objectTypesByMarkType = TDPlayableTrackTable.GetObjectTypesByMarkType(item);
				if (objectTypesByMarkType != null && objectTypesByMarkType.Contains(data.objectType))
				{
					return true;
				}
			}
			return false;
		}
		TDWorldmap? dataNullable = TDWorldmapTable.GetDataNullable(worldMapId, AzurWorld.Instance.CurWorldId);
		if (!dataNullable.HasValue || dataNullable.Value.id == 0)
		{
			return false;
		}
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(dataNullable.Value.spawnerId);
		if (data2 == null)
		{
			return false;
		}
		foreach (int item2 in WorldFilterMarkByTypeMarkTypes.ByTypeSet)
		{
			HashSet<int> objectTypesByMarkType2 = TDPlayableTrackTable.GetObjectTypesByMarkType(item2);
			if (objectTypesByMarkType2 != null && objectTypesByMarkType2.Contains(data2.objectType))
			{
				return true;
			}
		}
		return false;
	}

	public int GetVaildSceneId(int sceneId)
	{
		if (sceneId <= 0)
		{
			return AzurWorld.Instance.CurWorldId;
		}
		return sceneId;
	}

	public MapBuilderData CreateMapData(int areaId, bool isMini = false)
	{
		return new MapBuilderData(areaId, isMini);
	}

	private static bool TryParseLuaSize(object sizeArg, out Vector2 size)
	{
		size = Vector2.zero;
		if (sizeArg == null)
		{
			return false;
		}
		if (!(sizeArg is Vector2 vector))
		{
			if (!(sizeArg is LuaTable luaTable))
			{
				if (sizeArg is IList { Count: >=2 } list)
				{
					try
					{
						size = new Vector2(Convert.ToSingle(list.get_Item(0)), Convert.ToSingle(list.get_Item(1)));
						return size.x > 0f && size.y > 0f;
					}
					catch
					{
						return false;
					}
				}
				return false;
			}
			try
			{
				object obj2 = luaTable.Get<object>(1);
				object obj3 = luaTable.Get<object>(2);
				if (obj2 == null || obj3 == null)
				{
					return false;
				}
				size = new Vector2(Convert.ToSingle(obj2), Convert.ToSingle(obj3));
				return size.x > 0f && size.y > 0f;
			}
			catch
			{
				return false;
			}
		}
		size = vector;
		return true;
	}

	public MapBuilderData createMapData(int areaId)
	{
		return CreateMapData(areaId);
	}

	public MapBuilderData createMapData(int areaId, bool isMini)
	{
		return CreateMapData(areaId, isMini);
	}

	public MapBuilderData createMapData(int areaId, bool isMini, object sizeArg)
	{
		if (TryParseLuaSize(sizeArg, out var size))
		{
			return new MapBuilderData(areaId, size, isMini);
		}
		return CreateMapData(areaId, isMini);
	}

	public MapBuilder CreateMapBuilder(MapBuilderData mapBuilderData)
	{
		return new MapBuilder(mapBuilderData, null);
	}

	public MapBuilder createMapBuilder(MapBuilderData mapBuilderData)
	{
		return CreateMapBuilder(mapBuilderData);
	}

	public List<MapNodeBase> GetMapNodeList(int sceneId, Dictionary<mapSievingType, int> filterNode, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		foreach (KeyValuePair<mapSievingType, Func<int, bool, List<MapNodeBase>>> item in _mapKeyPair)
		{
			if (filterNode == null || !filterNode.ContainsKey(item.Key))
			{
				List<MapNodeBase> collection = item.Value(sceneId, isBigMap);
				list.AddRange(collection);
			}
		}
		return list;
	}

	public Dictionary<mapSievingType, List<MapNodeBase>> GetMapNodeDic(int sceneId, bool isBigMap = false)
	{
		Dictionary<mapSievingType, List<MapNodeBase>> dictionary = new Dictionary<mapSievingType, List<MapNodeBase>>();
		foreach (KeyValuePair<mapSievingType, Func<int, bool, List<MapNodeBase>>> item in _mapKeyPair)
		{
			List<MapNodeBase> value = item.Value(sceneId, isBigMap);
			dictionary.Add(item.Key, value);
		}
		int curTraceCollectionId = StoreManager.GetStore<MapStore>().GetCurTraceCollectionId();
		if (!isBigMap && curTraceCollectionId > 0)
		{
			dictionary.Add(mapSievingType.mapCollectionItem, GetCurMapCollectionItemNode(sceneId, curTraceCollectionId));
		}
		return dictionary;
	}

	public List<MapNodeBase> GetMapNodeListByType(int sceneId, mapSievingType type, bool isBigMap = false)
	{
		if (sceneId < 0)
		{
			sceneId = AzurWorld.Instance.CurWorldId;
		}
		List<MapNodeBase> list = new List<MapNodeBase>();
		if (_mapKeyPair.ContainsKey(type))
		{
			list.AddRange(_mapKeyPair.get_Item(type)(sceneId, isBigMap));
		}
		return list;
	}

	public List<MapNodeBase> GetMapNodeListByMarkType(int sceneId, mapSievingType markType, bool isBigMap = false)
	{
		if (sceneId < 0)
		{
			sceneId = AzurWorld.Instance.CurWorldId;
		}
		List<MapNodeBase> result = new List<MapNodeBase>();
		if (ShouldSkipNpcNodeMarkType(markType, isBigMap))
		{
			return result;
		}
		List<WorldFilterMarkNodeData> listDataByType = TDWorldFilterMarkTable.GetListDataByType(sceneId, (int)markType);
		for (int i = 0; i < listDataByType.Count; i++)
		{
			TryAppendNpcMapNode(result, listDataByType.get_Item(i), sceneId);
		}
		return result;
	}

	private void EnsureKiboDuelGroupParamCache()
	{
		if (_kiboDuelGroupParamCacheInitialized)
		{
			return;
		}
		_kiboDuelGroupParamCacheInitialized = true;
		_kiboDuelGroupParamBySpawnerIdCache.Clear();
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		if (store == null)
		{
			return;
		}
		foreach (KeyValuePair<int, TDKiboDuel> item in TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance())
		{
			TDKiboDuel value = item.Value;
			if (value.id == 0 || value.worldSpawnerId == 0)
			{
				continue;
			}
			int groupIDByLevel = store.GetGroupIDByLevel(value.id);
			if (groupIDByLevel == 0)
			{
				continue;
			}
			if (_kiboDuelGroupParamBySpawnerIdCache.TryGetValue(value.worldSpawnerId, out var value2))
			{
				if (value2 == groupIDByLevel)
				{
				}
			}
			else
			{
				_kiboDuelGroupParamBySpawnerIdCache.Add(value.worldSpawnerId, groupIDByLevel);
			}
		}
	}

	private int ResolveMapNodeParam(mapSievingType markType, TDWorldFilterMark tdFilterMark, TDWorldmap worldTpl)
	{
		if (markType != mapSievingType.kiboduelGroup || tdFilterMark.param > 0 || worldTpl.id == 0 || worldTpl.spawnerId == 0)
		{
			return tdFilterMark.param;
		}
		EnsureKiboDuelGroupParamCache();
		if (_kiboDuelGroupParamBySpawnerIdCache.TryGetValue(worldTpl.spawnerId, out var value))
		{
			return value;
		}
		return tdFilterMark.param;
	}

	private bool HasKiboDuelGroupInteract(TDWorldmap worldTpl, int expectedGroupId)
	{
		if (worldTpl.id == 0 || worldTpl.spawnerId == 0)
		{
			return false;
		}
		IReadOnlyList<int> getInteractList = worldTpl.GetInteractList;
		if (getInteractList != null && getInteractList.Count > 0)
		{
			List<List<string>> listListStr = Singleton<TableMgr>.Instance.GetListListStr(worldTpl.interactOverrideParamsVStr);
			return TryMatchKiboDuelGroupInteract(getInteractList, listListStr, expectedGroupId);
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldTpl.spawnerId);
		if (data == null)
		{
			return false;
		}
		return TryMatchKiboDuelGroupInteract(data.GetIneractOps(), data.GetIneractParams(), expectedGroupId);
	}

	private bool TryMatchKiboDuelGroupInteract(IReadOnlyList<int> interactIds, IReadOnlyList<List<string>> interactParams, int expectedGroupId)
	{
		if (interactIds == null || interactIds.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < interactIds.Count; i++)
		{
			TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(interactIds.get_Item(i));
			if (data == null || data.interactAction != 70)
			{
				continue;
			}
			string interactOverrideParam = GetInteractOverrideParam(data, interactParams, i);
			if (!string.IsNullOrEmpty(interactOverrideParam))
			{
				string[] array = interactOverrideParam.Split('|');
				if (array.Length != 0 && int.TryParse(array[0], out var result) && result == expectedGroupId)
				{
					return true;
				}
			}
		}
		return false;
	}

	private string GetInteractOverrideParam(TDWorldInteract interactTpl, IReadOnlyList<List<string>> interactParams, int index)
	{
		List<string> list = ((interactParams != null && index < interactParams.Count) ? interactParams.get_Item(index) : null);
		if (list == null || list.Count == 0)
		{
			return string.Empty;
		}
		int num = 0;
		if (interactTpl.interactAction < 10000 && list.Count > 1)
		{
			num = 1;
		}
		if (list.Count <= num)
		{
			return string.Empty;
		}
		return list.get_Item(num);
	}

	private static bool ShouldSkipNpcNodeMarkType(mapSievingType markType, bool isBigMap)
	{
		if (markType != mapSievingType.transfer && markType != mapSievingType.subTransfer && markType != mapSievingType.dynamicDungeon && markType != mapSievingType.sceneBorderTransfer && markType != mapSievingType.collection && markType != mapSievingType.homeArea && markType != mapSievingType.specialPet && markType != mapSievingType.homeTrace && markType != mapSievingType.mythicalPet && markType != mapSievingType.wildBuffBuild && !((markType == mapSievingType.explore) & isBigMap) && !((markType == mapSievingType.challenge) & isBigMap) && !((markType == mapSievingType.wumi) & isBigMap) && !((markType == mapSievingType.oculus) & isBigMap))
		{
			return markType == mapSievingType.abbys;
		}
		return true;
	}

	private void TryAppendNpcMapNode(List<MapNodeBase> result, WorldFilterMarkNodeData nodeData, int sceneId)
	{
		TDWorldFilterMark filterMark = nodeData.filterMark;
		mapSievingType markType = (mapSievingType)filterMark.markType;
		bool flag = markType == mapSievingType.kiboEgg || filterMark.id == 9601 || filterMark.id == 9602;
		if (filterMark.icon == null || filterMark.icon.Length == 0)
		{
			return;
		}
		MapNodeBase mapNodeBase = CreateMapNode(flag ? mapSievingType.kiboEgg : markType);
		if (mapNodeBase == null)
		{
			MJLog.LogError("创建MapNode失败，markType:{0}, filterMarkId:{1}", markType, filterMark.id);
			return;
		}
		TDWorldmap? dataNullable = TDWorldmapTable.GetDataNullable(nodeData.worldmapId, sceneId);
		bool flag2 = TDWorldmapTable.IsDynamicObject(nodeData.worldmapId);
		WorldMapObjCfgData worldMapObjCfgData = default;
		if (flag2)
		{
			worldMapObjCfgData = ((sceneId == AzurWorld.Instance.CurWorldId) ? AzurWorld.service.map.GetDynamicData(nodeData.worldmapId) : AzurWorld.service.map.GetRemoteDynamicData(sceneId, nodeData.worldmapId));
			if (worldMapObjCfgData.spawnerId == 0)
			{
				ClassManager.Free(mapNodeBase);
				return;
			}
		}
		else if (!dataNullable.HasValue || dataNullable.Value.id == 0)
		{
			ClassManager.Free(mapNodeBase);
			return;
		}
		int posId = filterMark.posId;
		if (flag)
		{
			int dynamicRefreshPosId = worldMapObjCfgData.dynamicRefreshPosId;
			if (dynamicRefreshPosId <= 0)
			{
				ClassManager.Free(mapNodeBase);
				return;
			}
			mapNodeBase.id = dynamicRefreshPosId;
			mapNodeBase.isUnlock = true;
			TDWorldRebornPos data = TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetData(dynamicRefreshPosId);
			if (data.rowOffset == 0)
			{
				ClassManager.Free(mapNodeBase);
				return;
			}
			mapNodeBase.configPos = data.position.ToVec3();
		}
		else if (posId == 0)
		{
			mapNodeBase.id = (flag2 ? nodeData.worldmapId : dataNullable.Value.id);
		}
		else
		{
			mapNodeBase.birthPosId = posId;
			mapNodeBase.id = posId;
			if (TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(posId) == null)
			{
				MJLog.LogError("worldFilterMark表中id为{0}的posId:{1}有问题", filterMark.id, posId);
				mapNodeBase.isUnlock = false;
			}
			else
			{
				try
				{
					mapNodeBase.isUnlock = _sceneStore.DoFunc<int, bool>("getPointIsUnlock", posId);
				}
				catch (Exception ex)
				{
					MJLog.LogError("调用getPointIsUnlock失败，birthPosId:{0}, 错误:{1}", posId, ex.Message);
					mapNodeBase.isUnlock = false;
				}
			}
		}
		if (!flag)
		{
			mapNodeBase.configPos = (flag2 ? worldMapObjCfgData.pos : dataNullable.Value.Position);
		}
		mapNodeBase.iconPath = filterMark.icon[0];
		if (!flag && filterMark.iconBg != null && filterMark.iconBg.Length != 0)
		{
			mapNodeBase.iconBg = filterMark.iconBg[0];
		}
		mapNodeBase.filterMarkId = filterMark.id;
		mapNodeBase.bossPosId = filterMark.bossPosId;
		mapNodeBase.bossType = filterMark.bossType;
		mapNodeBase.SetName(filterMark.name.value);
		mapNodeBase.SetDesc(filterMark.des.value);
		mapNodeBase.sceneId = sceneId;
		mapNodeBase.SetRewardShow(filterMark.rewardShow);
		int num = (flag2 ? filterMark.param : ResolveMapNodeParam(markType, filterMark, dataNullable.Value));
		if (markType == mapSievingType.kiboduelGroup && num <= 0)
		{
			ClassManager.Free(mapNodeBase);
			return;
		}
		if (markType == mapSievingType.kiboduelGroup && !flag2 && !HasKiboDuelGroupInteract(dataNullable.Value, num))
		{
			ClassManager.Free(mapNodeBase);
			return;
		}
		if (mapNodeBase is MapKiboDuelGroupNode mapKiboDuelGroupNode)
		{
			mapKiboDuelGroupNode.isSelectByKiboDuel = false;
		}
		mapNodeBase.param = num;
		mapNodeBase.worldMapId = nodeData.worldmapId;
		result.Add(mapNodeBase);
	}

	public List<MapNodeBase> GetAllNpcNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> result = new List<MapNodeBase>();
		List<WorldFilterMarkNodeData> listDataForNpcBySceneId = TDWorldFilterMarkTable.GetListDataForNpcBySceneId(sceneId);
		if (listDataForNpcBySceneId != null)
		{
			foreach (WorldFilterMarkNodeData item in listDataForNpcBySceneId)
			{
				TDWorldFilterMark filterMark = item.filterMark;
				if (!ShouldSkipNpcNodeMarkType((mapSievingType)filterMark.markType, isBigMap))
				{
					TryAppendNpcMapNode(result, item, sceneId);
				}
			}
		}
		return result;
	}

	public List<MapNodeBase> GetAllTransferNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		List<TDWorldFilterMark> listDataBySceneId = TDWorldFilterMarkTable.GetListDataBySceneId(sceneId, 2);
		if (listDataBySceneId != null)
		{
			foreach (TDWorldFilterMark item in listDataBySceneId)
			{
				if (item.icon == null || item.icon.Length == 0)
				{
					MJLog.LogError("worldFilterMark表中id为{0}的icon字段为空，跳过该传送点", item.id);
					continue;
				}
				TDWorldmap data = TDWorldmapTable.GetData(item.worldmapId, sceneId);
				if (!(data != null))
				{
					continue;
				}
				int posId = item.posId;
				if (!(CreateMapNode(mapSievingType.transfer) is MapTransferNode mapTransferNode))
				{
					MJLog.LogError("创建MapTransferNode失败，filterMarkId:{0}", item.id);
					continue;
				}
				mapTransferNode.id = posId;
				mapTransferNode.iconPath = item.icon[0];
				mapTransferNode.SetName(item.name.value);
				mapTransferNode.SetDesc(item.des.value);
				mapTransferNode.filterMarkId = item.id;
				mapTransferNode.sceneId = sceneId;
				mapTransferNode.SetWorldMapId(item.worldmapId);
				try
				{
					mapTransferNode.isUnlock = _sceneStore.DoFunc<int, bool>("getPointIsUnlock", posId);
				}
				catch (Exception ex)
				{
					MJLog.LogError("调用getPointIsUnlock失败，birthPosId:{0}, 错误:{1}", posId, ex.Message);
					mapTransferNode.isUnlock = false;
				}
				mapTransferNode.birthPosId = posId;
				mapTransferNode.configPos = data.Position;
				list.Add(mapTransferNode);
			}
		}
		return list;
	}

	public List<MapNodeBase> GetAllSubTransferNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		List<TDWorldFilterMark> listDataBySceneId = TDWorldFilterMarkTable.GetListDataBySceneId(sceneId, 44);
		if (listDataBySceneId != null)
		{
			foreach (TDWorldFilterMark item in listDataBySceneId)
			{
				if (item.icon == null || item.icon.Length == 0)
				{
					MJLog.LogError("worldFilterMark表中id为{0}的icon字段为空，跳过该次级传送点", item.id);
					continue;
				}
				TDWorldmap data = TDWorldmapTable.GetData(item.worldmapId, sceneId);
				if (!(data != null))
				{
					continue;
				}
				int posId = item.posId;
				if (!(CreateMapNode(mapSievingType.subTransfer) is MapSubTransferNode mapSubTransferNode))
				{
					MJLog.LogError("创建MapSubTransferNode失败，filterMarkId:{0}", item.id);
					continue;
				}
				mapSubTransferNode.id = posId;
				mapSubTransferNode.iconPath = item.icon[0];
				mapSubTransferNode.SetName(item.name.value);
				mapSubTransferNode.SetDesc(item.des.value);
				mapSubTransferNode.filterMarkId = item.id;
				mapSubTransferNode.sceneId = sceneId;
				mapSubTransferNode.SetWorldMapId(item.worldmapId);
				try
				{
					mapSubTransferNode.isUnlock = _sceneStore.DoFunc<int, bool>("getPointIsUnlock", posId);
				}
				catch (Exception ex)
				{
					MJLog.LogError("调用getPointIsUnlock失败，birthPosId:{0}, 错误:{1}", posId, ex.Message);
					mapSubTransferNode.isUnlock = false;
				}
				mapSubTransferNode.birthPosId = posId;
				mapSubTransferNode.configPos = data.Position;
				list.Add(mapSubTransferNode);
			}
		}
		return list;
	}

	public List<MapNodeBase> GetAllCollectionNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		foreach (KeyValuePair<int, int> item in StoreManager.GetStore<HomeStore>().WorldCollectModule.GetCollectionObjByScene(sceneId))
		{
			int key = item.Key;
			TDWorldmap data = TDWorldmapTable.GetData(key, sceneId);
			if (data == null)
			{
				MJLog.LogError("当前场景{0}, worldMapId = {1}不存在, 请检查home_collection_world表worldMapObjectUnfixed字段", sceneId, key);
				continue;
			}
			int filterMark = data.filterMark;
			if (filterMark != 0)
			{
				TDWorldFilterMark data2 = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(filterMark);
				if (data2 == null)
				{
					MJLog.LogError("当前场景{0}采集建筑id {1}对应的filterMarkId{2}不存在", sceneId, key, filterMark);
					continue;
				}
				MapCollectionNode mapCollectionNode = CreateMapNode(mapSievingType.collection) as MapCollectionNode;
				mapCollectionNode.id = key;
				mapCollectionNode.filterMarkId = filterMark;
				mapCollectionNode.configPos = data.Position;
				mapCollectionNode.sceneId = sceneId;
				mapCollectionNode.SetName(data2.name.value);
				mapCollectionNode.configData = data;
				mapCollectionNode.SetCollectionId(item.Value);
				list.Add(mapCollectionNode);
			}
		}
		return list;
	}

	public List<MapNodeBase> GetAllTaskNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		foreach (TraceInfoBase item in AzurWorld.TaskMgr.GetTaskTraceInfosBySceneId(sceneId, isBigMap))
		{
			int taskId = item.TaskId;
			bool flag = AzurWorld.TaskMgr.CheckTaskNodeMutexOccupiedByOther(taskId);
			bool flag2 = isBigMap && AzurWorld.TaskMgr.IsForceShowTaskOnBigMap(taskId);
			if (flag && !flag2)
			{
				continue;
			}
			TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
			if (data == null)
			{
				MJLog.LogError("获取任务配置失败，taskId:{0}", taskId);
				continue;
			}
			bool flag3 = item.CanTrace();
			bool flag4 = item.IsNpcAppearCondMet();
			if (!((isBigMap & flag4) | flag3))
			{
				continue;
			}
			Vector3 position = item.GetPosition(out var res, addHeight: false, sceneId);
			bool hideButExist = !AzurWorld.TaskMgr.IsTaskShouldShowOnBigMap(item, addHeight: true, sceneId);
			if (!res)
			{
				continue;
			}
			Vector3 configPos = new Vector3(position.x, position.y, position.z);
			if (!(CreateMapNode(mapSievingType.task) is MapTaskNode mapTaskNode))
			{
				MJLog.LogError("创建MapTaskNode失败，taskId:{0}", taskId);
				continue;
			}
			mapTaskNode.id = taskId;
			mapTaskNode.hideButExist = hideButExist;
			mapTaskNode.configPos = configPos;
			mapTaskNode.desc = data.desc.value;
			mapTaskNode.name = data.name.value;
			mapTaskNode.sceneId = sceneId;
			TDTaskType data2 = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(data.tabType);
			if (data2 != null)
			{
				bool optional = (mapTaskNode.isOptional = item.GetTaskInfoData().isUnneed);
				bool isPending = !AzurWorld.TaskMgr.HasExecuteTaskById(taskId);
				string mapIcon = data2.GetMapIcon(optional, isPending);
				if (!string.IsNullOrEmpty(mapIcon))
				{
					mapTaskNode.iconPath = mapIcon;
				}
				else
				{
					MJLog.LogError("TaskType表中tabType为{0}的mapIcon字段为空", data.tabType);
				}
				string mapIconBg = data2.GetMapIconBg(optional, isPending);
				if (!string.IsNullOrEmpty(mapIconBg))
				{
					mapTaskNode.iconBg = mapIconBg;
				}
			}
			mapTaskNode.iconBgResize = true;
			TaskMapTriggerData triggerData = item.TriggerData;
			mapTaskNode.taskTraceMergeId = triggerData.mergeId;
			mapTaskNode.taskTraceSceneId = triggerData.sceneId;
			mapTaskNode.taskTraceBirthId = triggerData.birthId;
			if (triggerData.sceneId > 0)
			{
				Vector3 position2 = item.GetPosition(out var res2, addHeight: false, triggerData.sceneId);
				if (res2)
				{
					mapTaskNode.taskTracePos = position2;
					mapTaskNode.hasTaskTracePos = true;
				}
			}
			if (triggerData.isNeedShowRange)
			{
				mapTaskNode.showRange = (float)triggerData.showRange;
				double num = ((triggerData.triggerRange > 0.0) ? triggerData.triggerRange : triggerData.showRange);
				mapTaskNode.triggerRangeSqr = (float)(num * num);
			}
			list.Add(mapTaskNode);
		}
		return list;
	}

	public List<MapNodeBase> GetAllTaskNpcNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		List<TaskGetNpc> startNpcIdList = AzurWorld.TaskMgr.GetStartNpcIdList();
		Dictionary<long, MapNodeBase> dictionary = new Dictionary<long, MapNodeBase>();
		if (startNpcIdList.Count > 0)
		{
			foreach (TaskGetNpc item in startNpcIdList)
			{
				if (item.sceneId != sceneId)
				{
					continue;
				}
				int taskId = item.taskId;
				TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
				if (!(data != null) || data.filter != 1 || data.mapShow != 1)
				{
					continue;
				}
				int type = data.type;
				if (isBigMap && type == 7)
				{
					continue;
				}
				Vector3? taskEntityPos = AzurWorld.TaskMgr.GetTaskEntityPos(item.taskId, item.npcId, item.sceneId, item.isCreateNpc);
				if (!taskEntityPos.HasValue)
				{
					continue;
				}
				if (!(CreateMapNode(mapSievingType.taskNpc) is MapTaskNpcNode mapTaskNpcNode))
				{
					MJLog.LogError("创建MapTaskNpcNode失败，taskId:{0}, npcId:{1}", taskId, item.npcId);
					continue;
				}
				mapTaskNpcNode.id = TaskDerivedIdUtility.ToLegacyIntId(item.npcId);
				mapTaskNpcNode.taskId = taskId;
				mapTaskNpcNode.npcId = item.npcId;
				mapTaskNpcNode.sceneId = item.sceneId;
				mapTaskNpcNode.isCreateNpc = item.isCreateNpc;
				mapTaskNpcNode.configPos = taskEntityPos.Value;
				mapTaskNpcNode.name = data.name.value;
				mapTaskNpcNode.desc = data.desc.value;
				mapTaskNpcNode.sceneId = sceneId;
				if (type == 7)
				{
					mapTaskNpcNode.iconPath = "UI/Atlas/MapNode/tex_icon_mapnode_zhixian.png";
					mapTaskNpcNode.iconBg = "UI/Atlas/MapNode/tex_icon_mapnode_zhixianbg.png";
				}
				else
				{
					TDTaskType data2 = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(type);
					if (data2 != null)
					{
						bool isPending = !AzurWorld.TaskMgr.HasExecuteTaskById(taskId);
						string mapIcon = data2.GetMapIcon(optional: false, isPending);
						if (!string.IsNullOrEmpty(mapIcon))
						{
							mapTaskNpcNode.iconPath = mapIcon;
						}
						else
						{
							MJLog.LogError("TaskType表中taskType为{0}的mapIcon字段为空", type);
						}
						string mapIconBg = data2.GetMapIconBg(optional: false, isPending);
						if (!string.IsNullOrEmpty(mapIconBg))
						{
							mapTaskNpcNode.iconBg = mapIconBg;
						}
					}
				}
				mapTaskNpcNode.iconBgResize = true;
				long key = mapTaskNpcNode.npcId * 1000 + mapTaskNpcNode.type;
				if (!dictionary.ContainsKey(key))
				{
					dictionary.set_Item(key, (MapNodeBase)mapTaskNpcNode);
				}
				else
				{
					ClassManager.Free(mapTaskNpcNode);
				}
			}
		}
		list.AddRange(dictionary.Values);
		return list;
	}

	public List<MapNodeBase> GetAllDynamicDungeonNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		List<TDWorldFilterMark> listDataBySceneId = TDWorldFilterMarkTable.GetListDataBySceneId(sceneId, 12);
		if (listDataBySceneId == null || listDataBySceneId.Count == 0)
		{
			return list;
		}
		foreach (TDWorldFilterMark item in listDataBySceneId)
		{
			if (item.icon == null || item.icon.Length == 0)
			{
				MJLog.LogError("worldFilterMark表中id为{0}的icon字段为空，跳过该动态副本", item.id);
				continue;
			}
			if (item.iconBg == null || item.iconBg.Length == 0)
			{
				MJLog.LogError("worldFilterMark表中id为{0}的iconBg字段为空，跳过该动态副本", item.id);
				continue;
			}
			int worldmapId = item.worldmapId;
			TDWorldmap data = TDWorldmapTable.GetData(worldmapId, sceneId);
			if (data != null)
			{
				if (!(CreateMapNode(mapSievingType.dynamicDungeon) is MapDynamicDungeonNode mapDynamicDungeonNode))
				{
					MJLog.LogError("创建MapDynamicDungeonNode失败，filterMarkId:{0}", item.id);
					continue;
				}
				mapDynamicDungeonNode.id = worldmapId;
				mapDynamicDungeonNode.configPos = data.Position;
				mapDynamicDungeonNode.name = item.name.value;
				mapDynamicDungeonNode.desc = item.des.value;
				mapDynamicDungeonNode.filterMarkId = item.id;
				mapDynamicDungeonNode.iconPath = item.icon[0];
				mapDynamicDungeonNode.iconBg = item.iconBg[0];
				mapDynamicDungeonNode.rewardShow = item.RewardShow;
				mapDynamicDungeonNode.sceneId = sceneId;
				list.Add(mapDynamicDungeonNode);
			}
		}
		return list;
	}

	public List<MapNodeBase> GetAllHomeAreaNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		if (TDWorldCityTable.GetWorldType(sceneId) == EWorldType.Home)
		{
			foreach (TDWorldFilterMark item in TDWorldFilterMarkTable.GetListDataBySceneId(sceneId, 17))
			{
				if (item.icon == null || item.icon.Length == 0)
				{
					MJLog.LogError("worldFilterMark表中id为{0}的icon字段为空，跳过该家园区域", item.id);
					continue;
				}
				TDWorldmap data = TDWorldmapTable.GetData(item.worldmapId, sceneId);
				if (data != null)
				{
					MapNodeBase mapNodeBase = CreateMapNode(mapSievingType.homeArea);
					if (mapNodeBase == null)
					{
						MJLog.LogError("创建MapHomeAreaNode失败，filterMarkId:{0}", item.id);
						continue;
					}
					mapNodeBase.id = item.id;
					mapNodeBase.name = item.name.value;
					mapNodeBase.desc = item.des.value;
					mapNodeBase.filterMarkId = item.id;
					mapNodeBase.entityId = (uint)item.worldmapId;
					mapNodeBase.iconPath = item.icon[0];
					mapNodeBase.configPos = data.Position;
					list.Add(mapNodeBase);
				}
			}
		}
		return list;
	}

	public List<MapNodeBase> GetAllSpecialPetNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		foreach (WorldSpecialMonster specialPet in StoreManager.GetStore<MapStore>().m_specialPets)
		{
			if (!mapStore.HasSpecialMonsterNew(specialPet.mapId, specialPet.objId, specialPet.specialType) || (specialPet.expireTime != 0 && TimeUtility.NowServer >= (double)specialPet.expireTime) || specialPet.mapId != sceneId)
			{
				continue;
			}
			TDWorldmap data = TDWorldmapTable.GetData((int)specialPet.objId, sceneId);
			if (!(data != null))
			{
				continue;
			}
			if (!(CreateMapNode(mapSievingType.specialPet) is MapSpecialPetNode mapSpecialPetNode))
			{
				MJLog.LogError("创建MapSpecialPetNode失败，objId:{0}", specialPet.objId);
				continue;
			}
			mapSpecialPetNode.id = data.id;
			mapSpecialPetNode.worldMapId = data.id;
			if (!string.IsNullOrEmpty(data.GetExpandParam("specialRandomBornPos")) && specialPet.pos != null)
			{
				mapSpecialPetNode.configPos = new Vector3((float)specialPet.pos.x / 100f, (float)specialPet.pos.y / 100f, (float)specialPet.pos.z / 100f);
			}
			else
			{
				mapSpecialPetNode.configPos = data.Position;
			}
			TDWorldFilterMark value = default;
			foreach (TDWorldFilterMark item in TDWorldFilterMarkTable.GetListDataBySceneId(0, 99))
			{
				if (item.param == specialPet.specialType)
				{
					value = item;
					break;
				}
			}
			if (!(value != null))
			{
				continue;
			}
			if (value.icon == null || value.icon.Length == 0)
			{
				MJLog.LogError("worldFilterMark表中id为{0}的icon字段为空，跳过该特殊宠物", value.id);
				continue;
			}
			mapSpecialPetNode.iconPath = value.icon[0];
			if (value.iconBg != null && value.iconBg.Length != 0 && value.iconBg[0].Length > 0)
			{
				mapSpecialPetNode.iconBg = value.iconBg[0];
			}
			mapSpecialPetNode.filterMarkId = value.id;
			mapSpecialPetNode.name = value.name.value;
			mapSpecialPetNode.desc = value.des.value;
			mapSpecialPetNode.sceneId = sceneId;
			mapSpecialPetNode.rewardShow = value.RewardShow;
			mapSpecialPetNode.param = value.param;
			list.Add(mapSpecialPetNode);
		}
		return list;
	}

	public bool IsMythicalPetWorldMap(int sceneId, int worldMapId)
	{
		if (sceneId <= 0 || worldMapId <= 0)
		{
			return false;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, sceneId);
		if (data == null || data.filterMark == 0)
		{
			return false;
		}
		TDWorldFilterMark data2 = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(data.filterMark);
		if (data2.id != 0)
		{
			return data2.markType == 97;
		}
		return false;
	}

	private void AppendRuntimeSpecialPetNodes(int sceneId, List<MapNodeBase> result)
	{
		if (sceneId != AzurWorld.Instance.CurWorldId)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (MapNodeBase item in result)
		{
			hashSet.Add(item.id);
		}
		AppendRuntimeSpecialPetNodesByType(sceneId, EWorldObjectType.FixedEnemies, result, hashSet);
		AppendRuntimeSpecialPetNodesByType(sceneId, EWorldObjectType.AffixBoss, result, hashSet);
		AppendRuntimeSpecialPetNodesByType(sceneId, EWorldObjectType.RandomEnemies, result, hashSet);
	}

	private void AppendRuntimeSpecialPetNodesByType(int sceneId, EWorldObjectType objectType, List<MapNodeBase> result, HashSet<int> addedObjIds)
	{
		List<int> objectsIdByType = AzurWorld.service.map.GetObjectsIdByType(sceneId, objectType);
		if (objectsIdByType == null)
		{
			return;
		}
		for (int i = 0; i < objectsIdByType.Count; i++)
		{
			int num = objectsIdByType.get_Item(i);
			if (addedObjIds.Contains(num) || !AzurWorld.service.map.IsObjectActive(num))
			{
				continue;
			}
			EnemyGroupSync enemyGroupSync = AzurWorld.service.map.GetServerData(num)?.GetSyncData<EnemyGroupSync>();
			if (enemyGroupSync == null || enemyGroupSync.SpecialType <= 0 || (enemyGroupSync.VisibleEnemies != null && !enemyGroupSync.VisibleEnemies.Contains(enemyGroupSync.SpecialIndex)))
			{
				continue;
			}
			TDWorldmap data = TDWorldmapTable.GetData(num, sceneId);
			if (!(data == null))
			{
				Vector3 configPos = data.Position;
				if (!string.IsNullOrEmpty(data.GetExpandParam("specialRandomBornPos")) && AzurWorld.WorldMapMgr.GetWorldMapCreatePos(num, out var pos))
				{
					configPos = pos;
				}
				MapNodeBase mapNodeBase = createSpecialPetNode(data, configPos, enemyGroupSync.SpecialType, sceneId);
				if (mapNodeBase != null)
				{
					result.Add(mapNodeBase);
					addedObjIds.Add(num);
				}
			}
		}
	}

	public List<MapNodeBase> GetAllHomeTraceNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		NodeTargetInfo curNodeTargetTracing = StoreManager.GetStore<MapStore>().GetCurNodeTargetTracing();
		if (curNodeTargetTracing == null || curNodeTargetTracing.id <= 0 || curNodeTargetTracing.nodeType != 98)
		{
			return list;
		}
		MapHomeTraceNode mapHomeTraceNode = CreateMapNode(mapSievingType.homeTrace) as MapHomeTraceNode;
		mapHomeTraceNode.id = curNodeTargetTracing.id;
		mapHomeTraceNode.configPos = curNodeTargetTracing.pos;
		TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(mapHomeTraceNode.id);
		if (data == null)
		{
			return list;
		}
		if (data.icon == null || data.icon.Length == 0)
		{
			return list;
		}
		mapHomeTraceNode.iconPath = data.icon[0];
		if (data.iconBg.Length != 0 && data.iconBg[0].Length > 0)
		{
			mapHomeTraceNode.iconBg = data.iconBg[0];
		}
		mapHomeTraceNode.filterMarkId = data.id;
		mapHomeTraceNode.name = curNodeTargetTracing.name;
		mapHomeTraceNode.desc = curNodeTargetTracing.desc;
		mapHomeTraceNode.sceneId = (int)curNodeTargetTracing.sceneId;
		mapHomeTraceNode.rewardShow = data.RewardShow;
		mapHomeTraceNode.param = data.param;
		list.Add(mapHomeTraceNode);
		return list;
	}

	public List<MapNodeBase> GetAllMythicalPetNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		if (HasSpecialPetNodeForMythicalWorldMap(sceneId))
		{
			return list;
		}
		foreach (MythicalPetData mythicalPet in StoreManager.GetStore<MapStore>().m_mythicalPets)
		{
			if (mythicalPet.sceneId != sceneId)
			{
				continue;
			}
			if (!(CreateMapNode(mapSievingType.mythicalPet) is MapMythicalPetNode mapMythicalPetNode))
			{
				MJLog.LogError("创建MapMythicalPetNode失败，id:{0}", mythicalPet.id);
				continue;
			}
			mapMythicalPetNode.id = (int)mythicalPet.id;
			mapMythicalPetNode.entityId = (uint)mythicalPet.entityId;
			mapMythicalPetNode.configPos = mythicalPet.pos;
			TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(mapMythicalPetNode.id);
			if (data == null)
			{
				MJLog.LogError("获取filterMarkCfg失败，mythicalPetId:{0}", mapMythicalPetNode.id);
				continue;
			}
			if (data.icon == null || data.icon.Length == 0)
			{
				MJLog.LogError("worldFilterMark表中id为{0}的icon字段为空，跳过该吉祥物", data.id);
				continue;
			}
			mapMythicalPetNode.iconPath = data.icon[0];
			if (data.iconBg != null && data.iconBg.Length != 0 && data.iconBg[0].Length > 0)
			{
				mapMythicalPetNode.iconBg = data.iconBg[0];
			}
			mapMythicalPetNode.filterMarkId = data.id;
			mapMythicalPetNode.name = data.name.value;
			mapMythicalPetNode.desc = data.des.value;
			mapMythicalPetNode.sceneId = mythicalPet.sceneId;
			mapMythicalPetNode.rewardShow = data.RewardShow;
			mapMythicalPetNode.param = data.param;
			list.Add(mapMythicalPetNode);
		}
		return list;
	}

	private bool HasSpecialPetNodeForMythicalWorldMap(int sceneId)
	{
		MapStore store = StoreManager.GetStore<MapStore>();
		foreach (WorldSpecialMonster specialPet in store.m_specialPets)
		{
			if (specialPet != null && specialPet.mapId == sceneId && store.HasSpecialMonsterNew(specialPet.mapId, specialPet.objId, specialPet.specialType) && (specialPet.expireTime == 0 || !(TimeUtility.NowServer >= (double)specialPet.expireTime)) && IsMythicalPetWorldMap(sceneId, (int)specialPet.objId))
			{
				return true;
			}
		}
		return false;
	}

	public List<MapNodeBase> GetAllWildBuffBuildNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		foreach (KeyValuePair<int, int> item in StoreManager.GetStore<HomeStore>().WorldCollectModule.GetWildBuffBuildObjByScene(sceneId))
		{
			TDWorldmap data = TDWorldmapTable.GetData(item.Key, sceneId);
			int filterMark = data.filterMark;
			if (filterMark == 0)
			{
				TDWorldFilterMark data2 = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(filterMark);
				if (data2 == null)
				{
					MJLog.LogError("当前场景{0}大世界野外buff建筑id {1}对应的filterMarkId{2}不存在", sceneId, item.Key, filterMark);
					continue;
				}
				MapWildBuffBuildNode mapWildBuffBuildNode = CreateMapNode(mapSievingType.wildBuffBuild) as MapWildBuffBuildNode;
				mapWildBuffBuildNode.id = item.Key;
				mapWildBuffBuildNode.filterMarkId = filterMark;
				mapWildBuffBuildNode.configPos = data.Position;
				mapWildBuffBuildNode.sceneId = sceneId;
				mapWildBuffBuildNode.SetName(data2.name.value);
				mapWildBuffBuildNode.configData = data;
				mapWildBuffBuildNode.SetCollectionId(item.Value);
				list.Add(mapWildBuffBuildNode);
			}
		}
		return list;
	}

	public List<MapNodeBase> GetCurMapTrackKiboNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>((!isBigMap) ? 1 : 2);
		MapStore store = StoreManager.GetStore<MapStore>();
		KiboTrackNodeInfo kiboTrackNodeInfo = store.GetTrackKiboNode();
		NodeTargetInfo curNodeTargetTracing = store.GetCurNodeTargetTracing();
		if (kiboTrackNodeInfo == null || curNodeTargetTracing == null || curNodeTargetTracing.id <= 0 || curNodeTargetTracing.id != kiboTrackNodeInfo.id || curNodeTargetTracing.nodeType != kiboTrackNodeInfo.nodeType || curNodeTargetTracing.sceneId != kiboTrackNodeInfo.sceneId)
		{
			kiboTrackNodeInfo = null;
		}
		if (kiboTrackNodeInfo != null && !kiboTrackNodeInfo.fromServerTrack && kiboTrackNodeInfo.sceneId == AzurWorld.Instance.CurWorldId && !AzurWorld.service.map.IsObjectActive(kiboTrackNodeInfo.id))
		{
			store.ClearTrackKiboNode();
			kiboTrackNodeInfo = null;
		}
		if (kiboTrackNodeInfo != null && kiboTrackNodeInfo.sceneId == sceneId)
		{
			MapKiboNode mapKiboNode = CreateMapNode(mapSievingType.kiboGroup) as MapKiboNode;
			mapKiboNode.InitDataFromTrackInfo(kiboTrackNodeInfo);
			if (!isBigMap)
			{
				mapKiboNode.iconPath = GetPetPixelIcon(mapKiboNode.petId);
			}
			list.Add(mapKiboNode);
		}
		KiboTrackNodeInfo kiboTrackNodeInfo2 = (isBigMap ? store.GetPreviewKiboNode() : null);
		if (kiboTrackNodeInfo2 != null && kiboTrackNodeInfo2.sceneId == sceneId && (kiboTrackNodeInfo == null || kiboTrackNodeInfo2.id != kiboTrackNodeInfo.id || kiboTrackNodeInfo2.petId != kiboTrackNodeInfo.petId))
		{
			MapKiboNode mapKiboNode2 = CreateMapNode(mapSievingType.kiboGroup) as MapKiboNode;
			mapKiboNode2.InitDataFromTrackInfo(kiboTrackNodeInfo2);
			list.Add(mapKiboNode2);
		}
		return list;
	}

	private static bool IsTraceableCollectionWorldMap(int sceneId, TDWorldmap worldMapTpl)
	{
		if (worldMapTpl == null || worldMapTpl.referObject || worldMapTpl.isstory == 1)
		{
			return false;
		}
		int id = worldMapTpl.id;
		if (sceneId == AzurWorld.Instance.CurWorldId && !AzurWorld.service.map.IsObjectActive(id))
		{
			return false;
		}
		return true;
	}

	private static bool HasCollectionAreaMask(TDWorldFilterMark filterMark)
	{
		if (filterMark.mapMaskIcon == null || filterMark.mapMaskIcon.Length == 0 || string.IsNullOrEmpty(filterMark.mapMaskIcon[0]))
		{
			return filterMark.mapMaskLock != 0;
		}
		return true;
	}

	private Dictionary<int, bool> BuildCollectionAreaUnlockDict(int sceneId)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		List<TDWorldFilterMark> listDataBySceneId = TDWorldFilterMarkTable.GetListDataBySceneId(sceneId, 2);
		if (listDataBySceneId == null || listDataBySceneId.Count == 0)
		{
			return dictionary;
		}
		foreach (TDWorldFilterMark item in listDataBySceneId)
		{
			if (HasCollectionAreaMask(item))
			{
				int areaIdByWorldFilterMarkId = TDWorldAreaTable.GetAreaIdByWorldFilterMarkId(sceneId, item.id);
				if (areaIdByWorldFilterMarkId > 0)
				{
					dictionary.set_Item(areaIdByWorldFilterMarkId, _sceneStore != null && _sceneStore.DoFunc<int, bool>("getPointIsUnlock", item.posId));
				}
			}
		}
		return dictionary;
	}

	private bool IsCollectionWorldMapAreaUnlock(int sceneId, TDWorldmap worldMapTpl, Dictionary<int, bool> areaUnlockDict)
	{
		int areaMaskAreaId = GetAreaMaskAreaId(worldMapTpl, sceneId, worldMapTpl.id);
		if (areaMaskAreaId <= 0)
		{
			return false;
		}
		if (!areaUnlockDict.TryGetValue(areaMaskAreaId, out var value))
		{
			return true;
		}
		return value;
	}

	private bool TryCheckCollectionTraceInScene(int collectionId, int sceneId, out bool noInCurWorld, out bool hasUnlock, out bool hasCanCollect, out bool hasLockCanCollect)
	{
		noInCurWorld = true;
		hasUnlock = false;
		hasCanCollect = false;
		hasLockCanCollect = false;
		TDWorldCollecting data = TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetData(collectionId);
		if (data.rowOffset == 0 || data.spawnerId == null)
		{
			return false;
		}
		Dictionary<int, bool> areaUnlockDict = BuildCollectionAreaUnlockDict(sceneId);
		foreach (int item in data.spawnerId)
		{
			List<TDWorldmap> allDataBySpawnerId = TDWorldmapTable.GetAllDataBySpawnerId(sceneId, item);
			if (allDataBySpawnerId == null)
			{
				continue;
			}
			foreach (TDWorldmap item2 in allDataBySpawnerId)
			{
				if (IsTraceableCollectionWorldMap(sceneId, item2))
				{
					noInCurWorld = false;
					bool flag = ((sceneId == AzurWorld.Instance.CurWorldId) ? (!AzurWorld.service.map.IsObjectComplete(item2.id)) : (!(AzurWorld.service.map.GetServerData(item2.id)?.complete ?? false)));
					bool flag2 = IsCollectionWorldMapAreaUnlock(sceneId, item2, areaUnlockDict);
					if (flag2 & flag)
					{
						return true;
					}
					if (flag2)
					{
						hasUnlock = true;
					}
					if (flag)
					{
						hasCanCollect = true;
					}
					if (!flag2 & flag)
					{
						hasLockCanCollect = true;
					}
				}
			}
		}
		return false;
	}

	private int TryFindMapAreaIdHasCollect(int collectionId, out bool hasLockedCanCollect)
	{
		hasLockedCanCollect = false;
		TDWorldCollecting data = TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetData(collectionId);
		if (data.rowOffset == 0 || data.spawnerId == null)
		{
			return 0;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, TDWorldArea> item in TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance())
		{
			hashSet.Add(item.Value.sceneId);
		}
		foreach (int item2 in hashSet)
		{
			Dictionary<int, bool> areaUnlockDict = BuildCollectionAreaUnlockDict(item2);
			foreach (int item3 in data.spawnerId)
			{
				List<TDWorldmap> allDataBySpawnerId = TDWorldmapTable.GetAllDataBySpawnerId(item2, item3);
				if (allDataBySpawnerId == null)
				{
					continue;
				}
				foreach (TDWorldmap item4 in allDataBySpawnerId)
				{
					if (!IsTraceableCollectionWorldMap(item2, item4))
					{
						continue;
					}
					bool flag = !(AzurWorld.service.map.GetServerData(item4.id)?.complete ?? false);
					bool flag2 = IsCollectionWorldMapAreaUnlock(item2, item4, areaUnlockDict);
					if (!flag)
					{
						continue;
					}
					if (!flag2)
					{
						hasLockedCanCollect = true;
						continue;
					}
					List<int> allArea = TDWorldAreaTable.GetAllArea(item2);
					if (allArea != null && allArea.Count > 0)
					{
						allArea.Sort();
						return allArea.get_Item(0);
					}
					return GetAreaMaskAreaId(item4, item2, item4.id);
				}
			}
		}
		return 0;
	}

	public (bool canTrace, string msg, int otherScene) CheckCanTraceCollection(int collectionId, int curSceneId)
	{
		if (TryCheckCollectionTraceInScene(collectionId, curSceneId, out var noInCurWorld, out var hasUnlock, out var hasCanCollect, out var hasLockCanCollect))
		{
			return (canTrace: true, msg: string.Empty, otherScene: 0);
		}
		string item = BuildCollectionNoItemMessage(collectionId);
		if (noInCurWorld)
		{
			int num = TryFindMapAreaIdHasCollect(collectionId, out var hasLockedCanCollect);
			if (num > 0)
			{
				return (canTrace: false, msg: item, otherScene: num);
			}
			if (hasLockedCanCollect)
			{
				return (canTrace: false, msg: TDWordsTable.GetValue("ui_collect_tips_01"), otherScene: 0);
			}
			return (canTrace: false, msg: item, otherScene: 0);
		}
		if (!hasUnlock | hasLockCanCollect)
		{
			return (canTrace: false, msg: TDWordsTable.GetValue("ui_collect_tips_01"), otherScene: 0);
		}
		if (!hasCanCollect)
		{
			return (canTrace: false, msg: TDWordsTable.GetValue("ui_world_collect_refresh_tips"), otherScene: 0);
		}
		return (canTrace: false, msg: string.Empty, otherScene: 0);
	}

	public bool checkCanTrace(int collectionId, int curSceneId, out string msg, out int otherScene)
	{
		(bool, string, int) tuple = CheckCanTraceCollection(collectionId, curSceneId);
		msg = tuple.Item2;
		otherScene = tuple.Item3;
		return tuple.Item1;
	}

	public void ShowCollectionCannotTraceTips(int collectionId)
	{
		TDWorldCollecting data = TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetData(collectionId);
		if (data.rowOffset != 0)
		{
			string text = data.name.value ?? string.Empty;
			string data2 = (string.IsNullOrEmpty(text) ? TDWordsTable.GetValue("ui_world_collect_noitem") : TDWordsTable.Get("ui_world_collect_noitem", text));
			AzurWorld.FlymsgManager.ShowNormalMsg(data2);
		}
	}

	public void canNotTraceTips(int collectionId)
	{
		ShowCollectionCannotTraceTips(collectionId);
	}

	private void CollectCurMapCollectionWorldMaps(int sceneId, int worldCollectionId, List<TDWorldmap> worldMaps)
	{
		worldMaps.Clear();
		TDWorldCollecting data = TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetData(worldCollectionId);
		if (data == null)
		{
			return;
		}
		Dictionary<int, bool> areaUnlockDict = BuildCollectionAreaUnlockDict(sceneId);
		foreach (int item in data.spawnerId)
		{
			List<TDWorldmap> allDataBySpawnerId = TDWorldmapTable.GetAllDataBySpawnerId(sceneId, item);
			if (allDataBySpawnerId == null)
			{
				continue;
			}
			for (int i = 0; i < allDataBySpawnerId.Count; i++)
			{
				TDWorldmap tDWorldmap = allDataBySpawnerId.get_Item(i);
				if (!tDWorldmap.referObject && tDWorldmap.isstory != 1 && IsCollectionWorldMapAreaUnlock(sceneId, tDWorldmap, areaUnlockDict))
				{
					worldMaps.Add(tDWorldmap);
				}
			}
		}
	}

	private List<MapNodeBase> CreateCollectionItemNodes(int sceneId, int worldCollectionId, List<TDWorldmap> worldMaps)
	{
		List<MapNodeBase> list = new List<MapNodeBase>(worldMaps.Count);
		if (sceneId != AzurWorld.Instance.CurWorldId)
		{
			return list;
		}
		TDWorldCollecting data = TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetData(worldCollectionId);
		if (data == null)
		{
			return list;
		}
		LuaTable luaTable = LuaShitManager.GetTable("L_ItemTplManager").DoFunc<int, int, LuaTable>("getItemConfig", data.itemType, data.itemId);
		string desc = LuaShitManager.GetTable("L_ItemTplManager").DoFunc<int, int, string>("getItemSpecialDesc", data.itemType, data.itemId);
		bool flag = sceneId == AzurWorld.Instance.CurWorldId;
		for (int i = 0; i < worldMaps.Count; i++)
		{
			TDWorldmap tDWorldmap = worldMaps.get_Item(i);
			if (!flag || AzurWorld.service.map.IsObjectActive(tDWorldmap.id))
			{
				MapCollectionItemNode mapCollectionItemNode = CreateMapNode(mapSievingType.mapCollectionItem) as MapCollectionItemNode;
				mapCollectionItemNode.id = tDWorldmap.id;
				mapCollectionItemNode.name = data.name.value;
				mapCollectionItemNode.desc = desc;
				mapCollectionItemNode.sceneId = sceneId;
				mapCollectionItemNode.worldCollectionId = worldCollectionId;
				mapCollectionItemNode.iconPath = luaTable.Get<string>("icon");
				mapCollectionItemNode.configPos = tDWorldmap.Position;
				mapCollectionItemNode.isUnlock = true;
				list.Add(mapCollectionItemNode);
			}
		}
		return list;
	}

	internal static void ReleaseMapNodeList(List<MapNodeBase> nodes)
	{
		if (nodes != null)
		{
			for (int i = 0; i < nodes.Count; i++)
			{
				ClassManager.Free(nodes.get_Item(i));
			}
		}
	}

	public List<MapNodeBase> GetCurMapCollectionItemNode(int sceneId, int worldCollectionId)
	{
		if (sceneId != AzurWorld.Instance.CurWorldId)
		{
			return new List<MapNodeBase>(0);
		}
		TDWorldCollecting data = TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetData(worldCollectionId);
		List<MapNodeBase> list = new List<MapNodeBase>();
		if (data != null)
		{
			bool flag = sceneId == AzurWorld.Instance.CurWorldId;
			Dictionary<int, bool> areaUnlockDict = BuildCollectionAreaUnlockDict(sceneId);
			List<int> spawnerId = data.spawnerId;
			LuaTable luaTable = LuaShitManager.GetTable("L_ItemTplManager").DoFunc<int, int, LuaTable>("getItemConfig", data.itemType, data.itemId);
			string desc = LuaShitManager.GetTable("L_ItemTplManager").DoFunc<int, int, string>("getItemSpecialDesc", data.itemType, data.itemId);
			foreach (int item in spawnerId)
			{
				List<TDWorldmap> allDataBySpawnerId = TDWorldmapTable.GetAllDataBySpawnerId(sceneId, item);
				if (allDataBySpawnerId == null)
				{
					continue;
				}
				foreach (TDWorldmap item2 in allDataBySpawnerId)
				{
					if (!item2.referObject && item2.isstory != 1 && (!flag || AzurWorld.service.map.IsObjectActive(item2.id)) && IsCollectionWorldMapAreaUnlock(sceneId, item2, areaUnlockDict))
					{
						MapCollectionItemNode mapCollectionItemNode = CreateMapNode(mapSievingType.mapCollectionItem) as MapCollectionItemNode;
						mapCollectionItemNode.id = item2.id;
						mapCollectionItemNode.name = data.name.value;
						mapCollectionItemNode.desc = desc;
						mapCollectionItemNode.sceneId = sceneId;
						mapCollectionItemNode.worldCollectionId = worldCollectionId;
						mapCollectionItemNode.iconPath = luaTable.Get<string>("icon");
						mapCollectionItemNode.configPos = item2.Position;
						mapCollectionItemNode.isUnlock = true;
						list.Add(mapCollectionItemNode);
					}
				}
			}
		}
		return list;
	}

	public List<MapNodeBase> GetAllAbbysNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		if (!StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(1700))
		{
			return list;
		}
		TDWorldFilterMark tDWorldFilterMark = default;
		List<TDWorldFilterMark> listDataBySceneId = TDWorldFilterMarkTable.GetListDataBySceneId(sceneId, 201);
		if (listDataBySceneId != null && listDataBySceneId.Count > 0)
		{
			tDWorldFilterMark = listDataBySceneId.get_Item(0);
		}
		if (tDWorldFilterMark == default(TDWorldFilterMark))
		{
			return list;
		}
		TDWorldFilterMark tDWorldFilterMark2 = tDWorldFilterMark;
		if (tDWorldFilterMark.worldId == sceneId)
		{
			int worldmapId = tDWorldFilterMark.worldmapId;
			TDWorldmap data = TDWorldmapTable.GetData(worldmapId, sceneId);
			if (data != null)
			{
				if (!(CreateMapNode(mapSievingType.abbys) is MapAbbysNode mapAbbysNode))
				{
					MJLog.LogError("创建MapAbbysNode失败，siteId:{0}", tDWorldFilterMark.id);
					return list;
				}
				mapAbbysNode.id = tDWorldFilterMark.id;
				mapAbbysNode.configPos = data.Position;
				mapAbbysNode.sceneId = sceneId;
				mapAbbysNode.name = tDWorldFilterMark2.name.value;
				mapAbbysNode.desc = tDWorldFilterMark2.des.value;
				mapAbbysNode.SetWorldMapId(worldmapId);
				mapAbbysNode.filterMarkId = tDWorldFilterMark2.id;
				AbbysStore store = StoreManager.GetStore<AbbysStore>();
				AbyssModeType abyssEntranceProgressMode = store.GetAbyssEntranceProgressMode(preferRotationMode: true);
				mapAbbysNode.iconPath = store.GetAbyssEntryIconPath(abyssEntranceProgressMode);
				if (string.IsNullOrEmpty(mapAbbysNode.iconPath))
				{
					MJLog.LogError("abbys_mode表中id为{0}的icon字段为空，跳过该节点", (int)abyssEntranceProgressMode);
					return list;
				}
				if (tDWorldFilterMark2.iconBg != null && tDWorldFilterMark2.iconBg.Length != 0 && !string.IsNullOrEmpty(tDWorldFilterMark2.iconBg[0]))
				{
					mapAbbysNode.iconBg = tDWorldFilterMark2.iconBg[0];
				}
				list.Add(mapAbbysNode);
			}
		}
		return list;
	}

	public List<MapNodeBase> GetAllKiboDuelNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		if (!StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(1010))
		{
			return list;
		}
		List<WorldFilterMarkNodeData> listDataByType = TDWorldFilterMarkTable.GetListDataByType(sceneId, 5);
		if (listDataByType == null || listDataByType.Count <= 0)
		{
			return list;
		}
		foreach (WorldFilterMarkNodeData item in listDataByType)
		{
			TDWorldFilterMark filterMark = item.filterMark;
			if (filterMark == null || filterMark.icon == null || filterMark.icon.Length == 0)
			{
				continue;
			}
			if (!(CreateMapNode(mapSievingType.kiboduelGroup) is MapKiboDuelGroupNode mapKiboDuelGroupNode))
			{
				MJLog.LogError("创建MapNode失败，markType:{0}, filterMarkId:{1}", mapSievingType.kiboduelGroup, filterMark.id);
				continue;
			}
			TDWorldmap data = TDWorldmapTable.GetData(item.worldmapId, sceneId);
			if (!(data != null))
			{
				continue;
			}
			int posId = filterMark.posId;
			if (posId == 0)
			{
				mapKiboDuelGroupNode.id = data.id;
			}
			else
			{
				mapKiboDuelGroupNode.birthPosId = posId;
				mapKiboDuelGroupNode.id = posId;
				if (TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(posId) == null)
				{
					MJLog.LogError("worldFilterMark表中id为{0}的posId:{1}有问题", filterMark.id, posId);
					mapKiboDuelGroupNode.isUnlock = false;
				}
				else
				{
					try
					{
						mapKiboDuelGroupNode.isUnlock = _sceneStore.DoFunc<int, bool>("getPointIsUnlock", posId);
					}
					catch (Exception ex)
					{
						MJLog.LogError("调用getPointIsUnlock失败，birthPosId:{0}, 错误:{1}", posId, ex.Message);
						mapKiboDuelGroupNode.isUnlock = false;
					}
				}
			}
			int num = ResolveMapNodeParam(mapSievingType.kiboduelGroup, filterMark, data);
			if (num <= 0 || !HasKiboDuelGroupInteract(data, num))
			{
				ClassManager.Free(mapKiboDuelGroupNode);
				continue;
			}
			mapKiboDuelGroupNode.isSelectByKiboDuel = true;
			mapKiboDuelGroupNode.iconPath = TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetData(num).npcHeadIcon[0];
			mapKiboDuelGroupNode.SetName(TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(num).name.value);
			mapKiboDuelGroupNode.configPos = data.Position;
			if (filterMark.iconBg != null && filterMark.iconBg.Length != 0)
			{
				mapKiboDuelGroupNode.iconBg = filterMark.iconBg[0];
			}
			mapKiboDuelGroupNode.sceneId = sceneId;
			mapKiboDuelGroupNode.filterMarkId = filterMark.id;
			mapKiboDuelGroupNode.param = num;
			mapKiboDuelGroupNode.worldMapId = item.worldmapId;
			mapKiboDuelGroupNode.SetDesc(filterMark.des.value);
			mapKiboDuelGroupNode.SetRewardShow(filterMark.rewardShow);
			list.Add(mapKiboDuelGroupNode);
		}
		return list;
	}

	public List<MapNodeBase> GetAllFxEffectNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		List<TDWorldMapEffect> listDataByWorldId = TDWorldMapEffectTable.GetListDataByWorldId(sceneId);
		if (listDataByWorldId == null || listDataByWorldId.Count == 0)
		{
			return list;
		}
		foreach (TDWorldMapEffect item in listDataByWorldId)
		{
			if (_hiddenMapEffects.Contains(item.id))
			{
				continue;
			}
			List<float> position = item.position;
			if (position != null && position.Count >= 3)
			{
				float num = position.get_Item(0);
				float num2 = position.get_Item(1);
				float num3 = position.get_Item(2);
				if (num != 0f || num2 != 0f || num3 != 0f)
				{
					MapFxEffectNode mapFxEffectNode = CreateMapNode(mapSievingType.mapFxEffect) as MapFxEffectNode;
					mapFxEffectNode.id = item.id;
					mapFxEffectNode.effectId = item.id;
					mapFxEffectNode.configPos = new Vector3(num, num2, num3);
					mapFxEffectNode.sceneId = sceneId;
					list.Add(mapFxEffectNode);
				}
			}
		}
		return list;
	}

	public bool GetIsAreaTransferUnlock(int sceneId, MapNodeBase mapNode, bool ignoreMultiPlayerCityArea = false)
	{
		int num;
		if (ignoreMultiPlayerCityArea)
		{
			num = TDWorldAreaTable.CalculateBelongAreaIgnoreMultiPlayerCity(sceneId, mapNode.configPos);
		}
		else
		{
			int worldMapId = mapNode.GetWorldMapId();
			if (worldMapId > 0 && worldMapId != int.MinValue)
			{
				TDWorldmap data = TDWorldmapTable.GetData(worldMapId, sceneId);
				num = ((!(data != null)) ? AzurWorld.WorldMapMgr.GetItemAreaIdWithPos(sceneId, mapNode.configPos) : GetAreaMaskAreaId(data, sceneId, worldMapId));
			}
			else
			{
				num = AzurWorld.WorldMapMgr.GetItemAreaIdWithPos(sceneId, mapNode.configPos);
			}
		}
		List<TDWorldFilterMark> listDataBySceneId = TDWorldFilterMarkTable.GetListDataBySceneId(sceneId, 2);
		if (listDataBySceneId != null && listDataBySceneId.Count > 0)
		{
			foreach (TDWorldFilterMark item in listDataBySceneId)
			{
				if (item.mapMaskIcon == null || item.mapMaskIcon.Length == 0 || string.IsNullOrEmpty(item.mapMaskIcon[0]))
				{
					continue;
				}
				TDWorldmap data2 = TDWorldmapTable.GetData(item.worldmapId, sceneId);
				if (!(data2 == null))
				{
					int num2 = ((!ignoreMultiPlayerCityArea) ? TDWorldAreaTable.GetAreaIdByWorldFilterMarkId(sceneId, item.id) : TDWorldAreaTable.CalculateBelongAreaIgnoreMultiPlayerCity(sceneId, data2.Position));
					if (num2 == num)
					{
						int posId = item.posId;
						return _sceneStore.DoFunc<int, bool>("getPointIsUnlock", posId);
					}
				}
			}
		}
		return false;
	}

	public bool GetIsLockMap()
	{
		if (!m_lockInit)
		{
			m_lockInit = true;
			RefreshIsLockMap();
		}
		return m_lockMap;
	}

	public void RefreshIsLockMap()
	{
		int settingValue = GameSettingManager.GetSettingValue(SettingType.SmallMap, 0);
		m_lockMap = settingValue == 1;
	}

	public bool CheckIsNoMaskNode(mapSievingType type)
	{
		return _noMaskNode.Contains(type);
	}

	public static float sqrDistance2(float x1, float y1, float z1, float x2, float y2, float z2)
	{
		float num = x1 - x2;
		float num2 = y1 - y2;
		float num3 = z1 - z2;
		return num * num + num2 * num2 + num3 * num3;
	}

	public GameObject GetMapNodeObj(string path)
	{
		return PrefabManager.Instance.defaultLoader.Spawn(path);
	}

	public void RecycleMapNodeObj(string path, GameObject obj)
	{
		PrefabManager.Instance.defaultLoader.Recycle(obj);
	}

	public bool CheckMapPlayableIdFinish(uint playableId)
	{
		return StoreManager.GetStore<PlayableStore>().CheckIsFinish(playableId);
	}

	public bool CheckMapObjectComplete(int worldMapId)
	{
		return AzurWorld.service.map.IsObjectComplete(worldMapId);
	}

	public Dictionary<mapSievingType, int> GetCanTelePortNodeEnum()
	{
		return _canTelePortNode;
	}

	public List<MapNodeBase> GetSelfNodeList(int sceneId, List<MapNodeBase> nodeList = null)
	{
		List<MapNodeBase> list = nodeList ?? new List<MapNodeBase>();
		list.Clear();
		if (TDWorldAreaTable.GetAllArea(sceneId) == null)
		{
			return list;
		}
		List<MapPointItem> selfNodeInfo = StoreManager.GetStore<MapStore>().GetSelfNodeInfo((uint)sceneId);
		if (selfNodeInfo != null)
		{
			foreach (MapPointItem item in selfNodeInfo)
			{
				MapNodeBase mapNodeBase = CreateMapNode(mapSievingType.selfNode);
				if (mapNodeBase == null)
				{
					MJLog.LogError("创建selfNode失败，guid:{0}", item.guid);
					continue;
				}
				TDMapNode data = TDBaseTable<TDMapNodeTable, TDMapNode, int>.GetData((int)item.markId);
				if (data == null)
				{
					MJLog.LogError("获取MapNode配置失败，markId:{0}", item.markId);
					continue;
				}
				if (data.icon == null || data.icon.Length == 0)
				{
					MJLog.LogError("MapNode表中markId为{0}的icon字段为空，跳过该自定义标记", item.markId);
					continue;
				}
				mapNodeBase.id = (int)item.guid;
				mapNodeBase.iconPath = data.icon[0];
				mapNodeBase.configPos = item.pos;
				mapNodeBase.name = ((item.notes != "") ? item.notes : TDWordsTable.GetValue("ui_signPiont"));
				mapNodeBase.sceneId = sceneId;
				mapNodeBase.filterMarkId = (int)item.markId;
				list.Add(mapNodeBase);
			}
		}
		return list;
	}

	public List<MapNodeBase> GetVoidTransferNode(uint sceneId, List<MapNodeBase> nodeList = null)
	{
		List<MapNodeBase> list = nodeList ?? new List<MapNodeBase>();
		list.Clear();
		List<int> allIdsByMapId = TDWorldBorthposTable.GetAllIdsByMapId((int)sceneId, 2);
		if (allIdsByMapId != null)
		{
			foreach (int item in allIdsByMapId)
			{
				TDWorldBorthpos data = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(item);
				if (!data.GetIsLockPoint())
				{
					MapTransferNode mapTransferNode = CreateMapNode(mapSievingType.transfer) as MapTransferNode;
					mapTransferNode.id = data.id;
					mapTransferNode.configPos = data.birthPoint;
					mapTransferNode.iconPath = "";
					mapTransferNode.name = data.name.value;
					mapTransferNode.desc = data.name.value;
					mapTransferNode.sceneId = (int)sceneId;
					list.Add(mapTransferNode);
				}
			}
		}
		return list;
	}

	public MapNodeBase GetMainBorthNode(uint sceneId)
	{
		if (!TDWorldBorthposTable.QueryCityBirthPos((int)sceneId, out var pointId) || pointId == 0)
		{
			return null;
		}
		TDWorldBorthpos data = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(pointId);
		MapNodeBase mapNodeBase = CreateMapNode(mapSievingType.transfer);
		mapNodeBase.id = data.id;
		mapNodeBase.configPos = data.borthPoint.ToVec3();
		mapNodeBase.name = data.name.value;
		mapNodeBase.desc = data.name.value;
		mapNodeBase.sceneId = (int)sceneId;
		return mapNodeBase;
	}

	public void SetEnableMark(bool enable)
	{
		m_enableMark = enable;
	}

	public bool GetEnableMark()
	{
		return m_enableMark;
	}

	public void SandwichClose(string pageName, string exitName)
	{
		if (string.IsNullOrEmpty(pageName) || string.IsNullOrEmpty(exitName))
		{
			return;
		}
		if (_revMapSandwich == null)
		{
			_revMapSandwich = new Dictionary<int, string>();
			foreach (KeyValuePair<string, int> item in _mapSandwich)
			{
				_revMapSandwich.set_Item(item.Value, item.Key);
			}
		}
		if (!_mapSandwich.TryGetValue(pageName, out var value) || !_mapSandwich.TryGetValue(exitName, out var value2))
		{
			return;
		}
		LuaTable table = LuaShitManager.GetTable("L_UI");
		if (value < value2)
		{
			if (_revMapSandwich.TryGetValue(value + 1, out var value3))
			{
				LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
				luaTable.Set("exitName", exitName);
				luaTable.Set("mode", "replace");
				table.DoAction("open", value3, luaTable);
			}
		}
		else if (value > value2)
		{
			if (_revMapSandwich.TryGetValue(value - 1, out var value4))
			{
				LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
				luaTable2.Set("exitName", exitName);
				luaTable2.Set("mode", "replace");
				table.DoAction("open", value4, luaTable2);
			}
		}
		else
		{
			table.DoAction("close", pageName);
		}
	}

	public object filterMarkRewardParse(int type, int rewardId)
	{
		switch (type)
		{
		case 1:
		{
			TDStaminaChestDrop data2 = TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetData(rewardId);
			if (data2 != null)
			{
				RewardData rewardData = DataUtil.ParseRewardConfig(data2.need).get_Item(0);
				return new
				{
					name = data2.name.value,
					cost = rewardData.itemNum,
					rewardDisplay = data2.rewardDisplay,
					upDuration = data2.upDuration
				};
			}
			break;
		}
		case 2:
		{
			TDFishPond data = TDBaseTable<TDFishPondTable, TDFishPond, int>.GetData(rewardId);
			if (!(data != null))
			{
				break;
			}
			int fishGroup = data.fishGroup;
			List<FilterMarkReward> list = new List<FilterMarkReward>();
			List<int> groupFish = TDBaseTable<TDFishGroupTable, TDFishGroup, int>.GetInstance().GetGroupFish(fishGroup);
			if (groupFish != null && groupFish.Count > 0)
			{
				foreach (int item in groupFish)
				{
					LuaTable luaTable = LuaShitManager.GetTable("L_ItemTplManager").DoFunc<int, LuaTable>("getCommonItem", item);
					if (luaTable != null)
					{
						list.Add(new FilterMarkReward
						{
							id = item,
							type = 1,
							quality = luaTable.Get<int>("quality")
						});
					}
				}
				list.Sort((FilterMarkReward a, FilterMarkReward b) =>
				{
					FilterMarkReward filterMarkReward = a;
					FilterMarkReward filterMarkReward2 = b;
					return filterMarkReward2.quality.CompareTo(filterMarkReward.quality);
				});
			}
			return list;
		}
		}
		return null;
	}

	private MapNodeBase createSpecialPetNode(TDWorldmap wpTpl, Vector3 configPos, int specialType, int sceneId)
	{
		if (!(CreateMapNode(mapSievingType.specialPet) is MapSpecialPetNode mapSpecialPetNode))
		{
			MJLog.LogError("创建MapSpecialPetNode失败，objId:{0}", wpTpl.id);
			return null;
		}
		mapSpecialPetNode.id = wpTpl.id;
		mapSpecialPetNode.worldMapId = wpTpl.id;
		mapSpecialPetNode.configPos = configPos;
		mapSpecialPetNode.sceneId = sceneId;
		TDWorldFilterMark? tDWorldFilterMark = null;
		List<TDWorldFilterMark> listDataBySceneId = TDWorldFilterMarkTable.GetListDataBySceneId(0, 99);
		if (listDataBySceneId != null)
		{
			foreach (TDWorldFilterMark item in listDataBySceneId)
			{
				if (item.param == specialType)
				{
					tDWorldFilterMark = item;
					break;
				}
			}
		}
		if (tDWorldFilterMark != null)
		{
			TDWorldFilterMark value = tDWorldFilterMark.Value;
			if (value.icon == null || value.icon.Length == 0)
			{
				MJLog.LogError("worldFilterMark表中id为{0}的icon字段为空，跳过该特殊宠物", value.id);
				return null;
			}
			mapSpecialPetNode.iconPath = value.icon[0];
			if (value.iconBg != null && value.iconBg.Length != 0 && !string.IsNullOrEmpty(value.iconBg[0]))
			{
				mapSpecialPetNode.iconBg = value.iconBg[0];
			}
			mapSpecialPetNode.filterMarkId = value.id;
			mapSpecialPetNode.name = value.name.value;
			mapSpecialPetNode.desc = value.des.value;
			mapSpecialPetNode.rewardShow = value.RewardShow;
			mapSpecialPetNode.param = value.param;
			return mapSpecialPetNode;
		}
		return null;
	}

	private static bool IsNightTime()
	{
		float sceneTimeOfDay = GameTime.GetSceneTimeOfDay();
		if (sceneTimeOfDay > 600f)
		{
			return !(sceneTimeOfDay < 1800f);
		}
		return true;
	}

	private static Vector3 GetMainPlayerPosOrBirth()
	{
		Vector3 vector = (AzurWorld.playerMgr?.myPlayerData?.mapData)?.GetPlayerPosition() ?? Vector3.zero;
		if (vector == Vector3.zero && AzurWorld.playerMgr?.myPlayerData != null)
		{
			vector = AzurWorld.playerMgr.myPlayerData.playerBirthPos;
		}
		return vector;
	}

	private static string GetPetPixelIcon(int petConfigId)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petConfigId);
		if (data == null || data.petPixelIcon == null || data.petPixelIcon.Length == 0)
		{
			return string.Empty;
		}
		return data.petPixelIcon[0];
	}

	private static string GetPetIcon(int petConfigId)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petConfigId);
		if (data == null || data.petIcon == null || data.petIcon.Length == 0)
		{
			return string.Empty;
		}
		return data.petIcon[0];
	}

	private static string GetPetName(int petConfigId)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petConfigId);
		if (!(data != null))
		{
			return string.Empty;
		}
		return data.name.value;
	}

	private static int GetHomeSceneId()
	{
		return TDGameTable.GetDataByDefaultInt("HOME_ID", 700);
	}

	private void CollectKiboEnemyGroupInfo(int petConfigId, HashSet<int> worldEnemyGroupIds, Dictionary<int, int> enemyPackIdByGroupId, Dictionary<int, int> enemyIndexByGroupId)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, TDEnemy> item in TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance())
		{
			TDEnemy value = item.Value;
			if (value.GetBasePetId() == petConfigId)
			{
				hashSet.Add(value.id);
			}
		}
		if (hashSet.Count == 0)
		{
			return;
		}
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (KeyValuePair<int, TDEnemyPack> item2 in TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetInstance())
		{
			TDEnemyPack value2 = item2.Value;
			if (hashSet.Contains(value2.enemyId))
			{
				hashSet2.Add(value2.id);
			}
		}
		if (hashSet2.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, TDWorldEnemyGroup> item3 in TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetInstance())
		{
			TDWorldEnemyGroup value3 = item3.Value;
			List<int> enemyList = value3.enemyList;
			if (enemyList == null || enemyList.Count == 0)
			{
				continue;
			}
			for (int i = 0; i < enemyList.Count; i++)
			{
				int num = enemyList.get_Item(i);
				if (hashSet2.Contains(num))
				{
					int id = value3.id;
					if (worldEnemyGroupIds.Add(id))
					{
						enemyPackIdByGroupId.set_Item(id, num);
						enemyIndexByGroupId.set_Item(id, i);
					}
				}
			}
		}
	}

	private MapNodeBase CreateKiboHabitatMapNode(bool isBigMap, int worldMapId, Vector3 configPos, string petIcon, string petName, int sceneId, int petConfigId, int enemyPackId, int enemyIndex, int enemyGroupId, float probability)
	{
		if (isBigMap)
		{
			if (!(CreateMapNode(mapSievingType.kiboGroup) is MapKiboNode mapKiboNode))
			{
				return null;
			}
			mapKiboNode.id = worldMapId;
			mapKiboNode.configPos = configPos;
			mapKiboNode.iconPath = petIcon;
			mapKiboNode.name = petName;
			mapKiboNode.sceneId = sceneId;
			mapKiboNode.petId = petConfigId;
			mapKiboNode.enemyPackId = enemyPackId;
			mapKiboNode.enemyIndex = enemyIndex;
			mapKiboNode.param = enemyGroupId;
			return mapKiboNode;
		}
		MapNodeBase mapNodeBase = CreateMapNode(mapSievingType.kiboHabitat);
		if (mapNodeBase == null)
		{
			return null;
		}
		mapNodeBase.id = worldMapId;
		mapNodeBase.configPos = configPos;
		mapNodeBase.iconPath = petIcon;
		mapNodeBase.name = petName;
		mapNodeBase.sceneId = sceneId;
		mapNodeBase.probabilityVal = probability;
		return mapNodeBase;
	}

	private void AppendKiboFixedNodes(int sceneId, bool isBigMap, int petConfigId, string petIcon, string petName, IReadOnlyCollection<int> worldEnemyGroupIds, IReadOnlyDictionary<int, int> enemyPackIdByGroupId, IReadOnlyDictionary<int, int> enemyIndexByGroupId, List<MapNodeBase> fixedNodes, List<(TDWorldmap worldMapTpl, int randomBornPosId, int worldEnemyGroupId)> mascotNodes)
	{
		foreach (KeyValuePair<int, TDWorldmap> item in TDWorldmapTable.GetInstance(sceneId))
		{
			TDWorldmap value = item.Value;
			if (value.spawnerId == 0)
			{
				continue;
			}
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(value.spawnerId);
			if (data.id == 0 || data.objectType != 50)
			{
				continue;
			}
			int expandId = value.expandId;
			if (!worldEnemyGroupIds.Contains(expandId))
			{
				continue;
			}
			string expandParam = value.GetExpandParam("specialRandomBornPos");
			if (!string.IsNullOrEmpty(expandParam) && int.TryParse(expandParam, out var result))
			{
				mascotNodes.Add((value, result, expandId));
			}
			else if (!value.referObject)
			{
				enemyPackIdByGroupId.TryGetValue(expandId, out var value2);
				enemyIndexByGroupId.TryGetValue(expandId, out var value3);
				MapNodeBase mapNodeBase = CreateKiboHabitatMapNode(isBigMap, value.id, value.Position, petIcon, petName, sceneId, petConfigId, value2, value3, expandId, 100f);
				if (mapNodeBase != null)
				{
					fixedNodes.Add(mapNodeBase);
				}
			}
		}
	}

	private void AppendKiboRandomNodes(int sceneId, bool isNight, bool isBigMap, int petConfigId, string petIcon, string petName, IReadOnlyCollection<int> worldEnemyGroupIds, IReadOnlyDictionary<int, int> enemyPackIdByGroupId, IReadOnlyDictionary<int, int> enemyIndexByGroupId, List<MapNodeBase> randomNodes)
	{
		Dictionary<int, MapNodeBase> dictionary = new Dictionary<int, MapNodeBase>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, TDWorldEnemyGroupRandom> item in TDBaseTable<TDWorldEnemyGroupRandomTable, TDWorldEnemyGroupRandom, int>.GetInstance())
		{
			TDWorldEnemyGroupRandom value = item.Value;
			string value2 = value.enemyGroupRandom;
			if (!string.IsNullOrEmpty(value.commonCondition) && WorldAdapter.CheckConditionIsComplete(value.commonCondition, isGroup: true) && !string.IsNullOrEmpty(value.conditionCompleteEnemyGroup))
			{
				value2 = value.conditionCompleteEnemyGroup;
			}
			if (string.IsNullOrEmpty(value2))
			{
				continue;
			}
			Dictionary<int, string> dict = new Dictionary<int, string>();
			value2.ToDict(ref dict);
			int num = ((!isNight) ? 1 : 2);
			foreach (KeyValuePair<int, string> item2 in dict)
			{
				if (item2.Key != 0 && item2.Key != num)
				{
					continue;
				}
				string[] array = item2.Value.Split(',');
				if (array.Length < 2 || array.Length % 2 != 0)
				{
					continue;
				}
				int num2 = 0;
				for (int i = 1; i < array.Length; i += 2)
				{
					num2 += (int.TryParse(array[i], out var result) ? result : 0);
				}
				if (num2 <= 0)
				{
					continue;
				}
				for (int j = 0; j < array.Length; j += 2)
				{
					if (!int.TryParse(array[j], out var result2) || !worldEnemyGroupIds.Contains(result2))
					{
						continue;
					}
					float num3 = (float)(int.TryParse(array[j + 1], out var result3) ? result3 : 0) * 100f / (float)num2;
					foreach (KeyValuePair<int, TDWorldmap> item3 in TDWorldmapTable.GetInstance(sceneId))
					{
						TDWorldmap value3 = item3.Value;
						if (value3.spawnerId == 0 || value3.referObject)
						{
							continue;
						}
						TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(value3.spawnerId);
						if (data.id == 0 || data.objectType != 51 || value3.expandId != value.id)
						{
							continue;
						}
						enemyPackIdByGroupId.TryGetValue(result2, out var value4);
						enemyIndexByGroupId.TryGetValue(result2, out var value5);
						MapNodeBase value6;
						if (isBigMap)
						{
							if (hashSet.Add(value3.id))
							{
								MapNodeBase mapNodeBase = CreateKiboHabitatMapNode(isBigMap: true, value3.id, value3.Position, petIcon, petName, sceneId, petConfigId, value4, value5, result2, num3);
								if (mapNodeBase != null)
								{
									randomNodes.Add(mapNodeBase);
								}
							}
						}
						else if (dictionary.TryGetValue(value3.id, out value6))
						{
							value6.probabilityVal += num3;
						}
						else
						{
							MapNodeBase mapNodeBase2 = CreateKiboHabitatMapNode(isBigMap: false, value3.id, value3.Position, petIcon, petName, sceneId, petConfigId, value4, value5, result2, num3);
							if (mapNodeBase2 != null)
							{
								dictionary.set_Item(value3.id, mapNodeBase2);
								randomNodes.Add(mapNodeBase2);
							}
						}
					}
				}
			}
		}
	}

	private void AppendKiboMascotNodes(int sceneId, bool isBigMap, int petConfigId, string petIcon, string petName, IReadOnlyDictionary<int, int> enemyPackIdByGroupId, IReadOnlyDictionary<int, int> enemyIndexByGroupId, IReadOnlyList<(TDWorldmap worldMapTpl, int randomBornPosId, int worldEnemyGroupId)> mascotNodes, List<MapNodeBase> outputNodes)
	{
		for (int i = 0; i < mascotNodes.Count; i++)
		{
			(TDWorldmap, int, int) tuple = mascotNodes.get_Item(i);
			TDWorldPathNode data = TDBaseTable<TDWorldPathNodeTable, TDWorldPathNode, int>.GetData(tuple.Item2);
			if (data.id == 0)
			{
				continue;
			}
			IReadOnlyList<Vector3> pathNodeVector = data.GetPathNodeVector();
			if (pathNodeVector == null || pathNodeVector.Count == 0 || tuple.Item1.referObject)
			{
				continue;
			}
			float probability = 100f / (float)pathNodeVector.Count;
			enemyPackIdByGroupId.TryGetValue(tuple.Item3, out var value);
			enemyIndexByGroupId.TryGetValue(tuple.Item3, out var value2);
			for (int j = 0; j < pathNodeVector.Count; j++)
			{
				MapNodeBase mapNodeBase = CreateKiboHabitatMapNode(isBigMap, tuple.Item1.id, pathNodeVector.get_Item(j), petIcon, petName, sceneId, petConfigId, value, value2, tuple.Item3, probability);
				if (mapNodeBase != null)
				{
					outputNodes.Add(mapNodeBase);
				}
			}
		}
	}

	private List<MapNodeBase> BuildKiboHabitatNodes(int sceneId, int petConfigId, bool isNight, bool isBigMap, bool ifFixedOnly)
	{
		sceneId = GetVaildSceneId(sceneId);
		List<MapNodeBase> list = new List<MapNodeBase>();
		HashSet<int> hashSet = new HashSet<int>();
		Dictionary<int, int> enemyPackIdByGroupId = new Dictionary<int, int>();
		Dictionary<int, int> enemyIndexByGroupId = new Dictionary<int, int>();
		CollectKiboEnemyGroupInfo(petConfigId, hashSet, enemyPackIdByGroupId, enemyIndexByGroupId);
		if (hashSet.Count == 0)
		{
			return list;
		}
		string petPixelIcon = GetPetPixelIcon(petConfigId);
		string petName = GetPetName(petConfigId);
		List<MapNodeBase> list2 = new List<MapNodeBase>();
		List<MapNodeBase> list3 = new List<MapNodeBase>();
		List<(TDWorldmap, int, int)> mascotNodes = new List<(TDWorldmap, int, int)>();
		AppendKiboFixedNodes(sceneId, isBigMap, petConfigId, petPixelIcon, petName, hashSet, enemyPackIdByGroupId, enemyIndexByGroupId, list2, mascotNodes);
		if (ifFixedOnly)
		{
			return list2;
		}
		AppendKiboRandomNodes(sceneId, isNight, isBigMap, petConfigId, petPixelIcon, petName, hashSet, enemyPackIdByGroupId, enemyIndexByGroupId, list3);
		List<MapNodeBase> list4 = new List<MapNodeBase>();
		AppendKiboMascotNodes(sceneId, isBigMap, petConfigId, petPixelIcon, petName, enemyPackIdByGroupId, enemyIndexByGroupId, mascotNodes, list4);
		list.AddRange(list2);
		list.AddRange(list3);
		list.AddRange(list4);
		return list;
	}

	private MapKiboNode GetCurTrackKiboNodeInternal(int petConfigId, bool selfMap, out int mapAreaId)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		mapAreaId = AzurWorld.areaManager.GetMapAreaId();
		bool isNight = IsNightTime();
		bool flag = curWorldId == GetHomeSceneId();
		List<MapNodeBase> list = ((!flag) ? BuildKiboHabitatNodes(curWorldId, petConfigId, isNight, isBigMap: true, ifFixedOnly: true) : new List<MapNodeBase>());
		if ((list == null || list.Count == 0) | flag)
		{
			if (!selfMap)
			{
				foreach (KeyValuePair<int, TDArea> item in TDBaseTable<TDAreaTable, TDArea, int>.GetInstance())
				{
					TDArea value = item.Value;
					if (value.isShowName && (string.IsNullOrEmpty(value.unlockCondition) || WorldAdapter.CheckConditionIsComplete(value.unlockCondition, isGroup: true)))
					{
						List<MapNodeBase> list2 = BuildKiboHabitatNodes(value.sceneId, petConfigId, isNight, isBigMap: true, ifFixedOnly: true);
						if (list2 != null && list2.Count != 0)
						{
							mapAreaId = value.worldAreaId;
							return list2.get_Item(0) as MapKiboNode;
						}
					}
				}
			}
			mapAreaId = 0;
			return null;
		}
		Vector3 mainPlayerPosOrBirth = GetMainPlayerPosOrBirth();
		if (mainPlayerPosOrBirth == Vector3.zero)
		{
			return list.get_Item(0) as MapKiboNode;
		}
		MapKiboNode result = null;
		float num = float.MaxValue;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) is MapKiboNode mapKiboNode && AzurWorld.service.map.IsObjectActive(mapKiboNode.id) && !m_mapStore.IsTrackedKiboClearedInGroup(mapKiboNode.id, (uint)mapKiboNode.sceneId, petConfigId))
			{
				float num2 = Vector3.Distance(mainPlayerPosOrBirth, mapKiboNode.configPos);
				if (num2 < num)
				{
					num = num2;
					result = mapKiboNode;
				}
			}
		}
		return result;
	}

	private void RequestTrackKiboFromServer(int petId, TrackKiboRequestMode mode, int currentNodeId = 0, bool catalogSession = false)
	{
		uint ts = GenerateTrackKiboRequestTs();
		TrackKiboRequestContext value = new TrackKiboRequestContext
		{
			petId = petId,
			ts = ts,
			mode = mode,
			currentNodeId = currentNodeId,
			catalogSession = catalogSession
		};
		_pendingTrackKiboRequests.set_Item(ts, value);
		ReqTrackPet(petId, ts, (int errorCode, object msgData) =>
		{
			OnTrackKiboReqAck(ts, errorCode);
		});
	}

	private uint GenerateTrackKiboRequestTs()
	{
		uint num = (uint)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		if (num == 0 || num <= _trackKiboRequestTsSeed)
		{
			num = _trackKiboRequestTsSeed + 1;
		}
		if (num == 0)
		{
			num = 1u;
		}
		_trackKiboRequestTsSeed = num;
		return num;
	}

	private void OnTrackKiboReqAck(uint ts, int errorCode)
	{
		if (_pendingTrackKiboRequests.TryGetValue(ts, out var value) && errorCode != 0)
		{
			_pendingTrackKiboRequests.Remove(ts);
			HandleTrackKiboNoTarget(value, errorCode);
		}
	}

	private void HandleTrackPetRsp(int errorCode, object msgData)
	{
		if (!(msgData is CSTrackPetRsp cSTrackPetRsp) || !_pendingTrackKiboRequests.TryGetValue(cSTrackPetRsp.ts, out var value))
		{
			return;
		}
		_pendingTrackKiboRequests.Remove(cSTrackPetRsp.ts);
		if (errorCode != 0 || cSTrackPetRsp.mapId == 0 || cSTrackPetRsp.objId == 0 || cSTrackPetRsp.pos == null)
		{
			HandleTrackKiboNoTarget(value, errorCode);
			return;
		}
		MapKiboNode mapKiboNode = BuildTrackKiboNodeFromServerResult((int)cSTrackPetRsp.mapId, (int)cSTrackPetRsp.objId, value.petId, cSTrackPetRsp.pos);
		if (mapKiboNode == null)
		{
			HandleTrackKiboNoTarget(value, errorCode);
		}
		else
		{
			HandleTrackKiboSuccess(value, mapKiboNode);
		}
	}

	private MapKiboNode BuildTrackKiboNodeFromServerResult(int sceneId, int worldMapId, int petConfigId, Position serverPos)
	{
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, sceneId);
		if (data == null)
		{
			return null;
		}
		if (!(CreateMapNode(mapSievingType.kiboGroup) is MapKiboNode mapKiboNode))
		{
			return null;
		}
		mapKiboNode.id = data.id;
		mapKiboNode.worldMapId = worldMapId;
		mapKiboNode.configPos = new Vector3((float)serverPos.x / 100f, (float)serverPos.y / 100f, (float)serverPos.z / 100f);
		mapKiboNode.fromServerTrack = true;
		mapKiboNode.iconPath = GetPetIcon(petConfigId);
		mapKiboNode.name = GetPetName(petConfigId);
		mapKiboNode.sceneId = sceneId;
		mapKiboNode.petId = petConfigId;
		TDWorldFilterMark? templateByMarkType = TDWorldFilterMarkTable.GetTemplateByMarkType(42);
		if (templateByMarkType.HasValue)
		{
			TDWorldFilterMark value = templateByMarkType.Value;
			mapKiboNode.filterMarkId = value.id;
			if (value.iconBg != null && value.iconBg.Length != 0)
			{
				mapKiboNode.iconBg = value.iconBg[0];
			}
			mapKiboNode.desc = value.des.value;
			mapKiboNode.SetRewardShow(value.rewardShow);
		}
		FillTrackKiboEnemyInfo(mapKiboNode, data.id, petConfigId);
		return mapKiboNode;
	}

	private void FillTrackKiboEnemyInfo(MapKiboNode node, int worldMapId, int petConfigId)
	{
		List<MapNodeBase> list = BuildKiboHabitatNodes(node.sceneId, petConfigId, IsNightTime(), isBigMap: true, ifFixedOnly: false);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) is MapKiboNode mapKiboNode && mapKiboNode.id == worldMapId)
			{
				node.param = mapKiboNode.param;
				node.enemyPackId = mapKiboNode.enemyPackId;
				node.enemyIndex = mapKiboNode.enemyIndex;
				break;
			}
		}
	}

	private void HandleTrackKiboSuccess(TrackKiboRequestContext context, MapKiboNode node)
	{
		switch (context.mode)
		{
		case TrackKiboRequestMode.OpenBigMap:
			OpenBigMapForTrackKiboNode(node);
			break;
		case TrackKiboRequestMode.FocusOpenedMap:
			FocusOpenedMapTrackKiboNode(node);
			break;
		case TrackKiboRequestMode.BigWorldTarget:
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("residual_code_mapmanager_02"));
			m_mapStore.SetTrackKiboNode(node);
			m_mapStore.SetNodeTargetTracing((uint)node.sceneId, node);
			ClassManager.Free(node);
			break;
		case TrackKiboRequestMode.NextNode:
			if (context.currentNodeId == node.id)
			{
				ClassManager.Free(node);
				HandleTrackKiboNoTarget(context, 0);
				break;
			}
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("residual_code_mapmanager_02"));
			m_mapStore.SetTrackKiboNode(node, context.catalogSession);
			m_mapStore.SetNodeTargetTracing((uint)node.sceneId, node);
			ClassManager.Free(node);
			break;
		}
	}

	private void FocusOpenedMapTrackKiboNode(MapKiboNode node)
	{
		PageBigMap page = UIManager.GetPage<PageBigMap>("pageBigMap");
		if (page != null && page.IsCurrentMapScene(node.sceneId) && node.sceneId == AzurWorld.Instance.CurWorldId)
		{
			m_mapStore.SetPreviewKiboNode(node);
			ClassManager.Free(node);
			page.FocusOpenedTrackKiboNode();
		}
		else if (page != null)
		{
			MapCollectionTraceFlow.RequestKiboTransfer(node, page);
			ClassManager.Free(node);
		}
		else
		{
			OpenBigMapForTrackKiboNode(node);
		}
	}

	private void OpenBigMapForTrackKiboNode(MapKiboNode node)
	{
		int num = ResolveTrackKiboMapAreaId(node);
		m_mapStore.SetPreviewKiboNode(node);
		PageBigMapOptions pageBigMapOptions = ClassManager.Get<PageBigMapOptions>();
		pageBigMapOptions.areaId = ((num > 0) ? num : 10000);
		pageBigMapOptions.trackNode = node;
		UIManager.Open("pageBigMap", pageBigMapOptions);
	}

	private int ResolveTrackKiboMapAreaId(MapKiboNode node)
	{
		if (node == null)
		{
			return 0;
		}
		if (node.sceneId == AzurWorld.Instance.CurWorldId)
		{
			int mapAreaId = AzurWorld.areaManager.GetMapAreaId();
			if (mapAreaId > 0)
			{
				return mapAreaId;
			}
		}
		int itemAreaIdWithPos = AzurWorld.WorldMapMgr.GetItemAreaIdWithPos(node.sceneId, node.configPos);
		if (itemAreaIdWithPos > 0)
		{
			return itemAreaIdWithPos;
		}
		foreach (KeyValuePair<int, TDArea> item in TDBaseTable<TDAreaTable, TDArea, int>.GetInstance())
		{
			TDArea value = item.Value;
			if (value.sceneId == node.sceneId && value.isShowName && (string.IsNullOrEmpty(value.unlockCondition) || WorldAdapter.CheckConditionIsComplete(value.unlockCondition, isGroup: true)))
			{
				return value.worldAreaId;
			}
		}
		return 0;
	}

	private void HandleTrackKiboNoTarget(TrackKiboRequestContext context, int errorCode)
	{
		switch (context.mode)
		{
		case TrackKiboRequestMode.OpenBigMap:
		case TrackKiboRequestMode.FocusOpenedMap:
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_pet_track_big_world_not_exist"));
			break;
		case TrackKiboRequestMode.BigWorldTarget:
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("residual_code_mapmanager_01"));
			m_mapStore.DisposeNodeTarget();
			break;
		case TrackKiboRequestMode.NextNode:
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("residual_code_mapmanager_01"));
			m_mapStore.DisposeNodeTarget();
			break;
		}
	}

	private void OnEvent_KibossEnterMapRange(EWorldEvent e, VarList varList)
	{
		int entityId = varList.GetInt(0);
		EntityHandle entity = EntityManager.GetEntity(entityId);
		MythicalPetData mythicalPet = new MythicalPetData(9910u, entityId, AzurWorld.Instance.CurWorldId, entity.entity.transform.position);
		StoreManager.GetStore<MapStore>().SetMythicalPet(mythicalPet);
	}

	private void OnEvent_KibossExitMapRange(EWorldEvent e, VarList varList)
	{
	}

	public Dictionary<mapSievingType, List<MapNodeBase>> getPetCatalogMapNodeDic(int sceneId, int petConfigId, bool isNight)
	{
		sceneId = GetVaildSceneId(sceneId);
		return new Dictionary<mapSievingType, List<MapNodeBase>> { [mapSievingType.kiboHabitat] = BuildKiboHabitatNodes(sceneId, petConfigId, isNight, isBigMap: false, ifFixedOnly: false) };
	}

	public bool checkIfBoss(int petConfigId)
	{
		TDEnemyTable instance = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetInstance();
		if (instance != null)
		{
			foreach (KeyValuePair<int, TDEnemy> item in instance)
			{
				TDEnemy value = item.Value;
				if (value.GetBasePetId() == petConfigId && value.enemyType == 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckIsTargetKiboAlive(MapNodeBase node)
	{
		if (!AzurWorld.service.map.IsObjectActive(node.id))
		{
			return false;
		}
		List<EntityHandle> allMonsters = EntityManager.GetAllMonsters();
		if (allMonsters != null)
		{
			foreach (EntityHandle item in allMonsters)
			{
				MonsterData monsterData = (MonsterData)(item?.entity?.data);
				if (monsterData?.BelongGroup != null && monsterData?.BelongGroup.ObjID == node.id)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void getNextTrackKiboNode()
	{
		foreach (TrackKiboRequestContext value in _pendingTrackKiboRequests.Values)
		{
			if (value.mode == TrackKiboRequestMode.NextNode)
			{
				return;
			}
		}
		KiboTrackNodeInfo trackKiboNode = m_mapStore.GetTrackKiboNode();
		if (trackKiboNode != null)
		{
			RequestTrackKiboFromServer(trackKiboNode.petId, TrackKiboRequestMode.NextNode, trackKiboNode.id, m_mapStore.IsCatalogKiboTracking());
		}
	}

	public MapKiboNode getCurTrackKiboNode(int petConfigId, out int mapAreaId)
	{
		return GetCurTrackKiboNodeInternal(petConfigId, selfMap: false, out mapAreaId);
	}

	public MapKiboNode getCurTrackKiboNodeOnCurrentMap(int petConfigId, out int mapAreaId)
	{
		return GetCurTrackKiboNodeInternal(petConfigId, selfMap: true, out mapAreaId);
	}

	public List<MapNodeBase> getCurKiBoHabitatNode(int sceneId, int petConfigId, bool isNight, bool isBigMap = false, bool ifFixedOnly = false)
	{
		return BuildKiboHabitatNodes(sceneId, petConfigId, isNight, isBigMap, ifFixedOnly);
	}

	internal Vector3 GetKiboTransferAnchorPos(int sceneId, int petId)
	{
		List<MapNodeBase> list = BuildKiboHabitatNodes(sceneId, petId, IsNightTime(), isBigMap: true, ifFixedOnly: false);
		try
		{
			return (list.Count > 0) ? list.get_Item(0).configPos : Vector3.zero;
		}
		finally
		{
			ReleaseMapNodeList(list);
		}
	}

	public void trackBoki(int petId)
	{
		TrackKibo(petId);
	}

	public void TrackKibo(int petId)
	{
		if (petId > 0)
		{
			RequestTrackKiboFromServer(petId, TrackKiboRequestMode.OpenBigMap);
		}
	}

	public void TrackKiboOnOpenedMap(int petId)
	{
		if (petId > 0)
		{
			RequestTrackKiboFromServer(petId, TrackKiboRequestMode.FocusOpenedMap);
		}
	}

	public void TrackKiboBigWorld(int petId)
	{
		if (petId > 0)
		{
			m_mapStore.ClearTrackKiboNode();
			RequestTrackKiboFromServer(petId, TrackKiboRequestMode.BigWorldTarget);
		}
	}

	public List<MapNodeBase> GetCurTrackExploreNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		MapStore store = StoreManager.GetStore<MapStore>();
		IReadOnlyList<NodeTargetInfo> battleExploreTraceInfos = store.GetBattleExploreTraceInfos();
		if (battleExploreTraceInfos != null && battleExploreTraceInfos.Count > 0 && !isBigMap)
		{
			for (int i = 0; i < battleExploreTraceInfos.Count; i++)
			{
				NodeTargetInfo nodeTargetInfo = battleExploreTraceInfos.get_Item(i);
				if (nodeTargetInfo != null && nodeTargetInfo.sceneId == sceneId)
				{
					MapNodeBase mapNodeBase;
					if (nodeTargetInfo.useSnapshotPosOnly)
					{
						mapNodeBase = ClassManager.Get<MapNode>();
						mapNodeBase.type = nodeTargetInfo.nodeType;
					}
					else
					{
						mapNodeBase = CreateMapNode((mapSievingType)nodeTargetInfo.nodeType);
					}
					if (mapNodeBase != null)
					{
						mapNodeBase.id = nodeTargetInfo.id;
						mapNodeBase.configPos = nodeTargetInfo.pos;
						mapNodeBase.iconPath = nodeTargetInfo.icon;
						mapNodeBase.iconBg = nodeTargetInfo.iconBg;
						mapNodeBase.name = nodeTargetInfo.name;
						mapNodeBase.desc = nodeTargetInfo.desc;
						mapNodeBase.sceneId = (int)nodeTargetInfo.sceneId;
						mapNodeBase.filterMarkId = nodeTargetInfo.filterMarkId;
						mapNodeBase.worldMapId = nodeTargetInfo.worldMapId;
						mapNodeBase.param = nodeTargetInfo.param;
						list.Add(mapNodeBase);
					}
				}
			}
		}
		IReadOnlyList<NodeTargetInfo> exploreNodeTargetTracings = store.GetExploreNodeTargetTracings();
		for (int j = 0; j < exploreNodeTargetTracings.Count; j++)
		{
			TryAddExploreTraceNode(list, sceneId, exploreNodeTargetTracings.get_Item(j));
		}
		return list;
	}

	private void TryAddExploreTraceNode(List<MapNodeBase> result, int sceneId, NodeTargetInfo traceInfo)
	{
		if (traceInfo == null || traceInfo.sceneId == 0 || !IsExploreTraceInfoInScene(sceneId, traceInfo))
		{
			return;
		}
		int worldMapId = traceInfo.worldMapId;
		int nodeType = traceInfo.nodeType;
		TDWorldFilterMark? specialOverrideByWorldmapId = TDWorldFilterMarkTable.GetSpecialOverrideByWorldmapId(sceneId, worldMapId, nodeType);
		TDWorldFilterMark? templateByMarkType = TDWorldFilterMarkTable.GetTemplateByMarkType(nodeType);
		if (!templateByMarkType.HasValue && !specialOverrideByWorldmapId.HasValue)
		{
			return;
		}
		TDWorldFilterMark filterMark = specialOverrideByWorldmapId ?? templateByMarkType.Value;
		if (ShouldShowExploreTraceNode(sceneId, worldMapId, filterMark))
		{
			MapNodeBase mapNodeBase = CreateMapNode((mapSievingType)filterMark.markType);
			if (mapNodeBase != null)
			{
				mapNodeBase.id = traceInfo.id;
				mapNodeBase.configPos = traceInfo.pos;
				mapNodeBase.iconPath = traceInfo.icon;
				mapNodeBase.iconBg = traceInfo.iconBg;
				mapNodeBase.name = traceInfo.name;
				mapNodeBase.desc = traceInfo.desc;
				mapNodeBase.sceneId = (int)traceInfo.sceneId;
				mapNodeBase.filterMarkId = filterMark.id;
				mapNodeBase.worldMapId = worldMapId;
				result.Add(mapNodeBase);
			}
		}
	}

	private bool IsExploreTraceInfoInScene(int sceneId, NodeTargetInfo traceInfo)
	{
		if (traceInfo == null)
		{
			return false;
		}
		int sceneId2 = (int)traceInfo.sceneId;
		if (sceneId2 == sceneId)
		{
			return true;
		}
		if (sceneId2 <= 0)
		{
			return false;
		}
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(sceneId2);
		if (data.id != 0)
		{
			return data.sceneId == sceneId;
		}
		return false;
	}

	private bool ShouldShowExploreTraceNode(int sceneId, int worldMapId, TDWorldFilterMark filterMark)
	{
		if (worldMapId <= 0)
		{
			return false;
		}
		TDWorldmap? dataNullable = TDWorldmapTable.GetDataNullable(worldMapId, sceneId);
		if (!dataNullable.HasValue || dataNullable.Value.id == 0 || dataNullable.Value.referObject)
		{
			return false;
		}
		if (IsWorldMapNodeComplete(dataNullable.Value, worldMapId, sceneId == AzurWorld.Instance.CurWorldId))
		{
			return filterMark.playableFinishPerform == 1;
		}
		return true;
	}

	private bool IsWorldMapNodeComplete(TDWorldmap worldTpl, int worldMapId, bool isCurrentScene)
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldTpl.spawnerId);
		if (data != null && data.objectType == 101)
		{
			PlayableStore store = StoreManager.GetStore<PlayableStore>();
			if (worldTpl.expandId != 0 && store != null)
			{
				return store.CheckIsFinish((uint)worldTpl.expandId);
			}
			return false;
		}
		if (!isCurrentScene)
		{
			return worldTpl.InitialComplete;
		}
		return AzurWorld.service.map.IsObjectComplete(worldMapId);
	}

	public MapNodeBase GetNearestChallengeExploreNode(int trackTypeFilter = -1)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		int markType2;
		if (trackTypeFilter <= 0 || !TDWorldFilterMarkTable.TryGetMarkTypeByTrackType(curWorldId, trackTypeFilter, out var markType) || !WorldFilterMarkByTypeMarkTypes.ByTypeSet.Contains(markType))
		{
			markType2 = ((trackTypeFilter == 2) ? 22 : 23);
		}
		else
		{
			markType2 = markType;
		}
		List<WorldFilterMarkNodeData> listDataByType = TDWorldFilterMarkTable.GetListDataByType(curWorldId, markType2);
		List<MapNodeBase> list = new List<MapNodeBase>();
		AddExploreChallengeNodes(list, curWorldId, listDataByType, trackTypeFilter);
		if (list.Count == 0)
		{
			return null;
		}
		Vector3 vector = (EntityManager.ControllingEntity?.GetEntity<AliveEntity>())?.data.GetPosition() ?? AzurWorld.playerMgr.myPlayerData.playerBirthPos;
		MapNodeBase mapNodeBase = null;
		float num = float.MaxValue;
		foreach (MapNodeBase item in list)
		{
			Vector3 vector2 = item.configPos - vector;
			float num2 = vector2.x * vector2.x + vector2.z * vector2.z;
			if (num2 < num)
			{
				num = num2;
				mapNodeBase = item;
			}
		}
		MapNodeBase mapNodeBase2 = mapNodeBase;
		if (mapNodeBase2 == null)
		{
			if (list.Count <= 0)
			{
				return null;
			}
			mapNodeBase2 = list.get_Item(0);
		}
		return mapNodeBase2;
	}

	public MapNodeBase BuildDetectorTraceMapNode(int worldMapId, int trackTypeFilter)
	{
		if (worldMapId <= 0)
		{
			return null;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (trackTypeFilter <= 0 || !TDWorldFilterMarkTable.TryGetMarkTypeByTrackType(curWorldId, trackTypeFilter, out var markType))
		{
			markType = ((trackTypeFilter == 2) ? 22 : 23);
		}
		TDWorldmap? dataNullable = TDWorldmapTable.GetDataNullable(worldMapId, curWorldId);
		if (dataNullable.HasValue && dataNullable.Value.id != 0)
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(dataNullable.Value.spawnerId);
			if (data != null && TDPlayableTrackTable.TryGetMarkTypeByObjectType(data.objectType, out var markType2))
			{
				markType = markType2;
			}
		}
		TDWorldFilterMark? templateByMarkType = TDWorldFilterMarkTable.GetTemplateByMarkType(markType);
		if (!templateByMarkType.HasValue || templateByMarkType.Value.id == 0)
		{
			return null;
		}
		return BuildBattleExploreTraceMapNode(curWorldId, worldMapId, templateByMarkType.Value);
	}

	private void AddExploreChallengeNodes(List<MapNodeBase> nodeList, int sceneId, List<WorldFilterMarkNodeData> dataList, int trackTypeFilter)
	{
		if (dataList == null)
		{
			return;
		}
		foreach (WorldFilterMarkNodeData data2 in dataList)
		{
			TDWorldFilterMark filterMark = data2.filterMark;
			if ((trackTypeFilter >= 0 && filterMark.trackType != trackTypeFilter) || filterMark.icon == null || filterMark.icon.Length == 0)
			{
				continue;
			}
			mapSievingType markType = (mapSievingType)filterMark.markType;
			MapNodeBase mapNodeBase = CreateMapNode(markType);
			if (mapNodeBase == null)
			{
				continue;
			}
			TDWorldmap data = TDWorldmapTable.GetData(data2.worldmapId, sceneId);
			if (data == null)
			{
				continue;
			}
			int posId = filterMark.posId;
			if (posId == 0)
			{
				mapNodeBase.id = data.id;
			}
			else
			{
				mapNodeBase.birthPosId = posId;
				mapNodeBase.id = posId;
				try
				{
					mapNodeBase.isUnlock = _sceneStore.DoFunc<int, bool>("getPointIsUnlock", posId);
				}
				catch
				{
					mapNodeBase.isUnlock = false;
				}
			}
			mapNodeBase.configPos = data.Position;
			mapNodeBase.iconPath = filterMark.icon[0];
			if (filterMark.iconBg != null && filterMark.iconBg.Length != 0)
			{
				mapNodeBase.iconBg = filterMark.iconBg[0];
			}
			mapNodeBase.filterMarkId = filterMark.id;
			mapNodeBase.SetName(filterMark.name.value);
			mapNodeBase.SetDesc(filterMark.des.value);
			mapNodeBase.sceneId = sceneId;
			mapNodeBase.SetRewardShow(filterMark.rewardShow);
			mapNodeBase.param = filterMark.param;
			mapNodeBase.worldMapId = data2.worldmapId;
			if (!IsWorldMapNodeComplete(data, data2.worldmapId, sceneId == AzurWorld.Instance.CurWorldId))
			{
				nodeList.Add(mapNodeBase);
			}
		}
	}

	public MapNodeBase BuildBattleExploreTraceMapNode(int sceneId, int worldMapId, TDWorldFilterMark seedFilterMark)
	{
		if (seedFilterMark.id == 0 || worldMapId <= 0)
		{
			return null;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, sceneId);
		if (data == null)
		{
			return null;
		}
		TDWorldFilterMark? specialOverrideByWorldmapId = TDWorldFilterMarkTable.GetSpecialOverrideByWorldmapId(sceneId, worldMapId, seedFilterMark.markType);
		TDWorldFilterMark? templateByMarkType = TDWorldFilterMarkTable.GetTemplateByMarkType(seedFilterMark.markType);
		TDWorldFilterMark tDWorldFilterMark;
		if (specialOverrideByWorldmapId.HasValue)
		{
			tDWorldFilterMark = specialOverrideByWorldmapId.Value;
		}
		else
		{
			tDWorldFilterMark = ((!templateByMarkType.HasValue) ? seedFilterMark : templateByMarkType.Value);
		}
		if (tDWorldFilterMark.icon == null || tDWorldFilterMark.icon.Length == 0)
		{
			return null;
		}
		mapSievingType markType = (mapSievingType)tDWorldFilterMark.markType;
		MapNodeBase mapNodeBase = CreateMapNode(markType);
		if (mapNodeBase == null)
		{
			return null;
		}
		int posId = tDWorldFilterMark.posId;
		if (posId == 0)
		{
			mapNodeBase.id = data.id;
		}
		else
		{
			mapNodeBase.birthPosId = posId;
			mapNodeBase.id = posId;
			try
			{
				mapNodeBase.isUnlock = m_SceneStore.DoFunc<int, bool>("getPointIsUnlock", posId);
			}
			catch
			{
				mapNodeBase.isUnlock = false;
			}
		}
		mapNodeBase.configPos = data.Position;
		mapNodeBase.iconPath = tDWorldFilterMark.icon[0];
		if (tDWorldFilterMark.iconBg != null && tDWorldFilterMark.iconBg.Length != 0)
		{
			mapNodeBase.iconBg = tDWorldFilterMark.iconBg[0];
		}
		mapNodeBase.filterMarkId = tDWorldFilterMark.id;
		mapNodeBase.SetName(tDWorldFilterMark.name.value);
		mapNodeBase.SetDesc(tDWorldFilterMark.des.value);
		mapNodeBase.sceneId = sceneId;
		mapNodeBase.SetRewardShow(tDWorldFilterMark.rewardShow);
		mapNodeBase.param = tDWorldFilterMark.param;
		mapNodeBase.worldMapId = worldMapId;
		return mapNodeBase;
	}

	private void OnBossEnterBattleRange(EWorldObjectEvent id, VarList args)
	{
		if (!args.GetBool(0))
		{
			return;
		}
		EntityHandle entity = EntityManager.GetEntity(args.GetInt(1));
		if (entity == null || !entity.IsValid())
		{
			return;
		}
		MonsterEntity entity2 = entity.GetEntity<MonsterEntity>();
		if (entity2?.data.BelongUnit?.BelongGroup != null)
		{
			int objID = entity2.data.BelongUnit.BelongGroup.ObjID;
			if (objID > 0 && !WorldAdapter.CheckObjDiscovered(AzurWorld.Instance.CurWorldId, objID))
			{
				CSRepeatedUint32 cSRepeatedUint = ProtoFactory.Get<CSRepeatedUint32>();
				cSRepeatedUint.u32s = new uint[1] { (uint)objID };
				NetManager.SendMessage(CSProtoIDType.CSProtoWorldObjDiscovery, cSRepeatedUint, null, isMask: false);
				int curWorldId = AzurWorld.Instance.CurWorldId;
				StoreManager.GetStore<MapStore>().SetObjDiscovered((uint)curWorldId, (uint)objID);
				EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshBossNode, VarList.Get() < objID);
			}
		}
	}

	private int GetBossNodeSceneId(int worldMapId)
	{
		if (worldMapId <= 0)
		{
			return 0;
		}
		if (_bossNodeSceneIdCache.TryGetValue(worldMapId, out var value))
		{
			return value;
		}
		value = 0;
		foreach (KeyValuePair<int, TDWorldFilterMark> item in TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance())
		{
			TDWorldFilterMark value2 = item.Value;
			if (value2.showIf == 0 && value2.worldmapId == worldMapId && (value2.markType == 11 || value2.markType == 15 || value2.markType == 96))
			{
				value = value2.worldId;
				if (value > 0)
				{
					break;
				}
			}
		}
		_bossNodeSceneIdCache.set_Item(worldMapId, value);
		return value;
	}

	public bool IsUnLockBossNodeByID(int id)
	{
		if (id <= 0)
		{
			return false;
		}
		foreach (KeyValuePair<int, TDWorldFilterMark> item in TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance())
		{
			TDWorldFilterMark value = item.Value;
			if (value.showIf == 0 && value.worldmapId == id)
			{
				if (value.markType == 96)
				{
					return true;
				}
				if (value.markType == 11)
				{
					return true;
				}
			}
		}
		int num = GetBossNodeSceneId(id);
		if (num <= 0)
		{
			num = AzurWorld.Instance.CurWorldId;
		}
		return WorldAdapter.CheckObjDiscovered(num, id);
	}

	public bool IsBossDiscoveredForDetailButton(int id)
	{
		if (id <= 0)
		{
			return false;
		}
		int num = GetBossNodeSceneId(id);
		if (num <= 0)
		{
			num = AzurWorld.Instance.CurWorldId;
		}
		return WorldAdapter.CheckObjDiscovered(num, id);
	}

	public bool IsBossTransferUnlocked(MapNodeBase node)
	{
		if (node == null)
		{
			return false;
		}
		TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(node.filterMarkId);
		if (data.id == 0 || data.bossPosId <= 0)
		{
			return false;
		}
		if (!CheckPointIsUnlock(node.bossPosId))
		{
			return false;
		}
		int id = ((node.worldMapId > 0) ? node.worldMapId : node.id);
		return IsBossDiscoveredForDetailButton(id);
	}

	public bool CheckPointIsUnlock(int id)
	{
		return m_SceneStore.DoFunc<int, bool>("getPointIsUnlock", id);
	}

	public bool IsTransferBoss(mapSievingType markType)
	{
		if (markType != mapSievingType.boss)
		{
			return markType == mapSievingType.monsterBoss;
		}
		return true;
	}

	public int[] GetEntriesByMapId(int worldMapId, int sceneId)
	{
		m_checkEnemyGroupExist.Clear();
		fixedEntries.Clear();
		if (worldMapId <= 0)
		{
			return null;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, sceneId);
		if (data != null && data.expandId > 0)
		{
			TDWorldEnemyGroup data2 = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(data.expandId);
			if (data2 != null)
			{
				List<int> enemyList = data2.enemyList;
				if (enemyList != null && enemyList.Count > 0)
				{
					for (int i = 0; i < enemyList.Count; i++)
					{
						int num = enemyList.get_Item(i);
						if (!m_checkEnemyGroupExist.Contains(num))
						{
							m_checkEnemyGroupExist.Add(num);
							TDEnemyPack data3 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(num);
							if (data3 != null && data3.fixPropertySkillList != null && data3.fixPropertySkillList.Count > 0)
							{
								fixedEntries.AddRange(data3.fixPropertySkillList);
							}
						}
					}
				}
			}
		}
		uint[] monsterRandPropSkills = AzurWorld.service.map.GetMonsterRandPropSkills(worldMapId);
		if (monsterRandPropSkills != null && monsterRandPropSkills.Length != 0)
		{
			List<int> list = new List<int>(fixedEntries.Count + monsterRandPropSkills.Length);
			list.AddRange(fixedEntries);
			uint[] array = monsterRandPropSkills;
			foreach (uint item in array)
			{
				list.Add((int)item);
			}
			return list.ToArray();
		}
		return fixedEntries.ToArray();
	}

	public CollectionTraceRoute ResolveCollectionTraceRoute(int collectionId, int viewedSceneId)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (TryCheckCollectionTraceInScene(collectionId, curWorldId, out var noInCurWorld, out var hasUnlock, out var hasCanCollect, out var hasLockCanCollect))
		{
			return new CollectionTraceRoute
			{
				kind = CollectionTraceRoute.Kind.SameMap
			};
		}
		if (TryPickCrossMapCollection(collectionId, viewedSceneId, curWorldId, out var targetSceneId, out var anchorPos, out var hasLockedPoint))
		{
			return new CollectionTraceRoute
			{
				kind = CollectionTraceRoute.Kind.CrossMap,
				targetSceneId = targetSceneId,
				anchorPos = anchorPos
			};
		}
		return new CollectionTraceRoute
		{
			kind = CollectionTraceRoute.Kind.Blocked,
			message = ((hasLockedPoint | hasLockCanCollect) ? TDWordsTable.GetValue("ui_collect_tips_01") : (((!noInCurWorld & hasUnlock) && !hasCanCollect) ? TDWordsTable.GetValue("ui_world_collect_refresh_tips") : BuildCollectionNoItemMessage(collectionId)))
		};
	}

	public void QueryCurMapCollectionItemNode(int sceneId, int worldCollectionId, Action<List<MapNodeBase>> callback)
	{
		QueryCollectionItemNodes(sceneId, worldCollectionId, callback, allowLocalFallback: true);
	}

	public void QueryCurrentSceneCollectionNodes(int worldCollectionId, Action<List<MapNodeBase>> callback)
	{
		QueryCollectionItemNodes(AzurWorld.Instance.CurWorldId, worldCollectionId, callback, allowLocalFallback: false);
	}

	private void QueryCollectionItemNodes(int sceneId, int worldCollectionId, Action<List<MapNodeBase>> callback, bool allowLocalFallback)
	{
		if (sceneId != AzurWorld.Instance.CurWorldId)
		{
			callback?.Invoke(null);
			return;
		}
		List<int> value;
		using (AzurCollectionPool<List<int>, int>.Get(out value))
		{
			List<TDWorldmap> list = AzurCollectionPool<List<TDWorldmap>, TDWorldmap>.Get();
			CollectCurMapCollectionWorldMaps(sceneId, worldCollectionId, list);
			if (list.Count == 0)
			{
				AzurCollectionPool<List<TDWorldmap>, TDWorldmap>.Release(list);
				callback?.Invoke(new List<MapNodeBase>(0));
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				value.Add(list.get_Item(i).id);
			}
			CollectionItemNodeQuery collectionItemNodeQuery = new CollectionItemNodeQuery
			{
				mapManager = this,
				sceneId = sceneId,
				worldCollectionId = worldCollectionId,
				worldMaps = list,
				callback = callback
			};
			if (!AzurWorld.service.map.TryQueryObjectsComplete(value, collectionItemNodeQuery.OnQueryFinished))
			{
				AzurCollectionPool<List<TDWorldmap>, TDWorldmap>.Release(list);
				collectionItemNodeQuery.worldMaps = null;
				if (allowLocalFallback)
				{
					callback?.Invoke(GetCurMapCollectionItemNode(sceneId, worldCollectionId));
				}
				else
				{
					callback?.Invoke(null);
				}
			}
		}
	}

	private static string BuildCollectionNoItemMessage(int collectionId)
	{
		TDWorldCollecting data = TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetData(collectionId);
		string text = ((data.rowOffset != 0) ? (data.name.value ?? string.Empty) : string.Empty);
		if (string.IsNullOrEmpty(text))
		{
			return TDWordsTable.GetValue("ui_world_collect_noitem");
		}
		return TDWordsTable.Get("ui_world_collect_noitem", text);
	}

	private bool TryPickCrossMapCollection(int collectionId, int viewedSceneId, int playerSceneId, out int targetSceneId, out Vector3 anchorPos, out bool hasLockedPoint)
	{
		targetSceneId = 0;
		anchorPos = default;
		hasLockedPoint = false;
		HashSet<int> value;
		using (AzurCollectionPool<HashSet<int>, int>.Get(out value))
		{
			foreach (KeyValuePair<int, TDArea> item in TDBaseTable<TDAreaTable, TDArea, int>.GetInstance())
			{
				TDArea value2 = item.Value;
				if (value2.rowOffset != 0 && value2.exploreMap == 1 && value2.sceneId > 0 && (string.IsNullOrEmpty(value2.unlockCondition) || WorldAdapter.CheckConditionIsComplete(value2.unlockCondition, isGroup: true)))
				{
					value.Add(value2.sceneId);
				}
			}
			if (viewedSceneId > 0 && viewedSceneId != playerSceneId && value.Contains(viewedSceneId))
			{
				InspectCollectionScene(collectionId, viewedSceneId, out var hasUnlocked, out anchorPos, out var hasLocked);
				hasLockedPoint = hasLocked;
				if (hasUnlocked)
				{
					targetSceneId = viewedSceneId;
					return true;
				}
			}
			HashSet<int> value3;
			using (AzurCollectionPool<HashSet<int>, int>.Get(out value3))
			{
				foreach (KeyValuePair<int, TDWorldArea> item2 in TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance())
				{
					int sceneId = item2.Value.sceneId;
					if (sceneId > 0 && sceneId != playerSceneId && sceneId != viewedSceneId && value.Contains(sceneId) && value3.Add(sceneId))
					{
						InspectCollectionScene(collectionId, sceneId, out var hasUnlocked2, out var anchorPos2, out var hasLocked2);
						if (hasLocked2)
						{
							hasLockedPoint = true;
						}
						if (hasUnlocked2)
						{
							targetSceneId = sceneId;
							anchorPos = anchorPos2;
							return true;
						}
					}
				}
				return false;
			}
		}
	}

	private void InspectCollectionScene(int collectionId, int sceneId, out bool hasUnlocked, out Vector3 anchorPos, out bool hasLocked)
	{
		hasUnlocked = false;
		hasLocked = false;
		anchorPos = default;
		TDWorldCollecting data = TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetData(collectionId);
		if (data.rowOffset == 0)
		{
			return;
		}
		List<int> spawnerId = data.spawnerId;
		if (spawnerId == null || spawnerId.Count == 0)
		{
			return;
		}
		TDWorldmapTable.ChangeLoadedWorldMapTable(sceneId, isAddition: true);
		Dictionary<int, bool> dictionary = null;
		for (int i = 0; i < spawnerId.Count; i++)
		{
			List<TDWorldmap> allDataBySpawnerId = TDWorldmapTable.GetAllDataBySpawnerId(sceneId, spawnerId.get_Item(i));
			if (allDataBySpawnerId == null)
			{
				continue;
			}
			for (int j = 0; j < allDataBySpawnerId.Count; j++)
			{
				TDWorldmap tDWorldmap = allDataBySpawnerId.get_Item(j);
				if (!(tDWorldmap == null) && !tDWorldmap.referObject && tDWorldmap.isstory != 1)
				{
					if (dictionary == null)
					{
						dictionary = BuildCollectionAreaUnlockDict(sceneId);
					}
					if (IsCollectionWorldMapAreaUnlock(sceneId, tDWorldmap, dictionary))
					{
						hasUnlocked = true;
						anchorPos = tDWorldmap.Position;
						return;
					}
					hasLocked = true;
				}
			}
		}
	}

	public List<MapNodeBase> GetAllManyKiboAppearNode(int sceneId, bool isBigMap = false)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		MapStore store = StoreManager.GetStore<MapStore>();
		if (store?.m_manyKiboAppears == null)
		{
			return list;
		}
		TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(9705);
		for (int i = 0; i < store.m_manyKiboAppears.Count; i++)
		{
			ManyKiboAppearData manyKiboAppearData = store.m_manyKiboAppears.get_Item(i);
			if (manyKiboAppearData.sceneId == sceneId && !manyKiboAppearData.IsExpired())
			{
				MapManyKiboAppearNode mapManyKiboAppearNode = ClassManager.Get<MapManyKiboAppearNode>();
				mapManyKiboAppearNode.type = 102;
				mapManyKiboAppearNode.id = manyKiboAppearData.instanceId;
				mapManyKiboAppearNode.sceneId = sceneId;
				mapManyKiboAppearNode.configPos = manyKiboAppearData.worldPos;
				mapManyKiboAppearNode.petConfigId = manyKiboAppearData.petConfigId;
				mapManyKiboAppearNode.rangeRadius = manyKiboAppearData.rangeRadius;
				mapManyKiboAppearNode.startTime = manyKiboAppearData.startTime;
				mapManyKiboAppearNode.endTime = manyKiboAppearData.endTime;
				mapManyKiboAppearNode.duration = manyKiboAppearData.duration;
				mapManyKiboAppearNode.iconPath = MapManyKiboAppearNode.ResolvePetIcon(manyKiboAppearData.petConfigId);
				mapManyKiboAppearNode.filterMarkId = 9705;
				mapManyKiboAppearNode.name = data.name.value;
				mapManyKiboAppearNode.desc = data.des.value;
				if (data.iconBg != null && data.iconBg.Length != 0)
				{
					mapManyKiboAppearNode.iconBg = data.iconBg[0];
				}
				list.Add(mapManyKiboAppearNode);
			}
		}
		return list;
	}

	private void ReqTrackPet(int petId, uint ts, OnNetMsgCallback callback)
	{
		CSTrackPetReq cSTrackPetReq = ProtoFactory.Get<CSTrackPetReq>();
		cSTrackPetReq.petId = (uint)petId;
		cSTrackPetReq.ts = ts;
		NetManager.SendMessage(CSProtoIDType.CSProtoTrackPetReq, cSTrackPetReq, callback, isMask: false);
	}

	public void Req_worldMapMarkDel(uint curGuid, uint mapId, OnNetMsgCallback callback)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = curGuid;
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldMapMarkDel, cSUint, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				StoreManager.GetStore<MapStore>().SyncWorldMapMarkDel(curGuid, mapId);
				if (callback != null)
				{
					callback(errorCode, rspData);
				}
			}
		});
	}

	public void Req_worldMapMarkAdd(MapMarkInfo markInfo, OnNetMsgCallback callback)
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldMapMarkAdd, markInfo, (int errorCode, object rspData) =>
		{
			switch (errorCode)
			{
			case 0:
			{
				MapMarkInfo markInfo2 = rspData as MapMarkInfo;
				StoreManager.GetStore<MapStore>().SyncWorldMapMarkAdd(markInfo2);
				if (callback != null)
				{
					callback(errorCode, rspData);
				}
				break;
			}
			case 12019:
				WorldAdapter.ShowFlyMsg(TDWordsTable.Get("map_manager_marker_sensitive_word"));
				break;
			}
		});
	}

	public void Req_worldMapMarkTraceDel(uint guid)
	{
		StoreManager.GetStore<MapStore>().ReqWorldMapMarkTraceDel(guid);
	}

	public void Req_worldMapMarkTracePointSet(uint guid)
	{
		StoreManager.GetStore<MapStore>().ReqWorldMapMarkTracePointSet(guid);
	}

	public void RegisterNetListener()
	{
		ListenNetMsg(CSProtoIDType.CSProtoWorldMapMarkListSync, OnSocket_9126);
		ListenNetMsg(CSProtoIDType.CSProtoWorldMapPointSync, OnSocketWorldMapPointSync);
		ListenNetMsg(CSProtoIDType.CSProtoTrackPetRsp, OnTrackPetRsp);
	}

	public void Rsp_syncWorldMapMarkTraceDel(uint guid)
	{
		if (guid != 0)
		{
			StoreManager.GetStore<MapStore>().ReqWorldMapMarkTraceDel(guid);
		}
	}

	private void OnSocket_9126(int protoId, object netInfo)
	{
		if (netInfo is CSWorldMapMark data)
		{
			StoreManager.GetStore<MapStore>().SyncMarkInfos(data);
			StoreManager.GetStore<MapStore>().SyncMarkInfosSpecial(data);
		}
	}

	private void OnSocketWorldMapPointSync(int protoId, object netInfo)
	{
		if (netInfo is CSRepeatedUint32 data)
		{
			StoreManager.GetStore<MapStore>().SyncUnlockMapPoint(data);
		}
	}

	private void OnTrackPetRsp(int errorCode, object msgData)
	{
		HandleTrackPetRsp(errorCode, msgData);
	}

	public MapNodeBase CreateMapNode(mapSievingType type)
	{
		if (SpecialMapNodeCreator.ContainsKey(type))
		{
			return SpecialMapNodeCreator.get_Item(type)();
		}
		MapNode mapNode = ClassManager.Get<MapNode>();
		mapNode.type = (int)type;
		return mapNode;
	}

	public List<MapNodeBase> GetMapAreaMask(int sceneId, List<MapNodeBase> nodeList = null)
	{
		List<MapNodeBase> list = nodeList ?? new List<MapNodeBase>();
		list.Clear();
		List<TDWorldFilterMark> listDataBySceneId = TDWorldFilterMarkTable.GetListDataBySceneId(sceneId, 2, 44);
		if (listDataBySceneId != null && listDataBySceneId.Count > 0)
		{
			foreach (TDWorldFilterMark item in listDataBySceneId)
			{
				TDWorldmap data = TDWorldmapTable.GetData(item.worldmapId, sceneId);
				if (!(data != null) || item.mapMaskIcon == null || item.mapMaskIcon.Length == 0 || string.IsNullOrEmpty(item.mapMaskIcon[0]))
				{
					continue;
				}
				int areaIdByWorldFilterMarkId = TDWorldAreaTable.GetAreaIdByWorldFilterMarkId(sceneId, item.id);
				if (areaIdByWorldFilterMarkId <= 0)
				{
					continue;
				}
				if (!(CreateMapNode(mapSievingType.areaMask) is MapAreaMaskNode mapAreaMaskNode))
				{
					MJLog.LogError("创建MapAreaMaskNode失败，filterMarkId:{0}", item.id);
					continue;
				}
				int num = (mapAreaMaskNode.id = item.posId);
				mapAreaMaskNode.iconPath = item.mapMaskIcon[0];
				mapAreaMaskNode.order = item.param;
				mapAreaMaskNode.name = "";
				mapAreaMaskNode.configPos = data.Position;
				mapAreaMaskNode.sceneId = sceneId;
				mapAreaMaskNode.areaId = areaIdByWorldFilterMarkId;
				try
				{
					mapAreaMaskNode.isUnlock = m_SceneStore.DoFunc<int, bool>("getPointIsUnlock", num);
				}
				catch (Exception ex)
				{
					MJLog.LogError("调用getPointIsUnlock失败，birthPosId:{0}, 错误:{1}", num, ex.Message);
					mapAreaMaskNode.isUnlock = false;
				}
				mapAreaMaskNode.cityId = item.worldId;
				mapAreaMaskNode.worldMapId = item.worldmapId;
				list.Add(mapAreaMaskNode);
			}
		}
		return list;
	}

	private int GetAreaMaskAreaId(TDWorldmap worldMapTpl, int cityId, int worldMapId)
	{
		List<int> worldAreaIds = worldMapTpl.worldAreaIds;
		if (worldAreaIds != null && worldAreaIds.Count > 0)
		{
			return worldAreaIds.get_Item(0);
		}
		return AzurWorld.WorldMapMgr.GetItemAreaId(cityId, worldMapId);
	}

	public List<MapNodeBase> GetMapAreaBlockList(int sceneId, List<MapNodeBase> nodeList = null)
	{
		List<MapNodeBase> list = nodeList ?? new List<MapNodeBase>();
		list.Clear();
		List<int> allArea = TDWorldAreaTable.GetAllArea(sceneId);
		if (allArea == null || allArea.Count == 0)
		{
			return list;
		}
		List<int> list2 = new List<int>(allArea);
		list2.Sort((int a, int b) => a.CompareTo(b));
		foreach (int item in list2)
		{
			TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(item);
			if (data == null || data.mainArea == 0)
			{
				continue;
			}
			TDWorldArea data2 = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(data.mainArea);
			if (!(data2 == null) && data2.mainArea == 0)
			{
				List<float> areaPos = data.areaPos;
				if (areaPos != null && areaPos.Count >= 3)
				{
					MapAreaBlockNode mapAreaBlockNode = CreateMapNode(mapSievingType.areaBlock) as MapAreaBlockNode;
					mapAreaBlockNode.id = data.id;
					mapAreaBlockNode.configPos = new Vector3(areaPos.get_Item(0), areaPos.get_Item(1), areaPos.get_Item(2));
					mapAreaBlockNode.name = data.name.value;
					mapAreaBlockNode.sceneId = sceneId;
					list.Add(mapAreaBlockNode);
				}
			}
		}
		return list;
	}

	public List<MapNodeBase> GetMiniAreaBlockList(int sceneId, List<MapNodeBase> nodeList = null)
	{
		List<MapNodeBase> list = nodeList ?? new List<MapNodeBase>();
		list.Clear();
		List<int> allIdsByMapId = TDWorldBorthposTable.GetAllIdsByMapId(sceneId, 3);
		if (allIdsByMapId == null)
		{
			return list;
		}
		foreach (int item in allIdsByMapId)
		{
			TDWorldBorthpos data = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(item);
			MapMiniAreaBlockNode mapMiniAreaBlockNode = CreateMapNode(mapSievingType.miniAreaBlock) as MapMiniAreaBlockNode;
			mapMiniAreaBlockNode.id = data.id;
			mapMiniAreaBlockNode.configPos = data.birthPoint;
			mapMiniAreaBlockNode.name = data.name.value;
			mapMiniAreaBlockNode.sceneId = sceneId;
			list.Add(mapMiniAreaBlockNode);
		}
		if (list.Count <= 1)
		{
			list.Clear();
		}
		return list;
	}

	public List<MapNodeBase> GetAllSceneBorderTransferNode(int sceneId, List<MapNodeBase> nodeList = null)
	{
		List<MapNodeBase> list = nodeList ?? new List<MapNodeBase>();
		list.Clear();
		List<TDWorldFilterMark> listDataBySceneId = TDWorldFilterMarkTable.GetListDataBySceneId(sceneId, 16);
		if (listDataBySceneId != null)
		{
			foreach (TDWorldFilterMark item in listDataBySceneId)
			{
				TDWorldmap data = TDWorldmapTable.GetData(item.worldmapId, sceneId);
				if (data != null)
				{
					MapSceneBorderTransferNode mapSceneBorderTransferNode = CreateMapNode(mapSievingType.sceneBorderTransfer) as MapSceneBorderTransferNode;
					mapSceneBorderTransferNode.id = data.id;
					mapSceneBorderTransferNode.configPos = data.Position;
					mapSceneBorderTransferNode.SetData(item.id);
					mapSceneBorderTransferNode.sceneId = sceneId;
					list.Add(mapSceneBorderTransferNode);
				}
			}
		}
		return list;
	}

	public List<MapNodeBase> GetMapAreaBoundary(int areaId, List<MapNodeBase> nodeList = null)
	{
		List<MapNodeBase> list = nodeList ?? new List<MapNodeBase>();
		list.Clear();
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaId);
		if (data != null)
		{
			string[] mapMaskIcon = data.mapMaskIcon;
			if (mapMaskIcon.Length != 0)
			{
				MapAreaBoundaryNode mapAreaBoundaryNode = CreateMapNode(mapSievingType.areaBoundary) as MapAreaBoundaryNode;
				mapAreaBoundaryNode.id = areaId;
				mapAreaBoundaryNode.iconPath = mapMaskIcon[0];
				mapAreaBoundaryNode.sceneId = data.sceneId;
				list.Add(mapAreaBoundaryNode);
			}
		}
		return list;
	}

	public void InitConstData()
	{
	}
}
