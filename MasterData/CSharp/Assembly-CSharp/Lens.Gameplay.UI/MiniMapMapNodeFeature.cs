using System.Collections.Generic;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.UI;

internal sealed class MiniMapMapNodeFeature
{
	private const float HeightRefreshThreshold = 0.01f;

	private const float CullingMoveThresholdSqr = 1f;

	private const int MaxAsyncSpawnPerFrame = 2;

	private readonly ModuleMainMiniMap _owner;

	private float _lastRotHeightPlayerY = float.NaN;

	private int _lastRotHeightNodeCount = -1;

	private Vector3 _lastCullingPlayerPos = Vector3.negativeInfinity;

	private bool _isCullingSweepActive = true;

	private readonly float _radarDisplayDistance;

	private float _scaleDistance;

	private readonly List<MapNode> _asyncStartQueue = new List<MapNode>(8);

	private readonly List<MapNode> _asyncWaitShow = new List<MapNode>(8);

	public const string RADAR_DISPLAY_DISTANCE_KEY = "OCULUS_MAP_RANGE";

	public MiniMapMapNodeFeature(ModuleMainMiniMap owner)
	{
		_owner = owner;
		_radarDisplayDistance = TDGameExtend.floatVal(TDGameTable.GetData("OCULUS_MAP_RANGE"));
	}

	public bool JudgeHeightOffset(float offsetHeight, out int index)
	{
		if (offsetHeight > _owner.HEIGHT_RANGE)
		{
			index = 1;
			return true;
		}
		if (offsetHeight < 0f - _owner.HEIGHT_RANGE)
		{
			index = 2;
			return true;
		}
		index = 0;
		return false;
	}

	public void RefreshDynamicNodeState(int nodeType)
	{
		foreach (MapNodeBase value in _owner._mapNodeShow.Values)
		{
			if (nodeType == value.type && _owner.m_dynamicType.Contains(value.type))
			{
				value.RefreshState(_owner.m_MapData);
				value.RefreshPosByMapData(_owner.m_MapData);
			}
		}
	}

	public void RemoveCompletedObjectNodes()
	{
		List<MapNodeBase> mapNodeList = _owner._mapNodeList;
		bool nodeListChanged = false;
		for (int num = mapNodeList.Count - 1; num >= 0; num--)
		{
			MapNodeBase mapNodeBase = mapNodeList.get_Item(num);
			if ((mapNodeBase.type == 23 || mapNodeBase.type == 25) && TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(mapNodeBase.filterMarkId).playableFinishPerform != 1 && AzurWorld.MapMgr.CheckMapObjectComplete(mapNodeBase.id))
			{
				_owner._traceNodeOverlayFeature?.DetachTraceMapNodeOverlay(mapNodeBase);
				RecycleShownMapNode(mapNodeBase, ref nodeListChanged);
				mapNodeList.RemoveAt(num);
				DetachAsyncNode(mapNodeBase);
				ClassManager.Free(mapNodeBase);
			}
		}
		if (nodeListChanged)
		{
			_lastRotHeightNodeCount = -1;
		}
	}

	public void RefreshPlayableRewardNode(int playableId)
	{
		if (playableId == 0 || _owner.m_MapData == null)
		{
			return;
		}
		foreach (MapNodeBase value in _owner._mapNodeShow.Values)
		{
			if ((value.type == 22 || value.type == 23) && TDWorldmapTable.GetData(value.id, value.sceneId).expandId == playableId)
			{
				value.RefreshState(_owner.m_MapData);
			}
		}
	}

	public void RebuildDynamicNodesByType(int nodeType)
	{
		if (_owner.m_MapData == null)
		{
			return;
		}
		List<MapNodeBase> mapNodeListByMarkType = AzurWorld.MapMgr.GetMapNodeListByMarkType(_owner.m_MapData.sceneId, (mapSievingType)nodeType);
		Dictionary<int, MapNodeBase> dictionary = new Dictionary<int, MapNodeBase>();
		if (mapNodeListByMarkType != null)
		{
			for (int i = 0; i < mapNodeListByMarkType.Count; i++)
			{
				MapNodeBase mapNodeBase = mapNodeListByMarkType.get_Item(i);
				int key = MapNodeBase.CalculatingMapNodeId(mapNodeBase.id, mapNodeBase.type);
				if (dictionary.ContainsKey(key))
				{
					ClassManager.Free(mapNodeBase);
				}
				else
				{
					dictionary.Add(key, mapNodeBase);
				}
			}
		}
		bool nodeListChanged = false;
		for (int num = _owner._mapNodeList.Count - 1; num >= 0; num--)
		{
			MapNodeBase mapNodeBase2 = _owner._mapNodeList.get_Item(num);
			if (mapNodeBase2.type == nodeType)
			{
				int key2 = MapNodeBase.CalculatingMapNodeId(mapNodeBase2.id, mapNodeBase2.type);
				if (dictionary.TryGetValue(key2, out var value))
				{
					RebindShownMapNode(mapNodeBase2);
					mapNodeBase2.ApplyQueryData(value);
					ClassManager.Free(value);
					dictionary.Remove(key2);
				}
				else
				{
					RecycleShownMapNode(mapNodeBase2, ref nodeListChanged);
					_owner._mapNodeList.RemoveAt(num);
					DetachAsyncNode(mapNodeBase2);
					ClassManager.Free(mapNodeBase2);
				}
			}
		}
		foreach (MapNodeBase value2 in dictionary.Values)
		{
			_owner._mapNodeList.Add(value2);
		}
		RequestCullingSweep();
		if (nodeListChanged || dictionary.Count > 0)
		{
			_lastRotHeightNodeCount = -1;
		}
	}

