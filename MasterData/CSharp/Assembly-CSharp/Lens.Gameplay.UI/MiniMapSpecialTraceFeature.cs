using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.MapManager;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

internal sealed class MiniMapSpecialTraceFeature
{
	private sealed class CollectionNodeRequest
	{
		public MiniMapSpecialTraceFeature feature;

		public int version;

		public void OnNodes(List<MapNodeBase> nodes)
		{
			feature.ApplyCollectionItemNode(version, nodes);
		}
	}

	private readonly MiniMapFeatureContext _context;

	private readonly Dictionary<MapNodeBase, NodeTargetInfo> _specialPetDisplayTargets = new Dictionary<MapNodeBase, NodeTargetInfo>(4);

	private int m_CollectionQueryVersion;

	public MiniMapSpecialTraceFeature(MiniMapFeatureContext context)
	{
		_context = context;
	}

	public void BindEvents()
	{
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshCollectionTrace, OnEventRefreshCollectionTrace);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshCollectionTraceItem, OnEventRefreshCollectionTraceItem);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshSpecialPetNode, OnEventRefreshSpecialPetNode);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshNodeTrace, OnEventRefreshTraceNode);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshMythicalPet, OnEventRefreshMythicalPetNode);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshTrackPet, OnEventRefreshTrackPet);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshManyKiboAppear, OnEventRefreshManyKiboAppear);
	}

	public void UnbindEvents()
	{
		m_CollectionQueryVersion++;
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshCollectionTrace, OnEventRefreshCollectionTrace);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshCollectionTraceItem, OnEventRefreshCollectionTraceItem);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshSpecialPetNode, OnEventRefreshSpecialPetNode);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnEventRefreshTraceNode);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshMythicalPet, OnEventRefreshMythicalPetNode);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshTrackPet, OnEventRefreshTrackPet);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshManyKiboAppear, OnEventRefreshManyKiboAppear);
	}

	public void Dispose(bool isRelease = false)
	{
		m_CollectionQueryVersion++;
		DestroySpecialPetMapNodeList(isRelease);
		DestroyManyKiboAppearNodeList(isRelease);
		DestroyMythicalPetNodeList(isRelease);
		DestroyTrackPetNode();
		DestroyHomeTraceMapNodeList(isRelease);
		DestroyCollectionMapNodeList();
	}

	private void OnEventRefreshSpecialPetNode(EMapStoreEvent id, VarList args)
	{
		InitSpecialPetMarkNode();
	}

	private void OnEventRefreshTraceNode(EMapStoreEvent id, VarList args)
	{
		InitTrackPetNode();
		foreach (MapNodeBase value in _context.MapNodeShow.Values)
		{
			if (!(value.trans == null))
			{
				value.RefreshNodeTraceState();
			}
		}
		InitHomeTraceMarkNode();
	}

	private void OnEventRefreshMythicalPetNode(EMapStoreEvent id, VarList args)
	{
		InitMythicalPetNode();
	}

	private void RefreshTrackPetNode()
	{
		InitTrackPetNode();
	}

	private void OnEventRefreshCollectionTrace(EMapStoreEvent id, VarList args)
	{
		RefreshCollectionTrace();
	}

	private void OnEventRefreshCollectionTraceItem(EMapStoreEvent id, VarList args)
	{
		int worldMapId = ((args != null && args.count > 0) ? args.GetInt(0) : 0);
		RefreshCollectionTraceItem(worldMapId);
	}

	private void OnEventRefreshTrackPet(EMapStoreEvent id, VarList args)
	{
		RefreshTrackPetNode();
	}

	private void OnEventRefreshManyKiboAppear(EMapStoreEvent id, VarList args)
	{
		InitManyKiboAppearNodes();
	}

	public void InitSpecialPetMarkNode()
	{
		DestroySpecialPetMapNodeList();
		List<MapNodeBase> specialPetNodes = _context.SpecialPetNodes;
		MapBuilderData mapData = _context.MapData;
		specialPetNodes.AddRange(AzurWorld.MapMgr.GetMapNodeListByType(AzurWorld.Instance.CurWorldId, mapSievingType.specialPet));
		foreach (MapNodeBase item in specialPetNodes)
		{
			item.Generate(_context.EntityNode, bIsMiniMap: true);
			_context.InsertMapNodeAtDisplayOrder(_context.EntityNode.transform, item.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(item));
			item.RefreshLockState();
			item.RefreshState(mapData);
			item.SetSize(new Vector2(50f, 50f));
			item.SetAniRootScale(0.8f);
			item.HideBtn();
			NodeTargetInfo nodeTargetInfo = new NodeTargetInfo();
			nodeTargetInfo.InitOrUpdate((uint)item.sceneId, item);
			_specialPetDisplayTargets.Add(item, nodeTargetInfo);
		}
		RefreshSpecialPetNodeListPos();
		_context.SetAllImageMat();
		_context.RefreshTraceNodeOverlays?.Invoke();
	}

	public void UpdateSpecialPetNodes(MiniMapTraceNodeOverlayFeature traceFeature)
	{
		MapBuilderData mapData = _context.MapData;
		List<MapNodeBase> specialPetNodes = _context.SpecialPetNodes;
		if (mapData == null || specialPetNodes.Count == 0)
		{
			return;
		}
		MapStore store = StoreManager.GetStore<MapStore>();
		for (int i = 0; i < specialPetNodes.Count; i++)
		{
			MapNodeBase mapNodeBase = specialPetNodes.get_Item(i);
			if (mapNodeBase.trans == null || !_specialPetDisplayTargets.TryGetValue(mapNodeBase, out var value))
			{
				continue;
			}
			value.pos = mapNodeBase.configPos;
			bool flag = store.TryGetTraceDisplayPosition(value, out var position);
			if (flag)
			{
				mapNodeBase.configPos = position;
			}
			if (traceFeature == null || !traceFeature.IsRealNodeEdgeTraceTarget(mapNodeBase.id, mapNodeBase.type))
			{
				mapNodeBase.isShow = mapNodeBase.trans.gameObject.activeSelf;
				if (!flag)
				{
					mapNodeBase.SetShow(isShow: false);
					continue;
				}
				mapNodeBase.RefreshState(mapData);
				mapNodeBase.RefreshPosByMapData(mapData);
			}
		}
	}

	private void RefreshSpecialPetNodeListPos()
	{
		MapBuilderData mapData = _context.MapData;
		foreach (MapNodeBase specialPetNode in _context.SpecialPetNodes)
		{
			specialPetNode.RefreshPosByMapData(mapData);
		}
	}

	private void DestroySpecialPetMapNodeList(bool isRelease = false)
	{
		List<MapNodeBase> specialPetNodes = _context.SpecialPetNodes;
		foreach (MapNodeBase item in specialPetNodes)
		{
			_context.DetachTraceMapNodeOverlay?.Invoke(item);
			_context.UnregisterTraceMapNodeFromShow?.Invoke(item);
			_context.RemoveDisplayOrder(item.trans);
			if (isRelease)
			{
				item.OnDestroy();
			}
			ClassManager.Free(item);
		}
		_specialPetDisplayTargets.Clear();
		specialPetNodes.Clear();
	}

	public void InitManyKiboAppearNodes()
	{
		DestroyManyKiboAppearNodeList();
		List<MapNodeBase> manyKiboAppearNodes = _context.ManyKiboAppearNodes;
		MapBuilderData mapData = _context.MapData;
		manyKiboAppearNodes.AddRange(AzurWorld.MapMgr.GetMapNodeListByType(AzurWorld.Instance.CurWorldId, mapSievingType.manyKiboAppear));
		foreach (MapNodeBase item in manyKiboAppearNodes)
		{
			item.Generate(_context.NoMaskNode, bIsMiniMap: true);
			_context.InsertMapNodeAtDisplayOrder(_context.NoMaskNode.transform, item.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(item));
			item.RefreshLockState();
			item.RefreshState(mapData);
			item.SetSize(new Vector2(50f, 50f));
			item.SetAniRootScale(0.8f);
			item.HideBtn();
		}
		RefreshManyKiboAppearNodeListPos();
		_context.SetAllImageMat();
		_context.RefreshTraceNodeOverlays?.Invoke();
	}

	private void RefreshManyKiboAppearNodeListPos()
	{
		MapBuilderData mapData = _context.MapData;
		foreach (MapNodeBase manyKiboAppearNode in _context.ManyKiboAppearNodes)
		{
			manyKiboAppearNode.RefreshPosByMapData(mapData);
		}
	}

	private void DestroyManyKiboAppearNodeList(bool isRelease = false)
	{
		List<MapNodeBase> manyKiboAppearNodes = _context.ManyKiboAppearNodes;
		foreach (MapNodeBase item in manyKiboAppearNodes)
		{
			_context.RemoveDisplayOrder(item.trans);
			if (isRelease)
			{
				item.OnDestroy();
			}
			ClassManager.Free(item);
		}
		manyKiboAppearNodes.Clear();
	}

	public void InitMythicalPetNode()
	{
		DestroyMythicalPetNodeList();
		List<MapNodeBase> mythicalPetNodes = _context.MythicalPetNodes;
		MapBuilderData mapData = _context.MapData;
		mythicalPetNodes.AddRange(AzurWorld.MapMgr.GetMapNodeListByType(AzurWorld.Instance.CurWorldId, mapSievingType.mythicalPet));
		foreach (MapNodeBase item in mythicalPetNodes)
		{
			item.Generate(_context.NoMaskNode, bIsMiniMap: true);
			_context.InsertMapNodeAtDisplayOrder(_context.NoMaskNode.transform, item.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(item));
			item.RefreshLockState();
			item.RefreshState(mapData);
			item.SetSize(new Vector2(50f, 50f));
			item.SetAniRootScale(0.8f);
			item.HideBtn();
		}
		RefreshMythicalPetNodeListPos();
		_context.SetAllImageMat();
	}

	private void RefreshMythicalPetNodeListPos()
	{
		MapBuilderData mapData = _context.MapData;
		foreach (MapNodeBase mythicalPetNode in _context.MythicalPetNodes)
		{
			mythicalPetNode.RefreshPosByMapData(mapData);
		}
	}

	private void DestroyMythicalPetNodeList(bool isRelease = false)
	{
		List<MapNodeBase> mythicalPetNodes = _context.MythicalPetNodes;
		foreach (MapNodeBase item in mythicalPetNodes)
		{
			_context.RemoveDisplayOrder(item.trans);
			if (isRelease)
			{
				item.OnDestroy();
			}
			ClassManager.Free(item);
		}
		mythicalPetNodes.Clear();
	}

	public void InitTrackPetNode()
	{
		List<MapNodeBase> trackPetNodes = _context.TrackPetNodes;
		MapBuilderData mapData = _context.MapData;
		List<MapNodeBase> mapNodeListByType = AzurWorld.MapMgr.GetMapNodeListByType(AzurWorld.Instance.CurWorldId, mapSievingType.kiboGroup);
		NodeTargetInfo curNodeTargetTracing = StoreManager.GetStore<MapStore>().GetCurNodeTargetTracing();
		if (mapNodeListByType.Count == 0 && trackPetNodes.Count == 1 && curNodeTargetTracing != null && curNodeTargetTracing.id > 0)
		{
			MapNodeBase mapNodeBase = trackPetNodes.get_Item(0);
			if (curNodeTargetTracing.id == mapNodeBase.id && curNodeTargetTracing.nodeType == mapNodeBase.type && curNodeTargetTracing.sceneId == mapNodeBase.sceneId && mapNodeBase.sceneId == AzurWorld.Instance.CurWorldId)
			{
				_context.RefreshTraceNodeOverlays?.Invoke();
				return;
			}
		}
		DestroyTrackPetNode();
		trackPetNodes.AddRange(mapNodeListByType);
		foreach (MapNodeBase item in trackPetNodes)
		{
			item.Generate(_context.NoMaskNode, bIsMiniMap: true);
			_context.InsertMapNodeAtDisplayOrder(_context.NoMaskNode.transform, item.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(item));
			item.RefreshLockState();
			item.RefreshState(mapData);
			item.SetSize(new Vector2(50f, 50f));
			item.SetAniRootScale(0.8f);
			item.HideBtn();
			if (item.type == 42)
			{
				(item as MapKiboNode).SetMaskScale(Vector2.one);
			}
		}
		RefreshTrackPetNodePos();
		_context.SetAllImageMat();
		_context.RefreshTraceNodeOverlays?.Invoke();
	}

	private void RefreshTrackPetNodePos()
	{
		MapBuilderData mapData = _context.MapData;
		foreach (MapNodeBase trackPetNode in _context.TrackPetNodes)
		{
			trackPetNode.RefreshPosByMapData(mapData);
		}
	}

	private void DestroyTrackPetNode()
	{
		List<MapNodeBase> trackPetNodes = _context.TrackPetNodes;
		foreach (MapNodeBase item in trackPetNodes)
		{
			_context.DetachTraceMapNodeOverlay?.Invoke(item);
			_context.RecycleTraceMapNode?.Invoke(item);
			_context.UnregisterTraceMapNodeFromShow?.Invoke(item);
			_context.RemoveDisplayOrder(item.trans);
			ClassManager.Free(item);
		}
		trackPetNodes.Clear();
	}

	public void InitHomeTraceMarkNode()
	{
		DestroyHomeTraceMapNodeList();
		List<MapNodeBase> homeTraceNodes = _context.HomeTraceNodes;
		MapBuilderData mapData = _context.MapData;
		homeTraceNodes.AddRange(AzurWorld.MapMgr.GetMapNodeListByType(AzurWorld.Instance.CurWorldId, mapSievingType.homeTrace));
		foreach (MapNodeBase item in homeTraceNodes)
		{
			item.Generate(_context.EntityNode, bIsMiniMap: true);
			_context.InsertMapNodeAtDisplayOrder(_context.EntityNode.transform, item.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(item));
			item.RefreshLockState();
			item.RefreshState(mapData);
			item.SetSize(new Vector2(50f, 50f));
			item.SetAniRootScale(0.8f);
			item.HideBtn();
		}
		RefreshHomeTraceNodeListPos();
		_context.SetAllImageMat();
	}

	private void RefreshHomeTraceNodeListPos()
	{
		MapBuilderData mapData = _context.MapData;
		foreach (MapNodeBase homeTraceNode in _context.HomeTraceNodes)
		{
			homeTraceNode.RefreshPosByMapData(mapData);
		}
	}

	private void DestroyHomeTraceMapNodeList(bool isRelease = false)
	{
		List<MapNodeBase> homeTraceNodes = _context.HomeTraceNodes;
		foreach (MapNodeBase item in homeTraceNodes)
		{
			_context.RemoveDisplayOrder(item.trans);
			if (isRelease)
			{
				item.OnDestroy();
			}
			ClassManager.Free(item);
		}
		homeTraceNodes.Clear();
	}

	public void InitCollectionTrace()
	{
		RefreshCollectionTrace();
	}

	private void RefreshCollectionTrace()
	{
		int curTraceCollectionId = StoreManager.GetStore<MapStore>().GetCurTraceCollectionId();
		int curWorldId = AzurWorld.Instance.CurWorldId;
		List<MapNodeBase> collectionTraceNodes = _context.CollectionTraceNodes;
		if (curTraceCollectionId <= 0 || (collectionTraceNodes.Count > 0 && collectionTraceNodes.get_Item(0) is MapCollectionItemNode mapCollectionItemNode && (mapCollectionItemNode.worldCollectionId != curTraceCollectionId || mapCollectionItemNode.sceneId != curWorldId)))
		{
			DestroyCollectionMapNodeList();
		}
		if (curTraceCollectionId <= 0)
		{
			m_CollectionQueryVersion++;
		}
		else
		{
			RefreshCollectionItemNode();
		}
	}

	public void SetSoftMask(bool isShow)
	{
		_context.SoftMask.enabled = isShow;
	}

	private void RefreshCollectionNodeListPos()
	{
		MapBuilderData mapData = _context.MapData;
		foreach (MapNodeBase collectionTraceNode in _context.CollectionTraceNodes)
		{
			if (!(collectionTraceNode.trans == null))
			{
				collectionTraceNode.RefreshPosByMapData(mapData);
			}
		}
	}

	private void RefreshCollectionItemNode()
	{
		int version = ++m_CollectionQueryVersion;
		int curTraceCollectionId = StoreManager.GetStore<MapStore>().GetCurTraceCollectionId();
		CollectionNodeRequest collectionNodeRequest = new CollectionNodeRequest
		{
			feature = this,
			version = version
		};
		AzurWorld.MapMgr.QueryCurMapCollectionItemNode(AzurWorld.Instance.CurWorldId, curTraceCollectionId, collectionNodeRequest.OnNodes);
	}

	private void ApplyCollectionItemNode(int version, List<MapNodeBase> nodes)
	{
		if (version != m_CollectionQueryVersion)
		{
			MapManager.ReleaseMapNodeList(nodes);
		}
		else
		{
			if (nodes == null)
			{
				return;
			}
			DestroyCollectionMapNodeList();
			List<MapNodeBase> collectionTraceNodes = _context.CollectionTraceNodes;
			Dictionary<int, MapNodeBase> collectionIdNodeMap = _context.CollectionIdNodeMap;
			collectionTraceNodes.AddRange(nodes);
			collectionIdNodeMap.Clear();
			foreach (MapNodeBase item in collectionTraceNodes)
			{
				collectionIdNodeMap.Add(item.id, item);
				item.hideNode = AzurWorld.service.map.IsObjectComplete(item.id);
			}
			RefreshCollectionNodeListPos();
			_context.SetAllImageMat();
			_context.RequestCullingSweep();
		}
	}

	private void RefreshCollectionTraceItem(int worldMapId)
	{
		Dictionary<int, MapNodeBase> collectionIdNodeMap = _context.CollectionIdNodeMap;
		if (!collectionIdNodeMap.ContainsKey(worldMapId))
		{
			return;
		}
		MapNodeBase mapNodeBase = collectionIdNodeMap.get_Item(worldMapId);
		if (!AzurWorld.service.map.IsObjectComplete(mapNodeBase.id))
		{
			mapNodeBase.hideNode = false;
		}
		else
		{
			mapNodeBase.hideNode = true;
			int num = StoreManager.GetStore<MapStore>().GetCurNodeTargetTracing()?.id ?? 0;
			if (mapNodeBase.id == num)
			{
				StoreManager.GetStore<MapStore>().CheckTraceNearestCollect();
			}
		}
		if (mapNodeBase.trans != null)
		{
			mapNodeBase.RefreshState(_context.MapData);
		}
	}

	private void DestroyCollectionMapNodeList()
	{
		List<MapNodeBase> collectionTraceNodes = _context.CollectionTraceNodes;
		foreach (MapNodeBase item in collectionTraceNodes)
		{
			_context.RecycleTraceMapNode(item);
			_context.UnregisterTraceMapNodeFromShow(item);
			if (item.trans != null)
			{
				_context.RemoveDisplayOrder(item.trans);
			}
			ClassManager.Free(item);
		}
		collectionTraceNodes.Clear();
		_context.CollectionIdNodeMap.Clear();
	}
}
