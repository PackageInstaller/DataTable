using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.GPUParticle;

public abstract class GPUParticleEmitter : MonoBehaviour
{
	public Vector3 m_directionMin = Vector3.up;

	public Vector3 m_directionMax = Vector3.up;

	public float m_emitIntervalInSeconds = 1f;

	public uint m_particleCountPerEmitMax;

	public uint m_particleCountPerEmitMin;

	public float m_particleTimeToLiveInSecondsMax = 1f;

	public float m_particleTimeToLiveInSecondsMin = 1f;

	public float m_particleVelocityPerSecondsMax;

	public float m_particleVelocityPerSecondsMin;

	[Range(0f, 360f)]
	public float m_particleSelfRotateSpeedInDegreePerSecondsMax;

	[Range(0f, 360f)]
	public float m_particleSelfRotateSpeedInDegreePerSecondsMin;

	[Range(0f, 360f)]
	public float m_particleInitSelfRotationInDegreeMax;

	[Range(0f, 360f)]
	public float m_particleInitSelfRotationInDegreeMin;

	public Vector2 m_particleScaleSpeedPerSecondsMax;

	public Vector2 m_particleScaleSpeedPerSecondsMin;

	public Vector2 m_particleInitScaleMax = Vector2.one;

	public Vector2 m_particleInitScaleMin = Vector2.one;

	public virtual List<GPUParticle> Generate()
	{
		uint num = (uint)Mathf.CeilToInt(m_particleTimeToLiveInSecondsMax / Mathf.Max(m_emitIntervalInSeconds, float.Epsilon));
		List<GPUParticle> list = new List<GPUParticle>((int)(num * m_particleCountPerEmitMax));
		for (uint num2 = 0u; num2 < num; num2++)
		{
			int num3 = UnityEngine.Random.Range((int)m_particleCountPerEmitMin, (int)m_particleCountPerEmitMax);
			for (int i = 0; i < num3; i++)
			{
				GPUParticle gPUParticle = new GPUParticle();
				gPUParticle.m_bornTime = (float)num2 * m_emitIntervalInSeconds;
				_InitParticle(gPUParticle);
				list.Add(gPUParticle);
			}
		}
		return list;
	}

	protected virtual void _InitParticle(GPUParticle _1)
	{
		_1.m_timeToLive = UnityEngine.Random.Range(m_particleTimeToLiveInSecondsMin, m_particleTimeToLiveInSecondsMax);
		_1.m_scale.x = UnityEngine.Random.Range(m_particleInitScaleMin.x, m_particleInitScaleMax.x);
		_1.m_scale.y = UnityEngine.Random.Range(m_particleInitScaleMin.y, m_particleInitScaleMax.y);
		_1.m_scaleSpeed.x = UnityEngine.Random.Range(m_particleScaleSpeedPerSecondsMin.x, m_particleScaleSpeedPerSecondsMax.x);
		_1.m_scaleSpeed.y = UnityEngine.Random.Range(m_particleScaleSpeedPerSecondsMin.y, m_particleScaleSpeedPerSecondsMax.y);
		_1.m_selfRotateSpeed = UnityEngine.Random.Range(m_particleSelfRotateSpeedInDegreePerSecondsMin, m_particleSelfRotateSpeedInDegreePerSecondsMax) / 180f * (float)Math.PI;
		_1.m_selfRotation = UnityEngine.Random.Range(m_particleInitSelfRotationInDegreeMin, m_particleInitSelfRotationInDegreeMax) / 180f * (float)Math.PI;
		_1.m_velocity = UnityEngine.Random.Range(m_particleVelocityPerSecondsMin, m_particleVelocityPerSecondsMax);
		_InitParticlePosition(_1);
		_InitParticleDirection(_1);
	}

	protected virtual void _InitParticlePosition(GPUParticle _1)
	{
	}

	protected virtual void _InitParticleDirection(GPUParticle _1)
	{
		_1.m_direction.x = UnityEngine.Random.Range(m_directionMin.x, m_directionMax.x);
		_1.m_direction.y = UnityEngine.Random.Range(m_directionMin.y, m_directionMax.y);
		_1.m_direction.z = UnityEngine.Random.Range(m_directionMin.z, m_directionMax.z);
		_1.m_direction.Normalize();
	}
}
