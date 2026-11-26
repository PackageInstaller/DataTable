using System.Collections.Generic;
using Cinemachine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class CameraShakeMixer : PlayableBehaviour
{
	internal PlayableDirector m_Director;

	internal IEnumerable<TimelineClip> m_Clips;

	internal CinemachineVirtualCamera m_Binding;

	private CinemachineBasicMultiChannelPerlin cameraShake;

	private Dictionary<CameraShakeBehaviour, float> availableData = new Dictionary<CameraShakeBehaviour, float>();

	private NoiseSettings maxNoiseSettings;

	private float maxWeight;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if ((bool)m_Binding)
		{
			cameraShake = m_Binding.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
			if (!cameraShake)
			{
				cameraShake = m_Binding.AddCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
			}
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!m_Binding)
		{
			return;
		}
		if (!cameraShake)
		{
			cameraShake = m_Binding.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
		}
		if (!cameraShake)
		{
			cameraShake = m_Binding.AddCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
		}
		availableData.Clear();
		maxWeight = -1f;
		int num = 0;
		foreach (TimelineClip clip in m_Clips)
		{
			_ = (ScriptPlayable<CameraShakeBehaviour>)playable.GetInput(num);
			float inputWeight = playable.GetInputWeight(num);
			CameraShakeBehaviour behaviour = ((CameraShakeClip)clip.asset).behaviour;
			if (behaviour == null)
			{
				continue;
			}
			if (inputWeight > 0f && behaviour.m_NoiseProfile != null)
			{
				if (inputWeight > maxWeight)
				{
					maxNoiseSettings = behaviour.m_NoiseProfile;
					maxWeight = inputWeight;
				}
				availableData.Add(behaviour, inputWeight);
			}
			num++;
		}
		if (availableData.Count > 0)
		{
			if (cameraShake.m_NoiseProfile != maxNoiseSettings)
			{
				cameraShake.m_NoiseProfile = maxNoiseSettings;
			}
			cameraShake.m_AmplitudeGain = 0f;
			cameraShake.m_FrequencyGain = 0f;
			{
				foreach (KeyValuePair<CameraShakeBehaviour, float> availableDatum in availableData)
				{
					cameraShake.m_AmplitudeGain += availableDatum.Key.m_AmplitudeGain * availableDatum.Value;
					cameraShake.m_FrequencyGain += availableDatum.Key.m_FrequencyGain * availableDatum.Value;
				}
				return;
			}
		}
		cameraShake.m_AmplitudeGain = 0f;
		cameraShake.m_FrequencyGain = 0f;
	}
}
