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

	public void UpdateInfo(TaiWuUnrealSeaViewData p1)
	{
		m_viewData = p1;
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

	public bool SelectBattleNode(TaiWuUnrealSeaNodeViewData p1)
	{
		if (p1 == null || !p1.IsBattle)
		{
			return false;
		}
		if (Owner != null && Owner.CurrentMapId == p1.MapId)
		{
			ApplyBattleNodeSelection(p1);
			return true;
		}
		m_selectedSeaInfoId = p1.UnrealSeaInfoId;
		return false;
	}

	public bool SelectDialogNode(TaiWuUnrealSeaNodeViewData p1)
	{
		if (p1 == null || !p1.IsDialog)
		{
			return false;
		}
		if (Owner != null && Owner.CurrentMapId == p1.MapId)
		{
			ApplyDialogNodeSelection(p1);
			return true;
		}
		m_selectedSeaInfoId = p1.UnrealSeaInfoId;
		return false;
	}

	public bool FocusNode(TaiWuUnrealSeaNodeViewData p1)
	{
		if (p1 == null || Owner == null)
		{
			return false;
		}
		if (p1.HasGrid && Owner.CurrentMapId == p1.MapId)
		{
			return Owner.FocusGrid(p1.GridX, p1.GridY);
		}
		if (!TryGetBattleItemController(p1, out var p2))
		{
			return false;
		}
		RectTransform rectTransform = p2.RectTransform;
		TaiWuMapViewportComponent mapComponent = Owner.GetMapComponent<TaiWuMapViewportComponent>();
		if (rectTransform != null && mapComponent != null)
		{
			return mapComponent.FocusWorldPosition(TaiWuUnrealSeaUIUtility.GetRectWorldCenter(rectTransform));
		}
		return false;
	}

	public bool TryGetNodeWorldPosition(TaiWuUnrealSeaNodeViewData p1, out Vector3 p2)
	{
		p2 = Vector3.zero;
		if (p1 == null || Owner == null)
		{
			return false;
		}
		TaiWuMapGridComponent mapComponent = Owner.GetMapComponent<TaiWuMapGridComponent>();
		if (p1.HasGrid && mapComponent != null)
		{
			return mapComponent.TryGetGridWorldPosition(p1.MapId, p1.GridX, p1.GridY, out p2);
		}
		if (!TryGetBattleItemController(p1, out var p3))
		{
			return false;
		}
		p2 = p3.GetInfoDummyWorldPosition();
		return true;
	}

	public bool TryGetBattleNodeContext(TaiWuUnrealSeaNodeViewData p1, out TaiWuBattleChapterItemUIController p2)
	{
		p2 = null;
		if (p1 == null || !p1.IsBattle)
		{
			return false;
		}
		if (!TryGetBattleItemController(p1, out p2))
		{
			return false;
		}
		return p2 != null;
	}

	public void PlaceRolesToNode(TaiWuUnrealSeaNodeViewData p1)
	{
		if (p1 != null && p1.IsBattle && p1.HasGrid && !(Owner == null) && Owner.CurrentMapId == p1.MapId)
		{
			StopRoleMove();
			GetRoleComponent()?.PlaceRolesToGrid(p1.GridX, p1.GridY, (p1.NodeConfig != null) ? p1.NodeConfig.ActorIds : null, GetMoveConfig(p1.MapId));
		}
	}

	public bool PlayRoleMove(TaiWuUnrealSeaNodeViewData p1, TaiWuUnrealSeaNodeViewData p2, Action p3)
	{
		if (p1 == null || p2 == null || !p1.HasGrid || !p2.HasGrid)
		{
			return false;
		}
		if (p1.MapId != p2.MapId || Owner == null || Owner.CurrentMapId != p2.MapId)
		{
			return false;
		}
		TaiWuMapRoleComponent roleComponent = GetRoleComponent();
		TaiWuMapRoleMoveComponent mapComponent = Owner.GetMapComponent<TaiWuMapRoleMoveComponent>();
		if (roleComponent == null || mapComponent == null)
		{
			return false;
		}
		roleComponent.UpdateRoleVisibleAndState((p2.NodeConfig != null) ? p2.NodeConfig.ActorIds : null);
		List<Vector2Int> list = new List<Vector2Int>();
		if (!p1.TryBuildMovePassGrids(p2.Grid, list))
		{
			return false;
		}
		return mapComponent.PlayMove(p1.Grid, p2.Grid, list, GetMoveConfig(p2.MapId), p3);
	}

	public bool DebugPlayRoleMove(int p1, Vector2Int p2, Vector2Int p3)
	{
		if (Owner == null || Owner.CurrentMapId != p1)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] DebugPlayRoleMove map is not current, mapId:" + p1);
			return false;
		}
		TaiWuMapRoleComponent mapComponent = Owner.GetMapComponent<TaiWuMapRoleComponent>();
		if (mapComponent == null || !mapComponent.HasVisibleRole)
		{
			return false;
		}
		List<Vector2Int> list = new List<Vector2Int>();
		if (TryGetDebugMoveStartNode(p1, p2, out var p4) && !p4.TryBuildMovePassGrids(p3, list))
		{
			return false;
		}
		return Owner.GetMapComponent<TaiWuMapRoleMoveComponent>()?.PlayMove(p2, p3, list, (Layer != null) ? Layer.GetMoveConfig(p1) : null, null) ?? false;
	}

	private TaiWuMoveConfig GetMoveConfig(int p1)
	{
		if (!(Layer != null))
		{
			return null;
		}
		return Layer.GetMoveConfig(p1);
	}

	private bool TryGetBattleItemController(TaiWuUnrealSeaNodeViewData p1, out TaiWuBattleChapterItemUIController p2)
	{
		p2 = null;
		if (p1 == null || Owner == null || p1.MapId != Owner.CurrentMapId)
		{
			return false;
		}
		if (!m_nodeControllerDict.TryGetValue(p1.UnrealSeaInfoId, out p2) || p2 == null || !p2.gameObject.activeSelf)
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
				taiWuBattleChapterItemUIController.gameObject.SetActiveSafely(p2: false);
			}
		}
		List<TaiWuDialogChapterItemUIController> list2 = m_dialogItemPool.GetList();
		for (int j = 0; j < list2.Count; j++)
		{
			TaiWuDialogChapterItemUIController taiWuDialogChapterItemUIController = list2.get_Item(j);
			if (!(taiWuDialogChapterItemUIController == null))
			{
				taiWuDialogChapterItemUIController.EventOnClick = (Action<TaiWuUnrealSeaNodeViewData, TaiWuDialogChapterItemUIController>)Delegate.Remove(taiWuDialogChapterItemUIController.EventOnClick, new Action<TaiWuUnrealSeaNodeViewData, TaiWuDialogChapterItemUIController>(OnDialogChapterItemClick));
				taiWuDialogChapterItemUIController.gameObject.SetActiveSafely(p2: false);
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
					bool p = taiWuUnrealSeaNodeViewData.UnrealSeaInfoId == m_selectedSeaInfoId;
					orCreateBattleItem.UpdateItem(taiWuUnrealSeaNodeViewData, p);
					if (orCreateBattleItem.gameObject.activeSelf)
					{
						m_nodeControllerDict.set_Item(taiWuUnrealSeaNodeViewData.UnrealSeaInfoId, orCreateBattleItem);
					}
				}
			}
		}
		m_battleItemPool.DeactiveFrom(num);
	}

	private TaiWuBattleChapterItemUIController GetOrCreateBattleItem(int p1)
	{
		if (Layer == null || Layer.ChapterItemTemplate == null || Layer.MapObjectRoot == null)
		{
			return null;
		}
		TaiWuBattleChapterItemUIController taiWuBattleChapterItemUIController = m_battleItemPool.Refresh(p1, out var _, Layer.MapObjectRoot.gameObject);
		if (taiWuBattleChapterItemUIController == null)
		{
			return null;
		}
		taiWuBattleChapterItemUIController.gameObject.name = "ChapterItem_" + Owner.CurrentMapId + "_" + p1;
		taiWuBattleChapterItemUIController.EventOnClick = (Action<TaiWuUnrealSeaNodeViewData, TaiWuBattleChapterItemUIController>)Delegate.Remove(taiWuBattleChapterItemUIController.EventOnClick, new Action<TaiWuUnrealSeaNodeViewData, TaiWuBattleChapterItemUIController>(OnBattleChapterItemClick));
		taiWuBattleChapterItemUIController.EventOnClick = (Action<TaiWuUnrealSeaNodeViewData, TaiWuBattleChapterItemUIController>)Delegate.Combine(taiWuBattleChapterItemUIController.EventOnClick, new Action<TaiWuUnrealSeaNodeViewData, TaiWuBattleChapterItemUIController>(OnBattleChapterItemClick));
		return taiWuBattleChapterItemUIController;
	}

	private void SetBattleItemPosition(TaiWuUnrealSeaNodeViewData p1, TaiWuBattleChapterItemUIController p2)
	{
		if (!(Layer == null) && p1 != null && !(p2 == null) && !(p2.RectTransform == null))
		{
			TaiWuMapGridComponent taiWuMapGridComponent = ((Owner != null) ? Owner.GetMapComponent<TaiWuMapGridComponent>() : null);
			if (taiWuMapGridComponent != null && p1.HasGrid && taiWuMapGridComponent.TryGetGridLocalPosition(p1.MapId, p1.GridX, p1.GridY, Layer.MapObjectRoot, out var p3))
			{
				p2.RectTransform.localPosition = p3;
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
						bool p = taiWuUnrealSeaNodeViewData.UnrealSeaInfoId == m_selectedSeaInfoId;
						orCreateDialogItem.UpdateItem(taiWuUnrealSeaNodeViewData, p);
					}
				}
			}
		}
		m_dialogItemPool.DeactiveFrom(num);
	}

	private TaiWuDialogChapterItemUIController GetOrCreateDialogItem(int p1)
	{
		if (Layer == null || Layer.DialogItemTemplate == null || Layer.MapObjectRoot == null)
		{
			return null;
		}
		TaiWuDialogChapterItemUIController taiWuDialogChapterItemUIController = m_dialogItemPool.Refresh(p1, out var _, Layer.MapObjectRoot.gameObject);
		if (taiWuDialogChapterItemUIController == null)
		{
			return null;
		}
		taiWuDialogChapterItemUIController.gameObject.name = "DialogItem_" + Owner.CurrentMapId + "_" + p1;
		taiWuDialogChapterItemUIController.EventOnClick = (Action<TaiWuUnrealSeaNodeViewData, TaiWuDialogChapterItemUIController>)Delegate.Remove(taiWuDialogChapterItemUIController.EventOnClick, new Action<TaiWuUnrealSeaNodeViewData, TaiWuDialogChapterItemUIController>(OnDialogChapterItemClick));
		taiWuDialogChapterItemUIController.EventOnClick = (Action<TaiWuUnrealSeaNodeViewData, TaiWuDialogChapterItemUIController>)Delegate.Combine(taiWuDialogChapterItemUIController.EventOnClick, new Action<TaiWuUnrealSeaNodeViewData, TaiWuDialogChapterItemUIController>(OnDialogChapterItemClick));
		return taiWuDialogChapterItemUIController;
	}

	private void SetDialogItemPosition(TaiWuUnrealSeaNodeViewData p1, TaiWuDialogChapterItemUIController p2)
	{
		if (!(Layer == null) && p1 != null && !(p2 == null) && !(p2.RectTransform == null))
		{
			TaiWuMapGridComponent taiWuMapGridComponent = ((Owner != null) ? Owner.GetMapComponent<TaiWuMapGridComponent>() : null);
			if (taiWuMapGridComponent != null && p1.HasGrid && taiWuMapGridComponent.TryGetGridLocalPosition(p1.MapId, p1.GridX, p1.GridY, Layer.MapObjectRoot, out var p3))
			{
				p2.RectTransform.localPosition = p3;
			}
		}
	}

	private void ApplyBattleNodeSelection(TaiWuUnrealSeaNodeViewData p1)
	{
		m_selectedSeaInfoId = p1?.UnrealSeaInfoId ?? 0;
		RefreshBattleNodeSelection();
		RefreshDialogNodeSelection();
	}

	private void ApplyDialogNodeSelection(TaiWuUnrealSeaNodeViewData p1)
	{
		m_selectedSeaInfoId = p1?.UnrealSeaInfoId ?? 0;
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

	private void OnBattleChapterItemClick(TaiWuUnrealSeaNodeViewData p1, TaiWuBattleChapterItemUIController p2)
	{
		if (p1 != null && p1.IsBattle && !(Layer == null) && p1.MapId == Layer.CurrentMapId)
		{
			Layer.RaiseBattleNodeClick(p1);
		}
	}

	private void OnDialogChapterItemClick(TaiWuUnrealSeaNodeViewData p1, TaiWuDialogChapterItemUIController p2)
	{
		if (p1 != null && p1.IsDialog && !(Layer == null) && p1.MapId == Layer.CurrentMapId)
		{
			Layer.RaiseDialogNodeClick(p1);
		}
	}

	private bool TryGetDebugMoveStartNode(int p1, Vector2Int p2, out TaiWuUnrealSeaNodeViewData p3)
	{
		p3 = null;
		if (m_viewData == null || m_viewData.Nodes == null)
		{
			return false;
		}
		for (int i = 0; i < m_viewData.Nodes.Count; i++)
		{
			TaiWuUnrealSeaNodeViewData taiWuUnrealSeaNodeViewData = m_viewData.Nodes.get_Item(i);
			if (taiWuUnrealSeaNodeViewData != null && taiWuUnrealSeaNodeViewData.MapId == p1 && taiWuUnrealSeaNodeViewData.HasGrid && !(taiWuUnrealSeaNodeViewData.Grid != p2))
			{
				p3 = taiWuUnrealSeaNodeViewData;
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
				Layer.ChapterItemTemplate.SetActiveSafely(p2: false);
				m_hasSetupBattleItemPool = true;
			}
			if (!m_hasSetupDialogItemPool && Layer.DialogItemTemplate != null)
			{
				m_dialogItemPool.Setup(Layer.DialogItemTemplate, gameObject);
				Layer.DialogItemTemplate.SetActiveSafely(p2: false);
				m_hasSetupDialogItemPool = true;
			}
		}
	}
}
