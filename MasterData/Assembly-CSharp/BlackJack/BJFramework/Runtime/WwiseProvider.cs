using System;
using System.Collections.Generic;
using AK.Wwise;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Utils;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime;

public class WwiseProvider : IWwiseProvider
{
	private class WwiseBankLoadedItem
	{
		private DateTime m_outDateTime = DateTime.MinValue;

		private int m_refCount;

		private const int DelayTime = 120;

		public void AddRef(bool p1, float p2 = 0f)
		{
			if (p1)
			{
				m_refCount++;
				return;
			}
			DateTime dateTime = DateTime.Now.AddSeconds(p2 + 120f);
			if (dateTime > m_outDateTime)
			{
				m_outDateTime = dateTime;
			}
		}

		public void DecRef()
		{
			m_refCount--;
			m_refCount = ((m_refCount >= 0) ? m_refCount : 0);
			if (!HasAnyRef())
			{
				DateTime dateTime = DateTime.Now.AddSeconds(120.0);
				if (dateTime > m_outDateTime)
				{
					m_outDateTime = dateTime;
				}
			}
		}

		public bool IsDead(DateTime p1)
		{
			if (!HasAnyRef() && m_outDateTime != DateTime.MinValue)
			{
				return m_outDateTime < p1;
			}
			return false;
		}

		public void Reset()
		{
			m_refCount = 0;
			m_outDateTime = DateTime.MinValue;
		}

		private bool HasAnyRef()
		{
			return m_refCount != 0;
		}
	}

	private string m_localization;

	private GameObject m_soundGameObject;

	private GameObject m_voiceGameObject;

	private GameObject m_wwiseGlobalGameObject;

	private readonly List<WwiseBankLoadedItem> m_cachedLoadedBankItems = new List<WwiseBankLoadedItem>();

	private readonly List<string> m_removeLoadedBankItems = new List<string>();

	private readonly Dictionary<string, WwiseBankLoadedItem> m_loadedBankItems = new Dictionary<string, WwiseBankLoadedItem>();

	private GameObject m_musicGameObject;

	private string m_currentMusicEvent = string.Empty;

	private bool m_isBGMEnterEventTrigger;

	private GameObject m_audioListener;

	private AkCallbackManager.EventCallback m_decBanksRefCallback;

	private const int DefaultGetPlayingIDCount = 512;

	private uint[] m_emptyPlayingIDs = new uint[0];

	private uint[] m_playingIDs = new uint[512];

	private const string AudioListenerGameObjectName = "AudioListener";

	private const string SFXEmitterGameObjectName = "SFXEmitter";

	private const string VoiceEmitterGameObjectName = "VoiceEmitter";

	private const string MusicEmitterGameObjectName = "MusicEmitter";

	private Dictionary<string, WwiseBanksManifestAsset.WwiseAkEvent> m_eventDictionary;

	private Dictionary<string, HashSet<string>> m_switchGroupDictionary;

	private Dictionary<uint, string> m_eventIDToNameDictionary;

	private bool IsInit { get; set; }

	private static string BGMNoneEventName => GameManager.Instance.GameClientSetting.AudioSetting.WwiseBgmEmptyEventName;

	private static string BGMEnterEventName => GameManager.Instance.GameClientSetting.AudioSetting.WwiseBgmEnterEventName;

	public void Tick()
	{
		if (IsInit)
		{
			TickForBankItem();
		}
	}

	public void SetLocalization(string p1)
	{
		if (IsInit && !string.IsNullOrEmpty(p1) && AkSoundEngine.SetCurrentLanguage(m_localization) == AKRESULT.AK_Success)
		{
			m_localization = p1;
		}
	}

	public void Init()
	{
		if (!IsInit && InitWwiseConfigData() && InitWwiseHierarchyStructure())
		{
			IsInit = true;
			if (m_localization == null)
			{
				m_localization = AkWwiseInitializationSettings.ActivePlatformSettings.InitialLanguage;
			}
			PlayMusic(BGMEnterEventName);
			BjWwiseEvent.SetupWwiseProvider(this);
			BjTimelineWwiseEventPlayableBehaviour.SetupWwiseProvider(this);
		}
	}

	public void UnInit()
	{
		if (IsInit)
		{
			IsInit = false;
			Reset();
			BjWwiseEvent.SetupWwiseProvider(null);
			BjTimelineWwiseEventPlayableBehaviour.SetupWwiseProvider(null);
			AkSoundEngineController.Instance.Terminate();
			UnityEngine.Object.DestroyImmediate(m_wwiseGlobalGameObject);
		}
	}

