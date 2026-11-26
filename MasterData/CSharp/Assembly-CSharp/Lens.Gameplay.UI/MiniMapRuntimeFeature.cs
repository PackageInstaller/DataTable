using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Service.Map;
using Azur.VersionCheck;
using Gameplay.Modules.Integrate;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using XLua;

namespace Lens.Gameplay.UI;

internal sealed class MiniMapRuntimeFeature
{
	private const int C_SHORTCUT_HINT_ID = 204;

	private readonly ModuleMainMiniMap _owner;

	private RectTransform _rectMapMask;

	private RectTransform _rectMapBack;

	private RectTransform _rectPlayerNode;

	private bool _pendingRefreshByTypeNodes;

	private bool _pendingCollectionTraceRestore;

	public MiniMapRuntimeFeature(ModuleMainMiniMap owner)
	{
		_owner = owner;
	}

	public void Created()
	{
		_owner.m_Timer = _owner.AddMiniMapTimerComponent();
		_owner.HEIGHT_RANGE = TDGameExtend.floatVal(TDGameTable.GetData("MAP_MARK_HEIGHT_DIFFERENCE"));
		IReadOnlyList<float> readOnlyList = TDGameTable.GetData("TIME_LOOP_BREAKPOINT").floatListVal();
		_owner.HalfDayHour1 = readOnlyList.get_Item(0);
		_owner.HalfDayHour2 = readOnlyList.get_Item(1);
		_owner._systemUnlockStore = StoreManager.GetStore<SystemUnlockStore>();
		_owner._rectCamera = _owner.GetBindComponent<RectTransform>("cameraDir");
		_owner._rectPlayer = _owner.GetBindComponent<RectTransform>("playerDir");
		_owner._rectMap = _owner.GetBindComponent<RectTransform>("rect_imgMap");
		_owner._rectNoMaskNode = _owner.GetBindComponent<RectTransform>("noMaskNode");
		_owner._rectEntityNode = _owner.GetBindComponent<RectTransform>("entityNode");
		_owner._rectMapMaskNode = _owner.GetBindComponent<RectTransform>("mapMaskNode");
		_rectMapMask = _owner.GetBindComponent<RectTransform>("mapMask");
		_rectMapBack = _owner.GetBindComponent<RectTransform>("mapBack");
		_rectPlayerNode = _owner.GetBindComponent<RectTransform>("player");
		_owner._groupSoftMask = _owner.GetBindComponent<LRendererGroupSoftMask>("softmaskGroupRender");
		_owner._mapNodeFeature = new MiniMapMapNodeFeature(_owner);
		MiniMapFeatureContext context = _owner.CreateMiniMapFeatureContext();
		_owner._selfMarkFeature = new MiniMapSelfMarkFeature(context);
		_owner._taskFeature = new MiniMapTaskFeature(context);
		_owner._specialTraceFeature = new MiniMapSpecialTraceFeature(context);
		_owner._journeyTraceFeature = new MiniMapJourneyTraceFeature(context);
		_owner._traceNodeOverlayFeature = new MiniMapTraceNodeOverlayFeature(context);
		_owner.GetBindComponent<LButton>("btnBigMap").onClick.AddListener(OnBtnBigMapClick);
		_owner.GetBindComponent<LButton>("btnTimeLoop").onClick.AddListener(OnBtnTimeLoopClick);
	}

	public void OnOpen()
	{
		if (!ModuleMiniMapUnlock.ShouldHideRadar())
		{
			InitData();
			InitEvent();
			InitSystem();
			OnEventSceneEndHandle();
			_owner._curTime = 0f;
			ShortcutGuidePcManager.ShowSingleShortcut(204, InputManager.IsEnableGamePad, isGray: false);
		}
	}

	public void OnShow()
	{
		if (ModuleMiniMapUnlock.ShouldHideRadar())
		{
			_owner.GetBindComponent<RectTransform>("minimapGo")?.gameObject.ActiveTrans(isActive: false);
			_owner._rectMap?.gameObject.ActiveTrans(isActive: false);
			return;
		}
		RefreshHalfMapMaskSize();
		OnEventDayTimeRefresh();
		if (_owner.m_Timer.FindTimer("arrowTimer"))
		{
			_owner.m_Timer.RemoveTimer("arrowTimer");
		}
		_owner.m_Timer.AddTimer("arrowTimer", (float _) =>
		{
			OnEventDayTimeRefresh();
		}, 2f);
		_owner._rectMap.gameObject.ActiveTrans(isActive: true);
		CheckTimeChangeLock();
		_owner._specialTraceFeature.SetSoftMask(isShow: true);
		ShortcutGuidePcManager.SetShortcutActive(204, isActive: true);
	}

