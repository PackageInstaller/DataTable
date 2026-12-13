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

	public void PlaySoundEvent(string _1, AudioType _1 = AudioType.Sound, int _1 = 0, uint _1 = 0u, Action _1 = null)
	{
		if (!m_disablePlaySoundGlobally && IsWwiseAudioManagerValid())
		{
			switch (_1)
			{
			case AudioType.Sound:
				WwiseAudioManager.PlaySound(_1, Application.isPlaying ? gameObject : null, _1, _1, _1);
				break;
			case AudioType.BGMusic:
				WwiseAudioManager.PlayBackGroundMusic(_1);
				break;
			case AudioType.NpcSpeech:
				WwiseAudioManager.PlayVoice(_1, Application.isPlaying ? gameObject : null, _1, _1);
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

	public void Stop(string _1, AudioType _1 = AudioType.Sound, int _1 = -1)
	{
		if (IsWwiseAudioManagerValid())
		{
			if (string.IsNullOrEmpty(_1))
			{
				StopAll(_1);
			}
			switch (_1)
			{
			case AudioType.Sound:
			case AudioType.NpcSpeech:
				WwiseAudioManager.StopSound(_1, Application.isPlaying ? gameObject : null, _1);
				break;
			case AudioType.BGMusic:
				WwiseAudioManager.StopAudio(AudioType.BGMusic);
				break;
			case AudioType.PlayerVoice:
				break;
			}
		}
	}

	public void SetVolume(float _1)
	{
		if (IsWwiseAudioManagerValid())
		{
			WwiseAudioManager.SetGameObjectVolume(gameObject, _1);
		}
	}

	public bool SetSwitch(string _1, string _1)
	{
		if (!IsWwiseAudioManagerValid())
		{
			return false;
		}
		return WwiseAudioManager.SetSwitch(_1, _1, gameObject);
	}

	public void SetRTPC(string _1, float _1)
	{
		if (IsWwiseAudioManagerValid())
		{
			WwiseAudioManager.SetSoundParameter(_1, _1, gameObject);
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

	private void StopAll(int _1 = -1)
	{
		if (IsWwiseAudioManagerValid())
		{
			if (Application.isPlaying)
			{
				WwiseAudioManager.StopSound("", gameObject, (_1 == -1) ? m_stopTransitionTime : _1);
			}
			else if (!string.IsNullOrEmpty(SoundName))
			{
				WwiseAudioManager.StopSound(SoundName, null, (_1 == -1) ? m_stopTransitionTime : _1);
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