	public uint PlaySound(string p1, GameObject p2 = null, int p3 = 0, uint p4 = 0u, Action p5 = null)
	{
		if (!IsInit)
		{
			return 0u;
		}
		p2 = ((p2 == null) ? m_soundGameObject : p2);
		return PostEvent(p1, p2, p3, p4, p5, null, p2 != m_soundGameObject);
	}

	public uint PlaySound(string p1, GameObject p2 = null, int p3 = 0, uint p4 = 0u, AkCallbackManager.EventCallback p5 = null)
	{
		if (!IsInit)
		{
			return 0u;
		}
		p2 = ((p2 == null) ? m_soundGameObject : p2);
		return PostEvent(p1, p2, p3, p4, null, p5, p2 != m_soundGameObject);
	}

	public uint PlayVoice(string p1, GameObject p2 = null, Action p3 = null, int p4 = 0)
	{
		if (!IsInit)
		{
			return 0u;
		}
		p2 = ((p2 == null) ? m_voiceGameObject : p2);
		return PostEvent(p1, p2, p4, 1u, p3, null, p2 != m_voiceGameObject);
	}

	public uint PlayVoice(string p1, GameObject p2 = null, uint p3 = 0u, AkCallbackManager.EventCallback p4 = null, int p5 = 0)
	{
		if (!IsInit)
		{
			return 0u;
		}
		p2 = ((p2 == null) ? m_voiceGameObject : p2);
		return PostEvent(p1, p2, p5, p3, null, p4, p2 != m_voiceGameObject);
	}

	public uint PlayUISound(string p1, GameObject p2 = null, int p3 = 0)
	{
		if (!IsInit)
		{
			return 0u;
		}
		p2 = ((p2 == null) ? m_soundGameObject : p2);
		return PostEvent(p1, p2, p3, 0u, null, null, p7: false);
	}

	public uint PostEvent(uint p1, GameObject p2)
	{
		if (!IsInit)
		{
			return 0u;
		}
		if (p2 == null)
		{
			Debug.LogError("WwiseProvider: Error: event emitter GameObject is null.");
			return 0u;
		}
		string eventNameFromID = GetEventNameFromID(p1);
		if (string.IsNullOrEmpty(eventNameFromID))
		{
			return 0u;
		}
		return PostEvent(eventNameFromID, p2);
	}

	public uint PostEvent(uint p1, GameObject p2, uint p3, AkCallbackManager.EventCallback p4, object p5 = null)
	{
		if (!IsInit)
		{
			return 0u;
		}
		if (p2 == null)
		{
			Debug.LogError("WwiseProvider: Error: event emitter GameObject is null.");
			return 0u;
		}
		string eventNameFromID = GetEventNameFromID(p1);
		if (string.IsNullOrEmpty(eventNameFromID))
		{
			return 0u;
		}
		return PostEventImp(eventNameFromID, p2, p3, null, p4, 0, p5);
	}

	public AKRESULT ExecuteActionOnEvent(uint p1, AkActionOnEventType p2, GameObject p3, int p4, AkCurveInterpolation p5)
	{
		if (!IsInit)
		{
			return AKRESULT.AK_Fail;
		}
		if (!IsEventValid(p1))
		{
			return AKRESULT.AK_Fail;
		}
		if (p3 == null)
		{
			Debug.LogError("WwiseProvider: Error: event emitter GameObject is null.");
			return AKRESULT.AK_Fail;
		}
		if (!AkGameObjManager.RegisterGameObj(p3))
		{
			return AKRESULT.AK_Fail;
		}
		return AkSoundEngine.ExecuteActionOnEvent(p1, p2, p3, p4, p5);
	}

	public bool ExecuteActionOnPlayingID(AkActionOnEventType p1, uint p2, int p3 = 0)
	{
		if (!IsInit)
		{
			return false;
		}
		AkSoundEngine.ExecuteActionOnPlayingID(p1, p2, p3);
		return true;
	}