	public void UpdateNodeListRot(Vector3 playerPos)
	{
		int num = _owner._mapNodeShow.Count + _owner._mapSpecialPetList.Count + _owner._mapManyKiboAppearList.Count + _owner._mapHomeTraceList.Count + _owner._mapCollectionTraceList.Count + _owner._taskLimitNode.Count + _owner._mapMarkNode.Count;
		if (num == 0 && _owner._mapTaskNpcList.Count == 0)
		{
			return;
		}
		float num2 = (_owner._mapLock ? 0f : (_owner.m_offsetRot + _owner.m_MapData.zRot));
		bool flag = (double)math.abs(_owner._nodeRotVector.z - num2) > 0.0001;
		bool flag2 = float.IsNaN(_lastRotHeightPlayerY) || math.abs(_lastRotHeightPlayerY - playerPos.y) > 0.01f;
		bool flag3 = _lastRotHeightNodeCount != num;
		if (!flag && !flag2 && !flag3)
		{
			return;
		}
		if (flag)
		{
			_owner._nodeRotVector.z = num2;
		}
		foreach (MapNodeBase value in _owner._mapNodeShow.Values)
		{
			RefreshNodeRotationAndHeight(value, playerPos, flag);
		}
		foreach (MapNodeBase mapSpecialPet in _owner._mapSpecialPetList)
		{
			RefreshNodeRotationAndHeight(mapSpecialPet, playerPos, flag);
		}
		foreach (MapNodeBase mapManyKiboAppear in _owner._mapManyKiboAppearList)
		{
			RefreshNodeRotationAndHeight(mapManyKiboAppear, playerPos, flag);
		}
		foreach (MapNodeBase mapHomeTrace in _owner._mapHomeTraceList)
		{
			RefreshNodeRotationAndHeight(mapHomeTrace, playerPos, flag);
		}
		foreach (MapNodeBase mapCollectionTrace in _owner._mapCollectionTraceList)
		{
			RefreshNodeRotationAndHeight(mapCollectionTrace, playerPos, flag);
		}
		foreach (KeyValuePair<MiniMapTaskTraceKey, ModuleMainMiniMap.MapMarkAndTaskData> item in _owner._taskLimitNode)
		{
			RefreshTaskNodeRotation(item.Value);
		}
		foreach (KeyValuePair<int, ModuleMainMiniMap.MapMarkAndTaskData> item2 in _owner._mapMarkNode)
		{
			RefreshTaskNodeRotation(item2.Value);
		}
		_lastRotHeightPlayerY = playerPos.y;
		_lastRotHeightNodeCount = num;
	}

	public void InvalidateNodeRotation()
	{
		_lastRotHeightNodeCount = -1;
	}

	private void RefreshNodeRotationAndHeight(MapNodeBase node, Vector3 playerPos, bool setRot)
	{
		if (!(node.trans == null))
		{
			if (setRot)
			{
				node.trans.SetLocalEulerAngles(_owner._nodeRotVector.x, _owner._nodeRotVector.y, _owner._nodeRotVector.z);
			}
			bool canShow = JudgeHeightOffset(node.configPos.y - playerPos.y, out var index);
			node.RefreshRelativeHeightPos(canShow, index);
		}
	}

	private void RefreshTaskNodeRotation(ModuleMainMiniMap.MapMarkAndTaskData node)
	{
		if (!(node.Trans == null))
		{
			node.Trans.SetLocalEulerAngles(_owner._nodeRotVector.x, _owner._nodeRotVector.y, _owner._nodeRotVector.z);
		}
	}

	private bool IsOculusMapNode(MapNodeBase node)
	{
		if (!(node is MapOculusNode))
		{
			return node.type == 90;
		}
		return true;
	}

	private float GetCullingDistance(MapNodeBase node)
	{
		if (IsOculusMapNode(node))
		{
			return _radarDisplayDistance;
		}
		return _scaleDistance * node.GetAoiScale();
	}

