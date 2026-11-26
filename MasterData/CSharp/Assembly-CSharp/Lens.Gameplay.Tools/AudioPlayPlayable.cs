using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class AudioPlayPlayable : PlayableBehaviour
{
	private const float TIME_SYNC_THRESHOLD = 500f;

	private const float TIMEOFF_THRESHOLD = 0.05f;

	[HideInInspector]
	public AudioSource audioSource;

	private float length;

	public AudioClip clip;

	[Range(0f, 1f)]
	public float volume = 1f;

	private bool inited;

	public AnimationCurve volumeCurve;

	public void SetLength(float _length)
	{
		length = _length;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		float num = (float)playable.GetTime();
		if (!(num > 0f))
		{
			return;
		}
		if (audioSource == null)
		{
			InitAudioSource(playerData);
		}
		if (length != 0f)
		{
			if (Math.Abs(length - num) < 0.05f)
			{
				AudioEnd();
			}
			else
			{
				TempSyncAudio(num);
			}
		}
	}

	private void AudioEnd()
	{
		audioSource.Stop();
	}

	private void InitAudioSource(object playerData)
	{
		if (!inited)
		{
			audioSource = playerData as AudioSource;
			if (audioSource != null)
			{
				audioSource.clip = clip;
				audioSource.volume = volume;
			}
			inited = true;
		}
	}

	private void TempSyncAudio(float time)
	{
		if (!(audioSource != null))
		{
			return;
		}
		float num = time * 1000f;
		if (audioSource.clip == null)
		{
			audioSource.clip = clip;
		}
		if (Mathf.Abs(audioSource.time * 1000f - num) > 500f)
		{
			audioSource.time = time;
		}
		if (!audioSource.isPlaying)
		{
			audioSource.Play();
		}
		if (volumeCurve != null)
		{
			float num2 = volumeCurve.Evaluate(time / length);
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			audioSource.volume = volume * num2;
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		if (audioSource != null)
		{
			audioSource.clip = clip;
			audioSource.volume = volume;
			audioSource.Play();
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (audioSource != null)
		{
			audioSource.Pause();
		}
	}

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		base.OnPlayableDestroy(playable);
		if (audioSource != null)
		{
			audioSource.Stop();
		}
	}
}