	public void StopSound(GameObject p1 = null, string p2 = "", int p3 = 0)
	{
		if (!IsInit)
		{
			return;
		}
		p1 = ((p1 == null) ? m_soundGameObject : p1);
		if (!AkGameObjManager.IsGameObjectRegister(p1))
		{
			return;
		}
		uint p4 = 0u;
		uint[] playingIDsFromGameObject = GetPlayingIDsFromGameObject(p1, ref p4);
		uint[] array;
		if (string.IsNullOrEmpty(p2))
		{
			array = playingIDsFromGameObject;
			for (int i = 0; i < array.Length; i++)
			{
				AkSoundEngine.StopPlayingID(array[i], p3);
			}
			return;
		}
		uint iDFromEventName = GetIDFromEventName(p2);
		if (iDFromEventName == 0)
		{
			return;
		}
		array = playingIDsFromGameObject;
		foreach (uint in_playingID in array)
		{
			if (AkSoundEngine.GetEventIDFromPlayingID(in_playingID) == iDFromEventName)
			{
				AkSoundEngine.StopPlayingID(in_playingID, p3);
			}
		}
	}

	public void StopAudio(AudioType p1, string p2 = "")
	{
		if (IsInit)
		{
			switch (p1)
			{
			case AudioType.NpcSpeech:
				StopSound(m_voiceGameObject, p2);
				break;
			case AudioType.BGMusic:
				StopMusic();
				break;
			case AudioType.Sound:
				StopSound(null, p2);
				break;
			case AudioType.PlayerVoice:
				break;
			}
		}
	}

	public void StopPlayingID(uint p1, int p2 = 0)
	{
		if (IsInit)
		{
			AkSoundEngine.StopPlayingID(p1, p2);
		}
	}

	public void StopAll()
	{
		if (IsInit)
		{
			AkSoundEngine.StopAll();
			PlayMusic(BGMEnterEventName);
		}
	}

	public bool IsAudioPlaying(AudioType p1, string p2 = "")
	{
		if (!IsInit)
		{
			return false;
		}
		return p1 switch
		{
			AudioType.BGMusic => IsMusicPlaying(), 
			AudioType.NpcSpeech => IsSoundEventPlaying(m_voiceGameObject, p2), 
			AudioType.PlayerVoice => false, 
			AudioType.Sound => IsSoundEventPlaying(null, p2), 
			_ => false, 
		};
	}

	public bool IsSoundEventPlaying(GameObject p1 = null, string p2 = "")
	{
		if (!IsInit)
		{
			return false;
		}
		p1 = ((p1 == null) ? m_soundGameObject : p1);
		if (!AkGameObjManager.IsGameObjectRegister(p1))
		{
			return false;
		}
		uint p3 = 0u;
		uint[] playingIDsFromGameObject = GetPlayingIDsFromGameObject(p1, ref p3);
		if (string.IsNullOrEmpty(p2))
		{
			return playingIDsFromGameObject.Length != 0;
		}
		uint iDFromEventName = GetIDFromEventName(p2);
		uint[] array = playingIDsFromGameObject;
		for (int i = 0; i < array.Length; i++)
		{
			if (AkSoundEngine.GetEventIDFromPlayingID(array[i]) == iDFromEventName)
			{
				return true;
			}
		}
		return false;
	}

	public bool PlayMusic(string p1)
	{
		if (!IsInit)
		{
			return false;
		}
		if (m_currentMusicEvent == p1)
		{
			return true;
		}
		if (p1 == BGMEnterEventName && m_isBGMEnterEventTrigger)
		{
			return true;
		}
		if (PostEvent(p1, m_musicGameObject, 0, 0u, null, null, p7: false) != 0)
		{
			m_currentMusicEvent = p1;
			if (p1 == BGMEnterEventName)
			{
				m_isBGMEnterEventTrigger = true;
			}
			return true;
		}
		return false;
	}

	public void StopMusic()
	{
		if (IsInit)
		{
			PlayMusic(BGMNoneEventName);
		}
	}

	public bool IsMusicPlaying()
	{
		if (IsInit && m_currentMusicEvent != string.Empty && m_currentMusicEvent != BGMEnterEventName)
		{
			return m_currentMusicEvent != BGMNoneEventName;
		}
		return false;
	}

	public void PlayBGMPlayListFromBeginning()
	{
		if (IsInit && AkGameObjManager.IsGameObjectRegister(m_musicGameObject))
		{
			AkSoundEngine.ExecuteActionOnEvent(BGMEnterEventName, AkActionOnEventType.AkActionOnEventType_Pause, m_musicGameObject);
			AkSoundEngine.SeekOnEvent(BGMEnterEventName, m_musicGameObject, 0f);
			AkSoundEngine.ExecuteActionOnEvent(BGMEnterEventName, AkActionOnEventType.AkActionOnEventType_Resume, m_musicGameObject);
		}
	}

