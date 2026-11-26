using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class PolyLineNavigatorWithNavMesh : PolyLineNavigator
{
	private bool m_IsFinding;

	private Vector3 m_PathFindStartPos;

	private List<Vector3> m_CurrentNavPoints = new List<Vector3>();

	private int m_CurrentNavPointIdx;

	private PolyLinePoint m_CurrentWayPoint
	{
		get
		{
			if (WayPointIdx < m_WayPointList.Count)
			{
				return m_WayPointList.get_Item(WayPointIdx);
			}
			return m_WayPointList.Last();
		}
	}

	private Vector3 m_CurrentNavPoint
	{
		get
		{
			if (m_CurrentNavPointIdx < m_CurrentNavPoints.Count)
			{
				return m_CurrentNavPoints.get_Item(m_CurrentNavPointIdx);
			}
			return m_GpsInfo.CurrentPos;
		}
	}

	protected override void Reset()
	{
		base.Reset();
		m_CurrentNavPoints.Clear();
		m_IsFinding = false;
		m_CurrentNavPointIdx = 0;
	}

	protected override void OnInit(NavigateInitData data)
	{
		base.OnInit(data);
		TryFindPath();
	}

	protected override void OnUpdate(float dTime)
	{
		Vector3 currentPos = m_GpsInfo.CurrentPos;
		if (IsCompleted())
		{
			if ((currentPos - GetDestination()).sqrMagnitude > 1f)
			{
				WayPointIdx = m_WayPointList.Count - 1;
			}
		}
		else if ((currentPos - m_WayPointList.get_Item(WayPointIdx).WorldPosition).sqrMagnitude <= GetSqrArriveThreshold())
		{
			WayPointIdx++;
			if (WayPointIdx < m_WayPointList.Count)
			{
				if (!m_IsFinding)
				{
					TryFindPath();
				}
			}
			else
			{
				m_CurrentNavPointIdx = m_CurrentNavPoints.Count - 1;
			}
		}
		else if ((currentPos - m_CurrentNavPoint).sqrMagnitude <= GetSqrArriveThreshold())
		{
			m_CurrentNavPointIdx++;
			if (m_CurrentNavPointIdx >= m_CurrentNavPoints.Count)
			{
				m_CurrentNavPointIdx = m_CurrentNavPoints.Count - 1;
			}
		}
	}

	private float GetArriveThreshold()
	{
		EntityHandle entity = EntityManager.GetEntity(m_GpsInfo.EntityId);
		if (entity == null || entity.entity == null)
		{
			return 1f;
		}
		if (entity.entity is AliveEntity aliveEntity)
		{
			return ((aliveEntity.characterMovement == null) ? 0f : aliveEntity.characterMovement.radius) + 1f;
		}
		return 1f;
	}

	private float GetSqrArriveThreshold()
	{
		return GetArriveThreshold() * GetArriveThreshold();
	}

	private void OnPathFindSuccess(List<Vector3> points)
	{
		m_CurrentNavPoints.Clear();
		if (points.Count == 0)
		{
			OnPathFindFail();
			return;
		}
		Vector3 vector = m_GpsInfo.CurrentPos;
		float num = 0f;
		for (int i = 0; i < points.Count; i++)
		{
			Vector3 vector2 = points.get_Item(i);
			num += (vector2 - vector).magnitude;
			if (!(num < GetArriveThreshold()))
			{
				EntityHandle entity = EntityManager.GetEntity(m_GpsInfo.EntityId);
				if (entity != null && entity.entity != null && entity.entity is AliveEntity)
				{
					m_CurrentNavPoints.Add(vector2);
					vector = vector2;
					num = 0f;
				}
			}
		}
		m_IsFinding = false;
	}

	private void OnPathFindFail()
	{
		m_CurrentNavPoints.Clear();
		m_CurrentNavPoints.Add(m_CurrentWayPoint.WorldPosition);
		m_IsFinding = false;
	}

	private void TryFindPath()
	{
		EntityHandle entity = EntityManager.GetEntity(m_GpsInfo.EntityId);
		if (entity != null && entity.entity != null && entity.entity is AliveEntity aliveEntity)
		{
			m_PathFindStartPos = m_GpsInfo.CurrentPos;
			m_IsFinding = true;
			PathFinder.ETagFlag eTagFlag = PathFinder.ETagFlag.None;
			if (aliveEntity.data.controlProperty.CanGround)
			{
				eTagFlag |= PathFinder.ETagFlag.Ground;
			}
			if (aliveEntity.data.controlProperty.CanWaterSurface)
			{
				eTagFlag |= PathFinder.ETagFlag.Water;
			}
			NavMeshManager.CalculatePath(m_GpsInfo.CurrentPos, m_CurrentWayPoint.WorldPosition, OnPathFindSuccess, OnPathFindFail, aliveEntity.characterMovement.radius, aliveEntity.data.characterControlProperty.MinSwimmingDepth(), (m_CurrentWayPoint.PointType != EPolyLinePoint.Ground) ? PathFinder.GraphType.Air : PathFinder.GraphType.World, eTagFlag, optimizedPath: false);
		}
	}

	public override Vector3 GetExpectWay()
	{
		Vector3 currentPos = m_GpsInfo.CurrentPos;
		if (IsCompleted())
		{
			return GetDestination() - currentPos;
		}
		if (m_IsFinding)
		{
			return Vector3.zero;
		}
		return m_CurrentNavPoint - currentPos;
	}

	public override ItemMoveConst.EMoveStateMark GetStateMark()
	{
		if (m_CurrentWayPoint.PointType != EPolyLinePoint.Ground && m_CurrentWayPoint.PointType != EPolyLinePoint.Air)
		{
			_ = m_CurrentWayPoint.PointType;
			_ = 2;
		}
		return base.GetStateMark();
	}
}
