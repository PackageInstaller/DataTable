using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.PushBox;

public class PushBoxCameraControl
{
	private enum CameraShakeState
	{
		None,
		Delay,
		Shaking
	}

	private PushBoxCameraShakeData m_ShakeData;

	private CameraShakeState m_ShakeState;

	private float m_NextShakeCheckTime;

	private NewCameraTacticsBase m_CameraShakeTactics;

	public void StartShake(PushBoxCameraShakeData data)
	{
		StopShake();
		m_ShakeState = CameraShakeState.Delay;
		m_ShakeData = data;
		m_NextShakeCheckTime = Time.time + m_ShakeData.delay;
	}

	public void UpdateShake(float deltaTime)
	{
		if (m_ShakeState != CameraShakeState.None && Time.time >= m_NextShakeCheckTime)
		{
			if (m_ShakeState == CameraShakeState.Delay)
			{
				m_ShakeState = CameraShakeState.Shaking;
				m_NextShakeCheckTime = Time.time + m_ShakeData.duration;
				InternalExecuteShake();
			}
			else if (m_ShakeState == CameraShakeState.Shaking)
			{
				StopShake();
			}
		}
	}

	public void StopShake()
	{
		if (m_ShakeState != CameraShakeState.None)
		{
			m_ShakeState = CameraShakeState.None;
			InternalStopShake();
		}
	}

	public void Reset()
	{
		StopShake();
		m_CameraShakeTactics = null;
		m_ShakeData = default;
	}

	private void InternalExecuteShake()
	{
		CameraShakeData shakeData = new CameraShakeData
		{
			frequencyGain = m_ShakeData.frequency,
			amplitudeGain = m_ShakeData.amplitude,
			posFreParam = m_ShakeData.positionFrequency,
			posAmpParam = m_ShakeData.positionAmplitude,
			rotFreParam = m_ShakeData.rotationFrequency,
			rotAmpParam = m_ShakeData.rotationAmplitude,
			offset = m_ShakeData.offset,
			fadeOut = m_ShakeData.fadeOut,
			isRandom = m_ShakeData.isRandom,
			m_dampingTime = m_ShakeData.dampingTime,
			type = (int)m_ShakeData.type
		};
		m_CameraShakeTactics?.StopShakeCamera();
		m_CameraShakeTactics = CameraManager.GetTactics();
		m_CameraShakeTactics.ShakeCamera(shakeData);
	}

	private void InternalStopShake()
	{
		if (m_CameraShakeTactics != null)
		{
			m_CameraShakeTactics.StopShakeCamera();
			m_CameraShakeTactics = null;
		}
	}
}
