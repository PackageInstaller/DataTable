using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TaiWuMapRoleMoveComponent : TaiWuMapComponentBase
{
	private RectTransform m_roleRoot;

	private TaiWuRoleGridMover m_mover;

	private TaiWuMoveConfig m_currentMoveConfig;

	private TaiWuRoleGridMover.TryGetGridPositionDelegate m_tryGetGridPosition;

	private Vector2Int m_moveStartGrid;

	private Vector2Int m_moveEndGrid;

	private bool m_hasMoveStopGrid;

	private Vector2 m_pendingRoleMoveFollowDelta;

	private Action m_onComplete;

	public override void Init(TaiWuMapLayerBase _1)
	{
		base.Init(_1);
		m_roleRoot = ((_1 != null) ? _1.RolesRoot : null);
		m_mover = ((m_roleRoot != null) ? m_roleRoot.gameObject.GetOrAddComponent<TaiWuRoleGridMover>() : null);
	}

	public bool PlayMove(Vector2Int _1, Vector2Int _1, IList<Vector2Int> _1, TaiWuMoveConfig _1, Action _1)
	{
		if (Owner == null || Owner.RolesRoot == null)
		{
			return false;
		}
		TaiWuMapRoleComponent mapComponent = Owner.GetMapComponent<TaiWuMapRoleComponent>();
		TaiWuMapGridComponent grid = Owner.GetMapComponent<TaiWuMapGridComponent>();
		if (mapComponent == null || grid == null || !mapComponent.HasVisibleRole)
		{
			return false;
		}
		List<Vector2Int> list = new List<Vector2Int>();
		TaiWuRoleGridMover.BuildManhattanPathThroughPoints(_1, _1, _1, list);
		if (list.Count <= 1)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (!grid.TryGetGridLocalPosition(list.get_Item(i).x, list.get_Item(i).y, Owner.RolesRoot, out var _))
			{
				return false;
			}
		}
		StopMove();
		if (m_mover == null)
		{
			return false;
		}
		m_currentMoveConfig = _1;
		m_tryGetGridPosition = delegate(Vector2Int vector2Int, out Vector3 reference)
		{
			if (Owner == null || Owner.RolesRoot == null)
			{
				reference = Vector3.zero;
				return false;
			}
			return grid.TryGetGridLocalPosition(vector2Int.x, vector2Int.y, Owner.RolesRoot, out reference);
		};
		m_moveStartGrid = list.get_Item(0);
		m_moveEndGrid = list.get_Item(list.Count - 1);
		m_hasMoveStopGrid = true;
		m_onComplete = _1;
		m_pendingRoleMoveFollowDelta = Vector2.zero;
		Owner.GetMapComponent<TaiWuMapRoleMoveLineComponent>()?.ShowPath(list, TryGetMoveGridPosition);
		m_mover.PlayMove(list, TryGetMoveGridPosition, _1, OnMoveFrame, OnReachGrid, OnMoveSegmentComplete, OnMoveComplete);
		return true;
	}

	public void StopMove()
	{
		if (m_mover != null)
		{
			m_mover.StopMove();
		}
		ClearMoveLine();
		ClearMoveContext();
		m_pendingRoleMoveFollowDelta = Vector2.zero;
	}

	public override void Clear()
	{
		StopMove();
	}

	private bool TryGetMoveGridPosition(Vector2Int _1, out Vector3 _1)
	{
		_1 = Vector3.zero;
		if (m_tryGetGridPosition == null || !m_tryGetGridPosition(_1, out _1))
		{
			return false;
		}
		if (m_hasMoveStopGrid && m_currentMoveConfig != null && (_1 == m_moveStartGrid || _1 == m_moveEndGrid))
		{
			Vector2 roleStopOffset = m_currentMoveConfig.roleStopOffset;
			_1 += new Vector3(roleStopOffset.x, roleStopOffset.y, 0f);
		}
		return true;
	}

	private void OnMoveFrame(Vector3 _1, Vector3 _1, Vector3 _1, Vector3 _1)
	{
		((Owner != null) ? Owner.GetMapComponent<TaiWuMapRoleComponent>() : null)?.ApplyMovePosition(_1, m_currentMoveConfig);
		((Owner != null) ? Owner.GetMapComponent<TaiWuMapRoleMoveLineComponent>() : null)?.UpdateLineHead(_1);
		if (Vector3.Magnitude(_1) > 0.001f)
		{
			ApplyRoleMoveFollow(_1, m_currentMoveConfig);
		}
	}

	private void OnReachGrid(Vector2Int _1, Vector3 _1, Vector3 _1, Vector3 _1)
	{
		if (m_currentMoveConfig != null && m_currentMoveConfig.style != TaiWuMapMoveStyle.Line)
		{
			((Owner != null) ? Owner.GetMapComponent<TaiWuMapRoleComponent>() : null)?.PlayArriveEffectForVisibleRoles();
		}
	}

	private void OnMoveSegmentComplete(Vector2Int _1, Vector3 _1, Vector3 _1, Vector3 _1)
	{
		((Owner != null) ? Owner.GetMapComponent<TaiWuMapRoleMoveLineComponent>() : null)?.ConsumeReachedGrid(_1, _1);
	}

	private void OnMoveComplete(Vector3 _1, Vector3 _1)
	{
		((Owner != null) ? Owner.GetMapComponent<TaiWuMapRoleComponent>() : null)?.ApplyMovePosition(_1, m_currentMoveConfig);
		ClearMoveLine();
		FlushRoleMoveFollow();
		Action onComplete = m_onComplete;
		ClearMoveContext();
		onComplete?.Invoke();
	}

	private void ApplyRoleMoveFollow(Vector3 _1, TaiWuMoveConfig _1)
	{
		if (!(Owner == null) && !(_1 == null) && _1.enableRoleMoveFollow && !(Owner.MapScrollContent == null) && !(Owner.MapViewport == null) && !(Owner.RolesRoot == null))
		{
			float num = Mathf.Max(0f, _1.roleMoveFollowRatio);
			if (!(num <= 0f))
			{
				Vector3 vector = Owner.RolesRoot.TransformVector(_1);
				Vector3 vector2 = Owner.MapScrollContent.InverseTransformVector(vector);
				m_pendingRoleMoveFollowDelta += -new Vector2(vector2.x, vector2.y) * num;
				ConsumeRoleMoveFollowDelta(_1, _1: false);
			}
		}
	}

	private void FlushRoleMoveFollow()
	{
		ConsumeRoleMoveFollowDelta(null, _1: true);
	}

	private void ClearMoveLine()
	{
		((Owner != null) ? Owner.GetMapComponent<TaiWuMapRoleMoveLineComponent>() : null)?.ClearPath();
	}

	private void ConsumeRoleMoveFollowDelta(TaiWuMoveConfig _1, bool _1)
	{
		if (!(Owner == null) && !(Owner.MapScrollContent == null) && !(Owner.MapViewport == null) && !(m_pendingRoleMoveFollowDelta.magnitude <= 0.0001f))
		{
			Vector2 pendingRoleMoveFollowDelta = m_pendingRoleMoveFollowDelta;
			if (!_1 && _1 != null && _1.roleMoveFollowSmoothTime > 0f)
			{
				float num = Mathf.Clamp01(Time.deltaTime / _1.roleMoveFollowSmoothTime);
				pendingRoleMoveFollowDelta *= num;
			}
			Vector2 vector = Owner.GetMapComponent<TaiWuMapViewportComponent>()?.MoveScrollContentBy(pendingRoleMoveFollowDelta) ?? Vector2.zero;
			if (_1 || (vector - pendingRoleMoveFollowDelta).magnitude > 0.0001f)
			{
				m_pendingRoleMoveFollowDelta = Vector2.zero;
			}
			else
			{
				m_pendingRoleMoveFollowDelta -= vector;
			}
		}
	}

	private void ClearMoveContext()
	{
		m_currentMoveConfig = null;
		m_tryGetGridPosition = null;
		m_hasMoveStopGrid = false;
		m_onComplete = null;
	}
}