	public void OnHide()
	{
		_owner._specialTraceFeature.SetSoftMask(isShow: false);
		_owner._rectMap.gameObject.ActiveTrans(isActive: false);
		_owner.m_Timer.RemoveTimer("arrowTimer");
		ShortcutGuidePcManager.SetShortcutActive(204, isActive: false);
	}

	public void OnClose()
	{
		_owner.m_Inited = false;
		_pendingRefreshByTypeNodes = false;
		_pendingCollectionTraceRestore = false;
		_owner.m_Timer.RemoveTimer("arrowTimer");
		DisposeEvent();
		_owner._traceNodeOverlayFeature.Dispose();
		_owner._mapNodeFeature.DestroyList(isRelease: true);
		_owner._specialTraceFeature.Dispose(isRelease: true);
		_owner._journeyTraceFeature?.Dispose(isRelease: true);
		_owner._taskFeature.DisposeItem();
		DestroyAllLocker();
		_owner._currentCullingIndex = 0;
		ShortcutGuidePcManager.ShowSingleShortcut(204, isAdd: false, isGray: false);
	}

	public void OnUpdate(float nowTime)
	{
		if (ModuleMiniMapUnlock.ShouldHideRadar())
		{
			return;
		}
		FlushPendingRefreshByTypeNodes();
		if (!_owner.m_Inited || _owner.m_MapData == null)
		{
			return;
		}
		MyPlayerData myPlayerData = AzurWorld.playerMgr.myPlayerData;
		if (myPlayerData == null || myPlayerData.mainControlEntityId <= 0)
		{
			return;
		}
		BaseData baseData = EntityManager.GetAliveEntity(myPlayerData.mainControlEntityId)?.entity.data;
		if (baseData != null)
		{
			Vector3 position = baseData.GetPosition();
			StoreManager.GetStore<MapStore>().TickExploreNodeTargetProximity(position);
			if (!MiniMapRefreshController.ShouldSkipThisFrame())
			{
				Vector3 worldEulerAngles = baseData.transform.worldEulerAngles;
				_owner._mapNodeFeature.CullingMapNode(position);
				_owner.m_offsetRot = _owner.m_MapData.zRot;
				_owner._mainCameraTrans.GetEulerAngles(out var _, out var y, out var _);
				bool isLockMap = AzurWorld.MapMgr.GetIsLockMap();
				RefreshRotation(isLockMap, y, worldEulerAngles);
				RefreshPlayerPosition(position);
				_owner._specialTraceFeature.UpdateSpecialPetNodes(_owner._traceNodeOverlayFeature);
				_owner._mapNodeFeature.UpdateNodeListRot(position);
				_owner._selfMarkFeature.Update(_owner._playerUIPos, position);
				_owner._taskFeature.Update(_owner._playerUIPos, position);
				_owner._journeyTraceFeature?.Update(_owner._playerUIPos, position);
				_owner._traceNodeOverlayFeature.Update(_owner._playerUIPos, position);
			}
		}
	}

	private void RefreshHalfMapMaskSize()
	{
		if (!(_owner._halfMapMaskSize > 100f) && !(_rectMapMask == null))
		{
			_rectMapMask.GetUISize(out var sizeX, out var _);
			if (sizeX <= 0f)
			{
				sizeX = _rectMapMask.rect.width;
			}
			_owner._halfMapMaskSize = sizeX / 2f;
		}
	}

	private void RefreshRotation(bool isLock, float cameraY, Vector3 playerRot)
	{
		if (!_owner._mapLockInit || _owner._mapLock != isLock)
		{
			_owner._mapLockInit = true;
			_owner._mapLock = isLock;
			if (isLock)
			{
				_rectMapBack.SetLocalEulerAngles(0f, 0f, _owner.m_MapData.zRot);
			}
			else
			{
				_owner._rectCamera.SetEulerAngles(0f, 0f, 0f);
			}
		}
		if (isLock)
		{
			_owner._rectCamera.SetEulerAngles(0f, 0f, 0f - cameraY + _owner.m_MapData.zRot);
			_owner._rectPlayer.SetEulerAngles(0f, 0f, 0f - playerRot.y + _owner.m_MapData.zRot);
			return;
		}
		_owner._rectCamera.SetEulerAngles(0f, 0f, 0f);
		_rectMapBack.SetEulerAngles(0f, 0f, cameraY);
		_owner._rectPlayer.SetEulerAngles(0f, 0f, cameraY - playerRot.y);
		_owner.m_offsetRot = 0f - cameraY;
	}

