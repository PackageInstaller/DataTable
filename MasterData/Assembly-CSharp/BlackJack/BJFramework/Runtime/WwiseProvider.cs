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

		public void AddRef(bool _1, float _1 = 0f)
		{
			if (_1)
			{
				m_refCount++;
				return;
			}
			DateTime dateTime = DateTime.Now.AddSeconds(_1 + 120f);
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

		public bool IsDead(DateTime _1)
		{
			if (!HasAnyRef() && m_outDateTime != DateTime.MinValue)
			{
				return m_outDateTime < _1;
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

	public void SetLocalization(string _1)
	{
		if (IsInit && !string.IsNullOrEmpty(_1) && AkSoundEngine.SetCurrentLanguage(m_localization) == AKRESULT.AK_Success)
		{
			m_localization = _1;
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

	public uint PlaySound(string _1, GameObject _1 = null, int _1 = 0, uint _1 = 0u, Action _1 = null)
	{
		if (!IsInit)
		{
			return 0u;
		}
		_1 = ((_1 == null) ? m_soundGameObject : _1);
		return PostEvent(_1, _1, _1, _1, _1, null, _1 != m_soundGameObject);
	}

	public uint PlaySound(string _1, GameObject _1 = null, int _1 = 0, uint _1 = 0u, AkCallbackManager.EventCallback _1 = null)
	{
		if (!IsInit)
		{
			return 0u;
		}
		_1 = ((_1 == null) ? m_soundGameObject : _1);
		return PostEvent(_1, _1, _1, _1, null, _1, _1 != m_soundGameObject);
	}

	public uint PlayVoice(string _1, GameObject _1 = null, Action _1 = null, int _1 = 0)
	{
		if (!IsInit)
		{
			return 0u;
		}
		_1 = ((_1 == null) ? m_voiceGameObject : _1);
		return PostEvent(_1, _1, _1, 1u, _1, null, _1 != m_voiceGameObject);
	}

	public uint PlayVoice(string _1, GameObject _1 = null, uint _1 = 0u, AkCallbackManager.EventCallback _1 = null, int _1 = 0)
	{
		if (!IsInit)
		{
			return 0u;
		}
		_1 = ((_1 == null) ? m_voiceGameObject : _1);
		return PostEvent(_1, _1, _1, _1, null, _1, _1 != m_voiceGameObject);
	}

	public uint PlayUISound(string _1, GameObject _1 = null, int _1 = 0)
	{
		if (!IsInit)
		{
			return 0u;
		}
		_1 = ((_1 == null) ? m_soundGameObject : _1);
		return PostEvent(_1, _1, _1, 0u, null, null, _1: false);
	}

	public uint PostEvent(uint _1, GameObject _1)
	{
		if (!IsInit)
		{
			return 0u;
		}
		if (_1 == null)
		{
			Debug.LogError("WwiseProvider: Error: event emitter GameObject is null.");
			return 0u;
		}
		string eventNameFromID = GetEventNameFromID(_1);
		if (string.IsNullOrEmpty(eventNameFromID))
		{
			return 0u;
		}
		return PostEvent(eventNameFromID, _1);
	}

	public uint PostEvent(uint _1, GameObject _1, uint _1, AkCallbackManager.EventCallback _1, object _1 = null)
	{
		if (!IsInit)
		{
			return 0u;
		}
		if (_1 == null)
		{
			Debug.LogError("WwiseProvider: Error: event emitter GameObject is null.");
			return 0u;
		}
		string eventNameFromID = GetEventNameFromID(_1);
		if (string.IsNullOrEmpty(eventNameFromID))
		{
			return 0u;
		}
		return PostEventImp(eventNameFromID, _1, _1, null, _1, 0, _1);
	}

	public AKRESULT ExecuteActionOnEvent(uint _1, AkActionOnEventType _1, GameObject _1, int _1, AkCurveInterpolation _1)
	{
		if (!IsInit)
		{
			return AKRESULT.AK_Fail;
		}
		if (!IsEventValid(_1))
		{
			return AKRESULT.AK_Fail;
		}
		if (_1 == null)
		{
			Debug.LogError("WwiseProvider: Error: event emitter GameObject is null.");
			return AKRESULT.AK_Fail;
		}
		if (!AkGameObjManager.RegisterGameObj(_1))
		{
			return AKRESULT.AK_Fail;
		}
		return AkSoundEngine.ExecuteActionOnEvent(_1, _1, _1, _1, _1);
	}

	public bool ExecuteActionOnPlayingID(AkActionOnEventType _1, uint _1, int _1 = 0)
	{
		if (!IsInit)
		{
			return false;
		}
		AkSoundEngine.ExecuteActionOnPlayingID(_1, _1, _1);
		return true;
	}

	public void StopSound(GameObject _1 = null, string _1 = "", int _1 = 0)
	{
		if (!IsInit)
		{
			return;
		}
		_1 = ((_1 == null) ? m_soundGameObject : _1);
		if (!AkGameObjManager.IsGameObjectRegister(_1))
		{
			return;
		}
		uint _2 = 0u;
		uint[] playingIDsFromGameObject = GetPlayingIDsFromGameObject(_1, ref _2);
		uint[] array;
		if (string.IsNullOrEmpty(_1))
		{
			array = playingIDsFromGameObject;
			for (int i = 0; i < array.Length; i++)
			{
				AkSoundEngine.StopPlayingID(array[i], _1);
			}
			return;
		}
		uint iDFromEventName = GetIDFromEventName(_1);
		if (iDFromEventName == 0)
		{
			return;
		}
		array = playingIDsFromGameObject;
		foreach (uint in_playingID in array)
		{
			if (AkSoundEngine.GetEventIDFromPlayingID(in_playingID) == iDFromEventName)
			{
				AkSoundEngine.StopPlayingID(in_playingID, _1);
			}
		}
	}

	public void StopAudio(AudioType _1, string _1 = "")
	{
		if (IsInit)
		{
			switch (_1)
			{
			case AudioType.NpcSpeech:
				StopSound(m_voiceGameObject, _1);
				break;
			case AudioType.BGMusic:
				StopMusic();
				break;
			case AudioType.Sound:
				StopSound(null, _1);
				break;
			case AudioType.PlayerVoice:
				break;
			}
		}
	}

	public void StopPlayingID(uint _1, int _1 = 0)
	{
		if (IsInit)
		{
			AkSoundEngine.StopPlayingID(_1, _1);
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

	public bool IsAudioPlaying(AudioType _1, string _1 = "")
	{
		if (!IsInit)
		{
			return false;
		}
		return _1 switch
		{
			AudioType.BGMusic => IsMusicPlaying(), 
			AudioType.NpcSpeech => IsSoundEventPlaying(m_voiceGameObject, _1), 
			AudioType.PlayerVoice => false, 
			AudioType.Sound => IsSoundEventPlaying(null, _1), 
			_ => false, 
		};
	}

	public bool IsSoundEventPlaying(GameObject _1 = null, string _1 = "")
	{
		if (!IsInit)
		{
			return false;
		}
		_1 = ((_1 == null) ? m_soundGameObject : _1);
		if (!AkGameObjManager.IsGameObjectRegister(_1))
		{
			return false;
		}
		uint _2 = 0u;
		uint[] playingIDsFromGameObject = GetPlayingIDsFromGameObject(_1, ref _2);
		if (string.IsNullOrEmpty(_1))
		{
			return playingIDsFromGameObject.Length != 0;
		}
		uint iDFromEventName = GetIDFromEventName(_1);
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

	public bool PlayMusic(string _1)
	{
		if (!IsInit)
		{
			return false;
		}
		if (m_currentMusicEvent == _1)
		{
			return true;
		}
		if (_1 == BGMEnterEventName && m_isBGMEnterEventTrigger)
		{
			return true;
		}
		if (PostEvent(_1, m_musicGameObject, 0, 0u, null, null, _1: false) != 0)
		{
			m_currentMusicEvent = _1;
			if (_1 == BGMEnterEventName)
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

	public bool SetState(string _1, string _1)
	{
		if (!IsInit)
		{
			return false;
		}
		if (AkSoundEngine.SetState(_1, _1) == AKRESULT.AK_Success)
		{
			return true;
		}
		Debug.LogError($"WwiseProvider: Error: SetState fail! StateGroup \"{_1}\", StateName \"{_1}\".");
		return false;
	}

	public bool SetSwitch(string _1, string _1, GameObject _1 = null)
	{
		if (!IsInit)
		{
			return false;
		}
		if (!IsSwitchGroupValid(_1, _1))
		{
			return false;
		}
		GameObject gameObject = ((_1 != null) ? _1 : m_soundGameObject);
		if (!AkGameObjManager.RegisterGameObj(_1))
		{
			return false;
		}
		if (AkSoundEngine.SetSwitch(_1, _1, gameObject) == AKRESULT.AK_Success)
		{
			return true;
		}
		Debug.LogError($"Wwise: Error: SetSwitch fail! GroupName: \"{_1}\", SwitchName: \"{_1}\", GameObject: \"{gameObject.name}\".");
		return false;
	}

	public bool SetRTPC(string _1, float _1, GameObject _1 = null)
	{
		if (!IsInit)
		{
			return false;
		}
		if ((bool)_1)
		{
			AkGameObjManager.RegisterGameObj(_1);
		}
		if (((_1 == null) ? AkSoundEngine.SetRTPCValue(_1, _1) : AkSoundEngine.SetRTPCValue(_1, _1, _1)) == AKRESULT.AK_Success)
		{
			return true;
		}
		return false;
	}

	public bool SetGameObjectVolume(GameObject _1, float _1)
	{
		if (!IsInit)
		{
			return false;
		}
		if (!AkGameObjManager.RegisterGameObj(_1))
		{
			return false;
		}
		_1 = ((_1 < 0f) ? 0f : _1);
		_1 = ((_1 > 1f) ? 1f : _1);
		if (AkSoundEngine.SetGameObjectOutputBusVolume(_1, m_audioListener, _1) == AKRESULT.AK_Success)
		{
			return true;
		}
		return false;
	}

	public void UpdateAudioListenerLocation(Vector3 _1, Quaternion _1)
	{
		if (IsInit && !(m_audioListener == null))
		{
			m_audioListener.transform.position = _1;
			m_audioListener.transform.rotation = _1;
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

	private bool IsLoadedBank(string _1)
	{
		if (!string.IsNullOrEmpty(_1))
		{
			return m_loadedBankItems.ContainsKey(_1);
		}
		return false;
	}

	private void IncBanksRef(HashSet<string> _1, bool _1, float _1 = 0f)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (string item in _1)
		{
			if (!m_loadedBankItems.TryGetValue(item, out var value))
			{
				value = AllocCachedBankItem();
				m_loadedBankItems.set_Item(item, value);
			}
			value.AddRef(_1, _1);
		}
	}

	private void DecBanksRef(HashSet<string> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (string item in _1)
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

	private void FreeLoadedBankItem(WwiseBankLoadedItem _1)
	{
		if (_1 != null)
		{
			_1.Reset();
			m_cachedLoadedBankItems.Add(_1);
		}
	}

	private uint PostEvent(string _1, GameObject _1, int _1 = 0, uint _1 = 0u, Action _1 = null, AkCallbackManager.EventCallback _1 = null, bool _1 = true)
	{
		if (_1 == null)
		{
			Debug.LogError("WwiseProvider: Error: event emitter GameObject is null.");
			return 0u;
		}
		if (!IsEventValid(_1))
		{
			if (_1 == 1)
			{
				_1?.Invoke();
				_1?.Invoke(null, AkCallbackType.AK_EndOfEvent, null);
			}
			return 0u;
		}
		uint num = PostEventImp(_1, _1, _1, _1, _1, _1, null, _1);
		if (num == 0 && _1 == 1)
		{
			_1?.Invoke();
			_1?.Invoke(null, AkCallbackType.AK_EndOfEvent, null);
		}
		return num;
	}

	private uint PostEventImp(string _1, GameObject _1, uint _1 = 0u, Action _1 = null, AkCallbackManager.EventCallback _1 = null, int _1 = 0, object _1 = null, bool _1 = true)
	{
		WwiseBanksManifestAsset.WwiseAkEvent eventDependencyInfo = GetEventDependencyInfo(_1);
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
		AkCallbackManager.EventCallback in_pfnCallback = CreateEventCallBack(_1, _1, _1, flag);
		if (flag)
		{
			_1 |= 1;
		}
		if (!AkGameObjManager.RegisterGameObj(_1, _1))
		{
			return 0u;
		}
		uint num = AkSoundEngine.PostEvent(eventDependencyInfo.ID, _1, _1, in_pfnCallback, _1);
		if (num == 0)
		{
			IncBanksRef(eventDependencyInfo.SoundBankList, false);
			return num;
		}
		if (_1 != 0)
		{
			AkSoundEngine.Seek(num, _1, in_bSeekToNearestMarker: false);
		}
		IncBanksRef(eventDependencyInfo.SoundBankList, flag, eventDependencyInfo.Duration);
		return num;
	}

	private AkCallbackManager.EventCallback CreatePostEventCallBack(Action _1, bool _1 = false)
	{
		if (_1 == null)
		{
			return _1 ? m_decBanksRefCallback : null;
		}
		return (object in_cookie, AkCallbackType akCallbackType, AkCallbackInfo in_info) =>
		{
			if (_1)
			{
				m_decBanksRefCallback(in_cookie, akCallbackType, in_info);
			}
			if (akCallbackType == AkCallbackType.AK_EndOfEvent)
			{
				_1();
			}
		};
	}

	private AkCallbackManager.EventCallback CreatePostEventCallBack(AkCallbackManager.EventCallback _1, bool _1 = false)
	{
		if (_1 == null)
		{
			return _1 ? m_decBanksRefCallback : null;
		}
		return (object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info) =>
		{
			if (_1)
			{
				m_decBanksRefCallback(in_cookie, in_type, in_info);
			}
			_1(in_cookie, in_type, in_info);
		};
	}

	private AkCallbackManager.EventCallback CreateEventCallBack(uint _1, Action _1, AkCallbackManager.EventCallback _1, bool _1 = false)
	{
		if (_1)
		{
			return (object in_cookie, AkCallbackType akCallbackType, AkCallbackInfo in_info) =>
			{
				if ((_1 & (uint)akCallbackType) != 0)
				{
					if (_1 != null)
					{
						_1();
					}
					if (_1 != null)
					{
						_1(in_cookie, akCallbackType, in_info);
					}
				}
				if (akCallbackType == AkCallbackType.AK_EndOfEvent && m_decBanksRefCallback != null)
				{
					m_decBanksRefCallback(in_cookie, akCallbackType, in_info);
				}
			};
		}
		if ((_1 == null && _1 == null) || _1 == 0)
		{
			return null;
		}
		return (object in_cookie, AkCallbackType akCallbackType, AkCallbackInfo in_info) =>
		{
			if ((_1 & (uint)akCallbackType) != 0)
			{
				if (_1 != null)
				{
					_1();
				}
				if (_1 != null)
				{
					_1(in_cookie, akCallbackType, in_info);
				}
			}
		};
	}

	private void DecBanksRefCallback(object _1, AkCallbackType _1, AkCallbackInfo _1)
	{
		if (_1 == AkCallbackType.AK_EndOfEvent && _1 is AkEventCallbackInfo akEventCallbackInfo)
		{
			string eventNameFromID = GetEventNameFromID(akEventCallbackInfo.eventID);
			WwiseBanksManifestAsset.WwiseAkEvent eventDependencyInfo = GetEventDependencyInfo(eventNameFromID);
			if (eventDependencyInfo != null)
			{
				DecBanksRef(eventDependencyInfo.SoundBankList);
			}
		}
	}

	private uint[] GetPlayingIDsFromGameObject(GameObject _1, ref uint _1)
	{
		if (!AkGameObjManager.IsGameObjectRegister(_1))
		{
			return m_emptyPlayingIDs;
		}
		_1 = ((_1 == 0) ? 512u : _1);
		AkSoundEngine.GetPlayingIDsFromGameObject(_1, ref _1, m_playingIDs);
		return m_playingIDs;
	}

	private WwiseBanksManifestAsset.WwiseAkEvent GetEventDependencyInfo(string _1)
	{
		if (string.IsNullOrEmpty(_1) || !IsInit)
		{
			return null;
		}
		if (!IsEventValid(_1))
		{
			return null;
		}
		return m_eventDictionary.get_Item(_1);
	}

	public uint GetIDFromEventName(string _1)
	{
		if (string.IsNullOrEmpty(_1) || !IsInit)
		{
			return 0u;
		}
		if (!IsEventValid(_1))
		{
			return 0u;
		}
		return m_eventDictionary.get_Item(_1).ID;
	}

	private string GetEventNameFromID(uint _1)
	{
		if (_1 == 0 || !IsInit)
		{
			return string.Empty;
		}
		if (!IsEventValid(_1))
		{
			return string.Empty;
		}
		return m_eventIDToNameDictionary.get_Item(_1);
	}

	public float GetEventLength(string _1)
	{
		if (string.IsNullOrEmpty(_1) || !IsInit)
		{
			return 0f;
		}
		if (!IsEventValid(_1))
		{
			return 0f;
		}
		if (m_eventDictionary.get_Item(_1).DurationType == WwiseBanksManifestAsset.WwiseAkEvent.DurationTypeEnum.Infinite)
		{
			return -1f;
		}
		return m_eventDictionary.get_Item(_1).Duration;
	}

	private bool IsEventValid(string _1)
	{
		if (string.IsNullOrEmpty(_1) || !IsInit)
		{
			return false;
		}
		return m_eventDictionary.ContainsKey(_1);
	}

	private bool IsEventValid(uint _1)
	{
		if (_1 == 0 || !IsInit)
		{
			return false;
		}
		return m_eventIDToNameDictionary.ContainsKey(_1);
	}

	private bool IsSwitchGroupValid(string _1, string _1)
	{
		if (string.IsNullOrEmpty(_1) || string.IsNullOrEmpty(_1) || !IsInit)
		{
			return false;
		}
		if (m_switchGroupDictionary.ContainsKey(_1))
		{
			return m_switchGroupDictionary.get_Item(_1).Contains(_1);
		}
		return false;
	}

	private void CreateEventDictionary(List<WwiseBanksManifestAsset.WwiseAkBank> _1)
	{
		m_eventDictionary = new Dictionary<string, WwiseBanksManifestAsset.WwiseAkEvent>();
		m_eventIDToNameDictionary = new Dictionary<uint, string>();
		foreach (WwiseBanksManifestAsset.WwiseAkBank item in _1)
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

	private void CreateSwitchGroupDictionary(List<WwiseBanksManifestAsset.WwiseAkSwitch> _1)
	{
		m_switchGroupDictionary = new Dictionary<string, HashSet<string>>();
		foreach (WwiseBanksManifestAsset.WwiseAkSwitch item in _1)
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
