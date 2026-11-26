using System.Collections.Generic;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemBezierMoveBehaviour : WorldItemBehaviourBaseV2<WorldItemBezierMoveState>
{
	private Vector3 m_StartLocalPos;

	private Vector3[] m_CurvePoints;

	private Transform m_TargetTransform;

	private CapsuleCollider m_TargetCollider;

	public override void Init(WorldItemDataAggregate dataAggregate)
	{
		base.Init(dataAggregate);
		gameObject.SetActive(value: false);
		m_StartLocalPos = transform.localPosition;
	}

	protected override void OnPlay(WorldItemBezierMoveState state)
	{
		gameObject.SetActive(value: true);
		m_Duration = Mathf.Max(state.Duration, 0.01f);
		m_PassTime = 0f;
		m_TargetTransform = null;
		m_TargetCollider = null;
		BuildCurvePoints(state);
	}

	protected override void OnTick(float deltaTime)
	{
		m_PassTime += deltaTime;
		float num = Mathf.Clamp01(m_PassTime / m_Duration);
		if (m_TargetTransform != null && m_CurvePoints.Length != 0)
		{
			m_CurvePoints[m_CurvePoints.Length - 1] = GetTargetLocalPosition();
		}
		transform.localPosition = EvaluateCurve(num);
		if (num >= 1f)
		{
			m_IsPlaying = false;
			gameObject.SetActive(value: false);
		}
	}

	protected override void OnStop(string performName)
	{
		m_TargetTransform = null;
		m_TargetCollider = null;
	}

	public override void StopAll()
	{
		m_IsPlaying = false;
		m_CurrentPerformName = string.Empty;
		m_PassTime = 0f;
		m_Duration = 0f;
		m_TargetTransform = null;
		m_TargetCollider = null;
	}

	public override void SetNormalizedTime(string performName, float normalizedTime)
	{
		if (TryGetPerform(performName, out var _))
		{
			m_PassTime = Mathf.Clamp01(normalizedTime) * m_Duration;
			if (m_TargetTransform != null && m_CurvePoints.Length != 0)
			{
				m_CurvePoints[m_CurvePoints.Length - 1] = GetTargetLocalPosition();
			}
			transform.localPosition = EvaluateCurve(Mathf.Clamp01(normalizedTime));
		}
	}

	public override void Pause()
	{
		m_IsPlaying = false;
	}

	public override void Resume()
	{
		if (!string.IsNullOrEmpty(m_CurrentPerformName) && !(m_PassTime >= m_Duration))
		{
			m_IsPlaying = true;
		}
	}

	private void BuildCurvePoints(WorldItemBezierMoveState state)
	{
		List<Vector3> list = new List<Vector3> { m_StartLocalPos };
		if (state.PointList != null)
		{
			for (int i = 0; i < state.PointList.Count; i++)
			{
				list.Add(m_StartLocalPos + state.PointList.get_Item(i));
			}
		}
		if (state.Target == EWorldItemBezierMoveTarget.Player)
		{
			AliveEntity aliveEntity = EntityManager.ControllingHeroEntity?.GetEntity<AliveEntity>();
			m_TargetCollider = aliveEntity?.transform.gameObject.GetComponent<CapsuleCollider>();
			m_TargetTransform = ((m_TargetCollider != null) ? m_TargetCollider.transform : aliveEntity?.model?.transform);
			list.Add(GetTargetLocalPosition());
		}
		m_CurvePoints = list.ToArray();
	}

	private Vector3 GetTargetLocalPosition()
	{
		if (m_TargetTransform == null)
		{
			return m_StartLocalPos;
		}
		Vector3 vector = ((m_TargetCollider != null) ? m_TargetCollider.transform.TransformPoint(m_TargetCollider.center) : m_TargetTransform.position);
		if (!(transform.parent != null))
		{
			return vector;
		}
		return transform.parent.InverseTransformPoint(vector);
	}

	private Vector3 EvaluateCurve(float t)
	{
		switch (m_CurvePoints.Length)
		{
		case 0:
		case 1:
			return m_StartLocalPos;
		case 2:
			return Bezier.BezierCurve(m_CurvePoints[0], m_CurvePoints[1], t);
		case 3:
			return Bezier.BezierCurve(m_CurvePoints[0], m_CurvePoints[1], m_CurvePoints[2], t);
		default:
			return Bezier.BezierCurve(m_CurvePoints[0], m_CurvePoints[1], m_CurvePoints[2], m_CurvePoints[3], t);
		}
	}
}
