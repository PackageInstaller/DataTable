using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.Utils;
using UnityEngine;
using UnityEngine.Audio;

namespace BlackJack.BJFramework.Runtime;

public class AudioManager4Unity : IAudioManager, ITickable
{
	private static AudioManager4Unity m_instance;

	private readonly TinyCorutineHelper m_corutineHelper = new TinyCorutineHelper();

	private GameObject m_audioRoot;

	private AudioSource m_backGroundAudioSource1;

	private AudioSource m_backGroundAudioSource2;

	private AudioSource m_currBackGroundAudioSource;

	private AudioSource m_oldBackGroundAudioSource;

	private DateTime? m_bgmSwapTime;

	private AudioSource m_soundAudioSource;

	private AudioSource m_playerVoiceAudioSource;

	private AudioSource m_speechAudioSource;

	private AudioMixer m_mainAudioMixer;

	private AudioListener m_mainAudioListener;

	private bool m_muteBackGroundMusic;

	private bool m_muteSound;

	private bool m_mutePlayerVoice;

	private bool m_muteSpeech;

	private float m_backGroundMusicVolume;

	private float m_soundVolume;

	private float m_playerVoiceVolume;

	private float m_speechVolume;

	private const float BGMSwapTime = 1f;

	public static AudioManager4Unity Instance => m_instance;

	private AudioListener MainAudioListener
	{
		get
		{
			if (m_mainAudioListener == null)
			{
				m_mainAudioListener = m_audioRoot.GetComponent<AudioListener>();
			}
			return m_mainAudioListener;
		}
	}

	public static AudioManager4Unity CreateAudioManager()
	{
		if (m_instance == null)
		{
			m_instance = new AudioManager4Unity();
		}
		return m_instance;
	}

	public IEnumerator Start(Action<bool> _1, params object[] _1)
	{
		string text = (string)_1[0];
		Debug.Log("AudioManager.Start");
		m_audioRoot = new GameObject("AudioRoot", typeof(AudioSource), typeof(AudioListener));
		m_backGroundAudioSource1 = m_audioRoot.GetComponent<AudioSource>();
		m_backGroundAudioSource1.playOnAwake = false;
		m_backGroundAudioSource1.loop = true;
		m_backGroundAudioSource2 = m_audioRoot.AddComponent<AudioSource>();
		m_backGroundAudioSource2.playOnAwake = false;
		m_backGroundAudioSource2.loop = true;
		m_soundAudioSource = m_audioRoot.AddComponent<AudioSource>();
		m_soundAudioSource.loop = false;
		m_soundAudioSource.playOnAwake = false;
		m_playerVoiceAudioSource = m_audioRoot.AddComponent<AudioSource>();
		m_playerVoiceAudioSource.loop = false;
		m_playerVoiceAudioSource.playOnAwake = false;
		m_speechAudioSource = m_audioRoot.AddComponent<AudioSource>();
		m_speechAudioSource.loop = false;
		m_speechAudioSource.playOnAwake = false;
		if (!string.IsNullOrEmpty(text))
		{
			yield return CreateMainAudioMixer(_1, text);
		}
		else
		{
			_1(obj: true);
		}
	}

	public void EnableDefaultAudioListener(bool _1)
	{
		if (MainAudioListener != null)
		{
			MainAudioListener.enabled = _1;
		}
	}

	public void Tick()
	{
		m_corutineHelper.Tick();
		if (m_muteBackGroundMusic || !(m_currBackGroundAudioSource != null) || !m_oldBackGroundAudioSource || !m_bgmSwapTime.HasValue)
		{
			return;
		}
		float num = ((m_mainAudioMixer == null) ? m_backGroundMusicVolume : 1f);
		double num2 = (DateTime.Now - m_bgmSwapTime.Value).TotalSeconds / 1.0;
		num2 = ((num2 < 0.0) ? 0.0 : num2);
		num2 = ((num2 > 1.0) ? 1.0 : num2);
		if (m_currBackGroundAudioSource.volume < num)
		{
			m_currBackGroundAudioSource.volume = num * (float)num2;
		}
		if (m_oldBackGroundAudioSource.volume > 0f)
		{
			m_oldBackGroundAudioSource.volume = num * (1f - (float)num2);
			if (m_oldBackGroundAudioSource.volume <= 0f)
			{
				m_oldBackGroundAudioSource.Stop();
				m_oldBackGroundAudioSource.clip = null;
			}
		}
	}