	public bool SetState(string p1, string p2)
	{
		if (!IsInit)
		{
			return false;
		}
		if (AkSoundEngine.SetState(p1, p2) == AKRESULT.AK_Success)
		{
			return true;
		}
		Debug.LogError($"WwiseProvider: Error: SetState fail! StateGroup \"{p1}\", StateName \"{p2}\".");
		return false;
	}

	public bool SetSwitch(string p1, string p2, GameObject p3 = null)
	{
		if (!IsInit)
		{
			return false;
		}
		if (!IsSwitchGroupValid(p1, p2))
		{
			return false;
		}
		GameObject gameObject = ((p3 != null) ? p3 : m_soundGameObject);
		if (!AkGameObjManager.RegisterGameObj(p3))
		{
			return false;
		}
		if (AkSoundEngine.SetSwitch(p1, p2, gameObject) == AKRESULT.AK_Success)
		{
			return true;
		}
		Debug.LogError($"Wwise: Error: SetSwitch fail! GroupName: \"{p1}\", SwitchName: \"{p2}\", GameObject: \"{gameObject.name}\".");
		return false;
	}

	public bool SetRTPC(string p1, float p2, GameObject p3 = null)
	{
		if (!IsInit)
		{
			return false;
		}
		if ((bool)p3)
		{
			AkGameObjManager.RegisterGameObj(p3);
		}
		if (((p3 == null) ? AkSoundEngine.SetRTPCValue(p1, p2) : AkSoundEngine.SetRTPCValue(p1, p2, p3)) == AKRESULT.AK_Success)
		{
			return true;
		}
		return false;
	}

	public bool SetGameObjectVolume(GameObject p1, float p2)
	{
		if (!IsInit)
		{
			return false;
		}
		if (!AkGameObjManager.RegisterGameObj(p1))
		{
			return false;
		}
		p2 = ((p2 < 0f) ? 0f : p2);
		p2 = ((p2 > 1f) ? 1f : p2);
		if (AkSoundEngine.SetGameObjectOutputBusVolume(p1, m_audioListener, p2) == AKRESULT.AK_Success)
		{
			return true;
		}
		return false;
	}

	public void UpdateAudioListenerLocation(Vector3 p1, Quaternion p2)
	{
		if (IsInit && !(m_audioListener == null))
		{
			m_audioListener.transform.position = p1;
			m_audioListener.transform.rotation = p2;
		}
	}

	private bool InitWwiseHierarchyStructure()
	{
		try
		{
			if (!InitWwiseHierarchyStructureFromAsset())
			{
				InitWwiseHierarchyStructureAuto();
			}
			if (m_wwiseGlobalGameObject.GetComponent<WwiseExtension>() == null)
			{
				m_wwiseGlobalGameObject.AddComponent<WwiseExtension>();
			}
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
			return false;
		}
	}

