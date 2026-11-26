using System;
using System.ComponentModel;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools.TimelineExtensions;

[Serializable]
[DisplayName("相机震动")]
public class WorldCameraShakeBehaviour : TimelineSpanBehaviour
{
	public EWorldCameraShakeType shakeType;

	public float frequency;

	public float shakeRange;

	public Vector3 positionShakeRange = new Vector3(0f, 0f, 0f);

	public Vector3 positionFrequency = new Vector3(0f, 0f, 0f);

	public Vector3 rotationShakeRange = new Vector3(0f, 0f, 0f);

	public Vector3 rotationFrequency = new Vector3(0f, 0f, 0f);

	public Vector3 offset = new Vector3(0f, 0f, 0f);

	public float fadeOut;

	public float damping = 1f;

	public override void OnActionStart()
	{
		if (Application.isPlaying && CameraManager.GetTactics(ECameraType.NewWorld) is NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager)
		{
			WorldCameraShakeInfo info = new WorldCameraShakeInfo
			{
				frequency = frequency,
				shakeTime = (float)m_duration,
				startTime = (float)(m_Director.time - m_Playable.GetTime()),
				shakeType = shakeType,
				shakeRange = shakeRange,
				positionFrequency = positionFrequency,
				positionShakeRange = positionShakeRange,
				rotationFrequency = rotationFrequency,
				rotationShakeRange = rotationShakeRange,
				offset = offset,
				fadeOut = fadeOut,
				damping = damping,
				battleDecayFactor = 1f
			};
			newBigWorldCameraTacticsManager.SetShakeInfo(info, (float)m_Director.time);
		}
	}

	public override void OnActionStop()
	{
		if (Application.isPlaying)
		{
			_ = AzurWorld.WorldCameraMgr;
		}
	}
}
