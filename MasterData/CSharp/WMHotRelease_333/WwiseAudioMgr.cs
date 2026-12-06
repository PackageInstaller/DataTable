using System.Collections.Generic;
using UnityEngine;

public class WwiseAudioMgr
{
	private uint wSoundID;

	public static Dictionary<string, string> wStoryBankLoading = new Dictionary<string, string>();

	private Dictionary<string, WwiseDicInit.SoundConfigXML> wSoundConfig = WwiseDicInit.configs;

	public static Dictionary<string, int> wBGMCount = new Dictionary<string, int>();

	private static string wCurrentBGM;

	private WwiseDicInit.SoundConfigXML _tmpSoundConfigInfo;

	private GameObject test;

	public uint wPlaySoundEvent(string eventName)
	{
		if (!wSoundConfig.ContainsKey(eventName))
		{
			EditorDebug.LogFormat("WwiseEvent {0} 无法播放", eventName);
			return 0u;
		}
		uint eventId = wSoundConfig.get_Item(eventName).EventId;
		return AkSoundEngine.PostEvent(eventId, GameObject.Find("SoundObj"));
	}

	public uint wPlaySoundEvent(string eventName, GameObject obj)
	{
		if (!wSoundConfig.ContainsKey(eventName))
		{
			EditorDebug.LogFormat("WwiseEvent {0} 无法播放", eventName);
			return 0u;
		}
		if (!wSoundConfig.TryGetValue(eventName, out _tmpSoundConfigInfo))
		{
			return 0u;
		}
		uint eventId = _tmpSoundConfigInfo.EventId;
		return AkSoundEngine.PostEvent(eventId, obj);
	}

	public uint wPlayMusicEvent(string eventName)
	{
		if (!wSoundConfig.ContainsKey(eventName))
		{
			EditorDebug.LogFormat("WwiseEvent {0} 无法播放", eventName);
			return 0u;
		}
		uint eventId = wSoundConfig.get_Item(eventName).EventId;
		return AkSoundEngine.PostEvent(eventId, GameObject.Find("MusicObj"));
	}

	public uint wPlayMusicEvent(string eventName, GameObject obj)
	{
		if (!wSoundConfig.ContainsKey(eventName))
		{
			EditorDebug.LogFormat("WwiseEvent {0} 无法播放", eventName);
			return 0u;
		}
		if (eventName.Contains("_Stop"))
		{
			string text = eventName.Replace("_Stop", "_Play");
			if (wBGMCount.ContainsKey(text))
			{
				wBGMCount.set_Item(text, wBGMCount.get_Item(text) - 1);
				EditorDebug.Log("audio -count: " + text + " + " + wBGMCount.get_Item(text));
			}
		}
		uint eventId = wSoundConfig.get_Item(eventName).EventId;
		return AkSoundEngine.PostEvent(eventId, obj);
	}

	public uint wPlayMusicEventWhenStopUnload(string eventName, GameObject obj)
	{
		if (!wSoundConfig.ContainsKey(eventName))
		{
			EditorDebug.LogFormat("WwiseEvent {0} 无法播放", eventName);
			return 0u;
		}
		if (eventName == wCurrentBGM && FadeMusic._wwiseBGMPlaying == "true")
		{
			return 0u;
		}
		string eventNamewithNoPlay = wSoundConfig.get_Item(eventName).BankNameForEvent;
		AkBankManager.LoadBank(eventNamewithNoPlay, decodeBank: false, saveDecodedBank: false);
		uint eventId = wSoundConfig.get_Item(eventName).EventId;
		uint num = AkSoundEngine.PostEvent(eventId, obj, 1u, (object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info) =>
		{
			if (wBGMCount.TryGetValue(eventName, out var value) && value == 0)
			{
				AkBankManager.UnloadBank(eventNamewithNoPlay);
				EditorDebug.Log("audio 0count: " + eventName + " + " + wBGMCount.get_Item(eventName));
				wBGMCount.Remove(eventName);
			}
		}, this);
		wCurrentBGM = eventName;
		if (eventName.Contains("_Play"))
		{
			if (wBGMCount.ContainsKey(eventName))
			{
				wBGMCount.set_Item(eventName, wBGMCount.get_Item(eventName) + 1);
				EditorDebug.Log("audio +count: " + eventName + " + " + wBGMCount.get_Item(eventName));
			}
			else
			{
				wBGMCount.Add(eventName, 1);
			}
		}
		return num - 1;
	}

	public WwiseDicInit.SoundConfigXML wPlayVoiceEvent(string eventName)
	{
		if (!wSoundConfig.ContainsKey(eventName))
		{
			EditorDebug.LogFormat("WwiseVoiceEvent {0} 无法播放", eventName);
			return null;
		}
		AkSoundEngine.PostEvent(wSoundConfig.get_Item(eventName).EventId, GameObject.Find("VoiceObj"));
		return wSoundConfig.get_Item(eventName);
	}

