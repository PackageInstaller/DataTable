using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime;

public class AudioManager4Wwise : IWwiseAudioManager, IAudioManager, ITickable
{
	private WwiseProvider m_wwiseProvider;

	public static AudioManager4Wwise Instance { get; private set; }

	private static List<AudioSettings.AudioBusTypeMap> WwiseAudioBusTypeMaps
	{
		get
		{
			List<AudioSettings.AudioBusTypeMap> wwiseAudioBusTypeMaps = GameManager.Instance.GameClientSetting.AudioSetting.WwiseAudioBusTypeMaps;
			if (wwiseAudioBusTypeMaps == null)
			{
				Debug.LogError("AudioManager4Wwise: Error: 无法在GameClientSetting中找到Wwise声音类型总线名称设置.");
			}
			return wwiseAudioBusTypeMaps;
		}
	}

	private AudioManager4Wwise()
	{
	}

	public static AudioManager4Wwise CreateAudioManager()
	{
		if (Instance == null)
		{
			Instance = new AudioManager4Wwise();
		}
		return Instance;
	}

	public void SetProvider(WwiseProvider _1)
	{
		m_wwiseProvider = _1;
	}

	public WwiseProvider GetProvider()
	{
		return m_wwiseProvider;
	}

	public void Tick()
	{
		m_wwiseProvider.Tick();
	}

	public bool Initlize()
	{
		Debug.Log("AudioManager4Wwise: AudioManager4Wwise Initialize.");
		return true;
	}

	public void Uninitlize()
	{
		m_wwiseProvider.UnInit();
	}

	public IEnumerator Start(Action<bool> _1, params object[] _1)
	{
		yield return null;
		m_wwiseProvider.Init();
		_1?.Invoke(obj: true);
	}

	public void SetVolumeToZero(bool _1, bool _1, bool _1, bool _1)
	{
		SetMuteState(_1, _1, _1, _1);
	}

	public void SetMuteState(bool _1, bool _1, bool _1, bool _1)
	{
		if (WwiseAudioBusTypeMaps == null)
		{
			return;
		}
		foreach (AudioSettings.AudioBusTypeMap wwiseAudioBusTypeMap in WwiseAudioBusTypeMaps)
		{
			if (!string.IsNullOrEmpty(wwiseAudioBusTypeMap.WwiseAudioBusName))
			{
				switch (wwiseAudioBusTypeMap.AudioType)
				{
				case "Sound":
					PlaySound(string.Format(_1 ? "Mute{0}" : "Unmute{0}", wwiseAudioBusTypeMap.WwiseAudioBusName), (GameObject)null, 0, 0u, (Action)null);
					break;
				case "NpcSpeech":
					PlaySound(string.Format(_1 ? "Mute{0}" : "Unmute{0}", wwiseAudioBusTypeMap.WwiseAudioBusName), (GameObject)null, 0, 0u, (Action)null);
					break;
				case "BGMusic":
					PlaySound(string.Format(_1 ? "Mute{0}" : "Unmute{0}", wwiseAudioBusTypeMap.WwiseAudioBusName), (GameObject)null, 0, 0u, (Action)null);
					break;
				}
			}
		}
	}

	public void SetVolume(AudioType _1, float _1)
	{
		if (WwiseAudioBusTypeMaps == null)
		{
			return;
		}
		foreach (AudioSettings.AudioBusTypeMap wwiseAudioBusTypeMap in WwiseAudioBusTypeMaps)
		{
			if (!string.IsNullOrEmpty(wwiseAudioBusTypeMap.WwiseAudioBusName) && ParseAudioType(wwiseAudioBusTypeMap.AudioType) == _1)
			{
				string text = $"RTPC_{wwiseAudioBusTypeMap.WwiseAudioBusName}Volume";
				SetSoundParameter(text, _1);
				break;
			}
		}
	}

	private AudioType ParseAudioType(string _1)
	{
		return _1 switch
		{
			"Sound" => AudioType.Sound, 
			"NpcSpeech" => AudioType.NpcSpeech, 
			"PlayerVoice" => AudioType.PlayerVoice, 
			"BGMusic" => AudioType.BGMusic, 
			_ => AudioType.Sound, 
		};
	}

