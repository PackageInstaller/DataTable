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

	public void SetProvider(WwiseProvider p1)
	{
		m_wwiseProvider = p1;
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

	public IEnumerator Start(Action<bool> p1, params object[] p2)
	{
		yield return null;
		m_wwiseProvider.Init();
		p1?.Invoke(obj: true);
	}

	public void SetVolumeToZero(bool p1, bool p2, bool p3, bool p4)
	{
		SetMuteState(p1, p2, p3, p4);
	}

	public void SetMuteState(bool p1, bool p2, bool p3, bool p4)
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
					PlaySound(string.Format(p2 ? "Mute{0}" : "Unmute{0}", wwiseAudioBusTypeMap.WwiseAudioBusName), (GameObject)null, 0, 0u, (Action)null);
					break;
				case "NpcSpeech":
					PlaySound(string.Format(p4 ? "Mute{0}" : "Unmute{0}", wwiseAudioBusTypeMap.WwiseAudioBusName), (GameObject)null, 0, 0u, (Action)null);
					break;
				case "BGMusic":
					PlaySound(string.Format(p1 ? "Mute{0}" : "Unmute{0}", wwiseAudioBusTypeMap.WwiseAudioBusName), (GameObject)null, 0, 0u, (Action)null);
					break;
				}
			}
		}
	}

	public void SetVolume(AudioType p1, float p2)
	{
		if (WwiseAudioBusTypeMaps == null)
		{
			return;
		}
		foreach (AudioSettings.AudioBusTypeMap wwiseAudioBusTypeMap in WwiseAudioBusTypeMaps)
		{
			if (!string.IsNullOrEmpty(wwiseAudioBusTypeMap.WwiseAudioBusName) && ParseAudioType(wwiseAudioBusTypeMap.AudioType) == p1)
			{
				string p3 = $"RTPC_{wwiseAudioBusTypeMap.WwiseAudioBusName}Volume";
				SetSoundParameter(p3, p2);
				break;
			}
		}
	}

	private AudioType ParseAudioType(string p1)
	{
		return p1 switch
		{
			"Sound" => AudioType.Sound, 
			"NpcSpeech" => AudioType.NpcSpeech, 
			"PlayerVoice" => AudioType.PlayerVoice, 
			"BGMusic" => AudioType.BGMusic, 
			_ => AudioType.Sound, 
		};
	}

	public void PlayBackGroundMusic(string p1, bool p2 = true)
	{
		m_wwiseProvider.PlayMusic(p1);
	}

	public void PlaySpeech(string p1, float p2 = 1f, Action p3 = null)
	{
		m_wwiseProvider.PlayVoice(p1, null, p3);
	}

	public void PlayPlayerVoice(AudioClip p1, float p2 = 1f)
	{
	}

	public void PlaySound(string p1, object p2, PlaySoundOption p3, bool p4 = false, float p5 = 1f)
	{
		m_wwiseProvider.PlaySound(p1, (GameObject)null, 0, 0u, (Action)null);
	}

	public void StopAudio(AudioType p1, string p2 = "")
	{
		m_wwiseProvider.StopAudio(p1, p2);
	}

	public void StopAll()
	{
		m_wwiseProvider.StopAll();
	}

	public bool IsAudioPlaying(AudioType p1, string p2 = null)
	{
		return m_wwiseProvider.IsAudioPlaying(p1, p2);
	}

	public void SetSoundParameter(string p1, float p2, GameObject p3 = null)
	{
		m_wwiseProvider.SetRTPC(p1, p2, p3);
	}

	public void ClearSpeechCache()
	{
	}

	public void SetLocalization(string p1)
	{
		m_wwiseProvider.SetLocalization(p1);
	}

	public void EnableAudioPlugin(bool p1)
	{
	}

	public uint PlaySound(string p1, GameObject p2 = null, int p3 = 0, uint p4 = 0u, Action p5 = null)
	{
		return m_wwiseProvider.PlaySound(p1, p2, p3, p4, p5);
	}

	public uint PlaySound(string p1, GameObject p2 = null, int p3 = 0, uint p4 = 0u, AkCallbackManager.EventCallback p5 = null)
	{
		return m_wwiseProvider.PlaySound(p1, p2, p3, p4, p5);
	}

	public bool ExecuteActionOnPlayingID(AkActionOnEventType p1, uint p2, int p3 = 0)
	{
		return m_wwiseProvider.ExecuteActionOnPlayingID(p1, p2, p3);
	}

	public float GetEventLength(string p1)
	{
		return m_wwiseProvider.GetEventLength(p1);
	}

	public void StopSound(string p1, GameObject p2 = null, int p3 = 0)
	{
		m_wwiseProvider.StopSound(p2, p1, p3);
	}

	public void StopPlayingID(uint p1, int p2 = 0)
	{
		m_wwiseProvider.StopPlayingID(p1, p2);
	}

	public uint PlayVoice(string p1, GameObject p2 = null, Action p3 = null, int p4 = 0)
	{
		return m_wwiseProvider.PlayVoice(p1, p2, p3, p4);
	}

	public uint PlayVoice(string p1, GameObject p2 = null, uint p3 = 0u, AkCallbackManager.EventCallback p4 = null, int p5 = 0)
	{
		return m_wwiseProvider.PlayVoice(p1, p2, p3, p4, p5);
	}

	public bool SetSwitch(string p1, string p2, GameObject p3 = null)
	{
		return m_wwiseProvider.SetSwitch(p1, p2, p3);
	}

	public bool SetState(string p1, string p2)
	{
		return m_wwiseProvider.SetState(p1, p2);
	}

	public uint PlayUISound(string p1, GameObject p2 = null)
	{
		return m_wwiseProvider.PlayUISound(p1, p2);
	}

	public void UpdateAudioListenerLocation(Vector3 p1, Quaternion p2)
	{
		m_wwiseProvider.UpdateAudioListenerLocation(p1, p2);
	}

	public void PlayBGMPlayListFromBeginning()
	{
		m_wwiseProvider.PlayBGMPlayListFromBeginning();
	}

	public bool SetGameObjectVolume(GameObject p1, float p2)
	{
		return m_wwiseProvider.SetGameObjectVolume(p1, p2);
	}
}