	public float wPlayStorySoundAndVoiceEvent(string eventName, GameObject obj)
	{
		if (!wSoundConfig.TryGetValue(eventName, out var value))
		{
			EditorDebug.LogFormat("AVGAudio: SoundBanksInfo里没有<{0}>", eventName);
			return 0f;
		}
		if (wStoryBankLoading.TryGetValue(value.BankNameForEvent, out var value2))
		{
			EditorDebug.LogFormat("AVGAudio: WwiseStoryEvent<{2}>所属的SoundBank<{0}>已被加载过于<{1}>", value.BankNameForEvent, value2, eventName);
		}
		else if (value.BankNameForEvent != "InitBank")
		{
			AkBankManager.LoadBank(value.BankNameForEvent, decodeBank: false, saveDecodedBank: false);
			wStoryBankLoading.Add(value.BankNameForEvent, eventName);
		}
		else
		{
			EditorDebug.LogFormat("AVGAudio: <{0}>事件加载的是InitBank", eventName);
		}
		AkSoundEngine.PostEvent(value.EventId, obj);
		return value.Length;
	}

	public void wStopAndUnloadStorySoundAndVoiceBanks(string eventSustain = null)
	{
		string text = null;
		if (wStoryBankLoading == null)
		{
			return;
		}
		if (eventSustain != null)
		{
			wSoundConfig.TryGetValue(eventSustain, out var value);
			bool flag = wStoryBankLoading.Remove(value.BankNameForEvent);
			text = value.BankNameForEvent;
			EditorDebug.LogFormat("<{1}> 保留bank <{0}>", value.BankNameForEvent, flag);
		}
		foreach (KeyValuePair<string, string> item in wStoryBankLoading)
		{
			AkBankManager.UnloadBank(item.Key);
			EditorDebug.LogFormat(item.Key);
		}
		wStoryBankLoading.Clear();
		if (eventSustain != null && text != null)
		{
			wStoryBankLoading.Add(text, eventSustain + "+Sustain");
			EditorDebug.LogFormat("加回bank <{0}>", text);
		}
	}

	public void wStopAllEvents()
	{
		AkSoundEngine.StopAll();
	}

	public void wSetRTPC(string rtpcName, float rtpcValue)
	{
		AkSoundEngine.SetRTPCValue(rtpcName, rtpcValue);
	}

	public void wSetRTPC(string rtpcName, float rtpcValue, GameObject gameObject)
	{
		AkSoundEngine.SetRTPCValue(rtpcName, rtpcValue, gameObject);
	}

	public float wGetRTPC(string rtpcName, float rtpcValue)
	{
		int io_rValueType = 1;
		float out_rValue = float.MaxValue;
		AkSoundEngine.GetRTPCValue(rtpcName, GameObject.Find("SFXObj"), 0u, out out_rValue, ref io_rValueType);
		return out_rValue;
	}

	public float wGetRTPC(string rtpcName, GameObject gameObject)
	{
		int io_rValueType = 2;
		float out_rValue = float.MaxValue;
		AkSoundEngine.GetRTPCValue(rtpcName, gameObject, 0u, out out_rValue, ref io_rValueType);
		return out_rValue;
	}

	public float wNormalizeRTPC(float valueToBeConverted, float lowerBound, float upperBound)
	{
		float num = 0f;
		if (valueToBeConverted <= lowerBound)
		{
			return 0f;
		}
		if (valueToBeConverted >= upperBound)
		{
			return 100f;
		}
		return (valueToBeConverted - lowerBound) / (upperBound - lowerBound) * 100f;
	}

	public void wSetSwitchWrapper(string group, string switchType)
	{
		AkSoundEngine.SetSwitch(group, switchType, GameObject.Find("SFXObj"));
	}

	public void wSetSwitchWrapper(string group, string switchType, GameObject gameObjectToPost)
	{
		AkSoundEngine.SetSwitch(group, switchType, gameObjectToPost);
	}

	public void wSwitchAndPlay(string switchGroupName, string switchName, string eventName)
	{
		wSetSwitchWrapper(switchGroupName, switchName);
		wPlaySoundEvent(eventName);
	}

	public void wSwitchAndPlay(string switchGroupName, string switchName, string eventName, GameObject gameObjectToPost)
	{
		wSetSwitchWrapper(switchGroupName, switchName, gameObjectToPost);
		wPlaySoundEvent(eventName, gameObjectToPost);
	}

	public void wSetState(string group, string stateType)
	{
		AkSoundEngine.SetState(group, stateType);
	}
}