	private AudioManager4Unity()
	{
	}

	private float GetRealSoundAudioSourceVolume(float _1)
	{
		if (m_mainAudioMixer != null)
		{
			return _1;
		}
		return m_soundVolume * _1;
	}

	private float GetPlayerVoiceAudioSourceVolume(float _1)
	{
		if (m_mainAudioMixer != null)
		{
			return _1;
		}
		return m_playerVoiceVolume * _1;
	}

	private void PlaySoundIndependently(string _1, AudioClip _1 = null, bool _1 = false, float _1 = 1f)
	{
		if (m_muteSound)
		{
			return;
		}
		if (_1 != null)
		{
			m_soundAudioSource.PlayOneShot(_1, GetRealSoundAudioSourceVolume(_1));
		}
		else if (!string.IsNullOrEmpty(_1))
		{
			IEnumerator enumerator = ResourceManager.Instance.LoadAsset(_1, (string text, AudioClip clip) =>
			{
				m_soundAudioSource.PlayOneShot(clip, GetRealSoundAudioSourceVolume(_1));
			});
			m_corutineHelper.StartCorutine(enumerator);
		}
	}

	private void PlaySoundDodgeSame(string _1, AudioClip _1 = null, bool _1 = false, float _1 = 1f)
	{
	}

	private void PlaySoundReplaceSame(string _1, AudioClip _1 = null, bool _1 = false, float _1 = 1f)
	{
	}

	public bool Initlize()
	{
		Debug.Log("AudioManager.Initlize start");
		return true;
	}

	public void Uninitlize()
	{
		Debug.Log("AudioManager.Uninitlize");
		StopAll();
	}

	public void StopAll()
	{
		if (m_mainAudioMixer != null)
		{
			StopAllByAudioMixer();
		}
		else
		{
			StopAllByAudioSource();
		}
		m_corutineHelper.CancelAll();
	}

	public void SetVolumeToZero(bool _1, bool _1, bool _1, bool _1)
	{
		m_muteSpeech = _1;
		m_mutePlayerVoice = _1;
		m_muteSound = _1;
		m_muteBackGroundMusic = _1;
		if (m_mainAudioMixer != null)
		{
			SetMuteByAudioMixer();
		}
		else
		{
			SetMuteByAudioSource();
		}
	}

	public void SetMuteState(bool _1, bool _1, bool _1, bool _1)
	{
		m_backGroundAudioSource1.enabled = !_1;
		m_backGroundAudioSource2.enabled = !_1;
		m_soundAudioSource.enabled = !_1;
		m_playerVoiceAudioSource.enabled = !_1;
		m_speechAudioSource.enabled = !_1;
	}

	public void SetVolume(AudioType _1, float _1)
	{
		switch (_1)
		{
		case AudioType.NpcSpeech:
			m_speechVolume = _1;
			break;
		case AudioType.PlayerVoice:
			m_playerVoiceVolume = _1;
			break;
		case AudioType.Sound:
			m_soundVolume = _1;
			break;
		case AudioType.BGMusic:
			m_backGroundMusicVolume = _1;
			break;
		}
		if (m_mainAudioMixer != null)
		{
			SetVolumeByAudioMixer();
		}
		else
		{
			SetVolumeByAudioSource();
		}
	}