	private void RefreshPlayerPosition(Vector3 pos)
	{
		if (_owner._lastPos != pos)
		{
			_owner._lastPos = pos;
			_owner._playerUIPos = _owner.m_MapData.WorldToLocal(pos);
			_rectPlayerNode.SetAnchoredPosition(_owner._playerUIPos.x, _owner._playerUIPos.y);
			float num = (pos.x - _owner.m_MapData.offset.x) * _owner.m_MapData.scale * _owner.m_MapData.imgScale;
			float num2 = (pos.z - _owner.m_MapData.offset.y) * _owner.m_MapData.scale * _owner.m_MapData.imgScale;
			_owner._rectMap.SetAnchoredPosition(0f - num, 0f - num2);
			_owner._rectMap.SetLocalEulerAngles(0f, 0f, 0f - _owner.m_MapData.zRot);
		}
		else if (_owner._playerUIPos == Vector3.negativeInfinity)
		{
			_rectPlayerNode.GetLocalPosition(out var x, out var y, out var z);
			_owner._playerUIPos = new Vector3(x, y, z);
		}
	}

	public bool JudgeNodeShowStateOutMask(ModuleMainMiniMap.MapMarkAndTaskData nodeIcon, Vector3 entityPos, Vector3 markPos, Vector3 playerPos, Vector3 playerUIPos, out Vector2 result)
	{
		RefreshHalfMapMaskSize();
		float offsetHeight = entityPos.y - playerPos.y;
		bool flag = _owner._mapNodeFeature.JudgeHeightOffset(offsetHeight, out var index);
		if (nodeIcon.ShowLocation != flag)
		{
			nodeIcon.ShowLocation = flag;
			nodeIcon.Location.ActiveTrans(flag);
		}
		if (nodeIcon.ShowLocation && nodeIcon.LocationIndex != index)
		{
			nodeIcon.LocationIndex = index;
			int num = ((index != 1) ? 180 : 0);
			nodeIcon.LocationTrans.SetLocalEulerAngles(0f, 0f, num);
		}
		float num2 = (_owner._halfMapMaskSize - nodeIcon.HalfIconSize) / _owner.m_MapData.imgScale / _owner.m_MapData.scale;
		if (Azur.Gameplay.MapManager.MapManager.sqrDistance2(entityPos.x, 0f, entityPos.z, playerPos.x, 0f, playerPos.z) >= num2 * num2)
		{
			result = new Vector3(markPos.x - playerUIPos.x, markPos.y - playerUIPos.y, 0f).normalized / _owner.m_MapData.imgScale;
			result.x = playerUIPos.x + (_owner._halfMapMaskSize - nodeIcon.HalfIconSize) * result.x;
			result.y = playerUIPos.y + (_owner._halfMapMaskSize - nodeIcon.HalfIconSize) * result.y;
			return true;
		}
		result = Vector2.negativeInfinity;
		return false;
	}

	private void InitData()
	{
		RefreshHalfMapMaskSize();
		_owner._mainCameraTrans = CameraManager.mainCamera.transform;
		_owner._systemConstEnum = LuaShitManager.SystemConst.Get<LuaTable>("enum");
		_owner._systemToTrans.Clear();
		_owner._systemLockers.Clear();
		List<RectTransform> value = new List<RectTransform> { _owner.GetBindComponent<RectTransform>("transTime") };
		_owner._systemToTrans.Add(_owner._systemConstEnum.Get<int>("timeChange"), value);
		List<RectTransform> value2 = new List<RectTransform> { _owner.GetBindComponent<RectTransform>("minimapGo") };
		_owner._systemToTrans.Add(30, value2);
		foreach (int dynamic in TDWorldFilterTable.GetDynamicList())
		{
			_owner.m_dynamicType.Add(dynamic);
		}
		_owner.m_dynamicType.Add(101);
		_owner.m_Inited = true;
	}

