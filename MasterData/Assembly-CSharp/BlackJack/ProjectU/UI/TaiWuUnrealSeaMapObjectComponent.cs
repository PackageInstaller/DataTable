using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuUnrealSeaMapObjectComponent : TaiWuMapObjectLayerBase
{
	private TaiWuUnrealSeaViewData m_viewData;

	private bool m_hasSetupBattleItemPool;

	private bool m_hasSetupDialogItemPool;

	private int m_selectedSeaInfoId;

	private readonly Dictionary<int, TaiWuBattleChapterItemUIController> m_nodeControllerDict = new Dictionary<int, TaiWuBattleChapterItemUIController>();

	private readonly GameObjectPool<TaiWuBattleChapterItemUIController> m_battleItemPool = new GameObjectPool<TaiWuBattleChapterItemUIController>();

	private readonly GameObjectPool<TaiWuDialogChapterItemUIController> m_dialogItemPool = new GameObjectPool<TaiWuDialogChapterItemUIController>();

	private TaiWuUnrealSeaMapLayer Layer => Owner as TaiWuUnrealSeaMapLayer;

	public void UpdateInfo(TaiWuUnrealSeaViewData _1)
	{
		m_viewData = _1;
	}

	public override void Refresh()
	{
		if (Layer == null || Layer.MapObjectRoot == null || Owner == null || Owner.CurrentMapId <= 0)
		{
			HideAllNodes();
			return;
		}
		EnsureNodePools();
		RefreshNodes();
	}

	public override void Clear()
	{
		ClearMapObjects();
		m_selectedSeaInfoId = 0;
		m_viewData = null;
		StopRoleMove();
		GetRoleComponent()?.HideAllRoles();
	}

	private void RefreshNodes()
	{
		m_nodeControllerDict.Clear();
		if (m_viewData == null || m_viewData.Nodes == null)
		{
			HideAllNodes();
			return;
		}
		RefreshBattleNodes();
		RefreshDialogNodes();
	}

	public bool SelectBattleNode(TaiWuUnrealSeaNodeViewData _1)
	{
		if (_1 == null || !_1.IsBattle)
		{
			return false;
		}
		if (Owner != null && Owner.CurrentMapId == _1.MapId)
		{
			ApplyBattleNodeSelection(_1);
			return true;
		}
		m_selectedSeaInfoId = _1.UnrealSeaInfoId;
		return false;
	}

	public bool SelectDialogNode(TaiWuUnrealSeaNodeViewData _1)
	{
		if (_1 == null || !_1.IsDialog)
		{
			return false;
		}
		if (Owner != null && Owner.CurrentMapId == _1.MapId)
		{
			ApplyDialogNodeSelection(_1);
			return true;
		}
		m_selectedSeaInfoId = _1.UnrealSeaInfoId;
		return false;
	}

	public bool FocusNode(TaiWuUnrealSeaNodeViewData _1)
	{
		if (_1 == null || Owner == null)
		{
			return false;
		}
		if (_1.HasGrid && Owner.CurrentMapId == _1.MapId)
		{
			return Owner.FocusGrid(_1.GridX, _1.GridY);
		}
		if (!TryGetBattleItemController(_1, out var _2))
		{
			return false;
		}
		RectTransform rectTransform = _2.RectTransform;
		TaiWuMapViewportComponent mapComponent = Owner.GetMapComponent<TaiWuMapViewportComponent>();
		if (rectTransform != null && mapComponent != null)
		{
			return mapComponent.FocusWorldPosition(TaiWuUnrealSeaUIUtility.GetRectWorldCenter(rectTransform));
		}
		return false;
	}

	public bool TryGetNodeWorldPosition(TaiWuUnrealSeaNodeViewData _1, out Vector3 _1)
	{
		_1 = Vector3.zero;
		if (_1 == null || Owner == null)
		{
			return false;
		}
		TaiWuMapGridComponent mapComponent = Owner.GetMapComponent<TaiWuMapGridComponent>();
		if (_1.HasGrid && mapComponent != null)
		{
			return mapComponent.TryGetGridWorldPosition(_1.MapId, _1.GridX, _1.GridY, out _1);
		}
		if (!TryGetBattleItemController(_1, out var _2))
		{
			return false;
		}
		_1 = _2.GetInfoDummyWorldPosition();
		return true;
	}

	public bool TryGetBattleNodeContext(TaiWuUnrealSeaNodeViewData _1, out TaiWuBattleChapterItemUIController _1)
	{
		_1 = null;
		if (_1 == null || !_1.IsBattle)
		{
			return false;
		}
		if (!TryGetBattleItemController(_1, out _1))
		{
			return false;
		}
		return _1 != null;
	}

	public void PlaceRolesToNode(TaiWuUnrealSeaNodeViewData _1)
	{
		if (_1 != null && _1.IsBattle && _1.HasGrid && !(Owner == null) && Owner.CurrentMapId == _1.MapId)
		{
			StopRoleMove();
			GetRoleComponent()?.PlaceRolesToGrid(_1.GridX, _1.GridY, (_1.NodeConfig != null) ? _1.NodeConfig.ActorIds : null, GetMoveConfig(_1.MapId));
		}
	}

	public bool PlayRoleMove(TaiWuUnrealSeaNodeViewData _1, TaiWuUnrealSeaNodeViewData _1, Action _1)
	{
		if (_1 == null || _1 == null || !_1.HasGrid || !_1.HasGrid)
		{
			return false;
		}
		if (_1.MapId != _1.MapId || Owner == null || Owner.CurrentMapId != _1.MapId)
		{
			return false;
		}
		TaiWuMapRoleComponent roleComponent = GetRoleComponent();
		TaiWuMapRoleMoveComponent mapComponent = Owner.GetMapComponent<TaiWuMapRoleMoveComponent>();
		if (roleComponent == null || mapComponent == null)
		{
			return false;
		}
		roleComponent.UpdateRoleVisibleAndState((_1.NodeConfig != null) ? _1.NodeConfig.ActorIds : null);
		List<Vector2Int> list = new List<Vector2Int>();
		if (!_1.TryBuildMovePassGrids(_1.Grid, list))
		{
			return false;
		}
		return mapComponent.PlayMove(_1.Grid, _1.Grid, list, GetMoveConfig(_1.MapId), _1);
	}

	public bool DebugPlayRoleMove(int _1, Vector2Int _1, Vector2Int _1)
	{
		if (Owner == null || Owner.CurrentMapId != _1)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] DebugPlayRoleMove map is not current, mapId:" + _1);
			return false;
		}
		TaiWuMapRoleComponent mapComponent = Owner.GetMapComponent<TaiWuMapRoleComponent>();
		if (mapComponent == null || !mapComponent.HasVisibleRole)
		{
			return false;
		}
		List<Vector2Int> list = new List<Vector2Int>();
		if (TryGetDebugMoveStartNode(_1, _1, out var _2) && !_2.TryBuildMovePassGrids(_1, list))
		{
			return false;
		}
		return Owner.GetMapComponent<TaiWuMapRoleMoveComponent>()?.PlayMove(_1, _1, list, (Layer != null) ? Layer.GetMoveConfig(_1) : null, null) ?? false;
	}

	private TaiWuMoveConfig GetMoveConfig(int _1)
	{
		if (!(Layer != null))
		{
			return null;
		}
		return Layer.GetMoveConfig(_1);
	}

	private bool TryGetBattleItemController(TaiWuUnrealSeaNodeViewData _1, out TaiWuBattleChapterItemUIController _1)
	{
		_1 = null;
		if (_1 == null || Owner == null || _1.MapId != Owner.CurrentMapId)
		{
			return false;
		}
		if (!m_nodeControllerDict.TryGetValue(_1.UnrealSeaInfoId, out _1) || _1 == null || !_1.gameObject.activeSelf)
		{
			return false;
		}
		return true;
	}

	private TaiWuMapRoleComponent GetRoleComponent()
	{
		if (!(Owner != null))
		{
			return null;
		}
		return Owner.GetMapComponent<TaiWuMapRoleComponent>();
	}

	private void StopRoleMove()
	{
		((Owner != null) ? Owner.GetMapComponent<TaiWuMapRoleMoveComponent>() : null)?.StopMove();
	}

	internal void HideAllNodes()
	{
		m_battleItemPool.DeactiveFrom(0);
		m_dialogItemPool.DeactiveFrom(0);
		m_nodeControllerDict.Clear();
	}

	private void ClearMapObjects()
	{
		List<TaiWuBattleChapterItemUIController> list = m_battleItemPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			TaiWuBattleChapterItemUIController taiWuBattleChapterItemUIController = list.get_Item(i);
			if (!(taiWuBattleChapterItemUIController == null))
			{
				taiWuBattleChapterItemUIController.EventOnClick = (Action<TaiWuUnrealSeaNodeViewData, TaiWuBattleChapterItemUIController>)Delegate.Remove(taiWuBattleChapterItemUIController.EventOnClick, new Action<TaiWuUnrealSeaNodeViewData, TaiWuBattleChapterItemUIController>(OnBattleChapterItemClick));
				taiWuBattleChapterItemUIController.gameObject.SetActiveSafely(_1: false);
			}
		}
		List<TaiWuDialogChapterItemUIController> list2 = m_dialogItemPool.GetList();
		for (int j = 0; j < list2.Count; j++)
		{
			TaiWuDialogChapterItemUIController taiWuDialogChapterItemUIController = list2.get_Item(j);
			if (!(taiWuDialogChapterItemUIController == null))
			{
				taiWuDialogChapterItemUIController.EventOnClick = (Action<TaiWuUnrealSeaNodeViewData, TaiWuDialogChapterItemUIController>)Delegate.Remove(taiWuDialogChapterItemUIController.EventOnClick, new Action<TaiWuUnrealSeaNodeViewData, TaiWuDialogChapterItemUIController>(OnDialogChapterItemClick));
				taiWuDialogChapterItemUIController.gameObject.SetActiveSafely(_1: false);
			}
		}
		m_nodeControllerDict.Clear();
	}

	private void RefreshBattleNodes()
	{
		int num = 0;
		if (Layer != null && Layer.ChapterItemTemplate != null && Layer.MapObjectRoot != null)
		{
			for (int i = 0; i < m_viewData.Nodes.Count; i++)
			{
				TaiWuUnrealSeaNodeViewData taiWuUnrealSeaNodeViewData = m_viewData.Nodes.get_Item(i);
				if (taiWuUnrealSeaNodeViewData == null || !taiWuUnrealSeaNodeViewData.IsBattle || taiWuUnrealSeaNodeViewData.MapId != Owner.CurrentMapId || !taiWuUnrealSeaNodeViewData.HasGrid)
				{
					continue;
				}
				TaiWuBattleChapterItemUIController orCreateBattleItem = GetOrCreateBattleItem(num);
				num++;
				if (!(orCreateBattleItem == null))
				{
					SetBattleItemPosition(taiWuUnrealSeaNodeViewData, orCreateBattleItem);
					bool flag = taiWuUnrealSeaNodeViewData.UnrealSeaInfoId == m_selectedSeaInfoId;
					orCreateBattleItem.UpdateItem(taiWuUnrealSeaNodeViewData, flag);
					if (orCreateBattleItem.gameObject.activeSelf)
					{
						m_nodeControllerDict.set_Item(taiWuUnrealSeaNodeViewData.UnrealSeaInfoId, orCreateBattleItem);
					}
				}
			}
		}
		m_battleItemPool.DeactiveFrom(num);
	}

	private TaiWuBattleChapterItemUIController GetOrCreateBattleItem(int _1)
	{
		if (Layer == null || Layer.ChapterItemTemplate == null || Layer.MapObjectRoot == null)
		{
			return null;
		}
		TaiWuBattleChapterItemUIController taiWuBattleChapterItemUIController = m_battleItemPool.Refresh(_1, out var _, Layer.MapObjectRoot.gameObject);
		if (taiWuBattleChapterItemUIController == null)
		{
			return null;
		}
		taiWuBattleChapterItemUIController.gameObject.name = "ChapterItem_" + Owner.CurrentMapId + "_" + _1;
		taiWuBattleChapterItemUIController.EventOnClick = (Action<TaiWuUnrealSeaNodeViewData, TaiWuBattleChapterItemUIController>)Delegate.Remove(taiWuBattleChapterItemUIController.EventOnClick, new Action<TaiWuUnrealSeaNodeViewData, TaiWuBattleChapterItemUIController>(OnBattleChapterItemClick));
		taiWuBattleChapterItemUIController.EventOnClick = (Action<TaiWuUnrealSeaNodeViewData, TaiWuBattleChapterItemUIController>)Delegate.Combine(taiWuBattleChapterItemUIController.EventOnClick, new Action<TaiWuUnrealSeaNodeViewData, TaiWuBattleChapterItemUIController>(OnBattleChapterItemClick));
		return taiWuBattleChapterItemUIController;
	}

	private void SetBattleItemPosition(TaiWuUnrealSeaNodeViewData _1, TaiWuBattleChapterItemUIController _1)
	{
		if (!(Layer == null) && _1 != null && !(_1 == null) && !(_1.RectTransform == null))
		{
			TaiWuMapGridComponent taiWuMapGridComponent = ((Owner != null) ? Owner.GetMapComponent<TaiWuMapGridComponent>() : null);
			if (taiWuMapGridComponent != null && _1.HasGrid && taiWuMapGridComponent.TryGetGridLocalPosition(_1.MapId, _1.GridX, _1.GridY, Layer.MapObjectRoot, out var _2))
			{
				_1.RectTransform.localPosition = _2;
			}
		}
	}

	private void RefreshDialogNodes()
	{
		int num = 0;
		if (Layer != null && Layer.DialogItemTemplate != null && Layer.MapObjectRoot != null)
		{
			for (int i = 0; i < m_viewData.Nodes.Count; i++)
			{
				TaiWuUnrealSeaNodeViewData taiWuUnrealSeaNodeViewData = m_viewData.Nodes.get_Item(i);
				if (taiWuUnrealSeaNodeViewData != null && taiWuUnrealSeaNodeViewData.IsDialog && taiWuUnrealSeaNodeViewData.MapId == Owner.CurrentMapId && taiWuUnrealSeaNodeViewData.HasGrid)
				{
					TaiWuDialogChapterItemUIController orCreateDialogItem = GetOrCreateDialogItem(num);
					num++;
					if (!(orCreateDialogItem == null))
					{
						SetDialogItemPosition(taiWuUnrealSeaNodeViewData, orCreateDialogItem);
						bool flag = taiWuUnrealSeaNodeViewData.UnrealSeaInfoId == m_selectedSeaInfoId;
						orCreateDialogItem.UpdateItem(taiWuUnrealSeaNodeViewData, flag);
					}
				}
			}
		}
		m_dialogItemPool.DeactiveFrom(num);
	}

	private TaiWuDialogChapterItemUIController GetOrCreateDialogItem(int _1)
	{
		if (Layer == null || Layer.DialogItemTemplate == null || Layer.MapObjectRoot == null)
		{
			return null;
		}
		TaiWuDialogChapterItemUIController taiWuDialogChapterItemUIController = m_dialogItemPool.Refresh(_1, out var _, Layer.MapObjectRoot.gameObject);
		if (taiWuDialogChapterItemUIController == null)
		{
			return null;
		}
		taiWuDialogChapterItemUIController.gameObject.name = "DialogItem_" + Owner.CurrentMapId + "_" + _1;
		taiWuDialogChapterItemUIController.EventOnClick = (Action<TaiWuUnrealSeaNodeViewData, TaiWuDialogChapterItemUIController>)Delegate.Remove(taiWuDialogChapterItemUIController.EventOnClick, new Action<TaiWuUnrealSeaNodeViewData, TaiWuDialogChapterItemUIController>(OnDialogChapterItemClick));
		taiWuDialogChapterItemUIController.EventOnClick = (Action<TaiWuUnrealSeaNodeViewData, TaiWuDialogChapterItemUIController>)Delegate.Combine(taiWuDialogChapterItemUIController.EventOnClick, new Action<TaiWuUnrealSeaNodeViewData, TaiWuDialogChapterItemUIController>(OnDialogChapterItemClick));
		return taiWuDialogChapterItemUIController;
	}

	private void SetDialogItemPosition(TaiWuUnrealSeaNodeViewData _1, TaiWuDialogChapterItemUIController _1)
	{
		if (!(Layer == null) && _1 != null && !(_1 == null) && !(_1.RectTransform == null))
		{
			TaiWuMapGridComponent taiWuMapGridComponent = ((Owner != null) ? Owner.GetMapComponent<TaiWuMapGridComponent>() : null);
			if (taiWuMapGridComponent != null && _1.HasGrid && taiWuMapGridComponent.TryGetGridLocalPosition(_1.MapId, _1.GridX, _1.GridY, Layer.MapObjectRoot, out var _2))
			{
				_1.RectTransform.localPosition = _2;
			}
		}
	}

	private void ApplyBattleNodeSelection(TaiWuUnrealSeaNodeViewData _1)
	{
		m_selectedSeaInfoId = _1?.UnrealSeaInfoId ?? 0;
		RefreshBattleNodeSelection();
		RefreshDialogNodeSelection();
	}

	private void ApplyDialogNodeSelection(TaiWuUnrealSeaNodeViewData _1)
	{
		m_selectedSeaInfoId = _1?.UnrealSeaInfoId ?? 0;
		RefreshBattleNodeSelection();
		RefreshDialogNodeSelection();
	}

	private void RefreshBattleNodeSelection()
	{
		List<TaiWuBattleChapterItemUIController> list = m_battleItemPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			TaiWuBattleChapterItemUIController taiWuBattleChapterItemUIController = list.get_Item(i);
			if (!(taiWuBattleChapterItemUIController == null) && taiWuBattleChapterItemUIController.NodeData != null)
			{
				taiWuBattleChapterItemUIController.UpdateSelectedState(taiWuBattleChapterItemUIController.NodeData.UnrealSeaInfoId == m_selectedSeaInfoId);
			}
		}
	}

	private void RefreshDialogNodeSelection()
	{
		List<TaiWuDialogChapterItemUIController> list = m_dialogItemPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			TaiWuDialogChapterItemUIController taiWuDialogChapterItemUIController = list.get_Item(i);
			if (!(taiWuDialogChapterItemUIController == null) && taiWuDialogChapterItemUIController.NodeData != null)
			{
				taiWuDialogChapterItemUIController.UpdateSelectedState(taiWuDialogChapterItemUIController.NodeData.UnrealSeaInfoId == m_selectedSeaInfoId);
			}
		}
	}

	private void OnBattleChapterItemClick(TaiWuUnrealSeaNodeViewData _1, TaiWuBattleChapterItemUIController _1)
	{
		if (_1 != null && _1.IsBattle && !(Layer == null) && _1.MapId == Layer.CurrentMapId)
		{
			Layer.RaiseBattleNodeClick(_1);
		}
	}

	private void OnDialogChapterItemClick(TaiWuUnrealSeaNodeViewData _1, TaiWuDialogChapterItemUIController _1)
	{
		if (_1 != null && _1.IsDialog && !(Layer == null) && _1.MapId == Layer.CurrentMapId)
		{
			Layer.RaiseDialogNodeClick(_1);
		}
	}

	private bool TryGetDebugMoveStartNode(int _1, Vector2Int _1, out TaiWuUnrealSeaNodeViewData _1)
	{
		_1 = null;
		if (m_viewData == null || m_viewData.Nodes == null)
		{
			return false;
		}
		for (int i = 0; i < m_viewData.Nodes.Count; i++)
		{
			TaiWuUnrealSeaNodeViewData taiWuUnrealSeaNodeViewData = m_viewData.Nodes.get_Item(i);
			if (taiWuUnrealSeaNodeViewData != null && taiWuUnrealSeaNodeViewData.MapId == _1 && taiWuUnrealSeaNodeViewData.HasGrid && !(taiWuUnrealSeaNodeViewData.Grid != _1))
			{
				_1 = taiWuUnrealSeaNodeViewData;
				return true;
			}
		}
		return false;
	}

	private void EnsureNodePools()
	{
		if (!(Layer == null) && !(Layer.MapObjectRoot == null))
		{
			GameObject gameObject = Layer.MapObjectRoot.gameObject;
			if (!m_hasSetupBattleItemPool && Layer.ChapterItemTemplate != null)
			{
				m_battleItemPool.Setup(Layer.ChapterItemTemplate, gameObject);
				Layer.ChapterItemTemplate.SetActiveSafely(_1: false);
				m_hasSetupBattleItemPool = true;
			}
			if (!m_hasSetupDialogItemPool && Layer.DialogItemTemplate != null)
			{
				m_dialogItemPool.Setup(Layer.DialogItemTemplate, gameObject);
				Layer.DialogItemTemplate.SetActiveSafely(_1: false);
				m_hasSetupDialogItemPool = true;
			}
		}
	}
}
