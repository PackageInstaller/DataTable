using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

internal sealed class MiniMapTraceNodeOverlayFeature
{
	private sealed class RealNodeEdgeTraceState
	{
		public bool OnEdgeLayer;

		public Transform NormalParent;

		public bool NormalUseNoMaskMaterial;

		public bool GeneratedForTraceOnly;

		public bool WasInMapNodeShow;
	}

	private sealed class TraceNodeOverlayData : ModuleMainMiniMap.MapMarkAndTaskData
	{
		public NodeTargetInfo TraceNodeTargetInfo;
	}

	private readonly MiniMapFeatureContext _context;

	private List<TraceNodeOverlayData> _traceNodeOverlays = new List<TraceNodeOverlayData>();

	private readonly List<NodeTargetInfo> _traceInfosCache = new List<NodeTargetInfo>(8);

	private readonly HashSet<(int id, int nodeType, uint sceneId)> _traceDedupeKeys = new HashSet<(int, int, uint)>();

	private int _traceOverlayNextUid = 1;

	private static readonly HashSet<int> TraceNodeTargetExcludeTypes = new HashSet<int> { 33 };

	private readonly Dictionary<int, RealNodeEdgeTraceState> _realNodeEdgeTraceStates = new Dictionary<int, RealNodeEdgeTraceState>();

	public MiniMapTraceNodeOverlayFeature(MiniMapFeatureContext context)
	{
		_context = context;
	}