	public void CullingMapNode(Vector3 playerPos)
	{
		if (_owner.m_MapData == null)
		{
			return;
		}
		if (MiniMapNodeLoadSettings.ConsumeModeChanged())
		{
			CancelQueuedAsyncCells();
			RequestCullingSweep();
		}
		if (MiniMapNodeLoadSettings.IsAsync)
		{
			TickAsyncNodeLoad(playerPos);
		}
		CullingCollectionTraceNodes(playerPos);
		if (_owner._mapNodeList.Count + _owner._mapTaskNpcList.Count == 0)
		{
			_isCullingSweepActive = false;
			_lastCullingPlayerPos = playerPos;
			return;
		}
		bool nodeListChanged = false;
		CullingOculusMapNodes(playerPos, ref nodeListChanged);
		if (!ShouldRunCulling(playerPos))
		{
			if (nodeListChanged)
			{
				_lastRotHeightNodeCount = -1;
			}
			return;
		}
		if (_owner._currentCullingIndex >= _owner._mapNodeList.Count + _owner._mapTaskNpcList.Count)
		{
			_owner._currentCullingIndex = 0;
		}
		int num = 0;
		while (_owner._currentCullingIndex < _owner._mapNodeList.Count + _owner._mapTaskNpcList.Count && num < 20)
		{
			MapNodeBase mapNodeBase = ((_owner._currentCullingIndex >= _owner._mapNodeList.Count) ? _owner._mapTaskNpcList.get_Item(_owner._currentCullingIndex - _owner._mapNodeList.Count) : _owner._mapNodeList.get_Item(_owner._currentCullingIndex));
			if (_owner._traceNodeOverlayFeature != null && _owner._traceNodeOverlayFeature.IsRealNodeEdgeTraceTarget(mapNodeBase.id, mapNodeBase.type))
			{
				_owner._currentCullingIndex++;
				num++;
				continue;
			}
			_owner._currentCullingIndex++;
			num++;
			if (!IsOculusMapNode(mapNodeBase))
			{
				ApplyNodeCulling(mapNodeBase, playerPos, ref nodeListChanged);
			}
		}
		if (_owner._currentCullingIndex >= _owner._mapNodeList.Count + _owner._mapTaskNpcList.Count)
		{
			_owner._currentCullingIndex = 0;
			_isCullingSweepActive = false;
			_lastCullingPlayerPos = playerPos;
		}
		if (nodeListChanged)
		{
			_lastRotHeightNodeCount = -1;
		}
	}

	private void CullingOculusMapNodes(Vector3 playerPos, ref bool nodeListChanged)
	{
		foreach (MapNodeBase mapNode in _owner._mapNodeList)
		{
			if (IsOculusMapNode(mapNode) && (_owner._traceNodeOverlayFeature == null || !_owner._traceNodeOverlayFeature.IsRealNodeEdgeTraceTarget(mapNode.id, mapNode.type)))
			{
				ApplyNodeCulling(mapNode, playerPos, ref nodeListChanged);
			}
		}
	}