	private bool InitWwiseHierarchyStructureFromAsset()
	{
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(GameManager.Instance.GameClientSetting.AudioSetting.WwiseGlobalAssetPath);
		if (gameObject == null)
		{
			return false;
		}
		m_wwiseGlobalGameObject = UnityEngine.Object.Instantiate(gameObject);
		m_wwiseGlobalGameObject.name = m_wwiseGlobalGameObject.name.Replace("(Clone)", "");
		Transform transform = m_wwiseGlobalGameObject.transform.Find("AudioListener");
		if (!transform)
		{
			Debug.LogError(string.Format("WwiseProvider: Can't find \"{0}\" GameObject in WwiseGlobal.prefab.", "AudioListener"));
			UnityEngine.Object.Destroy(m_wwiseGlobalGameObject);
			m_wwiseGlobalGameObject = null;
			return false;
		}
		Transform transform2 = m_wwiseGlobalGameObject.transform.Find("GameSoundSource");
		if ((bool)transform2)
		{
			transform2.gameObject.name = "SFXEmitter";
		}
		transform2 = m_wwiseGlobalGameObject.transform.Find("SFXEmitter");
		if (!transform2)
		{
			Debug.LogError(string.Format("WwiseProvider: Can't find \"{0}\" GameObject in WwiseGlobal.prefab.", "SFXEmitter"));
			UnityEngine.Object.Destroy(m_wwiseGlobalGameObject);
			m_wwiseGlobalGameObject = null;
			return false;
		}
		Transform transform3 = m_wwiseGlobalGameObject.transform.Find("SpeechSoundSource");
		if ((bool)transform3)
		{
			transform3.gameObject.name = "VoiceEmitter";
		}
		transform3 = m_wwiseGlobalGameObject.transform.Find("VoiceEmitter");
		if (!transform3)
		{
			Debug.LogError(string.Format("WwiseProvider: Can't find \"{0}\" GameObject in WwiseGlobal.prefab.", "VoiceEmitter"));
			UnityEngine.Object.Destroy(m_wwiseGlobalGameObject);
			m_wwiseGlobalGameObject = null;
			return false;
		}
		Transform transform4 = m_wwiseGlobalGameObject.transform.Find("BackgroundSoundSource");
		if ((bool)transform4)
		{
			transform4.gameObject.name = "MusicEmitter";
		}
		transform4 = m_wwiseGlobalGameObject.transform.Find("MusicEmitter");
		if (!transform4)
		{
			Debug.LogError(string.Format("WwiseProvider: Can't find \"{0}\" GameObject in WwiseGlobal.prefab.", "MusicEmitter"));
			UnityEngine.Object.Destroy(m_wwiseGlobalGameObject);
			m_wwiseGlobalGameObject = null;
			return false;
		}
		m_wwiseGlobalGameObject.GetOrAddComponent<AkInitializer>();
		m_audioListener = transform.gameObject;
		m_audioListener.GetOrAddComponent<AkAudioListener>();
		AkGameObj orAddComponent = m_audioListener.GetOrAddComponent<AkGameObj>();
		orAddComponent.IsUsingDefaultListeners = false;
		orAddComponent.Register();
		AkSoundEngine.AddDefaultListener(m_audioListener);
		m_soundGameObject = transform2.gameObject;
		m_voiceGameObject = transform3.gameObject;
		m_musicGameObject = transform4.gameObject;
		return true;
	}

	private void InitWwiseHierarchyStructureAuto()
	{
		m_wwiseGlobalGameObject = new GameObject("WwiseGlobal");
		m_wwiseGlobalGameObject.AddComponent<AkInitializer>();
		m_audioListener = new GameObject("AudioListener");
		m_audioListener.transform.SetParent(m_wwiseGlobalGameObject.transform);
		m_audioListener.AddComponent<AkAudioListener>();
		AkGameObj orAddComponent = m_audioListener.GetOrAddComponent<AkGameObj>();
		orAddComponent.IsUsingDefaultListeners = false;
		orAddComponent.Register();
		AkSoundEngine.AddDefaultListener(m_audioListener);
		m_soundGameObject = new GameObject("SFXEmitter");
		m_soundGameObject.transform.SetParent(m_wwiseGlobalGameObject.transform, worldPositionStays: false);
		m_voiceGameObject = new GameObject("VoiceEmitter");
		m_voiceGameObject.transform.SetParent(m_wwiseGlobalGameObject.transform, worldPositionStays: false);
		m_musicGameObject = new GameObject("MusicEmitter");
		m_musicGameObject.transform.SetParent(m_wwiseGlobalGameObject.transform, worldPositionStays: false);
	}

	private bool InitWwiseConfigData()
	{
		m_decBanksRefCallback = DecBanksRefCallback;
		GameClientSetting gameClientSetting = GameManager.Instance.GameClientSetting;
		string wwisePlatformAssetPath = gameClientSetting.AudioSetting.WwisePlatformAssetPath;
		if (!ResourceManager.Instance.LoadAssetSync<AkWwiseInitializationSettings>(wwisePlatformAssetPath))
		{
			Debug.LogError($"WwiseProvider: Error: Can't load AkWwiseInitializationSettings: \"{wwisePlatformAssetPath}\".");
			return false;
		}
		string wwiseBanksManifestAssetPath = gameClientSetting.AudioSetting.WwiseBanksManifestAssetPath;
		WwiseBanksManifestAsset wwiseBanksManifestAsset = ResourceManager.Instance.LoadAssetSync<WwiseBanksManifestAsset>(wwiseBanksManifestAssetPath);
		if (!wwiseBanksManifestAsset)
		{
			Debug.LogError($"WwiseProvider: Error: Can't load WwiseBanksManifestAsset: \"{wwiseBanksManifestAssetPath}\".");
			return false;
		}
		CreateEventDictionary(wwiseBanksManifestAsset.SoundBankList);
		CreateSwitchGroupDictionary(wwiseBanksManifestAsset.SwitchGroups);
		ResourceManager.Instance.UnloadAsset(wwiseBanksManifestAsset);
		return true;
	}

