using System;
using System.Collections;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime;

[ExecuteInEditMode]
public class WwiseAudioHelper : MonoBehaviour, IAudioHelper
{
	private static bool m_disablePlaySoundGlobally;

	public string m_uniqueName;

	public WwiseEventReference m_eventReference;

	public AudioType m_audioType;

	public bool m_playOnStart;

	public bool m_playOnEnable = true;

	public bool m_stopOnDisable = true;

	public int m_audioSeekTime;

	[SerializeField]
	private int m_playDelayTime;

	[SerializeField]
	private int m_stopTransitionTime = 1000;

	private bool m_isApplicationQuitting;

	public bool StopOnDisable
	{
		get
		{
			return m_stopOnDisable;
		}
		set
		{
			m_stopOnDisable = value;
		}
	}

	public AudioType AudioType
	{
		get
		{
			return m_audioType;
		}
		set
		{
			m_audioType = value;
		}
	}

	public string SoundName
	{
		get
		{
			if (!(m_eventReference != null))
			{
				return m_uniqueName;
			}
			return m_eventReference.DisplayName;
		}
		set
		{
		}
	}

	public float Delay
	{
		get
		{
			return (float)m_playDelayTime / 1000f;
		}
		set
		{
			m_playDelayTime = (int)(value * 1000f);
		}
	}

	private static IWwiseAudioManager WwiseAudioManager => AudioManager4Wwise.Instance;

	public static bool DisablePlaySoundGlobally
	{
		set
		{
			m_disablePlaySoundGlobally = value;
		}
	}

	public void Play()
	{
		if (gameObject.activeInHierarchy && !string.IsNullOrEmpty(SoundName))
		{
			if (Delay < 0.0001f)
			{
				PlaySoundEvent(SoundName, m_audioType, m_audioSeekTime);
			}
			else
			{
				StartCoroutine(PlayWithDelay());
			}
		}
	}

	public void PlaySoundEvent(string p1, AudioType p2 = AudioType.Sound, int p3 = 0, uint p4 = 0u, Action p5 = null)
	{
		if (!m_disablePlaySoundGlobally && IsWwiseAudioManagerValid())
		{
			switch (p2)
			{
			case AudioType.Sound:
				WwiseAudioManager.PlaySound(p1, Application.isPlaying ? gameObject : null, p3, p4, p5);
				break;
			case AudioType.BGMusic:
				WwiseAudioManager.PlayBackGroundMusic(p1);
				break;
			case AudioType.NpcSpeech:
				WwiseAudioManager.PlayVoice(p1, Application.isPlaying ? gameObject : null, p5, p3);
				break;
			case AudioType.PlayerVoice:
				break;
			}
		}
	}

	public void Stop()
	{
		if (IsWwiseAudioManagerValid())
		{
			WwiseAudioManager.StopSound(SoundName, Application.isPlaying ? gameObject : null, m_stopTransitionTime);
		}
	}

	public void Stop(string p1, AudioType p2 = AudioType.Sound, int p3 = -1)
	{
		if (IsWwiseAudioManagerValid())
		{
			if (string.IsNullOrEmpty(p1))
			{
				StopAll(p3);
			}
			switch (p2)
			{
			case AudioType.Sound:
			case AudioType.NpcSpeech:
				WwiseAudioManager.StopSound(p1, Application.isPlaying ? gameObject : null, p3);
				break;
			case AudioType.BGMusic:
				WwiseAudioManager.StopAudio(AudioType.BGMusic);
				break;
			case AudioType.PlayerVoice:
				break;
			}
		}
	}

	public void SetVolume(float p1)
	{
		if (IsWwiseAudioManagerValid())
		{
			WwiseAudioManager.SetGameObjectVolume(gameObject, p1);
		}
	}

	public bool SetSwitch(string p1, string p2)
	{
		if (!IsWwiseAudioManagerValid())
		{
			return false;
		}
		return WwiseAudioManager.SetSwitch(p1, p2, gameObject);
	}

	public void SetRTPC(string p1, float p2)
	{
		if (IsWwiseAudioManagerValid())
		{
			WwiseAudioManager.SetSoundParameter(p1, p2, gameObject);
		}
	}

	private bool IsWwiseAudioManagerValid()
	{
		return WwiseAudioManager != null;
	}

	private IEnumerator PlayWithDelay()
	{
		if (Delay > 0f)
		{
			yield return new WaitForSeconds(Delay);
		}
		PlaySoundEvent(SoundName, m_audioType, m_audioSeekTime);
	}

	private void StopAll(int p1 = -1)
	{
		if (IsWwiseAudioManagerValid())
		{
			if (Application.isPlaying)
			{
				WwiseAudioManager.StopSound("", gameObject, (p1 == -1) ? m_stopTransitionTime : p1);
			}
			else if (!string.IsNullOrEmpty(SoundName))
			{
				WwiseAudioManager.StopSound(SoundName, null, (p1 == -1) ? m_stopTransitionTime : p1);
			}
		}
	}

	private void Start()
	{
		if (m_playOnStart)
		{
			Play();
		}
	}

	private void OnEnable()
	{
		if (m_playOnEnable)
		{
			Play();
		}
	}

	private void OnDisable()
	{
		if (!m_isApplicationQuitting && m_stopOnDisable)
		{
			StopAll();
		}
	}

	private void OnDestroy()
	{
		if (!m_isApplicationQuitting && IsWwiseAudioManagerValid())
		{
			StopAll();
		}
	}

	private void OnApplicationQuit()
	{
		m_isApplicationQuitting = true;
	}
}