	private void InitEvent()
	{
		_owner._sceneStore.DoStoreListenCallFunc("refreshPoint", RefreshPoint);
		_owner._selfMarkFeature.BindEvents();
		_owner._taskFeature.BindEvents();
		_owner._specialTraceFeature.BindEvents();
		_owner._journeyTraceFeature?.BindEvents();
		_owner._traceNodeOverlayFeature.BindEvents();
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshBossNode, OnEventRefreshBossNode);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshBossFirstChestNode, OnEventRefreshBossFirstChestNode);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshByTypeNodes, OnEventRefreshByTypeNodes);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshPlayableRewardNode, OnEventRefreshPlayableRewardNode);
		EventAdapter<EAstraxiomEvent>.GetInstance().RegisterEvent(EAstraxiomEvent.Pickup, OnEventPickupOculus);
		AzurWorld.areaManager.RegisterEvent(WorldAreaEventDefine.MapAreaChanged, OnEventMapAreaChangedNew);
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, RefreshSystemCallWrapper);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		_owner._homeStore.DoStoreListenCallFunc("homeStore_syncHomeContentUnlock", OnEventRefreshHomeAreaNode);
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeWorldCollectRefreshCollection, OnEventRefreshCollectionNode);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnCollectBuildSync, OnEventCollectBuildSync);
		_owner._petDuelStore.DoStoreListenCallFunc("refresh_recordInfo", OnEventKiboDuelRefresh);
		EventAdapter<EKiboDuelStoreEvent>.instance.Listen(EKiboDuelStoreEvent.refreshMapNodeState, OnEventKiboDuelMapNodeRefresh);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTimeHourChange, OnEventDayTimeRefreshWrap);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnFullReconnected);
	}

	private void DisposeEvent()
	{
		_owner._sceneStore.DoStoreUnListenCallFunc("refreshPoint", RefreshPoint);
		_owner._selfMarkFeature.UnbindEvents();
		_owner._taskFeature.UnbindEvents();
		_owner._specialTraceFeature.UnbindEvents();
		_owner._journeyTraceFeature?.UnbindEvents();
		_owner._traceNodeOverlayFeature.UnbindEvents();
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshBossNode, OnEventRefreshBossNode);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshBossFirstChestNode, OnEventRefreshBossFirstChestNode);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshByTypeNodes, OnEventRefreshByTypeNodes);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshPlayableRewardNode, OnEventRefreshPlayableRewardNode);
		EventAdapter<EAstraxiomEvent>.GetInstance().UnregisterEvent(EAstraxiomEvent.Pickup, OnEventPickupOculus);
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, RefreshSystemCallWrapper);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		_owner._homeStore.DoStoreUnListenCallFunc("homeStore_syncHomeContentUnlock", OnEventRefreshHomeAreaNode);
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeWorldCollectRefreshCollection, OnEventRefreshCollectionNode);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnCollectBuildSync, OnEventCollectBuildSync);
		_owner._petDuelStore.DoStoreUnListenCallFunc("refresh_recordInfo", OnEventKiboDuelRefresh);
		EventAdapter<EKiboDuelStoreEvent>.instance.Cancel(EKiboDuelStoreEvent.refreshMapNodeState, OnEventKiboDuelMapNodeRefresh);
		AzurWorld.areaManager.UnregisterEvent(WorldAreaEventDefine.MapAreaChanged, OnEventMapAreaChangedNew);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimeHourChange, OnEventDayTimeRefreshWrap);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnFullReconnected);
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args)
	{
		RefreshRadarNodesAfterWorldResume();
	}

	private void OnFullReconnected(EGameConnectStatus id, VarList args)
	{
		RefreshRadarNodesAfterWorldResume();
	}

	private void RefreshRadarNodesAfterWorldResume()
	{
		if (_owner.m_Inited && !ModuleMiniMapUnlock.ShouldHideRadar())
		{
			OnEventSceneEndHandle();
			RefreshByTypeNodes();
		}
	}

	private void OnBtnBigMapClick()
	{
		if (!VersionCheckHelper.IsInLineReviewState() || !AzurWorld.HomeMgr.isInHome)
		{
			UIManager.Open("pageBigMap");
		}
	}

	private void OnBtnTimeLoopClick()
	{
		int num = _owner._systemConstEnum.Get<int>("timeChange");
		bool flag = LuaShitManager.SystemBreakManager.DoFunc<int, bool>("checkBanSystemAndTip", num);
		bool flag2 = AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(num);
		if (!flag & flag2)
		{
			UIManager.Open("pageTimeLoop");
		}
	}

	private void OnSceneLoaded(EWorldEvent id, VarList args)
	{
		int num = (AzurWorld.areaManager.BMapAreaIdValid() ? AzurWorld.areaManager.GetMapAreaId() : (-1));
		if (num > 0)
		{
			_owner._curAreaId = num;
		}
		AzurWorld.areaManager.UpdateSelfMark((num > 0) ? num : _owner._curAreaId);
		if (num > 0 && _owner.m_Inited)
		{
			_owner._selfMarkFeature.InitSelfMarkNode();
		}
		if (_pendingCollectionTraceRestore)
		{
			_pendingCollectionTraceRestore = false;
			StoreManager.GetStore<MapStore>().CheckTraceCollectionIdInStart();
		}
	}

	private void OnEventDayTimeRefresh()
	{
		float timeOfDay = RealWeather.GetTimeOfDay();
		if (math.abs(_owner._curTime - timeOfDay) < 1f)
		{
			return;
		}
		_owner._curTime = timeOfDay;
		float num = timeOfDay / 100f;
		float z = -90f - timeOfDay / 2400f * 2f * 360f;
		RectTransform bindComponent = _owner.GetBindComponent<RectTransform>("timeArrow");
		if (bindComponent != null)
		{
			bindComponent.SetLocalEulerAngles(0f, 0f, z);
		}
		bool flag = num >= _owner.HalfDayHour1 && num <= _owner.HalfDayHour2;
		if (_owner._isNotNight != flag)
		{
			_owner._isNotNight = flag;
			RectTransform bindComponent2 = _owner.GetBindComponent<RectTransform>("day");
			if (bindComponent2 != null)
			{
				bindComponent2.gameObject.ActiveTrans(flag);
			}
			RectTransform bindComponent3 = _owner.GetBindComponent<RectTransform>("night");
			if (bindComponent3 != null)
			{
				bindComponent3.gameObject.ActiveTrans(!flag);
			}
		}
	}

	private void OnEventDayTimeRefreshWrap(EWorldEvent id, VarList args)
	{
		if (_owner.m_Inited)
		{
			OnEventDayTimeRefresh();
			_owner._taskFeature.RefreshTaskUiNodes();
			StoreManager.GetStore<MapStore>().RefreshStpNpcNodeTargetTracing();
			_owner._mapNodeFeature.RefreshDynamicNodeState(5);
			_owner._mapNodeFeature.RefreshDynamicNodeState(18);
			_owner._mapNodeFeature.RefreshDynamicNodeState(3);
			_owner._mapNodeFeature.RefreshDynamicNodeState(19);
		}
	}

	private void OnEventMapAreaChangedNew(WorldAreaEventDefine id, VarList args)
	{
		int num = args.GetInt(0);
		_owner._curAreaId = num;
		if (0 == 0)
		{
			InitMap(num);
		}
		if (num > 0)
		{
			_owner._mapNodeFeature.InitMapNode();
			_owner._mapNodeFeature.RefreshNodeListPos();
			SyncManyKiboAppearForCurrentScene();
			if (AzurWorld.service.map.IsScenePrepared)
			{
				StoreManager.GetStore<MapStore>().CheckTraceCollectionIdInStart();
			}
			else
			{
				_pendingCollectionTraceRestore = true;
			}
		}
	}

	private void OnEventRefreshHomeAreaNode()
	{
		if (_owner._mapNodeShow.Count == 0)
		{
			return;
		}
		foreach (MapNodeBase value in _owner._mapNodeShow.Values)
		{
			if (value.type == 17)
			{
				value.RefreshLockState();
			}
		}
	}

	private void OnEventRefreshCollectionNode(EHomeStoreEvent id, VarList args)
	{
		_owner._mapNodeFeature.RefreshCollectionNodeLockState();
		_owner._traceNodeOverlayFeature.RefreshCollectionTraceOverlays();
	}

	private void OnEventCollectBuildSync(EWorldEvent id, VarList args)
	{
		OnEventRefreshCollectionNode(EHomeStoreEvent.HomeWorldCollectRefreshCollection, null);
	}

	private void OnEventPickupOculus(EAstraxiomEvent id, VarList args)
	{
		int worldMapId = args.GetInt(0);
		MapStore store = StoreManager.GetStore<MapStore>();
		store.TryDisposeNodeTargetIfTracingWorldMapId(worldMapId, 90);
		store.DisposeExploreNodeTargetByWorldMapId(worldMapId, 90);
		_owner._mapNodeFeature.RemoveOculusNode(worldMapId);
	}

	private void OnEventRefreshTransferNode()
	{
		_owner._mapNodeFeature.RefreshAreaMaskNodes();
		if (_owner._mapNodeShow.Count == 0)
		{
			return;
		}
		foreach (MapNodeBase value in _owner._mapNodeShow.Values)
		{
			value.RefreshLockState();
		}
	}

	private void OnEventRefreshBossNode(EMapStoreEvent id, VarList args)
	{
		int targetId = ((args != null && args.count > 0) ? args.GetInt(0) : 0);
		foreach (MapNodeBase mapNode in _owner._mapNodeList)
		{
			RefreshBossNode(mapNode);
		}
		foreach (MapNodeBase value in _owner._mapNodeShow.Values)
		{
			RefreshBossNode(value);
		}
		EnsureDiscoverBossRadarNode(targetId);
		void RefreshBossNode(MapNodeBase node)
		{
			if (node is MapBossNode mapBossNode && ShouldRefreshDiscoverBossNode(mapBossNode.id, mapBossNode.worldMapId, targetId))
			{
				mapBossNode.RefreshLockState();
			}
			else if (node is MapMonsterBossNode mapMonsterBossNode && ShouldRefreshDiscoverBossNode(mapMonsterBossNode.id, mapMonsterBossNode.worldMapId, targetId))
			{
				mapMonsterBossNode.RefreshLockState();
			}
		}
	}

	private void EnsureDiscoverBossRadarNode(int targetId)
	{
		EnsureDiscoverBossRadarNodeByType(targetId, mapSievingType.boss);
		EnsureDiscoverBossRadarNodeByType(targetId, mapSievingType.dungeonBoss);
		EnsureDiscoverBossRadarNodeByType(targetId, mapSievingType.monsterBoss);
	}

	private void EnsureDiscoverBossRadarNodeByType(int targetId, mapSievingType nodeType)
	{
		List<MapNodeBase> mapNodeListByType = AzurWorld.MapMgr.GetMapNodeListByType(AzurWorld.Instance.CurWorldId, nodeType);
		for (int i = 0; i < mapNodeListByType.Count; i++)
		{
			MapNodeBase mapNodeBase = mapNodeListByType.get_Item(i);
			if (mapNodeBase == null)
			{
				continue;
			}
			int id = mapNodeBase.id;
			int worldMapId = 0;
			if (mapNodeBase is MapBossNode mapBossNode)
			{
				worldMapId = mapBossNode.worldMapId;
			}
			else if (mapNodeBase is MapMonsterBossNode mapMonsterBossNode)
			{
				worldMapId = mapMonsterBossNode.worldMapId;
			}
			if (!ShouldRefreshDiscoverBossNode(id, worldMapId, targetId) || !AzurWorld.MapMgr.IsUnLockBossNodeByID(id))
			{
				continue;
			}
			int key = id * 1000 + mapNodeBase.type;
			if (!_owner._mapNodeShow.ContainsKey(key) && _owner._mapNodeFeature.EnsureTraceMapNodeGenerated(mapNodeBase))
			{
				if (mapNodeBase is MapBossNode mapBossNode2)
				{
					mapBossNode2.RefreshLockState();
				}
				else if (mapNodeBase is MapMonsterBossNode mapMonsterBossNode2)
				{
					mapMonsterBossNode2.RefreshLockState();
				}
				if (_owner.m_MapData != null && mapNodeBase is MapNode mapNode)
				{
					mapNode.RefreshPosByMapData(_owner.m_MapData);
				}
			}
		}
	}

	private static bool ShouldRefreshDiscoverBossNode(int nodeId, int worldMapId, int targetId)
	{
		if (targetId <= 0)
		{
			return true;
		}
		if (nodeId == targetId)
		{
			return true;
		}
		if (worldMapId > 0)
		{
			return worldMapId == targetId;
		}
		return false;
	}

	private void OnEventRefreshBossFirstChestNode(EMapStoreEvent id, VarList args)
	{
		int targetId = ((args != null && args.count > 0) ? args.GetInt(0) : 0);
		RefreshBossFirstChestNodeList(_owner._mapNodeList, targetId);
		RefreshBossFirstChestNodeList(_owner._mapNodeShow.Values, targetId);
	}

	private static void RefreshBossFirstChestNodeList(IEnumerable<MapNodeBase> nodes, int targetId)
	{
		if (nodes == null)
		{
			return;
		}
		foreach (MapNodeBase node in nodes)
		{
			if (node is MapBossNode mapBossNode && (targetId <= 0 || mapBossNode.id == targetId))
			{
				mapBossNode.RefreshFirstChestBox();
			}
			else if (node is MapMonsterBossNode mapMonsterBossNode && (targetId <= 0 || mapMonsterBossNode.id == targetId))
			{
				mapMonsterBossNode.RefreshFirstChestBox();
			}
		}
	}

	private void OnEventRefreshPlayableRewardNode(EMapStoreEvent id, VarList args)
	{
		if (_owner.m_Inited && _owner.m_MapData != null && args != null && args.count > 0)
		{
			_owner._mapNodeFeature.RefreshPlayableRewardNode(args.GetInt(0));
		}
	}

	private void OnEventRefreshByTypeNodes(EMapStoreEvent id, VarList args)
	{
		_pendingRefreshByTypeNodes = true;
	}

	private void FlushPendingRefreshByTypeNodes()
	{
		if (_pendingRefreshByTypeNodes && _owner.m_Inited && _owner.m_MapData != null)
		{
			RefreshByTypeNodes();
		}
	}

	private void RefreshByTypeNodes()
	{
		_pendingRefreshByTypeNodes = false;
		_owner._mapNodeFeature.RefreshTaskClearWorldNodes();
		_owner._mapNodeFeature.RefreshDynamicNodeState(22);
		_owner._mapNodeFeature.RemoveCompletedObjectNodes();
		_owner._mapNodeFeature.RefreshDynamicNodeState(23);
		_owner._mapNodeFeature.RefreshDynamicNodeState(25);
		_owner._mapNodeFeature.RefreshDynamicNodeState(5);
		_owner._mapNodeFeature.RefreshDynamicNodeState(3);
		_owner._mapNodeFeature.RebuildDynamicNodesByType(26);
		_owner._mapNodeFeature.RefreshDynamicNodeState(26);
		_owner._mapNodeFeature.RebuildDynamicNodesByType(28);
		_owner._mapNodeFeature.RefreshDynamicNodeState(28);
		_owner._mapNodeFeature.RebuildDynamicNodesByType(91);
		_owner._mapNodeFeature.RefreshDynamicNodeState(91);
		_owner._mapNodeFeature.RefreshDynamicNodeState(90);
		_owner._traceNodeOverlayFeature.Init();
	}

	private void OnEventKiboDuelRefresh()
	{
		_owner._mapNodeFeature.RefreshDynamicNodeState(23);
		_owner._mapNodeFeature.RefreshDynamicNodeState(22);
		_owner._mapNodeFeature.RefreshDynamicNodeState(5);
	}

	private void OnEventKiboDuelMapNodeRefresh(EKiboDuelStoreEvent id, VarList args)
	{
		if (_owner.m_Inited && _owner.m_MapData != null)
		{
			_owner._mapNodeFeature.RefreshDynamicNodeState(5);
		}
	}

	private void CheckTimeChangeLock()
	{
		int systemId = _owner._systemConstEnum.Get<int>("timeChange");
		bool isActive = AzurWorld.IntegrateMgr.SystemUnlockModule.Check(systemId);
		_owner.GetBindComponent<RectTransform>("time_root")?.gameObject?.ActiveTrans(isActive);
	}

	private void InitSystem()
	{
		foreach (KeyValuePair<int, List<RectTransform>> systemToTran in _owner._systemToTrans)
		{
			int key = systemToTran.Key;
			SystemLocker systemLocker = AzurWorld.IntegrateMgr.SystemUnlockModule.TryGenerateLocker(key);
			if (systemLocker != null)
			{
				_owner._systemLockers.Add(key, systemLocker);
				RefreshSystem(key, isUnlock: false);
				systemLocker.SetCallback((int j, bool k) =>
				{
					RefreshSystem(j, k);
				}, null, _owner.OwnerGameObject);
			}
		}
	}

	private void RefreshSystem(int systemId, bool isUnlock)
	{
		_owner._mapNodeFeature.RefreshNodeState(isUnlock);
		if (!_owner._systemToTrans.ContainsKey(systemId))
		{
			return;
		}
		List<RectTransform> list = _owner._systemToTrans.get_Item(systemId);
		SystemLocker systemLocker = _owner._systemLockers.get_Item(systemId);
		foreach (RectTransform item in list)
		{
			if (systemLocker.TryShowOrHide(item, isUnlock))
			{
				Transform transform = item.Find("lock");
				Transform transform2 = item.Find("unlock");
				if (transform != null)
				{
					transform.gameObject.ActiveTrans(!isUnlock);
				}
				if (transform2 != null)
				{
					transform2.gameObject.ActiveTrans(isUnlock);
				}
			}
		}
		if (isUnlock && systemId == 30)
		{
			OnEventSceneEndHandle();
		}
	}

	private void RefreshSystemCallWrapper(ESystemUnlockEvent id, VarList args)
	{
		int systemId = args.GetInt(0);
		RefreshSystem(systemId, isUnlock: true);
	}

	private void DestroyAllLocker()
	{
		foreach (SystemLocker value in _owner._systemLockers.Values)
		{
			AzurWorld.IntegrateMgr.SystemUnlockModule.RemoveLocker(value);
		}
		_owner._systemLockers.Clear();
		_owner._systemToTrans.Clear();
	}

	private void OnEventSceneEndHandle()
	{
		_owner._lastPos = Vector3.negativeInfinity;
		_owner._rectMap.gameObject.ActiveTrans(isActive: true);
		bool flag = AzurWorld.areaManager.BMapAreaIdValid();
		int num = (flag ? AzurWorld.areaManager.GetMapAreaId() : (-1));
		if (num > 0)
		{
			_owner._curAreaId = num;
		}
		InitMap(num);
		if (flag)
		{
			_owner._mapNodeFeature.InitMapNode();
			_owner._mapNodeFeature.RefreshNodeListPos();
			SyncManyKiboAppearForCurrentScene();
			SyncAffixBossMapNodesForCurrentScene();
		}
		OnUpdate(0f);
	}

	private void SyncManyKiboAppearForCurrentScene()
	{
		StoreManager.GetStore<MapStore>().SyncManyKiboAppearForSceneAsync(AzurWorld.Instance.CurWorldId, null);
	}

	private void SyncAffixBossMapNodesForCurrentScene()
	{
		StoreManager.GetStore<MapStore>().SyncAffixBossMapNodesForSceneAsync(AzurWorld.Instance.CurWorldId, null);
	}

	private void InitMap(int areaId)
	{
		if (ModuleMiniMapUnlock.ShouldHideRadar())
		{
			_owner.GetBindComponent<RectTransform>("minimapGo")?.gameObject.ActiveTrans(isActive: false);
		}
		else if (areaId > 0)
		{
			_owner.m_MapData = AzurWorld.MapMgr.CreateMapData(areaId);
			_owner.m_MapData.MiniMapCheckMinScale();
			_owner.m_MapData.imgScale = 0.5f;
			RectTransform bindComponent = _owner.GetBindComponent<RectTransform>("imgMap");
			Rect rect = bindComponent.rect;
			_owner.m_MapData.SetShowSize(rect.width / 2f, rect.height / 2f);
			bindComponent.SetUISize(_owner.m_MapData.imgSize.x, _owner.m_MapData.imgSize.y);
			bindComponent.SetScale(_owner.m_MapData.imgScale, _owner.m_MapData.imgScale, _owner.m_MapData.imgScale);
			bindComponent.SetAnchoredPosition(0f, 0f);
			if (_owner.m_MapBuilder != null && _owner.m_MapBuilder.GetData().m_areaId != areaId)
			{
				_owner.m_MapBuilder.RemovePaint();
				_owner.m_MapBuilder = null;
			}
			bool isCut = TDWorldAreaTable.GetIsCut(TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(_owner.m_MapData.m_areaId));
			if (_owner.m_MapBuilder == null)
			{
				_owner.m_MapBuilder = AzurWorld.MapMgr.CreateMapBuilder(_owner.m_MapData);
				_owner.m_MapBuilder.Paint(_owner.GetBindComponent<RectTransform>("entityLayer"));
				if (_owner.m_MapData.isStream & isCut)
				{
					_owner.m_MapBuilder.SetTargetTrans(_rectPlayerNode);
				}
			}
			float imgScale = _owner.m_MapData.imgScale;
			_owner._rectMap.transform.SetScale(imgScale, imgScale, imgScale);
			imgScale = 1f / imgScale;
			_owner._rectCamera.SetScale(imgScale, imgScale, imgScale);
			_owner._rectPlayer.SetScale(imgScale, imgScale, imgScale);
			_owner._mapLockInit = false;
			_owner.GetBindComponent<RectTransform>("minimapGo").gameObject.ActiveTrans(isActive: true);
		}
		else
		{
			bool isActive = RebornDoorBigMapOverride.IsActive();
			_owner.GetBindComponent<RectTransform>("minimapGo").gameObject.ActiveTrans(isActive);
		}
	}

	private void RefreshPoint()
	{
		_owner._mapNodeFeature.RefreshNodeListPos();
		OnEventRefreshTransferNode();
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		ShortcutGuidePcManager.ShowSingleShortcut(204, InputManager.IsEnableGamePad, isGray: false);
		ShortcutGuidePcManager.SetShortcutActive(204, _owner.status == EUIStatus.Showed);
	}
}