	private void Reset()
	{
		m_wwiseGlobalGameObject = null;
		m_audioListener = null;
		m_soundGameObject = null;
		m_voiceGameObject = null;
		m_musicGameObject = null;
		m_cachedLoadedBankItems.Clear();
		m_removeLoadedBankItems.Clear();
		m_loadedBankItems.Clear();
		m_decBanksRefCallback = null;
		m_currentMusicEvent = string.Empty;
		m_isBGMEnterEventTrigger = false;
	}

	private void TickForBankItem()
	{
		if (m_loadedBankItems.Count <= 0)
		{
			return;
		}
		DateTime currTime = Timer.m_currTime;
		if (m_removeLoadedBankItems.Count != 0)
		{
			m_removeLoadedBankItems.Clear();
		}
		foreach (KeyValuePair<string, WwiseBankLoadedItem> loadedBankItem in m_loadedBankItems)
		{
			if (loadedBankItem.Value != null && loadedBankItem.Value.IsDead(currTime))
			{
				m_removeLoadedBankItems.Add(loadedBankItem.Key);
				AkBankManager.UnloadBank(loadedBankItem.Key);
				FreeLoadedBankItem(loadedBankItem.Value);
			}
		}
		foreach (string removeLoadedBankItem in m_removeLoadedBankItems)
		{
			m_loadedBankItems.Remove(removeLoadedBankItem);
		}
	}

	private bool IsLoadedBank(string p1)
	{
		if (!string.IsNullOrEmpty(p1))
		{
			return m_loadedBankItems.ContainsKey(p1);
		}
		return false;
	}

