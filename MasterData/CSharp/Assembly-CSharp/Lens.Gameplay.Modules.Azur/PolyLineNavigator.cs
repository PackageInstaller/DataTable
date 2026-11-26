using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class PolyLineNavigator : ItemMoveNavigator
{
	protected int WayPointIdx;

	protected List<PolyLinePoint> m_WayPointList = new List<PolyLinePoint>();

	protected List<float> m_AlphaCache = new List<float>();

	protected List<Vector3> m_WayCache = new List<Vector3>();

	protected List<float> m_WayLengthCache = new List<float>();

	protected float m_TotalLength;

	private float m_DiagnosticElapsed;

	protected override void Reset()
	{
		m_WayPointList.Clear();
		WayPointIdx = 0;
		m_AlphaCache.Clear();
		m_WayCache.Clear();
		m_WayLengthCache.Clear();
		m_TotalLength = 0f;
		m_DiagnosticElapsed = 0f;
	}

	protected override void OnInit(NavigateInitData data)
	{
		PolyLineNavigatorInitData polyLineNavigatorInitData = data as PolyLineNavigatorInitData;
		m_WayPointList.Add(new PolyLinePoint
		{
			LocalPosition = m_StartInfo.CurrentPos
		});
		m_WayPointList.AddRange(polyLineNavigatorInitData.WayPointList);
		for (int i = 0; i < m_WayPointList.Count - 1; i++)
		{
			Vector3 worldPosition = m_WayPointList.get_Item(i).WorldPosition;
			Vector3 item = m_WayPointList.get_Item(i + 1).WorldPosition - worldPosition;
			m_WayCache.Add(item);
			float magnitude = item.magnitude;
			m_WayLengthCache.Add(magnitude);
			m_TotalLength += magnitude;
		}
		m_AlphaCache.Add(0f);
		for (int j = 0; j < m_WayCache.Count; j++)
		{
			float num = m_WayLengthCache.get_Item(j);
			m_AlphaCache.Add(num / m_TotalLength);
		}
		m_AlphaCache.set_Item(m_AlphaCache.Count - 1, 1f);
		WayPointIdx++;
		m_DiagnosticElapsed = 2f;
	}

	protected override void OnUpdate(float dTime)
	{
		Vector3 currentPos = m_GpsInfo.CurrentPos;
		m_DiagnosticElapsed += dTime;
		if (IsCompleted())
		{
			if ((currentPos - GetDestination()).sqrMagnitude > 1f)
			{
				WayPointIdx = m_WayPointList.Count - 1;
			}
		}
		else if ((currentPos - m_WayPointList.get_Item(WayPointIdx).WorldPosition).sqrMagnitude <= GetArriveThreshold() * GetArriveThreshold())
		{
			WayPointIdx++;
			m_DiagnosticElapsed = 0f;
		}
		else if (m_DiagnosticElapsed >= 2f)
		{
			m_DiagnosticElapsed = 0f;
			_ = EntityManager.GetEntity(m_GpsInfo.EntityId)?.entity;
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

	public override bool IsCompleted()
	{
		return WayPointIdx >= m_WayPointList.Count;
	}

	public override Vector3 GetDestination()
	{
		return m_WayPointList.Last().WorldPosition;
	}

	public override Vector3 GetExpectWay()
	{
		Vector3 currentPos = m_GpsInfo.CurrentPos;
		if (IsCompleted())
		{
			return GetDestination() - currentPos;
		}
		return m_WayPointList.get_Item(WayPointIdx).WorldPosition - currentPos;
	}

	private void GetWayIdxByAlpha(float alpha, out int preIdx, out int nextIdx)
	{
		if (alpha <= 0f)
		{
			preIdx = 0;
			nextIdx = 0;
			return;
		}
		if (alpha >= 1f)
		{
			preIdx = m_WayPointList.Count - 1;
			nextIdx = m_WayPointList.Count - 1;
			return;
		}
		nextIdx = 0;
		using (List<float>.Enumerator enumerator = m_AlphaCache.GetEnumerator())
		{
			while (enumerator.MoveNext() && !(enumerator.Current > alpha))
			{
				nextIdx++;
			}
		}
		preIdx = nextIdx - 1;
	}

	public override Vector3 GetSamplePosition(float alpha)
	{
		if (alpha <= 0f)
		{
			return m_WayPointList.get_Item(0).WorldPosition;
		}
		if (alpha >= 1f)
		{
			return GetDestination();
		}
		GetWayIdxByAlpha(alpha, out var preIdx, out var nextIdx);
		Vector3 worldPosition = m_WayPointList.get_Item(preIdx).WorldPosition;
		Vector3 worldPosition2 = m_WayPointList.get_Item(nextIdx).WorldPosition;
		float t = (alpha - m_AlphaCache.get_Item(nextIdx - 1)) / (m_AlphaCache.get_Item(nextIdx) - m_AlphaCache.get_Item(nextIdx - 1));
		return Vector3.Lerp(worldPosition, worldPosition2, t);
	}

	public override Vector3 GetSamplePosSlope(float alpha)
	{
		if (alpha <= 0f)
		{
			return m_WayCache.get_Item(0).normalized;
		}
		if (alpha >= 1f)
		{
			return m_WayCache.Last().normalized;
		}
		GetWayIdxByAlpha(alpha, out var preIdx, out var _);
		return m_WayCache.get_Item(preIdx).normalized;
	}
}