	public void PlayBackGroundMusic(string _1, bool _1 = true)
	{
		m_wwiseProvider.PlayMusic(_1);
	}

	public void PlaySpeech(string _1, float _1 = 1f, Action _1 = null)
	{
		m_wwiseProvider.PlayVoice(_1, null, _1);
	}

	public void PlayPlayerVoice(AudioClip _1, float _1 = 1f)
	{
	}

	public void PlaySound(string _1, object _1, PlaySoundOption _1, bool _1 = false, float _1 = 1f)
	{
		m_wwiseProvider.PlaySound(_1, (GameObject)null, 0, 0u, (Action)null);
	}

	public void StopAudio(AudioType _1, string _1 = "")
	{
		m_wwiseProvider.StopAudio(_1, _1);
	}

	public void StopAll()
	{
		m_wwiseProvider.StopAll();
	}

	public bool IsAudioPlaying(AudioType _1, string _1 = null)
	{
		return m_wwiseProvider.IsAudioPlaying(_1, _1);
	}

	public void SetSoundParameter(string _1, float _1, GameObject _1 = null)
	{
		m_wwiseProvider.SetRTPC(_1, _1, _1);
	}

	public void ClearSpeechCache()
	{
	}

	public void SetLocalization(string _1)
	{
		m_wwiseProvider.SetLocalization(_1);
	}

	public void EnableAudioPlugin(bool _1)
	{
	}

	public uint PlaySound(string _1, GameObject _1 = null, int _1 = 0, uint _1 = 0u, Action _1 = null)
	{
		return m_wwiseProvider.PlaySound(_1, _1, _1, _1, _1);
	}

	public uint PlaySound(string _1, GameObject _1 = null, int _1 = 0, uint _1 = 0u, AkCallbackManager.EventCallback _1 = null)
	{
		return m_wwiseProvider.PlaySound(_1, _1, _1, _1, _1);
	}

	public bool ExecuteActionOnPlayingID(AkActionOnEventType _1, uint _1, int _1 = 0)
	{
		return m_wwiseProvider.ExecuteActionOnPlayingID(_1, _1, _1);
	}

	public float GetEventLength(string _1)
	{
		return m_wwiseProvider.GetEventLength(_1);
	}

	public void StopSound(string _1, GameObject _1 = null, int _1 = 0)
	{
		m_wwiseProvider.StopSound(_1, _1, _1);
	}

	public void StopPlayingID(uint _1, int _1 = 0)
	{
		m_wwiseProvider.StopPlayingID(_1, _1);
	}

	public uint PlayVoice(string _1, GameObject _1 = null, Action _1 = null, int _1 = 0)
	{
		return m_wwiseProvider.PlayVoice(_1, _1, _1, _1);
	}

	public uint PlayVoice(string _1, GameObject _1 = null, uint _1 = 0u, AkCallbackManager.EventCallback _1 = null, int _1 = 0)
	{
		return m_wwiseProvider.PlayVoice(_1, _1, _1, _1, _1);
	}

	public bool SetSwitch(string _1, string _1, GameObject _1 = null)
	{
		return m_wwiseProvider.SetSwitch(_1, _1, _1);
	}

	public bool SetState(string _1, string _1)
	{
		return m_wwiseProvider.SetState(_1, _1);
	}

	public uint PlayUISound(string _1, GameObject _1 = null)
	{
		return m_wwiseProvider.PlayUISound(_1, _1);
	}

	public void UpdateAudioListenerLocation(Vector3 _1, Quaternion _1)
	{
		m_wwiseProvider.UpdateAudioListenerLocation(_1, _1);
	}

	public void PlayBGMPlayListFromBeginning()
	{
		m_wwiseProvider.PlayBGMPlayListFromBeginning();
	}

	public bool SetGameObjectVolume(GameObject _1, float _1)
	{
		return m_wwiseProvider.SetGameObjectVolume(_1, _1);
	}
}