	public void BindEvents()
	{
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshNodeTrace, OnEventRefreshTraceNodeTargetOverlay);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshExploreNodeTrace, OnEventRefreshTraceNodeTargetOverlay);
	}

	public void UnbindEvents()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnEventRefreshTraceNodeTargetOverlay);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshExploreNodeTrace, OnEventRefreshTraceNodeTargetOverlay);
	}

	private static void ApplyTraceTargetToMapNode(MapNodeBase mapNode, NodeTargetInfo info)
	{
		mapNode.id = info.id;
		mapNode.type = info.nodeType;
		mapNode.configPos = info.pos;
		mapNode.iconPath = info.icon ?? "";
		mapNode.iconBg = info.iconBg ?? "";
		mapNode.name = info.name ?? "";
		mapNode.desc = info.desc ?? "";
		mapNode.sceneId = (int)info.sceneId;
		mapNode.worldMapId = info.worldMapId;
		mapNode.filterMarkId = info.filterMarkId;
		mapNode.param = info.param;
	}

	private void ApplyTraceOverlayMiniMapNodeLayout(MapNode mapNode)
	{
		MapBuilderData mapData = _context.MapData;
		mapSievingType type = (mapSievingType)mapNode.type;
		mapNode.SetIsBigMap(isBigMap: false);
		mapNode.LoadMaterial(needShow: true);
		mapNode.RefreshLockState();
		mapNode.RefreshState(mapData);
		mapNode.SetSize(new Vector2(50f, 50f));
		float num = 1f / mapData.imgScale;
		mapNode.trans?.SetScale(num, num, num);
		mapNode.SetAniRootScale(0.8f);
		switch (type)
		{
		case mapSievingType.boss:
		case mapSievingType.dungeonBoss:
			if (mapNode is MapBossNode mapBossNode)
			{
				mapBossNode.SetMaskScale(new Vector2(0.5f, 0.5f));
				mapBossNode.SetNameVisiable(isVisiable: false);
			}
			break;
		case mapSievingType.monsterBoss:
			if (mapNode is MapMonsterBossNode mapMonsterBossNode)
			{
				mapMonsterBossNode.SetMaskScale(new Vector2(0.5f, 0.5f));
				mapMonsterBossNode.SetNameVisiable(isVisiable: false);
			}
			break;
		case mapSievingType.eliteBoss:
			if (mapNode is MapEliteBossNode mapEliteBossNode)
			{
				mapEliteBossNode.SetMaskScale(new Vector2(0.5f, 0.5f));
				mapEliteBossNode.SetNameVisible(isVisible: false);
			}
			break;
		case mapSievingType.kiboGroup:
			if (mapNode is MapKiboNode mapKiboNode)
			{
				mapKiboNode.SetMaskScale(Vector2.one);
			}
			break;
		case mapSievingType.challenge:
		case mapSievingType.explore:
		case mapSievingType.wumi:
			mapNode.SetNodeIconSize(new Vector2(10f, 10f));
			break;
		case mapSievingType.entrustTaskNpc:
			if (mapNode is MapEntrustTaskNode mapEntrustTaskNode)
			{
				mapEntrustTaskNode.SetIconBgActive(bgactive: false);
			}
			break;
		}
		if (type != mapSievingType.boss && type != mapSievingType.dungeonBoss && type != mapSievingType.eliteBoss && type != mapSievingType.monsterBoss)
		{
			mapNode.iconBg = "";
			mapNode.LoadIconBg();
		}
		mapNode.HideBtn();
		mapNode.RefreshPosByMapData(mapData);
		mapNode.SetShow(mapNode.CheckShow(mapData));
		if (type == mapSievingType.manyKiboAppear && mapNode is MapManyKiboAppearNode mapManyKiboAppearNode)
		{
			mapManyKiboAppearNode.SetSuppressAreaGuideForTraceEdge(suppress: true);
		}
	}

	private static void SetManyKiboTraceEdgeAreaGuideVisible(MapNode mapNode, bool visible)
	{
		if (mapNode is MapManyKiboAppearNode mapManyKiboAppearNode)
		{
			mapManyKiboAppearNode.SetSuppressAreaGuideForTraceEdge(!visible);
		}
	}

	private static bool IsPlayerInManyKiboAppearRange(MapManyKiboAppearNode manyKiboNode, Vector3 playerPos)
	{
		if (manyKiboNode.rangeRadius <= 0f)
		{
			return false;
		}
		float num = playerPos.x - manyKiboNode.configPos.x;
		float num2 = playerPos.y - manyKiboNode.configPos.y;
		float num3 = playerPos.z - manyKiboNode.configPos.z;
		float num4 = manyKiboNode.rangeRadius * manyKiboNode.rangeRadius;
		return num * num + num2 * num2 + num3 * num3 <= num4;
	}

	private void ShowManyKiboAppearNodeInRange(ModuleMainMiniMap.MapMarkAndTaskData overlay, MapNode mapNode, Vector3 l2wPos)
	{
		SetManyKiboTraceEdgeAreaGuideVisible(mapNode, visible: true);
		if (overlay.TraceMapNodeRef is MapNode mapNode2 && _realNodeEdgeTraceStates.TryGetValue(mapNode2.id * 1000 + mapNode2.type, out var value))
		{
			EnsureRealNodeOnEntityLayer(mapNode2, value);
		}
		mapNode.SetShow(true);
		if (_context.MapData != null)
		{
			mapNode.RefreshPosByMapData(_context.MapData);
		}
		MiniMapEdgeGuideFeature.Show(_context, overlay, l2wPos, outMap: false);
	}

	public void Init()
	{
		if (_context.MapData != null)
		{
			_traceInfosCache.Clear();
			CollectValidTraceInfos(_traceInfosCache);
			SyncTraceOverlays(_traceInfosCache);
		}
	}

	private void CollectValidTraceInfos(List<NodeTargetInfo> outList)
	{
		MapStore store = StoreManager.GetStore<MapStore>();
		int curWorldId = AzurWorld.Instance.CurWorldId;
		int mapSceneId = _context.MapData?.sceneId ?? 0;
		int curAreaId = _context.MapData?.m_areaId ?? _context.CurAreaId;
		_traceDedupeKeys.Clear();
		IReadOnlyList<NodeTargetInfo> battleExploreTraceInfos = store.GetBattleExploreTraceInfos();
		TryAdd(store.GetCurNodeTargetTracing());
		IReadOnlyList<NodeTargetInfo> exploreNodeTargetTracings = store.GetExploreNodeTargetTracings();
		for (int i = 0; i < exploreNodeTargetTracings.Count; i++)
		{
			NodeTargetInfo nodeTargetInfo = exploreNodeTargetTracings.get_Item(i);
			if (nodeTargetInfo != null && nodeTargetInfo.isTracing)
			{
				TryAdd(nodeTargetInfo);
			}
		}
		if (battleExploreTraceInfos != null)
		{
			for (int j = 0; j < battleExploreTraceInfos.Count; j++)
			{
				TryAdd(battleExploreTraceInfos.get_Item(j));
			}
		}
		void TryAdd(NodeTargetInfo info)
		{
			if (info != null && IsValidTraceInfo(info, curWorldId, mapSceneId, curAreaId))
			{
				(int, int, uint) traceTargetKey = GetTraceTargetKey(info);
				if (_traceDedupeKeys.Add(traceTargetKey))
				{
					outList.Add(info);
				}
			}
		}
	}

	private static bool IsSpecialPetTrace(NodeTargetInfo info)
	{
		if (info.nodeType != 99)
		{
			return info.filterMarkId == 9913;
		}
		return true;
	}

	private static (int id, int nodeType, uint sceneId) GetTraceTargetKey(NodeTargetInfo info)
	{
		if (IsSpecialPetTrace(info))
		{
			return (id: (info.worldMapId > 0) ? info.worldMapId : info.id, nodeType: 99, sceneId: info.sceneId);
		}
		return (id: info.id, nodeType: info.nodeType, sceneId: info.sceneId);
	}

	private static bool TraceOverlaySameTarget(TraceNodeOverlayData o, NodeTargetInfo t)
	{
		if (o.TraceNodeTargetInfo != null)
		{
			(int, int, uint) traceTargetKey = GetTraceTargetKey(o.TraceNodeTargetInfo);
			(int, int, uint) traceTargetKey2 = GetTraceTargetKey(t);
			if (traceTargetKey.Item1 == traceTargetKey2.Item1 && traceTargetKey.Item2 == traceTargetKey2.Item2)
			{
				return traceTargetKey.Item3 == traceTargetKey2.Item3;
			}
			return false;
		}
		return false;
	}

	private MapNodeBase FindTraceMapNode(NodeTargetInfo info)
	{
		if (_context.FindTraceMapNode == null)
		{
			return null;
		}
		if (info.battleExploreSnapshot)
		{
			if (!IsSpecialPetTrace(info))
			{
				return null;
			}
			(int, int, uint) traceTargetKey = GetTraceTargetKey(info);
			return _context.FindTraceMapNode(traceTargetKey.Item1, traceTargetKey.Item2);
		}
		return _context.FindTraceMapNode(info.id, info.nodeType);
	}

	private bool IsValidTraceInfo(NodeTargetInfo info, int curWorldId, int mapSceneId, int curAreaId)
	{
		if (info == null || info.id <= 0 || TraceNodeTargetExcludeTypes.Contains(info.nodeType))
		{
			return false;
		}
		int sceneId = (int)info.sceneId;
		if (sceneId != 0 && sceneId != curWorldId && sceneId != mapSceneId && sceneId != curAreaId)
		{
			return false;
		}
		return IsTraceTargetValidForCurrentMap(info, mapSceneId);
	}

	private bool IsTraceTargetValidForCurrentMap(NodeTargetInfo info, int mapSceneId)
	{
		if (info == null)
		{
			return false;
		}
		mapSievingType nodeType = (mapSievingType)info.nodeType;
		if (nodeType != mapSievingType.explore && nodeType != mapSievingType.challenge && nodeType != mapSievingType.wumi)
		{
			if (info.battleExploreSnapshot && mapSceneId == AzurWorld.Instance.CurWorldId)
			{
				int num = ((info.worldMapId > 0) ? info.worldMapId : info.id);
				if (num <= 0)
				{
					return false;
				}
				return StoreManager.GetStore<MapStore>().IsBattleExploreWorldMapTargetActive(num, info.nodeType, info.filterMarkId);
			}
			return true;
		}
		if (info.worldMapId <= 0 || mapSceneId <= 0)
		{
			return false;
		}
		TDWorldmap? dataNullable = TDWorldmapTable.GetDataNullable(info.worldMapId, mapSceneId);
		if (!dataNullable.HasValue || dataNullable.Value.id == 0 || dataNullable.Value.referObject)
		{
			return false;
		}
		if (mapSceneId == AzurWorld.Instance.CurWorldId && !AzurWorld.service.map.IsObjectActive(info.worldMapId))
		{
			return false;
		}
		TDWorldFilterMark? tDWorldFilterMark = ResolveTraceFilterMark(info, mapSceneId);
		if (!tDWorldFilterMark.HasValue)
		{
			return false;
		}
		if (IsTraceWorldMapNodeComplete(dataNullable.Value, info.worldMapId, mapSceneId == AzurWorld.Instance.CurWorldId))
		{
			return tDWorldFilterMark.Value.playableFinishPerform == 1;
		}
		return true;
	}

	private static TDWorldFilterMark? ResolveTraceFilterMark(NodeTargetInfo info, int mapSceneId)
	{
		if (info.filterMarkId > 0)
		{
			TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(info.filterMarkId);
			if (data.id != 0)
			{
				return data;
			}
		}
		TDWorldFilterMark? specialOverrideByWorldmapId = TDWorldFilterMarkTable.GetSpecialOverrideByWorldmapId(mapSceneId, info.worldMapId, info.nodeType);
		if (specialOverrideByWorldmapId.HasValue)
		{
			return specialOverrideByWorldmapId.Value;
		}
		return TDWorldFilterMarkTable.GetTemplateByMarkType(info.nodeType);
	}

	private static bool IsTraceWorldMapNodeComplete(TDWorldmap worldTpl, int worldMapId, bool isCurrentScene)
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

	private void SyncTraceOverlays(List<NodeTargetInfo> traceInfos)
	{
		if (traceInfos.Count == 0)
		{
			foreach (TraceNodeOverlayData traceNodeOverlay in _traceNodeOverlays)
			{
				DisposeSingleOverlay(traceNodeOverlay);
			}
			_traceNodeOverlays.Clear();
			return;
		}
		List<TraceNodeOverlayData> list = new List<TraceNodeOverlayData>(traceInfos.Count);
		foreach (NodeTargetInfo traceInfo in traceInfos)
		{
			TraceNodeOverlayData traceNodeOverlayData = null;
			for (int i = 0; i < _traceNodeOverlays.Count; i++)
			{
				TraceNodeOverlayData traceNodeOverlayData2 = _traceNodeOverlays.get_Item(i);
				if (TraceOverlaySameTarget(traceNodeOverlayData2, traceInfo))
				{
					traceNodeOverlayData = traceNodeOverlayData2;
					break;
				}
			}
			if (traceNodeOverlayData != null)
			{
				if (traceNodeOverlayData.UseRealNodeEdgeTrace && _context.FindTraceMapNode != null)
				{
					MapNodeBase mapNodeBase = FindTraceMapNode(traceInfo);
					bool num = traceNodeOverlayData.TraceMapNodeRef == null || traceNodeOverlayData.TraceMapNodeRef.go == null || traceNodeOverlayData.TraceMapNodeRef.trans == null;
					bool flag = traceNodeOverlayData.TraceMapNodeRef != null && (traceNodeOverlayData.Obj != traceNodeOverlayData.TraceMapNodeRef.go || traceNodeOverlayData.Trans != traceNodeOverlayData.TraceMapNodeRef.trans);
					if ((num | flag) || (mapNodeBase != null && mapNodeBase != traceNodeOverlayData.TraceMapNodeRef))
					{
						DisposeSingleOverlay(traceNodeOverlayData);
						_traceNodeOverlays.Remove(traceNodeOverlayData);
						TraceNodeOverlayData traceNodeOverlayData3 = TryCreateRealNodeEdgeTraceOverlay(traceInfo);
						if (traceNodeOverlayData3 != null)
						{
							list.Add(traceNodeOverlayData3);
						}
						continue;
					}
				}
				ApplyTraceInfoToOverlay(traceNodeOverlayData, traceInfo);
				if (!traceNodeOverlayData.UseRealNodeEdgeTrace)
				{
					TraceNodeOverlayData traceNodeOverlayData4 = TryCreateRealNodeEdgeTraceOverlay(traceInfo);
					if (traceNodeOverlayData4 != null)
					{
						DisposeSingleOverlay(traceNodeOverlayData);
						list.Add(traceNodeOverlayData4);
						_traceNodeOverlays.Remove(traceNodeOverlayData);
						continue;
					}
				}
				list.Add(traceNodeOverlayData);
				_traceNodeOverlays.Remove(traceNodeOverlayData);
			}
			else
			{
				TraceNodeOverlayData traceNodeOverlayData5 = TryCreateRealNodeEdgeTraceOverlay(traceInfo) ?? CreateTraceOverlay(traceInfo);
				if (traceNodeOverlayData5 != null)
				{
					list.Add(traceNodeOverlayData5);
				}
			}
		}
		foreach (TraceNodeOverlayData traceNodeOverlay2 in _traceNodeOverlays)
		{
			DisposeSingleOverlay(traceNodeOverlay2);
		}
		_traceNodeOverlays = list;
	}

	private void ApplyTraceInfoToOverlay(TraceNodeOverlayData overlay, NodeTargetInfo traceInfo)
	{
		overlay.PosX = traceInfo.pos.x;
		overlay.PosY = traceInfo.pos.y;
		overlay.PosZ = traceInfo.pos.z;
		overlay.l2wPos = ((_context.MapData != null) ? _context.MapData.WorldToLocal(traceInfo.pos) : traceInfo.pos);
		overlay.Guid = traceInfo.id;
		overlay.MarkId = traceInfo.nodeType;
		overlay.TraceSceneId = traceInfo.sceneId;
		overlay.IsBattleExploreSnapshot = traceInfo.battleExploreSnapshot;
		overlay.TraceNodeTargetInfo = traceInfo;
	}

	private static bool ShouldPlayTraceEdgeEffect(int nodeType)
	{
		return nodeType != 34;
	}

	private static bool ShouldHandoffToRadarAfterTraceDispose(MapNode mapNode)
	{
		if (mapNode == null)
		{
			return false;
		}
		mapSievingType type = (mapSievingType)mapNode.type;
		if (type != mapSievingType.boss && type != mapSievingType.dungeonBoss && type != mapSievingType.monsterBoss)
		{
			return false;
		}
		return AzurWorld.MapMgr.IsUnLockBossNodeByID(mapNode.id);
	}

	private TraceNodeOverlayData TryCreateRealNodeEdgeTraceOverlay(NodeTargetInfo traceInfo)
	{
		if (_context.FindTraceMapNode == null || _context.EnsureTraceMapNodeGenerated == null)
		{
			return null;
		}
		MapNodeBase mapNodeBase = FindTraceMapNode(traceInfo);
		if (mapNodeBase == null || !(mapNodeBase is MapNode { MapNodeID: var mapNodeID } mapNode))
		{
			return null;
		}
		bool flag = _context.MapNodeShow.ContainsKey(mapNodeID);
		bool flag2 = mapNode.go != null && mapNode.trans != null;
		if (!_context.EnsureTraceMapNodeGenerated(mapNodeBase))
		{
			return null;
		}
		mapNode.ClearTraceEffectForRadarOverlay();
		TraceNodeOverlayData traceNodeOverlayData = BuildRealNodeEdgeTraceMarkData(mapNode, traceInfo);
		if (ShouldPlayTraceEdgeEffect(traceInfo.nodeType))
		{
			AttachTraceEdgeEffect(traceNodeOverlayData);
		}
		mapSievingType type = (mapSievingType)mapNode.type;
		bool flag3 = AzurWorld.MapMgr.CheckIsNoMaskNode(type);
		_realNodeEdgeTraceStates.set_Item(mapNodeID, new RealNodeEdgeTraceState
		{
			NormalParent = (flag3 ? _context.NoMaskNode : _context.EntityNode),
			NormalUseNoMaskMaterial = flag3,
			GeneratedForTraceOnly = (!flag && !flag2),
			WasInMapNodeShow = flag
		});
		return traceNodeOverlayData;
	}

	private TraceNodeOverlayData BuildRealNodeEdgeTraceMarkData(MapNode mapNode, NodeTargetInfo traceInfo)
	{
		mapNode.GetTraceMiniMapUiRefs(out var imgNodeOut, out var locationOut, out var transOut);
		TraceNodeOverlayData traceNodeOverlayData = new TraceNodeOverlayData
		{
			TraceMapNodeRef = mapNode,
			Obj = mapNode.go,
			Trans = transOut,
			IsShow = true,
			ImgNode = imgNodeOut,
			PosX = traceInfo.pos.x,
			PosY = traceInfo.pos.y,
			PosZ = traceInfo.pos.z,
			l2wPos = _context.MapData.WorldToLocal(traceInfo.pos),
			HalfIconSize = 25f,
			Guid = traceInfo.id,
			MarkId = traceInfo.nodeType,
			TraceSceneId = traceInfo.sceneId,
			IsBattleExploreSnapshot = traceInfo.battleExploreSnapshot,
			TraceNodeTargetInfo = traceInfo,
			UseRealNodeEdgeTrace = true
		};
		if (locationOut != null)
		{
			traceNodeOverlayData.Location = locationOut;
			traceNodeOverlayData.LocationTrans = locationOut.GetComponent<RectTransform>();
		}
		else
		{
			GameObject gameObject = new GameObject("traceHeightLoc");
			gameObject.transform.SetParent(traceNodeOverlayData.Trans, worldPositionStays: false);
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			Vector2 anchorMin = (rectTransform.anchorMax = new Vector2(0.5f, 0.5f));
			rectTransform.anchorMin = anchorMin;
			rectTransform.sizeDelta = Vector2.zero;
			gameObject.SetActive(value: false);
			traceNodeOverlayData.Location = gameObject;
			traceNodeOverlayData.LocationTrans = rectTransform;
		}
		traceNodeOverlayData.Trans.SetUISize(50f, 50f);
		return traceNodeOverlayData;
	}

	private void AttachTraceEdgeEffect(ModuleMainMiniMap.MapMarkAndTaskData markNode)
	{
		GameObject gameObject = PrefabManager.Instance.Instantiate("UI/Pages/Map/BigMap/pre_ui_guide.prefab", EAssetOperationModule.UI);
		gameObject.transform.Reset(markNode.Trans);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = new Vector3(90f, 90f, 1f);
		markNode.EffectControlNode = gameObject.GetComponent<UIEffectControl>();
		markNode.EffectTimer = "traceOverlayEffect_" + _traceOverlayNextUid++;
		_context.Timer.AddTimer(markNode.EffectTimer, (float _) =>
		{
			markNode.EffectControlNode?.Play();
		}, 1.1f);
		_context.Timer.PauseTimer(markNode.EffectTimer);
		markNode.Resume = false;
	}

	public bool IsRealNodeEdgeTraceTarget(int id, int type)
	{
		for (int i = 0; i < _traceNodeOverlays.Count; i++)
		{
			TraceNodeOverlayData traceNodeOverlayData = _traceNodeOverlays.get_Item(i);
			if (traceNodeOverlayData != null && traceNodeOverlayData.UseRealNodeEdgeTrace && traceNodeOverlayData.TraceMapNodeRef != null && traceNodeOverlayData.TraceMapNodeRef.id == id && traceNodeOverlayData.TraceMapNodeRef.type == type)
			{
				return true;
			}
		}
		return false;
	}

	private void EnsureRealNodeOnEdgeLayer(MapNode mapNode, RealNodeEdgeTraceState state)
	{
		if (!state.OnEdgeLayer)
		{
			state.OnEdgeLayer = true;
			if (!(state.NormalParent == _context.NoMaskNode))
			{
				mapNode.trans.SetParent(_context.NoMaskNode, worldPositionStays: false);
				_context.InsertMapNodeAtDisplayOrder(_context.NoMaskNode.transform, mapNode.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(mapNode));
				mapNode.LoadMaterial(needShow: true);
			}
		}
	}

	private void EnsureRealNodeOnEntityLayer(MapNode mapNode, RealNodeEdgeTraceState state)
	{
		if (!state.OnEdgeLayer)
		{
			return;
		}
		state.OnEdgeLayer = false;
		if (state.NormalParent == _context.NoMaskNode)
		{
			if (_context.MapData != null)
			{
				mapNode.RefreshPosByMapData(_context.MapData);
			}
			return;
		}
		mapNode.trans.SetParent(state.NormalParent, worldPositionStays: false);
		_context.InsertMapNodeAtDisplayOrder(state.NormalParent.transform, mapNode.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(mapNode));
		mapNode.LoadMaterial(state.NormalUseNoMaskMaterial);
		if (_context.MapData != null)
		{
			mapNode.RefreshPosByMapData(_context.MapData);
		}
	}

	private RealNodeEdgeTraceState RestoreRealNodeEdgeLayer(MapNode mapNode)
	{
		if (mapNode?.trans == null)
		{
			return null;
		}
		int key = mapNode.id * 1000 + mapNode.type;
		if (!_realNodeEdgeTraceStates.TryGetValue(key, out var value))
		{
			return null;
		}
		if (value.OnEdgeLayer)
		{
			value.OnEdgeLayer = false;
			if (value.NormalParent != _context.NoMaskNode)
			{
				mapNode.trans.SetParent(value.NormalParent, worldPositionStays: false);
				_context.InsertMapNodeAtDisplayOrder(value.NormalParent.transform, mapNode.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(mapNode));
				mapNode.LoadMaterial(value.NormalUseNoMaskMaterial);
			}
		}
		_realNodeEdgeTraceStates.Remove(key);
		SetManyKiboTraceEdgeAreaGuideVisible(mapNode, visible: true);
		if (_context.MapData != null)
		{
			mapNode.RefreshPosByMapData(_context.MapData);
		}
		return value;
	}

	private void UpdateRealNodeEdgeTrace(ModuleMainMiniMap.MapMarkAndTaskData overlay, Vector3 playerUIPos, Vector3 playerPos)
	{
		if (!(overlay.TraceMapNodeRef is MapNode mapNode) || mapNode.trans == null)
		{
			return;
		}
		int key = mapNode.id * 1000 + mapNode.type;
		if (!_realNodeEdgeTraceStates.TryGetValue(key, out var value))
		{
			return;
		}
		if (mapNode is MapTaskNpcNode)
		{
			Vector3 configPos = mapNode.configPos;
			if (overlay.PosX != configPos.x || overlay.PosY != configPos.y || overlay.PosZ != configPos.z)
			{
				overlay.PosX = configPos.x;
				overlay.PosY = configPos.y;
				overlay.PosZ = configPos.z;
				overlay.l2wPos = _context.MapData.WorldToLocal(configPos);
			}
		}
		Vector3 entityPos = new Vector3(overlay.PosX, overlay.PosY, overlay.PosZ);
		Vector3 l2wPos = overlay.l2wPos;
		Vector2 result;
		if (mapNode is MapManyKiboAppearNode manyKiboNode && IsPlayerInManyKiboAppearRange(manyKiboNode, playerPos))
		{
			ShowManyKiboAppearNodeInRange(overlay, mapNode, l2wPos);
		}
		else if (_context.JudgeOutMask(overlay, entityPos, l2wPos, playerPos, playerUIPos, out result))
		{
			SetManyKiboTraceEdgeAreaGuideVisible(mapNode, visible: false);
			EnsureRealNodeOnEdgeLayer(mapNode, value);
			MiniMapEdgeGuideFeature.Show(_context, overlay, result, outMap: true, ShouldPlayTraceEdgeEffect(overlay.MarkId));
		}
		else if (!ShouldShowRealNodeInRadar(mapNode))
		{
			SetManyKiboTraceEdgeAreaGuideVisible(mapNode, visible: false);
			EnsureRealNodeOnEntityLayer(mapNode, value);
			mapNode.SetShow(false);
			MiniMapEdgeGuideFeature.Hide(_context, overlay);
		}
		else
		{
			SetManyKiboTraceEdgeAreaGuideVisible(mapNode, visible: true);
			EnsureRealNodeOnEntityLayer(mapNode, value);
			MiniMapEdgeGuideFeature.Show(_context, overlay, l2wPos, outMap: false, ShouldPlayTraceEdgeEffect(overlay.MarkId));
		}
	}

	private bool ShouldShowRealNodeInRadar(MapNode mapNode)
	{
		if (_context.MapData != null)
		{
			return mapNode.CheckShow(_context.MapData);
		}
		return false;
	}

	private TraceNodeOverlayData CreateTraceOverlay(NodeTargetInfo traceInfo)
	{
		MapNodeBase mapNodeBase = AzurWorld.MapMgr.CreateMapNode((mapSievingType)traceInfo.nodeType);
		if (!(mapNodeBase is MapNode mapNode))
		{
			mapNodeBase.OnReset();
			ClassManager.Free(mapNodeBase);
			return null;
		}
		ApplyTraceTargetToMapNode(mapNode, traceInfo);
		mapNode.Generate(_context.NoMaskNode.transform, bIsMiniMap: true);
		_context.InsertMapNodeAtDisplayOrder(_context.NoMaskNode.transform, mapNode.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(mapNode));
		mapNode.go.name = "TraceEdgeOverlay_" + traceInfo.nodeType;
		ApplyTraceOverlayMiniMapNodeLayout(mapNode);
		mapNode.ClearTraceEffectForRadarOverlay();
		mapNode.GetTraceMiniMapUiRefs(out var imgNodeOut, out var locationOut, out var transOut);
		float num = 50f;
		TraceNodeOverlayData markNode = new TraceNodeOverlayData();
		markNode.TraceMapNodeRef = mapNode;
		markNode.Obj = mapNode.go;
		markNode.Trans = transOut;
		markNode.IsShow = true;
		markNode.ImgNode = imgNodeOut;
		if (locationOut != null)
		{
			markNode.Location = locationOut;
			markNode.LocationTrans = locationOut.GetComponent<RectTransform>();
		}
		else
		{
			GameObject gameObject = new GameObject("traceHeightLoc");
			gameObject.transform.SetParent(markNode.Trans, worldPositionStays: false);
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			Vector2 anchorMin = (rectTransform.anchorMax = new Vector2(0.5f, 0.5f));
			rectTransform.anchorMin = anchorMin;
			rectTransform.sizeDelta = Vector2.zero;
			gameObject.SetActive(value: false);
			markNode.Location = gameObject;
			markNode.LocationTrans = rectTransform;
		}
		markNode.PosX = traceInfo.pos.x;
		markNode.PosY = traceInfo.pos.y;
		markNode.PosZ = traceInfo.pos.z;
		markNode.l2wPos = _context.MapData.WorldToLocal(traceInfo.pos);
		markNode.HalfIconSize = num / 2f;
		markNode.Guid = traceInfo.id;
		markNode.MarkId = traceInfo.nodeType;
		markNode.TraceSceneId = traceInfo.sceneId;
		markNode.IsBattleExploreSnapshot = traceInfo.battleExploreSnapshot;
		markNode.TraceNodeTargetInfo = traceInfo;
		markNode.Trans.SetUISize(num, num);
		if (ShouldPlayTraceEdgeEffect(traceInfo.nodeType))
		{
			GameObject gameObject2 = PrefabManager.Instance.Instantiate("UI/Pages/Map/BigMap/pre_ui_guide.prefab", EAssetOperationModule.UI);
			gameObject2.transform.Reset(markNode.Trans);
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localScale = new Vector3(90f, 90f, 1f);
			markNode.EffectControlNode = gameObject2.GetComponent<UIEffectControl>();
			markNode.EffectTimer = "traceOverlayEffect_" + _traceOverlayNextUid++;
			_context.Timer.AddTimer(markNode.EffectTimer, (float _) =>
			{
				markNode.EffectControlNode?.Play();
			}, 1.1f);
			_context.Timer.PauseTimer(markNode.EffectTimer);
			markNode.Resume = false;
		}
		return markNode;
	}

	private void DisposeSingleOverlay(TraceNodeOverlayData overlay)
	{
		if (overlay.EffectTimer != null && _context.Timer.FindTimer(overlay.EffectTimer))
		{
			_context.Timer.RemoveTimer(overlay.EffectTimer);
		}
		if (overlay.EffectControlNode != null && overlay.EffectControlNode.gameObject != null)
		{
			Object.Destroy(overlay.EffectControlNode.gameObject);
		}
		overlay.EffectControlNode = null;
		overlay.EffectTimer = null;
		if (overlay.UseRealNodeEdgeTrace && overlay.TraceMapNodeRef is MapNode mapNode)
		{
			RealNodeEdgeTraceState realNodeEdgeTraceState = RestoreRealNodeEdgeLayer(mapNode);
			if (realNodeEdgeTraceState != null)
			{
				if (realNodeEdgeTraceState.GeneratedForTraceOnly)
				{
					if (ShouldHandoffToRadarAfterTraceDispose(mapNode))
					{
						mapNode.RefreshLockState();
					}
					else
					{
						_context.RecycleTraceMapNode?.Invoke(mapNode);
					}
				}
				else if (!realNodeEdgeTraceState.WasInMapNodeShow)
				{
					_context.UnregisterTraceMapNodeFromShow?.Invoke(mapNode);
				}
			}
			overlay.TraceMapNodeRef = null;
			overlay.Obj = null;
			overlay.Trans = null;
			overlay.TraceNodeTargetInfo = null;
			return;
		}
		if (overlay.TraceMapNodeRef != null)
		{
			if (overlay.TraceMapNodeRef.trans != null)
			{
				_context.RemoveDisplayOrder(overlay.TraceMapNodeRef.trans);
			}
			overlay.TraceMapNodeRef.OnReset();
			ClassManager.Free(overlay.TraceMapNodeRef);
			overlay.TraceMapNodeRef = null;
			overlay.Obj = null;
			overlay.Trans = null;
		}
		else if (overlay.Obj != null)
		{
			Object.Destroy(overlay.Obj);
		}
		overlay.TraceNodeTargetInfo = null;
	}

	public void Update(Vector3 playerUIPos, Vector3 playerPos)
	{
		if (_context.MapData == null || _traceNodeOverlays.Count == 0)
		{
			return;
		}
		MapStore store = StoreManager.GetStore<MapStore>();
		bool flag = store.IsBattleExploreTraceBlockedByFlightChase();
		for (int i = 0; i < _traceNodeOverlays.Count; i++)
		{
			TraceNodeOverlayData traceNodeOverlayData = _traceNodeOverlays.get_Item(i);
			if (traceNodeOverlayData?.Obj == null || traceNodeOverlayData.Trans == null)
			{
				continue;
			}
			if (traceNodeOverlayData.IsBattleExploreSnapshot & flag)
			{
				MiniMapEdgeGuideFeature.Hide(_context, traceNodeOverlayData);
				continue;
			}
			if (traceNodeOverlayData.TraceNodeTargetInfo != null && (traceNodeOverlayData.IsBattleExploreSnapshot || traceNodeOverlayData.MarkId == 99))
			{
				if (!store.TryGetTraceDisplayPosition(traceNodeOverlayData.TraceNodeTargetInfo, out var position))
				{
					MiniMapEdgeGuideFeature.Hide(_context, traceNodeOverlayData);
					continue;
				}
				traceNodeOverlayData.PosX = position.x;
				traceNodeOverlayData.PosY = position.y;
				traceNodeOverlayData.PosZ = position.z;
				traceNodeOverlayData.l2wPos = _context.MapData.WorldToLocal(position);
			}
			if (traceNodeOverlayData.UseRealNodeEdgeTrace)
			{
				UpdateRealNodeEdgeTrace(traceNodeOverlayData, playerUIPos, playerPos);
				continue;
			}
			Vector3 entityPos = new Vector3(traceNodeOverlayData.PosX, traceNodeOverlayData.PosY, traceNodeOverlayData.PosZ);
			Vector3 l2wPos = traceNodeOverlayData.l2wPos;
			bool hideWhenInside = !traceNodeOverlayData.IsBattleExploreSnapshot;
			MiniMapEdgeGuideFeature.Refresh(_context, traceNodeOverlayData, entityPos, l2wPos, playerPos, playerUIPos, enableEdgeGuide: true, hideWhenInside);
		}
	}

	public void Dispose()
	{
		foreach (TraceNodeOverlayData traceNodeOverlay in _traceNodeOverlays)
		{
			DisposeSingleOverlay(traceNodeOverlay);
		}
		_traceNodeOverlays.Clear();
		_realNodeEdgeTraceStates.Clear();
		_traceInfosCache.Clear();
	}

	public void DetachTraceMapNodeOverlay(MapNodeBase node)
	{
		for (int num = _traceNodeOverlays.Count - 1; num >= 0; num--)
		{
			TraceNodeOverlayData traceNodeOverlayData = _traceNodeOverlays.get_Item(num);
			if (traceNodeOverlayData.TraceMapNodeRef == node)
			{
				DisposeSingleOverlay(traceNodeOverlayData);
				_traceNodeOverlays.RemoveAt(num);
			}
		}
	}

	private void OnEventRefreshTraceNodeTargetOverlay(EMapStoreEvent id, VarList args)
	{
		Init();
	}

	public void RefreshCollectionTraceOverlays()
	{
		for (int i = 0; i < _traceNodeOverlays.Count; i++)
		{
			if (_traceNodeOverlays.get_Item(i)?.TraceMapNodeRef is MapNode mapNode)
			{
				mapNode.RefreshLockState();
			}
		}
	}
}
