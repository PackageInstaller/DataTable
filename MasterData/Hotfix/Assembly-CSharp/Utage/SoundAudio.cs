using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/Sound/SoundAudio")]
internal class SoundAudio : MonoBehaviour
{
	private enum SoundStreamStatus
	{
		None,
		FadeIn,
		Play,
		FadeOut,
		Delay
	}

	[CompilerGenerated]
	private sealed class _003CCoWaitDelay_003Ed__38 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SoundAudio _003C_003E4__this;

		public float delay;

		public float fadeInTime;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/< -1)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/< -1)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoWaitDelay_003Ed__38(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			SoundAudio soundAudio = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				soundAudio.status = SoundStreamStatus.Delay;
				soundAudio.IsLoading = soundAudio.Data.File != null && !soundAudio.Data.File.IsLoadEnd;
				if (soundAudio.IsLoading)
				{
					AssetFileManager.Load(soundAudio.Data.File, soundAudio);
				}
				if (delay > 0f)
				{
					soundAudio.waitDelay = false;
					_003C_003E2__current = new WaitForSecondsRealtime(delay);
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_00af;
			case 1:
				_003C_003E1__state = -1;
				soundAudio.waitDelay = true;
				goto IL_00af;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_00d0;
				}
				IL_00af:
				if (!soundAudio.IsLoading)
				{
					break;
				}
				goto IL_00d0;
				IL_00d0:
				if (!soundAudio.Data.File.IsLoadEnd)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				soundAudio.Data.File.Unuse(soundAudio);
				break;
			}
			soundAudio.IsLoading = false;
			soundAudio.PlaySub(fadeInTime);
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private SoundStreamStatus status;

	private LinearValue fadeValue = new LinearValue(unslaed: true);

	private const int samples = 256;

	private const int channel = 0;

	private static float[] waveData = new float[256];

	private bool waitDelay;

	private SoundStreamStatus Status => status;

	public AudioSource AudioSource { get; private set; }

	private AudioSource AudioSourceForIntroLoop { get; set; }

	private AudioSource Audio0 { get; set; }

	private AudioSource Audio1 { get; set; }

	internal SoundData Data { get; private set; }

	private SoundAudioPlayer Player { get; set; }

	internal bool IsLoading { get; private set; }

	internal bool EnableSave
	{
		get
		{
			SoundStreamStatus soundStreamStatus = Status;
			if ((uint)(soundStreamStatus - 1) <= 1u || soundStreamStatus == SoundStreamStatus.Delay)
			{
				return Data.EnableSave;
			}
			return false;
		}
	}

	public void Init(SoundAudioPlayer player, SoundData soundData)
	{
		Player = player;
		Data = soundData;
		Audio0 = gameObject.AddComponent<AudioSource>();
		Audio0.playOnAwake = false;
		if (Data.EnableIntroLoop)
		{
			Audio1 = gameObject.AddComponent<AudioSource>();
			Audio1.playOnAwake = false;
			Audio1.clip = Data.Clip;
			Audio1.loop = false;
		}
		AudioSource = Audio0;
		AudioSource.clip = Data.Clip;
		AudioSource.loop = Data.IsLoop && !Data.EnableIntroLoop;
		if (Data.File != null)
		{
			Data.File.AddReferenceComponent(gameObject);
		}
	}

	private void OnDestroy()
	{
		Player.Remove(this);
	}

	internal void Play(float fadeInTime, float delay = 0f)
	{
		StartCoroutine(CoWaitDelay(fadeInTime, delay));
	}

	[IteratorStateMachine(typeof(_003CCoWaitDelay_003Ed__38))]
	private IEnumerator CoWaitDelay(float fadeInTime, float delay)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoWaitDelay_003Ed__38(0)
		{
			_003C_003E4__this = this,
			fadeInTime = fadeInTime,
			delay = delay
		};
	}

	private void PlaySub(float fadeInTime)
	{
		float volume = GetVolume();
		AudioSource.clip = Data.Clip;
		if (Data.EnableIntroLoop)
		{
			Audio1.clip = Data.Clip;
			Audio1.volume = volume;
		}
		if (fadeInTime > 0f)
		{
			status = SoundStreamStatus.FadeIn;
			fadeValue.Init(fadeInTime, fadeValue.GetValue(), 1f);
		}
		else
		{
			status = SoundStreamStatus.Play;
			fadeValue.Init(0f, 1f, 1f);
		}
		AudioSource.volume = volume;
		if (Data.EnableIntroLoop)
		{
			AudioSource.PlayScheduled(AudioSettings.dspTime + 0.10000000149011612);
		}
		else
		{
			AudioSource.Play();
		}
	}

	public void Pause()
	{
		if (Audio0 != null)
		{
			Audio0.Pause();
		}
		if (Audio1 != null)
		{
			Audio1.Pause();
		}
	}

	public void Resume()
	{
		if (Audio0 != null)
		{
			Audio0.UnPause();
		}
		if (Audio1 != null)
		{
			Audio1.UnPause();
		}
	}

	public void End()
	{
		if (Audio0 != null)
		{
			Audio0.Stop();
		}
		if (Audio1 != null)
		{
			Audio1.Stop();
		}
		UnityEngine.Object.Destroy(gameObject);
	}

	private void EndFadeOut()
	{
		End();
	}

	public bool IsEqualClip(AudioClip clip)
	{
		if (AudioSource != null)
		{
			return AudioSource.clip == clip;
		}
		return false;
	}

	public bool IsPlaying(AudioClip clip)
	{
		if (IsEqualClip(clip) && IsPlaying())
		{
			return status == SoundStreamStatus.Play;
		}
		return false;
	}

	public bool IsPlaying()
	{
		SoundStreamStatus soundStreamStatus = status;
		if ((uint)(soundStreamStatus - 1) <= 1u)
		{
			return true;
		}
		return false;
	}

	public bool IsWaitingDelay()
	{
		return waitDelay;
	}

	public void ClearWaitingTime()
	{
		waitDelay = false;
	}

	public bool IsPlayingLoop()
	{
		if (IsPlaying())
		{
			return Data.IsLoop;
		}
		return false;
	}

	public void FadeOut(float fadeTime)
	{
		if (fadeTime > 0f && IsPlaying())
		{
			status = SoundStreamStatus.FadeOut;
			fadeValue.Init(fadeTime, fadeValue.GetValue(), 0f);
		}
		else
		{
			EndFadeOut();
		}
	}

	private void Update()
	{
		switch (status)
		{
		case SoundStreamStatus.Play:
			IntroUpdate();
			UpdatePlay();
			break;
		case SoundStreamStatus.FadeIn:
			IntroUpdate();
			UpdateFadeIn();
			break;
		case SoundStreamStatus.FadeOut:
			IntroUpdate();
			UpdateFadeOut();
			break;
		}
	}

	private void IntroUpdate()
	{
		if (!Data.EnableIntroLoop)
		{
			return;
		}
		if (AudioSourceForIntroLoop == null && AudioSource.time > 0f)
		{
			SetNextIntroLoop();
		}
		if (IsEndCurrentAudio())
		{
			AudioSource = AudioSourceForIntroLoop;
			if (AudioSource != null && !AudioSource.isPlaying)
			{
				AudioSource.Play();
			}
			SetNextIntroLoop();
		}
	}

	private void SetNextIntroLoop()
	{
		AudioSourceForIntroLoop = ((AudioSource == Audio0) ? Audio1 : Audio0);
		AudioSourceForIntroLoop.Stop();
		AudioSourceForIntroLoop.time = Data.IntroTime;
		if (AudioSource != null && AudioSource.clip != null)
		{
			float num = Mathf.Max(0f, AudioSource.clip.length - AudioSource.time);
			AudioSourceForIntroLoop.PlayScheduled(AudioSettings.dspTime + (double)num);
		}
	}

	private bool IsEndCurrentAudio()
	{
		if (AudioSource == null)
		{
			return false;
		}
		if (AudioSource.isPlaying)
		{
			return false;
		}
		if (AudioSource.clip.length - AudioSource.time < 0.001f)
		{
			return true;
		}
		if (Mathf.Approximately(AudioSource.time, 0f) || Mathf.Approximately(AudioSource.time, Data.IntroTime))
		{
			return true;
		}
		return false;
	}

	private void UpdatePlay()
	{
		if (!Data.IsLoop && IsEndCurrentAudio())
		{
			EndFadeOut();
		}
	}

	private void UpdateFadeIn()
	{
		fadeValue.IncTime();
		if (fadeValue.IsEnd())
		{
			status = SoundStreamStatus.Play;
		}
	}

	private void UpdateFadeOut()
	{
		fadeValue.IncTime();
		if (fadeValue.IsEnd())
		{
			EndFadeOut();
		}
	}

	private void LateUpdate()
	{
		if (AudioSource == null)
		{
			return;
		}
		float volume = GetVolume();
		if (!Mathf.Approximately(volume, AudioSource.volume))
		{
			if (Audio0 != null)
			{
				Audio0.volume = volume;
			}
			if (Audio1 != null)
			{
				Audio1.volume = volume;
			}
		}
	}

	private float GetVolume()
	{
		return fadeValue.GetValue() * Data.Volume * Player.Group.GetVolume(Data.Tag);
	}

	public float GetSamplesVolume()
	{
		if (AudioSource.isPlaying)
		{
			return GetSamplesVolume(AudioSource);
		}
		return 0f;
	}

	private float GetSamplesVolume(AudioSource audio)
	{
		audio.GetOutputData(waveData, 0);
		float num = 0f;
		float[] array = waveData;
		foreach (float f in array)
		{
			num += Mathf.Abs(f);
		}
		return num / 256f;
	}
}