	private void IncBanksRef(HashSet<string> p1, bool p2, float p3 = 0f)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (string item in p1)
		{
			if (!m_loadedBankItems.TryGetValue(item, out var value))
			{
				value = AllocCachedBankItem();
				m_loadedBankItems.set_Item(item, value);
			}
			value.AddRef(p2, p3);
		}
	}

	private void DecBanksRef(HashSet<string> p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (string item in p1)
		{
			if (m_loadedBankItems.TryGetValue(item, out var value))
			{
				value?.DecRef();
			}
		}
	}

	private WwiseBankLoadedItem AllocCachedBankItem()
	{
		WwiseBankLoadedItem wwiseBankLoadedItem = null;
		if (m_cachedLoadedBankItems.Count > 0)
		{
			wwiseBankLoadedItem = m_cachedLoadedBankItems.get_Item(m_cachedLoadedBankItems.Count - 1);
			m_cachedLoadedBankItems.RemoveAt(m_cachedLoadedBankItems.Count - 1);
		}
		if (wwiseBankLoadedItem == null)
		{
			wwiseBankLoadedItem = new WwiseBankLoadedItem();
		}
		return wwiseBankLoadedItem;
	}

	private void FreeLoadedBankItem(WwiseBankLoadedItem p1)
	{
		if (p1 != null)
		{
			p1.Reset();
			m_cachedLoadedBankItems.Add(p1);
		}
	}

	private uint PostEvent(string p1, GameObject p2, int p3 = 0, uint p4 = 0u, Action p5 = null, AkCallbackManager.EventCallback p6 = null, bool p7 = true)
	{
		if (p2 == null)
		{
			Debug.LogError("WwiseProvider: Error: event emitter GameObject is null.");
			return 0u;
		}
		if (!IsEventValid(p1))
		{
			if (p4 == 1)
			{
				p5?.Invoke();
				p6?.Invoke(null, AkCallbackType.AK_EndOfEvent, null);
			}
			return 0u;
		}
		uint num = PostEventImp(p1, p2, p4, p5, p6, p3, null, p7);
		if (num == 0 && p4 == 1)
		{
			p5?.Invoke();
			p6?.Invoke(null, AkCallbackType.AK_EndOfEvent, null);
		}
		return num;
	}

	private uint PostEventImp(string p1, GameObject p2, uint p3 = 0u, Action p4 = null, AkCallbackManager.EventCallback p5 = null, int p6 = 0, object p7 = null, bool p8 = true)
	{
		WwiseBanksManifestAsset.WwiseAkEvent eventDependencyInfo = GetEventDependencyInfo(p1);
		bool flag = eventDependencyInfo.DurationType != WwiseBanksManifestAsset.WwiseAkEvent.DurationTypeEnum.OneShot;
		foreach (string soundBank in eventDependencyInfo.SoundBankList)
		{
			if (!IsLoadedBank(soundBank))
			{
				if (ResourceManager.Instance != null && ResourceManager.Instance.CollectResourceLogOpen)
				{
					Debug.Log($"collection sound path={soundBank}");
				}
				AkBankManager.LoadBank(soundBank, decodeBank: false, saveDecodedBank: false);
			}
		}
		AkCallbackManager.EventCallback in_pfnCallback = CreateEventCallBack(p3, p4, p5, flag);
		if (flag)
		{
			p3 |= 1;
		}
		if (!AkGameObjManager.RegisterGameObj(p2, p8))
		{
			return 0u;
		}
		uint num = AkSoundEngine.PostEvent(eventDependencyInfo.ID, p2, p3, in_pfnCallback, p7);
		if (num == 0)
		{
			IncBanksRef(eventDependencyInfo.SoundBankList, p2: false);
			return num;
		}
		if (p6 != 0)
		{
			AkSoundEngine.Seek(num, p6, in_bSeekToNearestMarker: false);
		}
		IncBanksRef(eventDependencyInfo.SoundBankList, flag, eventDependencyInfo.Duration);
		return num;
	}

	private AkCallbackManager.EventCallback CreatePostEventCallBack(Action p1, bool p2 = false)
	{
		if (p1 == null)
		{
			return p2 ? m_decBanksRefCallback : null;
		}
		return (object in_cookie, AkCallbackType akCallbackType, AkCallbackInfo in_info) =>
		{
			if (p2)
			{
				m_decBanksRefCallback(in_cookie, akCallbackType, in_info);
			}
			if (akCallbackType == AkCallbackType.AK_EndOfEvent)
			{
				p1();
			}
		};
	}

	private AkCallbackManager.EventCallback CreatePostEventCallBack(AkCallbackManager.EventCallback p1, bool p2 = false)
	{
		if (p1 == null)
		{
			return p2 ? m_decBanksRefCallback : null;
		}
		return (object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info) =>
		{
			if (p2)
			{
				m_decBanksRefCallback(in_cookie, in_type, in_info);
			}
			p1(in_cookie, in_type, in_info);
		};
	}

	private AkCallbackManager.EventCallback CreateEventCallBack(uint p1, Action p2, AkCallbackManager.EventCallback p3, bool p4 = false)
	{
		if (p4)
		{
			return (object in_cookie, AkCallbackType akCallbackType, AkCallbackInfo in_info) =>
			{
				if ((p1 & (uint)akCallbackType) != 0)
				{
					if (p2 != null)
					{
						p2();
					}
					if (p3 != null)
					{
						p3(in_cookie, akCallbackType, in_info);
					}
				}
				if (akCallbackType == AkCallbackType.AK_EndOfEvent && m_decBanksRefCallback != null)
				{
					m_decBanksRefCallback(in_cookie, akCallbackType, in_info);
				}
			};
		}
		if ((p2 == null && p3 == null) || p1 == 0)
		{
			return null;
		}
		return (object in_cookie, AkCallbackType akCallbackType, AkCallbackInfo in_info) =>
		{
			if ((p1 & (uint)akCallbackType) != 0)
			{
				if (p2 != null)
				{
					p2();
				}
				if (p3 != null)
				{
					p3(in_cookie, akCallbackType, in_info);
				}
			}
		};
	}

	private void DecBanksRefCallback(object p1, AkCallbackType p2, AkCallbackInfo p3)
	{
		if (p2 == AkCallbackType.AK_EndOfEvent && p3 is AkEventCallbackInfo akEventCallbackInfo)
		{
			string eventNameFromID = GetEventNameFromID(akEventCallbackInfo.eventID);
			WwiseBanksManifestAsset.WwiseAkEvent eventDependencyInfo = GetEventDependencyInfo(eventNameFromID);
			if (eventDependencyInfo != null)
			{
				DecBanksRef(eventDependencyInfo.SoundBankList);
			}
		}
	}

	private uint[] GetPlayingIDsFromGameObject(GameObject p1, ref uint p2)
	{
		if (!AkGameObjManager.IsGameObjectRegister(p1))
		{
			return m_emptyPlayingIDs;
		}
		p2 = ((p2 == 0) ? 512u : p2);
		AkSoundEngine.GetPlayingIDsFromGameObject(p1, ref p2, m_playingIDs);
		return m_playingIDs;
	}

	private WwiseBanksManifestAsset.WwiseAkEvent GetEventDependencyInfo(string p1)
	{
		if (string.IsNullOrEmpty(p1) || !IsInit)
		{
			return null;
		}
		if (!IsEventValid(p1))
		{
			return null;
		}
		return m_eventDictionary.get_Item(p1);
	}

	public uint GetIDFromEventName(string p1)
	{
		if (string.IsNullOrEmpty(p1) || !IsInit)
		{
			return 0u;
		}
		if (!IsEventValid(p1))
		{
			return 0u;
		}
		return m_eventDictionary.get_Item(p1).ID;
	}

	private string GetEventNameFromID(uint p1)
	{
		if (p1 == 0 || !IsInit)
		{
			return string.Empty;
		}
		if (!IsEventValid(p1))
		{
			return string.Empty;
		}
		return m_eventIDToNameDictionary.get_Item(p1);
	}

	public float GetEventLength(string p1)
	{
		if (string.IsNullOrEmpty(p1) || !IsInit)
		{
			return 0f;
		}
		if (!IsEventValid(p1))
		{
			return 0f;
		}
		if (m_eventDictionary.get_Item(p1).DurationType == WwiseBanksManifestAsset.WwiseAkEvent.DurationTypeEnum.Infinite)
		{
			return -1f;
		}
		return m_eventDictionary.get_Item(p1).Duration;
	}

	private bool IsEventValid(string p1)
	{
		if (string.IsNullOrEmpty(p1) || !IsInit)
		{
			return false;
		}
		return m_eventDictionary.ContainsKey(p1);
	}

	private bool IsEventValid(uint p1)
	{
		if (p1 == 0 || !IsInit)
		{
			return false;
		}
		return m_eventIDToNameDictionary.ContainsKey(p1);
	}

	private bool IsSwitchGroupValid(string p1, string p2)
	{
		if (string.IsNullOrEmpty(p1) || string.IsNullOrEmpty(p2) || !IsInit)
		{
			return false;
		}
		if (m_switchGroupDictionary.ContainsKey(p1))
		{
			return m_switchGroupDictionary.get_Item(p1).Contains(p2);
		}
		return false;
	}

	private void CreateEventDictionary(List<WwiseBanksManifestAsset.WwiseAkBank> p1)
	{
		m_eventDictionary = new Dictionary<string, WwiseBanksManifestAsset.WwiseAkEvent>();
		m_eventIDToNameDictionary = new Dictionary<uint, string>();
		foreach (WwiseBanksManifestAsset.WwiseAkBank item in p1)
		{
			foreach (WwiseBanksManifestAsset.WwiseAkEvent @event in item.EventList)
			{
				if (!@event.SoundBankList.Contains(item.SoundBankName))
				{
					@event.SoundBankList.Add(item.SoundBankName);
				}
				if (!m_eventDictionary.ContainsKey(@event.Name))
				{
					m_eventDictionary.set_Item(@event.Name, @event);
				}
				if (!m_eventIDToNameDictionary.ContainsKey(@event.ID))
				{
					m_eventIDToNameDictionary.set_Item(@event.ID, @event.Name);
				}
			}
		}
	}

	private void CreateSwitchGroupDictionary(List<WwiseBanksManifestAsset.WwiseAkSwitch> p1)
	{
		m_switchGroupDictionary = new Dictionary<string, HashSet<string>>();
		foreach (WwiseBanksManifestAsset.WwiseAkSwitch item in p1)
		{
			if (!m_switchGroupDictionary.ContainsKey(item.GroupName))
			{
				m_switchGroupDictionary.set_Item(item.GroupName, new HashSet<string>());
			}
			foreach (string valueName in item.ValueNames)
			{
				if (!m_switchGroupDictionary.get_Item(item.GroupName).Contains(valueName))
				{
					m_switchGroupDictionary.get_Item(item.GroupName).Add(valueName);
				}
			}
		}
	}
}
