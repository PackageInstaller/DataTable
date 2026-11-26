using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class DoShakeAsset : PlayableBehaviour
{
	[Tooltip("淡入时间")]
	public float fadeInTime;

	[Tooltip("淡出时间")]
	public float fadeOutTime;

	[Tooltip("震动的力度（范围）")]
	public float strength;

	[Tooltip("震动速度")]
	public int vibrato;

	[Tooltip("pitch角震动强度")]
	public float pitchStrength;

	[Tooltip("pitch角频率")]
	public float pitchVibrato;

	[Tooltip("pitch随机")]
	public bool pitchRandom;

	[Tooltip("yaw角震动强度")]
	public float yawStrength;

	[Tooltip("yaw角频率")]
	public float yawVibarto;

	[Tooltip("yaw随机")]
	public bool yawRandom;

	[Tooltip("roll角震动强度")]
	public float rollStrength;

	[Tooltip("roll角频率")]
	public float rollVibarto;

	[Tooltip("yaw随机")]
	public bool rollRandom;

	[Tooltip("fov强度")]
	public float fovStrength;

	[Tooltip("fov频率")]
	public float fovVibarto;

	[Tooltip("fov随机")]
	public bool fovRandom;

	[NonSerialized]
	private bool isPlayed;

	[NonSerialized]
	private Transform target;

	private CinemachineCustomShake cameraShake;

	public PlayableDirector mPd { get; set; }

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		if (cameraShake == null)
		{
			cameraShake = FindShake(playerData as Transform);
		}
		if (mPd != null)
		{
			if (mPd.state == PlayState.Playing)
			{
				ProcessCameraShake(cameraShake, playable);
			}
		}
		else
		{
			Debug.LogError("check PlayableDirector is null");
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		ClearShake();
	}

	private CinemachineCustomShake FindShake(Transform tran)
	{
		if (tran == null)
		{
			return null;
		}
		CinemachineCustomShake cinemachineCustomShake = tran.gameObject.GetComponent<CinemachineCustomShake>();
		if (cinemachineCustomShake == null)
		{
			cinemachineCustomShake = tran.gameObject.AddComponent<CinemachineCustomShake>();
		}
		return cinemachineCustomShake;
	}

	private void ProcessCameraShake(CinemachineCustomShake cameraShake, Playable playable)
	{
		if (!(cameraShake == null))
		{
			float num = 1f;
			float num2 = (float)playable.GetTime();
			float num3 = (float)playable.GetDuration();
			if (fadeInTime != 0f && num2 < fadeInTime)
			{
				num = num2 / fadeInTime;
			}
			if (fadeOutTime != 0f && num2 > num3 - fadeOutTime)
			{
				float b = (num3 - num2) / fadeOutTime;
				num = Mathf.Min(num, b);
			}
			TimelineShakeData data = TimelineShakeData.CopyFrom(this);
			data.fadeValue = Mathf.Clamp01(num);
			cameraShake.Set(data);
		}
	}

	private void ClearShake()
	{
		if (cameraShake != null)
		{
			cameraShake.Clear();
		}
		cameraShake = null;
	}
}
