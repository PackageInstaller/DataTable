using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Battle;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class VirtualCameraShake : MonoSingleton<VirtualCameraShake>
{
	private bool m_isShaking;

	private float m_duration;

	private Action m_onEnd;

	private Dictionary<ICinemachineCamera, CinemachineBasicMultiChannelPerlin> m_noiseDic;

	private CinemachineBrain m_cinemachineBrain;

	private CinemachineBasicMultiChannelPerlin CurrentNoiseComponent { get; set; }

	private CinemachineBrain CinemachineBrain
	{
		get
		{
			if (m_cinemachineBrain == null)
			{
				m_cinemachineBrain = Camera.main.GetComponent<CinemachineBrain>();
			}
			return m_cinemachineBrain;
		}
	}

	public static void Shake(float _1, float _1 = 1f, float _1 = 2f, Action _1 = null)
	{
		MonoSingleton<VirtualCameraShake>.Instance.OnStart(_1, _1, _1, _1);
	}

	public static void Stop()
	{
		MonoSingleton<VirtualCameraShake>.Instance.OnStop();
	}

	protected void Update()
	{
		if (m_isShaking)
		{
			if (m_duration > 0f)
			{
				m_duration -= Time.deltaTime;
			}
			else
			{
				OnStop();
			}
		}
	}

	private void OnStart(float _1, float _1 = 1f, float _1 = 2f, Action _1 = null)
	{
		OnStop();
		CurrentNoiseComponent = GetCurrentActiveVirtualCameraPerlinComponent();
		m_duration = _1;
		CurrentNoiseComponent.m_AmplitudeGain = _1;
		CurrentNoiseComponent.m_FrequencyGain = _1;
		if (CurrentNoiseComponent.m_NoiseProfile == null)
		{
			NoiseSettings resource = Singleton<LoaderManager>.Instance.GetResource<NoiseSettings>("Assets/GameProject/RuntimeAssets/Noise_ABS/Presets/Noise/ProjectUBattleCameraShake.asset");
			if (resource == null)
			{
				Debug.LogError("[CameraShake] 加载NoiseSettings Fail, NoiseSettingName = ProjectUBattleCameraShake");
			}
			else
			{
				CurrentNoiseComponent.m_NoiseProfile = resource;
			}
		}
		m_onEnd = _1;
		m_isShaking = true;
	}

	private void OnStop()
	{
		m_duration = 0f;
		m_isShaking = false;
		if (CurrentNoiseComponent != null)
		{
			CurrentNoiseComponent.m_AmplitudeGain = 0f;
			CurrentNoiseComponent.m_FrequencyGain = 0f;
		}
		if (m_onEnd != null)
		{
			m_onEnd();
			m_onEnd = null;
		}
	}

	private CinemachineBasicMultiChannelPerlin GetCurrentActiveVirtualCameraPerlinComponent()
	{
		ICinemachineCamera activeVirtualCamera = CinemachineBrain.ActiveVirtualCamera;
		if (!m_noiseDic.TryGetValue(activeVirtualCamera, out var value))
		{
			CinemachineVirtualCamera cinemachineVirtualCamera = (CinemachineVirtualCamera)CinemachineBrain.ActiveVirtualCamera;
			value = cinemachineVirtualCamera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
			if (value == null)
			{
				value = cinemachineVirtualCamera.AddCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
			}
			m_noiseDic.Add(activeVirtualCamera, value);
		}
		return value;
	}

	protected override void UnInit()
	{
		m_noiseDic.Clear();
		m_isShaking = false;
	}

	protected override void Init()
	{
		m_noiseDic = new Dictionary<ICinemachineCamera, CinemachineBasicMultiChannelPerlin>();
		m_isShaking = false;
	}

	public void Reset()
	{
		m_cinemachineBrain = null;
	}
}
