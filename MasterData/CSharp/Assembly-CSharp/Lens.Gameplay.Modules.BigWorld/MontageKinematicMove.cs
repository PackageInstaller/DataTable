using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Montage;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MontageKinematicMove : KinematicBase
{
	[SerializeField]
	private bool m_WorldSpace;

	private PositionCurveData m_CurrentCurveData;

	private float m_CurrentTime;

	private bool m_IsPlay;

	public void InitWithCurve(PositionCurveData curve)
	{
		m_CurrentCurveData = curve;
		m_CurrentTime = 0f;
		m_IsPlay = curve?.IsValid ?? false;
	}

	public void StopCurve()
	{
		m_IsPlay = false;
	}

	public override void Init()
	{
	}

	protected override void OnInit(float speed, Vector3 startPos, Vector3 endPos, MoveMode moveMode)
	{
	}

	protected override void OnInit(VehicleEventData data, MoveMode moveMode)
	{
	}

	protected override void OnPlay(Action endCb)
	{
	}

	protected override void OnSetPos()
	{
	}

	public override void BeforeUpdate()
	{
		if (!AzurWorld.WorldElapseMgr.IsPauseState() && !AzurWorld.PetCatchManagerMgr.IsPlayerInPetCatchState() && m_IsPlay && m_CurrentCurveData != null && m_CurrentCurveData.IsValid)
		{
			m_CurrentTime += Time.deltaTime;
			if (m_CurrentTime >= m_CurrentCurveData.duration)
			{
				m_CurrentTime = m_CurrentCurveData.duration;
				m_IsPlay = false;
			}
			float time = Mathf.Clamp(m_CurrentTime, 0f, m_CurrentCurveData.duration);
			Vector3 vector = SamplePosition(m_CurrentCurveData, time);
			if (!m_WorldSpace && transform.parent != null)
			{
				vector = transform.parent.TransformPoint(vector);
			}
			UpdatePosition(vector);
		}
	}

	protected override void OnReset()
	{
		m_IsPlay = false;
		m_CurrentCurveData = null;
	}

	private static Vector3 SamplePosition(PositionCurveData curve, float time)
	{
		PositionKeyframe[] keyframes = curve.keyframes;
		if (keyframes == null || keyframes.Length == 0)
		{
			return Vector3.zero;
		}
		if (keyframes.Length == 1)
		{
			return keyframes[0].position;
		}
		if (time <= keyframes[0].time)
		{
			return keyframes[0].position;
		}
		if (time >= keyframes[^1].time)
		{
			return keyframes[^1].position;
		}
		for (int i = 0; i < keyframes.Length - 1; i++)
		{
			if (time >= keyframes[i].time && time <= keyframes[i + 1].time)
			{
				float t = Mathf.InverseLerp(keyframes[i].time, keyframes[i + 1].time, time);
				return Vector3.Lerp(keyframes[i].position, keyframes[i + 1].position, t);
			}
		}
		return keyframes[^1].position;
	}
}
