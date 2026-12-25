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

	public IEnumerator Start(Action<bool> p1, params object[] p2)
	{
		string text = (string)p2[0];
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
			yield return CreateMainAudioMixer(p1, text);
		}
		else
		{
			p1(obj: true);
		}
	}

	public void EnableDefaultAudioListener(bool p1)
	{
		if (MainAudioListener != null)
		{
			MainAudioListener.enabled = p1;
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

	private float GetRealSoundAudioSourceVolume(float p1)
	{
		if (m_mainAudioMixer != null)
		{
			return p1;
		}
		return m_soundVolume * p1;
	}

	private float GetPlayerVoiceAudioSourceVolume(float p1)
	{
		if (m_mainAudioMixer != null)
		{
			return p1;
		}
		return m_playerVoiceVolume * p1;
	}

	private void PlaySoundIndependently(string p1, AudioClip p2 = null, bool p3 = false, float p4 = 1f)
	{
		if (m_muteSound)
		{
			return;
		}
		if (p2 != null)
		{
			m_soundAudioSource.PlayOneShot(p2, GetRealSoundAudioSourceVolume(p4));
		}
		else if (!string.IsNullOrEmpty(p1))
		{
			IEnumerator p5 = ResourceManager.Instance.LoadAsset(p1, (string text, AudioClip clip) =>
			{
				m_soundAudioSource.PlayOneShot(clip, GetRealSoundAudioSourceVolume(p4));
			});
			m_corutineHelper.StartCorutine(p5);
		}
	}

	private void PlaySoundDodgeSame(string p1, AudioClip p2 = null, bool p3 = false, float p4 = 1f)
	{
	}

	private void PlaySoundReplaceSame(string p1, AudioClip p2 = null, bool p3 = false, float p4 = 1f)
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

	public void SetVolumeToZero(bool p1, bool p2, bool p3, bool p4)
	{
		m_muteSpeech = p4;
		m_mutePlayerVoice = p3;
		m_muteSound = p2;
		m_muteBackGroundMusic = p1;
		if (m_mainAudioMixer != null)
		{
			SetMuteByAudioMixer();
		}
		else
		{
			SetMuteByAudioSource();
		}
	}

	public void SetMuteState(bool p1, bool p2, bool p3, bool p4)
	{
		m_backGroundAudioSource1.enabled = !p1;
		m_backGroundAudioSource2.enabled = !p1;
		m_soundAudioSource.enabled = !p2;
		m_playerVoiceAudioSource.enabled = !p3;
		m_speechAudioSource.enabled = !p4;
	}

	public void SetVolume(AudioType p1, float p2)
	{
		switch (p1)
		{
		case AudioType.NpcSpeech:
			m_speechVolume = p2;
			break;
		case AudioType.PlayerVoice:
			m_playerVoiceVolume = p2;
			break;
		case AudioType.Sound:
			m_soundVolume = p2;
			break;
		case AudioType.BGMusic:
			m_backGroundMusicVolume = p2;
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

	public void PlayBackGroundMusic(string p1, bool p2)
	{
		if (string.IsNullOrEmpty(p1))
		{
			Debug.LogError("AudioManager4Unity.PlayBackGroundMusic failed!, music name is empty!");
			return;
		}
		if (m_currBackGroundAudioSource == null)
		{
			m_currBackGroundAudioSource = m_backGroundAudioSource1;
			m_oldBackGroundAudioSource = m_backGroundAudioSource2;
		}
		IEnumerator p3 = ResourceManager.Instance.LoadAsset(p1, (string text, AudioClip audioClip) =>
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
		m_corutineHelper.StartCorutine(p3);
	}

	public void PlaySound(string p1, object p2, PlaySoundOption p3, bool p4 = false, float p5 = 1f)
	{
		switch (p3)
		{
		case PlaySoundOption.Immediately:
			PlaySoundIndependently(p1, p2 as AudioClip, p4, p5);
			break;
		case PlaySoundOption.DodgeSameSound:
			PlaySoundDodgeSame(p1, p2 as AudioClip, p4, p5);
			break;
		case PlaySoundOption.ReplaceSameSound:
			PlaySoundReplaceSame(p1, p2 as AudioClip, p4, p5);
			break;
		}
	}

	public void StopAudio(AudioType p1, string p2 = null)
	{
		switch (p1)
		{
		case AudioType.Sound:
			if (!string.IsNullOrEmpty(p2))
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
			if (!string.IsNullOrEmpty(p2))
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

	public void PlaySpeech(string p1, float p2 = 1f, Action p3 = null)
	{
		if (m_muteSpeech || string.IsNullOrEmpty(p1))
		{
			return;
		}
		SetVolume(AudioType.NpcSpeech, p2);
		IEnumerator p4 = ResourceManager.Instance.LoadAsset(p1, (string text, AudioClip audioClip) =>
		{
			if (audioClip != null)
			{
				m_speechAudioSource.clip = audioClip;
				m_speechAudioSource.Play();
			}
		});
		m_corutineHelper.StartCorutine(p4);
	}

	public void PlayPlayerVoice(AudioClip p1, float p2 = 1f)
	{
		if (!m_mutePlayerVoice && !(p1 == null))
		{
			m_playerVoiceAudioSource.PlayOneShot(p1, GetPlayerVoiceAudioSourceVolume(p2));
		}
	}

	public bool IsAudioPlaying(AudioType p1, string p2 = null)
	{
		switch (p1)
		{
		case AudioType.BGMusic:
			return m_currBackGroundAudioSource.isPlaying;
		case AudioType.NpcSpeech:
			if (string.IsNullOrEmpty(p2))
			{
				return m_speechAudioSource.isPlaying;
			}
			return false;
		case AudioType.PlayerVoice:
			return m_playerVoiceAudioSource.isPlaying;
		case AudioType.Sound:
			if (string.IsNullOrEmpty(p2))
			{
				return m_soundAudioSource.isPlaying;
			}
			return false;
		default:
			return false;
		}
	}

	public void SetSoundParameter(string p1, float p2, GameObject p3 = null)
	{
	}

	public void ClearSpeechCache()
	{
		Debug.Log("AudioManager4Unity::ClearSpeechSheetDesc");
	}

	public void SetLocalization(string p1)
	{
		Debug.Log("AudioManager4Unity::SetLocalization - " + p1);
	}

	public void EnableAudioPlugin(bool p1)
	{
		Debug.Log("AudioManager4Unity::EnableAudioPlugin - " + p1);
	}

	private IEnumerator CreateMainAudioMixer(Action<bool> p1, string p2)
	{
		yield return ResourceManager.Instance.LoadAsset(p2, (string text, AudioMixer audioMixer) =>
		{
			if (audioMixer == null)
			{
				Debug.LogError($"AudioManager.Start load AudioMixer fail path={p2}");
				p1(obj: false);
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
			p1(obj: true);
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

	private float TransformNormalizeVolumeToRealAudioMixerGroupVolume(float p1)
	{
		float num = 100f * p1 - 80f;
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

	private AudioMixerGroup GetAudioMixerGroupBySubPathName(AudioMixer p1, string p2)
	{
		AudioMixerGroup[] array = p1.FindMatchingGroups(p2);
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
