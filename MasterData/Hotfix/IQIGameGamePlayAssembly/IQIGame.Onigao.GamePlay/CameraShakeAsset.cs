using System;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[CreateAssetMenu(fileName = "CameraShakeAsset", menuName = "Create Scriptable Config/CameraShakeAsset")]
public class CameraShakeAsset : ScriptableObject
{
	[Serializable]
	public class ShakeConfig
	{
		public NoiseSettings profile;

		public AnimationCurve amplitudeIn = AnimationCurve.Linear(0f, 0f, 0.5f, 1f);

		public AnimationCurve amplitudeOut = AnimationCurve.Linear(0f, 1f, 0.5f, 0f);

		public float frequency = 1f;
	}

	public List<ShakeConfig> configs;
}
