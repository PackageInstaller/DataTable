using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class CameraConditionShake : MonoBehaviour
{
	protected CinemachineVirtualCamera m_virtualCamera;

	protected CinemachineTrackedDolly m_dolly;

	protected Transform m_cameraTransform;

	protected CameraConditionShakeData m_currentShakeData;

	public List<CameraConditionData> ConditionDatas = new List<CameraConditionData>();

	public List<CameraConditionShakeData> ConditionShakeDatas = new List<CameraConditionShakeData>();

	private void Awake()
	{
		m_virtualCamera = transform.GetComponentInChildren<CinemachineVirtualCamera>();
		m_cameraTransform = m_virtualCamera.transform;
		m_dolly = m_virtualCamera.GetCinemachineComponent<CinemachineTrackedDolly>();
	}

	public void UpdateNoise()
	{
		bool flag = true;
		foreach (CameraConditionData conditionData in ConditionDatas)
		{
			flag &= IsConditionTrue(conditionData);
			if (!flag)
			{
				break;
			}
		}
		CameraConditionShakeData shakeData = GetShakeData(flag);
		if (shakeData != null && !shakeData.Equals(m_currentShakeData))
		{
			m_currentShakeData = shakeData;
			CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = UpdateNoise(shakeData.IsNoiseEnabled);
			if (!(null == cinemachineBasicMultiChannelPerlin))
			{
				cinemachineBasicMultiChannelPerlin.enabled = shakeData.IsNoiseEnabled;
				cinemachineBasicMultiChannelPerlin.m_NoiseProfile = shakeData.NoiseSetting;
				cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = shakeData.Amplitude;
				cinemachineBasicMultiChannelPerlin.m_FrequencyGain = shakeData.Frequncy;
				UpdateNoise(shakeData.IsNoiseEnabled);
			}
		}
	}

	protected bool IsConditionTrue(CameraConditionData _1)
	{
		switch (_1.ConditionType)
		{
		case ENCameraConditionType.DollyPathGreater:
			if (null != m_dolly)
			{
				return m_dolly.m_PathPosition >= _1.FloatValue;
			}
			return false;
		case ENCameraConditionType.WorldYLower:
			return m_cameraTransform.position.y <= _1.FloatValue;
		default:
			return false;
		}
	}

	private CameraConditionShakeData GetShakeData(bool _1)
	{
		foreach (CameraConditionShakeData conditionShakeData in ConditionShakeDatas)
		{
			if (conditionShakeData.IsConditionMatch == _1)
			{
				return conditionShakeData;
			}
		}
		return null;
	}

	protected CinemachineBasicMultiChannelPerlin UpdateNoise(bool _1)
	{
		CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = m_virtualCamera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
		if ((null == cinemachineBasicMultiChannelPerlin) & _1)
		{
			cinemachineBasicMultiChannelPerlin = m_virtualCamera.AddCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
		}
		return cinemachineBasicMultiChannelPerlin;
	}
}
