using System;
using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class CameraShakeBehaviour : PlayableBehaviour
{
	public NoiseSettings m_NoiseProfile;

	public Vector3 m_PivotOffset = Vector3.zero;

	public float m_AmplitudeGain = 1f;

	public float m_FrequencyGain = 1f;
}