	public void PlayBackGroundMusic(string _1, bool _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			Debug.LogError("AudioManager4Unity.PlayBackGroundMusic failed!, music name is empty!");
			return;
		}
		if (m_currBackGroundAudioSource == null)
		{
			m_currBackGroundAudioSource = m_backGroundAudioSource1;
			m_oldBackGroundAudioSource = m_backGroundAudioSource2;
		}
		IEnumerator enumerator = ResourceManager.Instance.LoadAsset(_1, (string text, AudioClip audioClip) =>
		{
			if (audioClip != null)
			{
				if (m_currBackGroundAudioSource == null)
				{
					m_currBackGroundAudioSource = m_backGroundAudioSource1;
				}
				if (m_currBackGroundAudioSource.clip != audioClip)
				{
					m_oldBackGroundAudioSource = m_currBackGroundAudioSource;
					m_currBackGroundAudioSource = ((m_currBackGroundAudioSource == m_backGroundAudioSource1) ? m_backGroundAudioSource2 : m_backGroundAudioSource1);
					m_bgmSwapTime = DateTime.Now;
					m_currBackGroundAudioSource.clip = audioClip;
					if (!m_muteBackGroundMusic)
					{
						SetVolume(AudioType.BGMusic, m_backGroundMusicVolume);
					}
					m_currBackGroundAudioSource.volume = 0f;
					m_currBackGroundAudioSource.Play();
				}
			}
		});
		m_corutineHelper.StartCorutine(enumerator);
	}

	public void PlaySound(string _1, object _1, PlaySoundOption _1, bool _1 = false, float _1 = 1f)
	{
		switch (_1)
		{
		case PlaySoundOption.Immediately:
			PlaySoundIndependently(_1, _1 as AudioClip, _1, _1);
			break;
		case PlaySoundOption.DodgeSameSound:
			PlaySoundDodgeSame(_1, _1 as AudioClip, _1, _1);
			break;
		case PlaySoundOption.ReplaceSameSound:
			PlaySoundReplaceSame(_1, _1 as AudioClip, _1, _1);
			break;
		}
	}

	public void StopAudio(AudioType _1, string _1 = null)
	{
		switch (_1)
		{
		case AudioType.Sound:
			if (!string.IsNullOrEmpty(_1))
			{
				throw new NotImplementedException();
			}
			if (m_mainAudioMixer != null)
			{
				StopSoundByAudioMixer();
			}
			else
			{
				StopSoundByAudioSource();
			}
			break;
		case AudioType.NpcSpeech:
			if (!string.IsNullOrEmpty(_1))
			{
				throw new NotImplementedException();
			}
			if (m_mainAudioMixer != null)
			{
				StopSpeechByAudioMixer();
			}
			else
			{
				StopSpeechByAudioSource();
			}
			break;
		case AudioType.PlayerVoice:
			if (m_mainAudioMixer != null)
			{
				StopPlayerVoiceByAudioMixer();
			}
			else
			{
				StopPlayerVoiceByAudioSource();
			}
			break;
		case AudioType.BGMusic:
			if (m_mainAudioMixer != null)
			{
				StopBackGroundMusicByAudioMixer();
			}
			else
			{
				StopBackGroundMusicByAudioSource();
			}
			break;
		}
	}

	public void PlaySpeech(string _1, float _1 = 1f, Action _1 = null)
	{
		if (m_muteSpeech || string.IsNullOrEmpty(_1))
		{
			return;
		}
		SetVolume(AudioType.NpcSpeech, _1);
		IEnumerator enumerator = ResourceManager.Instance.LoadAsset(_1, (string text, AudioClip audioClip) =>
		{
			if (audioClip != null)
			{
				m_speechAudioSource.clip = audioClip;
				m_speechAudioSource.Play();
			}
		});
		m_corutineHelper.StartCorutine(enumerator);
	}

	public void PlayPlayerVoice(AudioClip _1, float _1 = 1f)
	{
		if (!m_mutePlayerVoice && !(_1 == null))
		{
			m_playerVoiceAudioSource.PlayOneShot(_1, GetPlayerVoiceAudioSourceVolume(_1));
		}
	}

	public bool IsAudioPlaying(AudioType _1, string _1 = null)
	{
		switch (_1)
		{
		case AudioType.BGMusic:
			return m_currBackGroundAudioSource.isPlaying;
		case AudioType.NpcSpeech:
			if (string.IsNullOrEmpty(_1))
			{
				return m_speechAudioSource.isPlaying;
			}
			return false;
		case AudioType.PlayerVoice:
			return m_playerVoiceAudioSource.isPlaying;
		case AudioType.Sound:
			if (string.IsNullOrEmpty(_1))
			{
				return m_soundAudioSource.isPlaying;
			}
			return false;
		default:
			return false;
		}
	}

	public void SetSoundParameter(string _1, float _1, GameObject _1 = null)
	{
	}

	public void ClearSpeechCache()
	{
		Debug.Log("AudioManager4Unity::ClearSpeechSheetDesc");
	}

	public void SetLocalization(string _1)
	{
		Debug.Log("AudioManager4Unity::SetLocalization - " + _1);
	}

	public void EnableAudioPlugin(bool _1)
	{
		Debug.Log("AudioManager4Unity::EnableAudioPlugin - " + _1);
	}

	private IEnumerator CreateMainAudioMixer(Action<bool> _1, string _1)
	{
		yield return ResourceManager.Instance.LoadAsset(_1, (string text, AudioMixer audioMixer) =>
		{
			if (audioMixer == null)
			{
				Debug.LogError($"AudioManager.Start load AudioMixer fail path={_1}");
				_1(obj: false);
			}
			m_mainAudioMixer = audioMixer;
		});
		if (m_mainAudioMixer != null)
		{
			GameClientSetting gameClientSetting = GameManager.Instance.GameClientSetting;
			AudioMixerGroup audioMixerGroupBySubPathName = GetAudioMixerGroupBySubPathName(m_mainAudioMixer, gameClientSetting.AudioSetting.AudioMixerBGMGroupSubPath);
			if (audioMixerGroupBySubPathName == null)
			{
				Debug.LogError($"AudioManager.Start find AudioMixerBGMGroup fail subpath = {gameClientSetting.AudioSetting.AudioMixerBGMGroupSubPath}");
			}
			m_backGroundAudioSource1.outputAudioMixerGroup = audioMixerGroupBySubPathName;
			m_backGroundAudioSource2.outputAudioMixerGroup = audioMixerGroupBySubPathName;
			AudioMixerGroup audioMixerGroupBySubPathName2 = GetAudioMixerGroupBySubPathName(m_mainAudioMixer, gameClientSetting.AudioSetting.AudioMixerSoundEffectGroupSubPath);
			if (audioMixerGroupBySubPathName2 == null)
			{
				Debug.LogError($"AudioManager.Start find AudioMixerSoundEffectGroup fail subpath = {gameClientSetting.AudioSetting.AudioMixerBGMGroupSubPath}");
			}
			m_soundAudioSource.outputAudioMixerGroup = audioMixerGroupBySubPathName2;
			AudioMixerGroup audioMixerGroupBySubPathName3 = GetAudioMixerGroupBySubPathName(m_mainAudioMixer, gameClientSetting.AudioSetting.AudioMixerPlayerVoiceGroupSubPath);
			if (audioMixerGroupBySubPathName3 == null)
			{
				Debug.LogError($"AudioManager.Start find AudioMixerPlayerVoiceGroup fail subpath = {gameClientSetting.AudioSetting.AudioMixerPlayerVoiceGroupSubPath}");
			}
			m_playerVoiceAudioSource.outputAudioMixerGroup = audioMixerGroupBySubPathName3;
			AudioMixerGroup audioMixerGroupBySubPathName4 = GetAudioMixerGroupBySubPathName(m_mainAudioMixer, gameClientSetting.AudioSetting.AudioMixerSpeechGroupSubPath);
			if (audioMixerGroupBySubPathName4 == null)
			{
				Debug.LogError($"AudioManager.Start find AudioMixerSpeechGroup fail subpath = {gameClientSetting.AudioSetting.AudioMixerSpeechGroupSubPath}");
			}
			m_speechAudioSource.outputAudioMixerGroup = audioMixerGroupBySubPathName4;
			_1(obj: true);
		}
	}

	private void StopAllByAudioMixer()
	{
		GameClientSetting gameClientSetting = GameManager.Instance.GameClientSetting;
		m_mainAudioMixer.SetFloat(gameClientSetting.AudioSetting.AudioMixerBGMVolumeParamName, TransformNormalizeVolumeToRealAudioMixerGroupVolume(0f));
		m_mainAudioMixer.SetFloat(gameClientSetting.AudioSetting.AudioMixerSoundEffectParamName, TransformNormalizeVolumeToRealAudioMixerGroupVolume(0f));
		m_mainAudioMixer.SetFloat(gameClientSetting.AudioSetting.AudioMixerPlayerVoiceVolumeParamName, TransformNormalizeVolumeToRealAudioMixerGroupVolume(0f));
		m_mainAudioMixer.SetFloat(gameClientSetting.AudioSetting.AudioMixerSpeechVolumeParamName, TransformNormalizeVolumeToRealAudioMixerGroupVolume(0f));
	}

	private void SetMuteByAudioMixer()
	{
		GameClientSetting gameClientSetting = GameManager.Instance.GameClientSetting;
		m_mainAudioMixer.SetFloat(gameClientSetting.AudioSetting.AudioMixerBGMVolumeParamName, m_muteBackGroundMusic ? TransformNormalizeVolumeToRealAudioMixerGroupVolume(0f) : TransformNormalizeVolumeToRealAudioMixerGroupVolume(m_backGroundMusicVolume));
		m_mainAudioMixer.SetFloat(gameClientSetting.AudioSetting.AudioMixerSoundEffectParamName, m_muteSound ? TransformNormalizeVolumeToRealAudioMixerGroupVolume(0f) : TransformNormalizeVolumeToRealAudioMixerGroupVolume(m_soundVolume));
		m_mainAudioMixer.SetFloat(gameClientSetting.AudioSetting.AudioMixerPlayerVoiceVolumeParamName, m_mutePlayerVoice ? TransformNormalizeVolumeToRealAudioMixerGroupVolume(0f) : TransformNormalizeVolumeToRealAudioMixerGroupVolume(m_soundVolume));
		m_mainAudioMixer.SetFloat(gameClientSetting.AudioSetting.AudioMixerSpeechVolumeParamName, m_muteSpeech ? TransformNormalizeVolumeToRealAudioMixerGroupVolume(0f) : TransformNormalizeVolumeToRealAudioMixerGroupVolume(m_speechVolume));
	}

	private void SetVolumeByAudioMixer()
	{
		GameClientSetting gameClientSetting = GameManager.Instance.GameClientSetting;
		m_mainAudioMixer.SetFloat(gameClientSetting.AudioSetting.AudioMixerBGMVolumeParamName, TransformNormalizeVolumeToRealAudioMixerGroupVolume(m_backGroundMusicVolume));
		m_mainAudioMixer.SetFloat(gameClientSetting.AudioSetting.AudioMixerMovieBGMVolumeParamName, TransformNormalizeVolumeToRealAudioMixerGroupVolume(m_backGroundMusicVolume));
		m_mainAudioMixer.SetFloat(gameClientSetting.AudioSetting.AudioMixerSoundEffectParamName, TransformNormalizeVolumeToRealAudioMixerGroupVolume(m_soundVolume));
		m_mainAudioMixer.SetFloat(gameClientSetting.AudioSetting.AudioMixerPlayerVoiceVolumeParamName, TransformNormalizeVolumeToRealAudioMixerGroupVolume(m_soundVolume));
		m_mainAudioMixer.SetFloat(gameClientSetting.AudioSetting.AudioMixerSpeechVolumeParamName, TransformNormalizeVolumeToRealAudioMixerGroupVolume(m_speechVolume));
	}

	private void StopBackGroundMusicByAudioMixer()
	{
		GameClientSetting gameClientSetting = GameManager.Instance.GameClientSetting;
		m_mainAudioMixer.SetFloat(gameClientSetting.AudioSetting.AudioMixerBGMVolumeParamName, TransformNormalizeVolumeToRealAudioMixerGroupVolume(0f));
	}

	private void StopSoundByAudioMixer()
	{
		GameClientSetting gameClientSetting = GameManager.Instance.GameClientSetting;
		m_mainAudioMixer.SetFloat(gameClientSetting.AudioSetting.AudioMixerSoundEffectParamName, TransformNormalizeVolumeToRealAudioMixerGroupVolume(0f));
	}

	private void StopSpeechByAudioMixer()
	{
		GameClientSetting gameClientSetting = GameManager.Instance.GameClientSetting;
		m_mainAudioMixer.SetFloat(gameClientSetting.AudioSetting.AudioMixerSpeechVolumeParamName, TransformNormalizeVolumeToRealAudioMixerGroupVolume(0f));
	}

	private void StopPlayerVoiceByAudioMixer()
	{
		GameClientSetting gameClientSetting = GameManager.Instance.GameClientSetting;
		m_mainAudioMixer.SetFloat(gameClientSetting.AudioSetting.AudioMixerPlayerVoiceVolumeParamName, TransformNormalizeVolumeToRealAudioMixerGroupVolume(0f));
	}

	private float TransformNormalizeVolumeToRealAudioMixerGroupVolume(float _1)
	{
		float num = 100f * _1 - 80f;
		if (num < -80f)
		{
			num = -80f;
		}
		if (num > 20f)
		{
			num = 20f;
		}
		return num;
	}

	private AudioMixerGroup GetAudioMixerGroupBySubPathName(AudioMixer _1, string _1)
	{
		AudioMixerGroup[] array = _1.FindMatchingGroups(_1);
		if (array != null && array.Length != 0)
		{
			return array[0];
		}
		return null;
	}

	private void StopAllByAudioSource()
	{
		if (m_currBackGroundAudioSource != null)
		{
			m_currBackGroundAudioSource.Stop();
			m_currBackGroundAudioSource.clip = null;
		}
		if (m_soundAudioSource != null)
		{
			m_soundAudioSource.Stop();
			m_soundAudioSource.clip = null;
		}
		if (m_playerVoiceAudioSource != null)
		{
			m_playerVoiceAudioSource.Stop();
			m_playerVoiceAudioSource.clip = null;
		}
		if (!(m_speechAudioSource == null))
		{
			m_speechAudioSource.Stop();
			m_speechAudioSource.clip = null;
		}
	}

	private void SetMuteByAudioSource()
	{
		m_currBackGroundAudioSource.volume = (m_muteBackGroundMusic ? 0f : m_backGroundMusicVolume);
		m_soundAudioSource.volume = (m_muteSound ? 0f : m_soundVolume);
		m_playerVoiceAudioSource.volume = (m_mutePlayerVoice ? 0f : m_playerVoiceVolume);
		m_speechAudioSource.volume = (m_muteSpeech ? 0f : m_playerVoiceVolume);
	}

	private void SetVolumeByAudioSource()
	{
		m_currBackGroundAudioSource.volume = m_backGroundMusicVolume;
		m_soundAudioSource.volume = m_soundVolume;
		m_playerVoiceAudioSource.volume = m_playerVoiceVolume;
		m_speechAudioSource.volume = m_speechVolume;
	}

	private void StopBackGroundMusicByAudioSource()
	{
		m_currBackGroundAudioSource.Stop();
		m_currBackGroundAudioSource.clip = null;
	}

	private void StopSoundByAudioSource()
	{
		m_soundAudioSource.Stop();
		m_soundAudioSource.clip = null;
	}

	private void StopSpeechByAudioSource()
	{
		m_speechAudioSource.Stop();
		m_speechAudioSource.clip = null;
	}

	private void StopPlayerVoiceByAudioSource()
	{
		m_playerVoiceAudioSource.Stop();
		m_playerVoiceAudioSource.clip = null;
	}
}