	private void CullingCollectionTraceNodes(Vector3 playerPos)
	{
		List<MapNodeBase> mapCollectionTraceList = _owner._mapCollectionTraceList;
		if (mapCollectionTraceList.Count == 0)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < mapCollectionTraceList.Count; i++)
		{
			MapNodeBase mapNodeBase = mapCollectionTraceList.get_Item(i);
			if (_owner._traceNodeOverlayFeature != null && _owner._traceNodeOverlayFeature.IsRealNodeEdgeTraceTarget(mapNodeBase.id, mapNodeBase.type))
			{
				continue;
			}
			float cullingDistance = GetCullingDistance(mapNodeBase);
			Vector3 nodePos = mapNodeBase.GetNodePos();
			if (!mapNodeBase.hideNode && math.abs(nodePos.x - playerPos.x) <= cullingDistance && math.abs(nodePos.z - playerPos.z) <= cullingDistance)
			{
				if ((!MiniMapNodeLoadSettings.IsAsync || PrepareAsyncCell(mapNodeBase, inShowRange: true)) && _owner._mapNodeShowSet.Add(mapNodeBase.MapNodeID))
				{
					_owner._mapNodeShow.set_Item(mapNodeBase.MapNodeID, mapNodeBase);
					GenerateMapNode(mapNodeBase);
					flag = true;
				}
				continue;
			}
			if (MiniMapNodeLoadSettings.IsAsync)
			{
				PrepareAsyncCell(mapNodeBase, inShowRange: false);
			}
			if (_owner._mapNodeShowSet.Remove(mapNodeBase.MapNodeID))
			{
				_owner._mapNodeShow.Remove(mapNodeBase.MapNodeID);
				RecycleMapNode(mapNodeBase);
				flag = true;
			}
		}
		if (flag)
		{
			_lastRotHeightNodeCount = -1;
		}
	}

	private void ApplyNodeCulling(MapNodeBase node, Vector3 playerPos, ref bool nodeListChanged)
	{
		float cullingDistance = GetCullingDistance(node);
		Vector3 nodePos = node.GetNodePos();
		if (math.abs(nodePos.x - playerPos.x) <= cullingDistance && math.abs(nodePos.z - playerPos.z) <= cullingDistance)
		{
			if (ShouldHideRadarNodeByTaskClear(node))
			{
				if (MiniMapNodeLoadSettings.IsAsync)
				{
					CancelAsyncCell(node);
				}
				RecycleShownMapNode(node, ref nodeListChanged);
			}
			else if (!MiniMapNodeLoadSettings.IsAsync || PrepareAsyncCell(node, inShowRange: true))
			{
				if (_owner._mapNodeShowSet.Add(node.MapNodeID))
				{
					_owner._mapNodeShow.set_Item(node.MapNodeID, node);
					GenerateMapNode(node);
					nodeListChanged = true;
				}
				else if (IsOculusMapNode(node))
				{
					RefreshVisibleOculusNode(node, ref nodeListChanged);
				}
			}
		}
		else
		{
			if (MiniMapNodeLoadSettings.IsAsync)
			{
				PrepareAsyncCell(node, inShowRange: false);
			}
			if (_owner._mapNodeShowSet.Remove(node.MapNodeID))
			{
				_owner._mapNodeShow.Remove(node.MapNodeID);
				RecycleMapNode(node);
				nodeListChanged = true;
			}
		}
	}

	private void TickAsyncNodeLoad(Vector3 playerPos)
	{
		int num = 0;
		int num2 = 0;
		while (num2 < _asyncStartQueue.Count && num < 2)
		{
			MapNode mapNode = _asyncStartQueue.get_Item(num2);
			_asyncStartQueue.RemoveAt(num2);
			if (!mapNode.IsMiniMapCellReady && !mapNode.IsMiniMapCellSpawning && mapNode.TryBeginMiniMapAsyncCell())
			{
				num++;
			}
		}
		for (int num3 = _asyncWaitShow.Count - 1; num3 >= 0; num3--)
		{
			MapNode mapNode2 = _asyncWaitShow.get_Item(num3);
			if (mapNode2.IsMiniMapCellReady)
			{
				_asyncWaitShow.RemoveAt(num3);
				bool nodeListChanged = false;
				ApplyNodeCulling(mapNode2, playerPos, ref nodeListChanged);
				if (nodeListChanged)
				{
					_lastRotHeightNodeCount = -1;
				}
			}
		}
	}

	private bool PrepareAsyncCell(MapNodeBase node, bool inShowRange)
	{
		if (!MiniMapNodeLoadSettings.IsAsync || node.go != null)
		{
			return true;
		}
		if (!(node is MapNode mapNode))
		{
			return true;
		}
		if (!inShowRange)
		{
			CancelAsyncCell(mapNode);
			return false;
		}
		if (mapNode.IsMiniMapCellReady)
		{
			RemoveWaitShow(mapNode);
			return true;
		}
		if (!mapNode.IsMiniMapCellSpawning)
		{
			EnqueueAsyncStart(mapNode);
		}
		AddWaitShow(mapNode);
		return false;
	}

	private void CancelAsyncCell(MapNodeBase node)
	{
		DetachAsyncNode(node);
		if (node is MapNode mapNode)
		{
			mapNode.CancelMiniMapAsyncCell();
		}
	}

	private void CancelQueuedAsyncCells()
	{
		for (int num = _asyncStartQueue.Count - 1; num >= 0; num--)
		{
			_asyncStartQueue.get_Item(num).CancelMiniMapAsyncCell();
		}
		_asyncStartQueue.Clear();
		for (int num2 = _asyncWaitShow.Count - 1; num2 >= 0; num2--)
		{
			_asyncWaitShow.get_Item(num2).CancelMiniMapAsyncCell();
		}
		_asyncWaitShow.Clear();
	}

	private void EnqueueAsyncStart(MapNode mapNode)
	{
		for (int i = 0; i < _asyncStartQueue.Count; i++)
		{
			if (_asyncStartQueue.get_Item(i) == mapNode)
			{
				return;
			}
		}
		_asyncStartQueue.Add(mapNode);
	}

	private void AddWaitShow(MapNode mapNode)
	{
		for (int i = 0; i < _asyncWaitShow.Count; i++)
		{
			if (_asyncWaitShow.get_Item(i) == mapNode)
			{
				return;
			}
		}
		_asyncWaitShow.Add(mapNode);
	}

	public void DetachAsyncNode(MapNodeBase node)
	{
		if ((_asyncStartQueue.Count == 0 && _asyncWaitShow.Count == 0) || !(node is MapNode mapNode))
		{
			return;
		}
		for (int num = _asyncStartQueue.Count - 1; num >= 0; num--)
		{
			if (_asyncStartQueue.get_Item(num) == mapNode)
			{
				_asyncStartQueue.RemoveAt(num);
			}
		}
		RemoveWaitShow(mapNode);
	}

	private void RemoveWaitShow(MapNode mapNode)
	{
		for (int num = _asyncWaitShow.Count - 1; num >= 0; num--)
		{
			if (_asyncWaitShow.get_Item(num) == mapNode)
			{
				_asyncWaitShow.RemoveAt(num);
			}
		}
	}

	public void RemoveOculusNode(int worldMapId)
	{
		bool nodeListChanged = false;
		for (int num = _owner._mapNodeList.Count - 1; num >= 0; num--)
		{
			MapNodeBase mapNodeBase = _owner._mapNodeList.get_Item(num);
			if (IsOculusMapNode(mapNodeBase) && mapNodeBase.worldMapId == worldMapId)
			{
				UnregisterShownMapNode(mapNodeBase, ref nodeListChanged);
				_owner._mapNodeList.RemoveAt(num);
				DetachAsyncNode(mapNodeBase);
				ClassManager.Free(mapNodeBase);
			}
		}
		if (nodeListChanged)
		{
			_lastRotHeightNodeCount = -1;
		}
	}

	private void RecycleShownMapNode(MapNodeBase node, ref bool nodeListChanged)
	{
		int num = MapNodeBase.CalculatingMapNodeId(node.id, node.type);
		if (_owner._mapNodeShow.TryGetValue(num, out var value))
		{
			_owner._mapNodeShowSet.Remove(num);
			_owner._mapNodeShow.Remove(num);
			RecycleMapNode(value);
			if (value != node)
			{
				DetachAsyncNode(value);
				ClassManager.Free(value);
			}
			nodeListChanged = true;
		}
	}

	private void RebindShownMapNode(MapNodeBase canonical)
	{
		int key = MapNodeBase.CalculatingMapNodeId(canonical.id, canonical.type);
		if (_owner._mapNodeShow.TryGetValue(key, out var value) && value != canonical)
		{
			RecycleMapNode(value);
			DetachAsyncNode(value);
			ClassManager.Free(value);
			_owner._mapNodeShow.set_Item(key, canonical);
		}
	}

	private void UnregisterShownMapNode(MapNodeBase node, ref bool nodeListChanged)
	{
		if (_owner._mapNodeShowSet.Remove(node.MapNodeID))
		{
			_owner._mapNodeShow.Remove(node.MapNodeID);
			if (node.trans != null)
			{
				_owner._transToDisplayOrder.Remove(node.trans);
			}
			_owner.miniMapNodeList.Remove(node);
			nodeListChanged = true;
		}
	}

	private void RefreshVisibleOculusNode(MapNodeBase node, ref bool nodeListChanged)
	{
		if (node.trans == null)
		{
			_owner._mapNodeShow.set_Item(node.MapNodeID, node);
			GenerateMapNode(node);
			nodeListChanged = true;
		}
		else if (!node.isShow || !node.trans.gameObject.activeSelf)
		{
			node.RefreshState(_owner.m_MapData);
			node.RefreshPosByMapData(_owner.m_MapData);
			nodeListChanged = true;
		}
	}

	private bool ShouldRunCulling(Vector3 playerPos)
	{
		if (_isCullingSweepActive)
		{
			return true;
		}
		if (float.IsNegativeInfinity(_lastCullingPlayerPos.x) || (playerPos - _lastCullingPlayerPos).sqrMagnitude >= 1f)
		{
			_owner._currentCullingIndex = 0;
			_isCullingSweepActive = true;
			return true;
		}
		return false;
	}

	public void RequestCullingSweep()
	{
		if (!_isCullingSweepActive)
		{
			_owner._currentCullingIndex = _owner._mapNodeList.Count;
		}
		_lastCullingPlayerPos = Vector3.negativeInfinity;
		_isCullingSweepActive = true;
	}

	public void RefreshTaskClearWorldNodes()
	{
		if (_owner.m_MapData == null)
		{
			return;
		}
		RequestCullingSweep();
		List<MapNodeBase> list = null;
		foreach (MapNodeBase value in _owner._mapNodeShow.Values)
		{
			if (ShouldHideRadarNodeByTaskClear(value))
			{
				if (list == null)
				{
					list = new List<MapNodeBase>();
				}
				list.Add(value);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (MapNodeBase item in list)
		{
			_owner._mapNodeShowSet.Remove(item.MapNodeID);
			_owner._mapNodeShow.Remove(item.MapNodeID);
			RecycleMapNode(item);
		}
		_lastRotHeightNodeCount = -1;
	}

	private void GenerateMapNode(MapNodeBase node)
	{
		if (!ShouldHideRadarNodeByTaskClear(node) && (!(node.go != null) || !(node.trans != null)))
		{
			if (AzurWorld.MapMgr.CheckIsNoMaskNode((mapSievingType)node.type))
			{
				node.Generate(_owner._rectNoMaskNode.transform, bIsMiniMap: true);
				_owner.miniMapNodeList.Add(node);
				node.LoadMaterial(needShow: true);
			}
			else
			{
				node.Generate(_owner._rectEntityNode.transform, bIsMiniMap: true);
				_owner.miniMapNodeList.Add(node);
				node.LoadMaterial(needShow: false);
			}
			node.RefreshLockState();
			node.RefreshState(_owner.m_MapData);
			node.SetSize(new Vector2(50f, 50f));
			float num = 1f / _owner.m_MapData.imgScale;
			node.trans?.SetScale(num, num, num);
			node.SetAniRootScale(1f);
			ApplyMiniMapNodeStyle(node);
			node.HideBtn();
			node.RefreshPosByMapData(_owner.m_MapData);
			if (node.trans != null)
			{
				RectTransform rectTransform = (AzurWorld.MapMgr.CheckIsNoMaskNode((mapSievingType)node.type) ? _owner._rectNoMaskNode : _owner._rectEntityNode);
				InsertMapNodeAtDisplayOrder(rectTransform.transform, node.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(node));
			}
		}
	}

	private bool ShouldHideRadarNodeByTaskClear(MapNodeBase node)
	{
		TDWorldmap data = TDWorldmapTable.GetData(node.id, node.sceneId);
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
		if (data2 == null)
		{
			return false;
		}
		return AzurWorld.TaskMgr.ShouldHideMapNodeByTaskClearWorld(node.configPos, (EWorldObjectType)data2.objectType, data.expandId);
	}

	private void ApplyMiniMapNodeStyle(MapNodeBase node)
	{
		if (node is MapBossNode mapBossNode)
		{
			mapBossNode.SetMaskScale(new Vector2(0.5f, 0.5f));
			mapBossNode.SetNameVisiable(isVisiable: false);
		}
		else if (node is MapEliteBossNode mapEliteBossNode)
		{
			mapEliteBossNode.SetMaskScale(new Vector2(0.5f, 0.5f));
			mapEliteBossNode.SetNameVisible(isVisible: false);
		}
		else if (node is MapRebornDoorNode mapRebornDoorNode)
		{
			mapRebornDoorNode.SetMaskScale(new Vector2(0.5f, 0.5f));
			mapRebornDoorNode.SetNameVisible(isVisible: false);
		}
		else if (node is MapMonsterBossNode mapMonsterBossNode)
		{
			mapMonsterBossNode.SetMaskScale(new Vector2(0.5f, 0.5f));
			mapMonsterBossNode.SetNameVisiable(isVisiable: false);
		}
		else if (node is MapKiboNode mapKiboNode)
		{
			mapKiboNode.SetMaskScale(Vector2.one);
		}
		else if (node.type == 23 || node.type == 22 || node.type == 25)
		{
			((MapNode)node).SetNodeIconSize(new Vector2(10f, 10f));
		}
		else if (node is MapEntrustTaskNode mapEntrustTaskNode)
		{
			mapEntrustTaskNode.SetIconBgActive(bgactive: false);
		}
		else if (node is MapManyKiboAppearNode mapManyKiboAppearNode)
		{
			mapManyKiboAppearNode.SetRootScale(1f);
		}
	}

	private void RecycleMapNode(MapNodeBase node)
	{
		if (node.trans != null)
		{
			_owner._transToDisplayOrder.Remove(node.trans);
		}
		node.OnReset();
		_owner.miniMapNodeList.Remove(node);
	}

	public void InsertMapNodeAtDisplayOrder(Transform parent, RectTransform trans, int displayOrder)
	{
		if (!(trans == null))
		{
			_owner._transToDisplayOrder.set_Item((Transform)trans, displayOrder);
			MapNodeDisplayOrderUtil.InsertAtDisplayOrder(parent, trans, displayOrder, (Transform t) => _owner._transToDisplayOrder.TryGetValue(t, out var value) ? value : 0);
		}
	}

	public void InitMapNode()
	{
		_owner._traceNodeOverlayFeature.Dispose();
		DestroyList();
		if (_owner.m_MapData == null)
		{
			return;
		}
		_owner._areaBlockDic.Clear();
		_owner._areaBlockDic.Add("areaMask", new List<MapNodeBase>());
		_owner._areaBlockDic.Add("areaBoundary", new List<MapNodeBase>());
		_owner._mapNodeList = AzurWorld.MapMgr.GetMapNodeList(AzurWorld.Instance.CurWorldId, _owner.FilterNode);
		SetAllImageMat();
		RefreshAreaMaskNodes();
		ModuleMainMiniMap owner = _owner;
		if (owner.m_airWallNode == null)
		{
			owner.m_airWallNode = new MapAirWallNode();
		}
		_owner.m_airWallNode.Generate((_owner._rectNoMaskNode != null) ? ((_owner._rectNoMaskNode.parent as RectTransform) ?? _owner._rectMap) : _owner._rectMap, _owner.m_MapData);
		foreach (KeyValuePair<string, List<MapNodeBase>> item in _owner._areaBlockDic)
		{
			foreach (MapNodeBase item2 in item.Value)
			{
				if (item2.type != 38)
				{
					item2.Generate(_owner._rectEntityNode.transform, bIsMiniMap: true);
					InsertMapNodeAtDisplayOrder(_owner._rectEntityNode.transform, item2.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(item2));
					item2.HideBtn();
				}
			}
		}
		_owner._taskFeature.InitTaskNpcNode();
		_owner._specialTraceFeature.InitSpecialPetMarkNode();
		_owner._specialTraceFeature.InitManyKiboAppearNodes();
		_owner._specialTraceFeature.InitMythicalPetNode();
		_owner._specialTraceFeature.InitTrackPetNode();
		_owner._specialTraceFeature.InitHomeTraceMarkNode();
		_owner._specialTraceFeature.InitCollectionTrace();
		_owner._journeyTraceFeature?.InitJourneyTraceMarkNode();
		_owner._taskFeature.RefreshTask();
		_owner._selfMarkFeature.InitSelfMarkNode();
		_owner._traceNodeOverlayFeature.Init();
		_lastCullingPlayerPos = Vector3.negativeInfinity;
		_isCullingSweepActive = true;
	}

	public void DestroyList(bool isRelease = false)
	{
		_owner._transToDisplayOrder.Clear();
		_owner.m_airWallNode?.OnDestroy();
		HashSet<MapNodeBase> released = new HashSet<MapNodeBase>();
		foreach (MapNodeBase value in _owner._mapNodeShow.Values)
		{
			ReleaseNode(value);
		}
		foreach (MapNodeBase mapNode in _owner._mapNodeList)
		{
			ReleaseNode(mapNode);
		}
		foreach (MapNodeBase miniMapNode in _owner.miniMapNodeList)
		{
			ReleaseNode(miniMapNode);
		}
		_owner._mapNodeList.Clear();
		_owner._mapNodeShow.Clear();
		_owner._mapNodeShowSet.Clear();
		_owner.miniMapNodeList.Clear();
		foreach (KeyValuePair<string, List<MapNodeBase>> item in _owner._areaBlockDic)
		{
			foreach (MapNodeBase item2 in item.Value)
			{
				if (isRelease)
				{
					item2.OnDestroy();
				}
				ClassManager.Free(item2);
			}
		}
		_owner._areaBlockDic.Clear();
		_asyncStartQueue.Clear();
		_asyncWaitShow.Clear();
		_lastRotHeightPlayerY = float.NaN;
		_lastRotHeightNodeCount = -1;
		_lastCullingPlayerPos = Vector3.negativeInfinity;
		_isCullingSweepActive = true;
		_owner._currentCullingIndex = 0;
		void ReleaseNode(MapNodeBase node)
		{
			if (node != null && !_owner._mapTrackPetList.Contains(node) && released.Add(node))
			{
				DetachAsyncNode(node);
				if (isRelease)
				{
					node.OnDestroy();
				}
				ClassManager.Free(node);
			}
		}
	}

	public void RefreshAreaMaskNodes()
	{
		if (_owner.m_MapData == null || _owner._rectMapMaskNode == null)
		{
			return;
		}
		_scaleDistance = 200f / _owner.m_MapData.scale;
		if (!_owner._areaBlockDic.TryGetValue("areaMask", out var value))
		{
			value = new List<MapNodeBase>();
			_owner._areaBlockDic.set_Item("areaMask", value);
		}
		if (value.Count == 0)
		{
			value.AddRange(AzurWorld.MapMgr.GetMapAreaMask(_owner.m_MapData.sceneId));
		}
		_owner._rectMapMaskNode.gameObject.ActiveTrans(value.Count > 0);
		foreach (MapNodeBase item in value)
		{
			item.Generate(_owner._rectMapMaskNode.transform, bIsMiniMap: true);
			item.HideBtn();
			item.RefreshLockState();
		}
	}

	public void RefreshNodeListPos()
	{
		foreach (MapNodeBase value in _owner._mapNodeShow.Values)
		{
			value.RefreshPosByMapData(_owner.m_MapData);
		}
		foreach (KeyValuePair<string, List<MapNodeBase>> item in _owner._areaBlockDic)
		{
			foreach (MapNodeBase item2 in item.Value)
			{
				item2.RefreshPosByMapData(_owner.m_MapData);
				item2.RefreshState(_owner.m_MapData);
			}
		}
		_owner._journeyTraceFeature?.RefreshJourneyTraceNodeListPos();
	}

	public void RefreshNodeState(bool isUnLock)
	{
		if (_owner._mapNodeShow.Count == 0)
		{
			return;
		}
		foreach (MapNodeBase value in _owner._mapNodeShow.Values)
		{
			value.RefreshState(_owner.m_MapData);
			if (isUnLock)
			{
				value.RefreshPosByMapData(_owner.m_MapData);
			}
		}
	}

	public void RefreshCollectionNodeLockState()
	{
		if (_owner._mapNodeShow.Count == 0)
		{
			return;
		}
		foreach (MapNodeBase value in _owner._mapNodeShow.Values)
		{
			if (value.type == 9)
			{
				value.RefreshLockState();
			}
		}
	}

	public void RefreshMapEffectNode(int effectId, bool visible)
	{
		if (_owner._mapNodeShow.Count == 0 || _owner.m_MapData == null)
		{
			return;
		}
		foreach (MapNodeBase value in _owner._mapNodeShow.Values)
		{
			if (value.type == 101 && value is MapFxEffectNode mapFxEffectNode && mapFxEffectNode.effectId == effectId)
			{
				mapFxEffectNode.hideNode = !visible;
				mapFxEffectNode.RefreshState(_owner.m_MapData);
			}
		}
	}

	public void SetAllImageMat()
	{
		foreach (MapNodeBase miniMapNode in _owner.miniMapNodeList)
		{
			bool needShow = AzurWorld.MapMgr.CheckIsNoMaskNode((mapSievingType)miniMapNode.type);
			miniMapNode.LoadMaterial(needShow);
		}
	}

	public MapNodeBase FindTraceMapNode(int id, int type)
	{
		MapNodeBase mapNodeBase = FindInIndependentFeatureLists(id, type);
		if (mapNodeBase != null)
		{
			return mapNodeBase;
		}
		int key = MapNodeBase.CalculatingMapNodeId(id, type);
		if (_owner._mapNodeShow.TryGetValue(key, out var value))
		{
			return value;
		}
		foreach (MapNodeBase mapNode in _owner._mapNodeList)
		{
			if (mapNode.id == id && mapNode.type == type)
			{
				return mapNode;
			}
		}
		foreach (MapNodeBase miniMapNode in _owner.miniMapNodeList)
		{
			if (miniMapNode.id == id && miniMapNode.type == type)
			{
				return miniMapNode;
			}
		}
		return TakeCanonicalTraceMapNode(id, type);
	}

	private MapNodeBase TakeCanonicalTraceMapNode(int id, int type)
	{
		int sceneId = ((_owner.m_MapData != null) ? _owner.m_MapData.sceneId : AzurWorld.Instance.CurWorldId);
		List<MapNodeBase> list = ((!WorldFilterMarkByTypeMarkTypes.ByTypeSet.Contains(type)) ? AzurWorld.MapMgr.GetMapNodeListByType(sceneId, (mapSievingType)type) : AzurWorld.MapMgr.GetMapNodeListByMarkType(sceneId, (mapSievingType)type));
		if (list == null || list.Count == 0)
		{
			return null;
		}
		MapNodeBase mapNodeBase = null;
		for (int i = 0; i < list.Count; i++)
		{
			MapNodeBase mapNodeBase2 = list.get_Item(i);
			if (mapNodeBase == null && mapNodeBase2.id == id && mapNodeBase2.type == type)
			{
				mapNodeBase = mapNodeBase2;
			}
			else
			{
				ClassManager.Free(mapNodeBase2);
			}
		}
		if (mapNodeBase != null)
		{
			_owner._mapNodeList.Add(mapNodeBase);
		}
		return mapNodeBase;
	}

	private MapNodeBase FindInIndependentFeatureLists(int id, int type)
	{
		MapNodeBase mapNodeBase = FindInNodeList(_owner._mapTaskNpcList, id, type);
		if (mapNodeBase != null)
		{
			return mapNodeBase;
		}
		mapNodeBase = FindInNodeList(_owner._mapSpecialPetList, id, type);
		if (mapNodeBase != null)
		{
			return mapNodeBase;
		}
		mapNodeBase = FindInNodeList(_owner._mapMythicalPetList, id, type);
		if (mapNodeBase != null)
		{
			return mapNodeBase;
		}
		mapNodeBase = FindInNodeList(_owner._mapTrackPetList, id, type);
		if (mapNodeBase != null)
		{
			return mapNodeBase;
		}
		mapNodeBase = FindInNodeList(_owner._mapHomeTraceList, id, type);
		if (mapNodeBase != null)
		{
			return mapNodeBase;
		}
		mapNodeBase = FindInNodeList(_owner._mapCollectionTraceList, id, type);
		if (mapNodeBase != null)
		{
			return mapNodeBase;
		}
		return FindInNodeList(_owner._mapManyKiboAppearList, id, type);
	}

	private MapNodeBase FindInNodeList(List<MapNodeBase> list, int id, int type)
	{
		if (list == null)
		{
			return null;
		}
		foreach (MapNodeBase item in list)
		{
			if (item.id == id && item.type == type)
			{
				return item;
			}
		}
		return null;
	}

	public bool EnsureTraceMapNodeGenerated(MapNodeBase node)
	{
		if (node == null || _owner.m_MapData == null)
		{
			return false;
		}
		int mapNodeID = node.MapNodeID;
		if (_owner._mapNodeShowSet.Contains(mapNodeID))
		{
			if (_owner._mapNodeShow.TryGetValue(mapNodeID, out var value))
			{
				if (value == node)
				{
					if (node.go != null && node.trans != null)
					{
						return true;
					}
					_owner._mapNodeShowSet.Remove(mapNodeID);
					_owner._mapNodeShow.Remove(mapNodeID);
				}
				else
				{
					RecycleTraceMapNode(value);
				}
			}
			else
			{
				_owner._mapNodeShowSet.Remove(mapNodeID);
			}
		}
		_owner._mapNodeShowSet.Add(mapNodeID);
		_owner._mapNodeShow.set_Item(mapNodeID, node);
		if (node.trans != null && node.go != null)
		{
			return true;
		}
		GenerateMapNode(node);
		return true;
	}

	public void UnregisterTraceMapNodeFromShow(MapNodeBase node)
	{
		if (node != null)
		{
			int mapNodeID = node.MapNodeID;
			_owner._mapNodeShowSet.Remove(mapNodeID);
			_owner._mapNodeShow.Remove(mapNodeID);
		}
	}

	public void RecycleTraceMapNode(MapNodeBase node)
	{
		if (node != null)
		{
			DetachAsyncNode(node);
			int mapNodeID = node.MapNodeID;
			if (_owner._mapNodeShowSet.Remove(mapNodeID))
			{
				_owner._mapNodeShow.Remove(mapNodeID);
				RecycleMapNode(node);
			}
		}
	}
}
