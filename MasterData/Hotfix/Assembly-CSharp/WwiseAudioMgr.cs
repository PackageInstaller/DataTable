using System;
using System.Collections.Generic;
using System.IO;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

public class WwiseAudioMgr : MonoBehaviour
{
	public class Playing
	{
		public string bankName;

		public string eventName;

		public GameObject go;

		public uint id;

		public void Post(Action<Playing> success, Action<uint> finish, Action<uint, float> played = null)
		{
			if (string.IsNullOrEmpty(eventName))
			{
				if (go != null)
				{
					Debug.LogError("try play empty: " + go.name);
				}
				return;
			}
			string evtName = eventName;
			id = AkSoundEngine.PostEvent(evtName, go, 9u, (object _, AkCallbackType in_type, AkCallbackInfo in_info) =>
			{
				switch (in_type)
				{
				case AkCallbackType.AK_Duration:
				{
					AkDurationCallbackInfo akDurationCallbackInfo = in_info as AkDurationCallbackInfo;
					float num = 0f;
					if (akDurationCallbackInfo != null)
					{
						num = akDurationCallbackInfo.fEstimatedDuration / 1000f;
						if (MonoSingleton<WwiseAudioMgr>.Valid())
						{
							MonoSingleton<WwiseAudioMgr>.Get().PlayingEventDuration_add(evtName, num);
						}
					}
					played?.Invoke(id, num);
					break;
				}
				case AkCallbackType.AK_EndOfEvent:
					finish?.Invoke(id);
					if (MonoSingleton<WwiseAudioMgr>.Valid())
					{
						MonoSingleton<WwiseAudioMgr>.Get().PlayingEventDuration_remove(evtName);
					}
					Singleton<SignalManager>.Get().Find<Signal_wwise__audioPlayEnd>()?.Invoke(evtName);
					break;
				}
			}, null);
			success?.Invoke(this);
		}

		public void Stop(int duration = 0)
		{
			if (!string.IsNullOrEmpty(eventName))
			{
				AkSoundEngine.ExecuteActionOnEvent(eventName, AkActionOnEventType.AkActionOnEventType_Stop, go, duration, AkCurveInterpolation.AkCurveInterpolation_Linear);
				eventName = null;
			}
		}

		public void Stop(string stopEvent)
		{
			if (!string.IsNullOrEmpty(stopEvent))
			{
				AkSoundEngine.PostEvent(stopEvent, go);
			}
		}
	}

	private class BankInfo
	{
		public string bankName;

		public uint bankId;

		public float unloadTime;

		public int refCount;
	}

	private class EventInfo
	{
		public string bankName;

		public string eventName;
	}

	public class AudioLanguageData
	{
		public long RemoteLength;

		public bool Updating;

		public string Language { get; private set; }

		public bool Valid
		{
			get
			{
				if (Language == "None" || Language == Singleton<LocalizationManager>.Get().DefaultVoice)
				{
					return true;
				}
				return Directory.Exists(Singleton<AssetsManager>.Get().GetLocalAudioPath() + "/" + Language);
			}
		}

		public AudioLanguageData(string language)
		{
			Language = language;
			RemoteLength = 0L;
			Updating = false;
		}
	}

	public const string RTPC_STRING_VOLUME__MASTER = "Bus_Master";

	public const string RTPC_STRING_VOLUME__BGM = "Bus_Music";

	public const string RTPC_STRING_VOLUME__SE = "Bus_Sound";

	public const string RTPC_STRING_VOLUME__CV = "Bus_Voice";

	public const string RTPC_STRING_VOLUME__UI = "Bus_UI";

	public const string RTPC_STRING_CHARACTER_TYPE = "Sound_DiffP";

	public const string EVENT_STOP_MUSIC = "Stop_Music";

	public const string EVENT_STOP_SOUND = "Stop_Sound";

	public const string EVENT_STOP_SOUND_LOOP = "Stop_Sound_Loop";

	public const string EVENT_SLOW_MOTION = "Common_SlowMotion";

	public const string STATE_GROUP_GAMERATE = "GameRate";

	public const string STATE_GROUP_GAMERATE__NORMAL = "Normal";

	public const string STATE_GROUP_GAMERATE__SLOW = "Slow";

	public const string STATE_GROUP_COMBATSTAGE = "Music_Combat_Stage";

	public const string STATE_GROUP_COMBATSTAGE__NORMAL = "Normal";

	public const string STATE_GROUP_COMBATSTAGE__ELITE = "Elite";

	public Transform listener;

	private Dictionary<string, BankInfo> _bankUsePool = new Dictionary<string, BankInfo>();

	private Dictionary<string, BankInfo> _bankRecyclePool = new Dictionary<string, BankInfo>();

	private List<BankInfo> _bankUnloadPool = new List<BankInfo>();

	private Dictionary<uint, Playing> _sfxPlayingPool = new Dictionary<uint, Playing>();

	private List<Playing> _bgmPlayings = new List<Playing>();

	private Playing _voicePlaying;

	private Dictionary<string, float> _dictRunTimeEventDruation = new Dictionary<string, float>();

	private Dictionary<string, EventInfo> _dictEventToBankName = new Dictionary<string, EventInfo>();

	private string _remoteUri;

	private readonly List<AudioLanguageData> _remoteLanguageList = new List<AudioLanguageData>();

	private readonly List<string> _ignoreUpdateLanguage = new List<string>();

	public List<AudioLanguageData> RemoteLanguageList => _remoteLanguageList;

	public bool IsUpdating
	{
		get
		{
			foreach (AudioLanguageData remoteLanguage in _remoteLanguageList)
			{
				if (remoteLanguage.Updating)
				{
					return true;
				}
			}
			return false;
		}
	}

	public List<string> IgnoreUpdateLanguage
	{
		get
		{
			_ignoreUpdateLanguage.Clear();
			for (int i = 0; i < _remoteLanguageList.Count; i++)
			{
				AudioLanguageData audioLanguageData = _remoteLanguageList.get_Item(i);
				if (!audioLanguageData.Valid && !audioLanguageData.Updating)
				{
					_ignoreUpdateLanguage.Add(_remoteLanguageList.get_Item(i).Language);
				}
			}
			return _ignoreUpdateLanguage;
		}
	}

	public void PlayingEventDuration_add(string in_eventName, float in_duration)
	{
		if (!in_eventName.IsNullOrEmpty() && !_dictRunTimeEventDruation.ContainsKey(in_eventName))
		{
			_dictRunTimeEventDruation.set_Item(in_eventName, in_duration);
		}
	}

	public void PlayingEventDuration_remove(string in_eventName)
	{
		if (!in_eventName.IsNullOrEmpty() && _dictRunTimeEventDruation.ContainsKey(in_eventName))
		{
			_dictRunTimeEventDruation.Remove(in_eventName);
		}
	}

	public float PlayingEventDuration_get(string in_eventName)
	{
		if (!in_eventName.IsNullOrEmpty() && _dictRunTimeEventDruation.ContainsKey(in_eventName))
		{
			return _dictRunTimeEventDruation.get_Item(in_eventName);
		}
		return 0f;
	}

	public bool IsPlayingBGM(string bgm)
	{
		if (_bgmPlayings == null || string.IsNullOrEmpty(bgm))
		{
			return false;
		}
		foreach (Playing bgmPlaying in _bgmPlayings)
		{
			if (!string.IsNullOrEmpty(bgmPlaying.eventName) && bgm.Contains(bgmPlaying.eventName))
			{
				return true;
			}
		}
		return false;
	}

	public void SetMainVolume(float vol)
	{
		SetRTPC("Bus_Master", vol * 100f);
	}

	public void SetBGMVolume(float vol)
	{
		SetRTPC("Bus_Music", vol * 100f);
	}

	public void SetSFXVolume(string rtpcParam, float vol)
	{
		SetRTPC(rtpcParam, vol * 100f);
	}

	public void SetRTPC(string rtpcName, float value)
	{
		AkSoundEngine.SetRTPCValue(rtpcName, value);
	}

	public void SetState(string in_stateGroupName, string in_stateName)
	{
		AkSoundEngine.SetState(in_stateGroupName, in_stateName);
		if (in_stateName == "Slow")
		{
			AkSoundEngine.PostEvent("Common_SlowMotion", null);
		}
	}

	public uint CommonWwise_play(string in_fullName, Action<uint, float> cb = null)
	{
		uint result = 0u;
		if (!in_fullName.IsNullOrEmpty())
		{
			string[] array = in_fullName.Split("/");
			if (array.Length == 2)
			{
				Playing playing = new Playing
				{
					bankName = array[0],
					eventName = array[1],
					go = gameObject
				};
				PlaySFX(playing, cb);
				result = playing.id;
			}
		}
		return result;
	}

	public uint CommonWwise_play(string in_bankName, string in_eventName, Action<uint, float> cb = null)
	{
		uint result = 0u;
		if (!in_bankName.IsNullOrEmpty() && !in_eventName.IsNullOrEmpty())
		{
			Playing playing = new Playing
			{
				bankName = in_bankName,
				eventName = in_eventName,
				go = gameObject
			};
			PlaySFX(playing, cb);
			result = playing.id;
		}
		return result;
	}

	public void CommonWwise_play(uint playingId)
	{
		_sfxPlayingPool.TryGetValue(playingId, out var value);
		if (value != null)
		{
			PlaySFX(value);
		}
	}

	public void CommonWwise_stop(uint in_playingId)
	{
		StopSFX(in_playingId, isloop: false);
	}

	public void PlayBGM(string path, bool stopNow = true)
	{
		if (!path.IsNullOrEmpty())
		{
			int num = path.IndexOf('/');
			if (num != -1)
			{
				string bankName = path.Substring(0, num);
				string eventName = path.Substring(num + 1);
				PlayBGM(bankName, eventName, stopNow);
			}
			else
			{
				Debug.LogError("Play BGM Error: Invalid bgm path");
			}
		}
	}

	public void PlayBGM(string bankName, string eventName, bool stopNow = true)
	{
		bankName = GetWwiseEventBank(eventName, bankName);
		if (bankName.IsNullOrEmpty() || eventName.IsNullOrEmpty())
		{
			return;
		}
		if (stopNow)
		{
			StopBGM();
		}
		LoadSoundBank(bankName, (bool ret) =>
		{
			if (ret)
			{
				Playing playing = new Playing();
				playing.bankName = bankName;
				playing.eventName = eventName;
				playing.go = gameObject;
				playing.Post((Playing p) =>
				{
					if (p.id != 0)
					{
						_bgmPlayings?.Add(p);
					}
					else
					{
						UnloadSoundBank(p.bankName, immediate: true);
					}
				}, null);
			}
		});
	}

	public void PlayVoice(string path, Action finish = null, Action<float> played = null)
	{
		StopVoice();
		if (path.IsNullOrEmpty())
		{
			return;
		}
		int num = path.IndexOf('/');
		if (num != -1)
		{
			string bankName = path.Substring(0, num);
			string eventName = path.Substring(num + 1);
			if (bankName.IsNullOrEmpty() || eventName.IsNullOrEmpty())
			{
				return;
			}
			bankName = GetWwiseEventBank(eventName, bankName);
			LoadSoundBank(bankName, (bool ret) =>
			{
				if (ret)
				{
					Playing playing = new Playing();
					playing.bankName = bankName;
					playing.eventName = eventName;
					playing.go = gameObject;
					playing.Post((Playing p) =>
					{
						if (p.id != 0)
						{
							_voicePlaying = p;
						}
						else
						{
							UnloadSoundBank(p.bankName, immediate: true);
						}
					}, (uint id) =>
					{
						finish?.Invoke();
					}, (uint id, float duration) =>
					{
						played?.Invoke(duration);
					});
				}
				else
				{
					finish?.Invoke();
				}
			});
		}
		else
		{
			Debug.LogError("Play Voice Error: Invalid voice path");
		}
	}

	public void PlaySFX(string path, Action<uint, float> cb = null)
	{
		if (path.IsNullOrEmpty())
		{
			return;
		}
		int num = path.IndexOf('/');
		if (num != -1)
		{
			string text = path.Substring(0, num);
			string text2 = path.Substring(num + 1);
			if (!text.IsNullOrEmpty() && !text2.IsNullOrEmpty())
			{
				text = GetWwiseEventBank(text2, text);
				PlaySFX(new Playing
				{
					bankName = text,
					eventName = text2,
					go = gameObject
				}, cb);
			}
		}
		else
		{
			Debug.LogError("Play SFX Error: Invalid sfx path");
		}
	}

	public void PlaySFX(Playing playing, Action<uint, float> cb = null)
	{
		playing.bankName = GetWwiseEventBank(playing.eventName, playing.bankName);
		if (playing.eventName.IsNullOrEmpty() || playing.bankName.IsNullOrEmpty())
		{
			Debug.LogError("try playing empty " + ((playing.go != null) ? playing.go.name : ""));
			return;
		}
		LoadSoundBank(playing.bankName, (bool ret) =>
		{
			if (ret)
			{
				playing.Post(AddSFXPlaying, RemoveSFXPlaying, cb);
			}
		});
	}

	public VecStr2 GetNowPlayingBgm()
	{
		if (_bgmPlayings == null || _bgmPlayings.Count == 0)
		{
			return VecStr2.zero;
		}
		Playing playing = _bgmPlayings.get_Item(0);
		if (playing != null && !playing.bankName.IsNormalized() && !playing.eventName.IsNormalized())
		{
			return new VecStr2(playing.bankName, playing.eventName);
		}
		return VecStr2.zero;
	}

	public void StopBGM(int duration = 500)
	{
		if (_bgmPlayings == null)
		{
			return;
		}
		foreach (Playing bgmPlaying in _bgmPlayings)
		{
			bgmPlaying.Stop(duration);
			UnloadSoundBank(bgmPlaying.bankName, immediate: false);
		}
		_bgmPlayings.Clear();
	}

	public void StopVoice()
	{
		if (_voicePlaying != null)
		{
			_voicePlaying.Stop(500);
			UnloadSoundBank(_voicePlaying.bankName, immediate: false);
			_voicePlaying = null;
		}
	}

	public void StopSFX(uint id, bool isloop)
	{
		if (_sfxPlayingPool.TryGetValue(id, out var value))
		{
			value.Stop();
		}
	}

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectAudioPlay>(Callback_EffectAudioPlay);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectAudioStop>(Callback_EffectAudioStop);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__Create>(Callback_CombaterCreate);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__RemoveCombater>(Callback_CombaterDestroy);
		Singleton<SignalManager>.Get().Subscribe<Signal_AssetBundleDownloadComplete>(CallBack_DownloadComplete);
	}

	private void Start()
	{
		AkSoundEngine.AddBasePath(Singleton<AssetsManager>.Get().GetLocalAudioPath());
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectAudioPlay>(Callback_EffectAudioPlay);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectAudioStop>(Callback_EffectAudioStop);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__Create>(Callback_CombaterCreate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__RemoveCombater>(Callback_CombaterDestroy);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_AssetBundleDownloadComplete>(CallBack_DownloadComplete);
	}

	private void Update()
	{
		_bankUnloadPool.Clear();
		foreach (KeyValuePair<string, BankInfo> item in _bankRecyclePool)
		{
			item.Value.unloadTime += Time.unscaledDeltaTime;
			if (item.Value.unloadTime >= 10f)
			{
				_bankUnloadPool.Add(item.Value);
			}
		}
		for (int i = 0; i < _bankUnloadPool.Count; i++)
		{
			_bankRecyclePool.Remove(_bankUnloadPool.get_Item(i).bankName);
			AkSoundEngine.UnloadBank(_bankUnloadPool.get_Item(i).bankId, IntPtr.Zero, null, null);
		}
	}

	private void LoadSoundBank(string bankName, Action<bool> cb)
	{
		if (Singleton<LocalizationManager>.Get().Voice == "None" && bankName == "Voice")
		{
			cb?.Invoke(obj: false);
			return;
		}
		if (_bankUsePool.TryGetValue(bankName, out var value))
		{
			value.refCount++;
			cb?.Invoke(obj: true);
			return;
		}
		if (_bankRecyclePool.TryGetValue(bankName, out value))
		{
			_bankRecyclePool.Remove(bankName);
			value.refCount = 1;
			value.unloadTime = 0f;
			_bankUsePool.Add(bankName, value);
			cb?.Invoke(obj: true);
			return;
		}
		AKRESULT aKRESULT = AkSoundEngine.LoadBank(bankName, out var out_bankID);
		if (aKRESULT == AKRESULT.AK_Success || aKRESULT == AKRESULT.AK_BankAlreadyLoaded)
		{
			_bankUsePool.Add(bankName, new BankInfo
			{
				bankName = bankName,
				bankId = out_bankID,
				refCount = 1,
				unloadTime = 0f
			});
			cb?.Invoke(obj: true);
		}
		else
		{
			cb?.Invoke(obj: false);
		}
	}

	private void UnloadSoundBank(string bankName, bool immediate)
	{
		if (!_bankUsePool.TryGetValue(bankName, out var value))
		{
			return;
		}
		value.refCount--;
		if (value.refCount <= 0)
		{
			_bankUsePool.Remove(bankName);
			if (immediate)
			{
				AkSoundEngine.UnloadBank(value.bankId, IntPtr.Zero, null, null);
			}
			else
			{
				_bankRecyclePool.Add(bankName, value);
			}
		}
	}

	private void UnloadSoundBankOfPrefix(string bankPrefix, bool immediate)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, BankInfo> item in _bankUsePool)
		{
			if (item.Key.StartsWith(bankPrefix))
			{
				item.Value.refCount--;
				if (item.Value.refCount <= 0)
				{
					list.Add(item.Key);
				}
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			string key = list.get_Item(i);
			if (_bankUsePool.TryGetValue(key, out var value))
			{
				if (immediate)
				{
					AkSoundEngine.UnloadBank(value.bankId, IntPtr.Zero, null, null);
				}
				else
				{
					_bankRecyclePool.Add(key, value);
				}
				_bankUsePool.Remove(key);
			}
		}
	}

	private void AddSFXPlaying(Playing playing)
	{
		if (playing.id != 0)
		{
			if (!_sfxPlayingPool.ContainsKey(playing.id))
			{
				_sfxPlayingPool.set_Item(playing.id, playing);
			}
		}
		else
		{
			UnloadSoundBank(playing.bankName, immediate: true);
		}
	}

	private void RemoveSFXPlaying(uint id)
	{
		if (_sfxPlayingPool.TryGetValue(id, out var value))
		{
			_sfxPlayingPool.Remove(id);
			UnloadSoundBank(value.bankName, immediate: false);
		}
	}

	private void Callback_EffectAudioPlay(GameObject go)
	{
		CUWwiseEvent component = go.GetComponent<CUWwiseEvent>();
		if (component != null)
		{
			component.Play();
		}
		else
		{
			Debug.LogError("Found invalid wwise event object " + go.name);
		}
	}

	private void Callback_EffectAudioStop(GameObject go)
	{
		CUWwiseEvent component = go.GetComponent<CUWwiseEvent>();
		if (component != null)
		{
			component.Stop();
		}
	}

	private void Callback_CombaterCreate(DCombater combater)
	{
		if (combater != null && !(combater.BindChar == null) && combater.BindChar.Data != null && !(combater.BindChar.ActiveModel == null) && combater.Camp == Camp.Red && AkSoundEngine.RegisterGameObj(combater.BindChar.ActiveModel.gameObject) == AKRESULT.AK_Success)
		{
			AkSoundEngine.SetRTPCValue("Sound_DiffP", (combater.Data.type == 0) ? 0f : 1f, combater.BindChar.ActiveModel.gameObject);
		}
	}

	private void Callback_CombaterDestroy(DCombater combater)
	{
		if (combater != null && !(combater.BindChar == null) && combater.BindChar.Data != null && !(combater.BindChar.ActiveModel == null) && combater.Camp == Camp.Red)
		{
			AkSoundEngine.UnregisterGameObj(combater.BindChar.ActiveModel.gameObject);
		}
	}

	public string GetWwiseEventBank(string eventName, string bankName)
	{
		if (!eventName.IsNullOrEmpty() && _dictEventToBankName.ContainsKey(eventName))
		{
			return _dictEventToBankName.get_Item(eventName).bankName;
		}
		return bankName;
	}

	public void LoadWwiseBankTxt()
	{
		string path = "Wwise/WwiseBankEvent";
		TextAsset textAsset = Singleton<AssetsManager>.Get().Load<TextAsset>(path);
		if (textAsset == null || textAsset.text.IsNullOrEmpty())
		{
			return;
		}
		_dictEventToBankName.Clear();
		string[] array = textAsset.text.Split('\n');
		foreach (string text in array)
		{
			if (text.IsNullOrEmpty())
			{
				continue;
			}
			string[] array2 = text.Split(',');
			if (array2.Length >= 2 && !array2[0].IsNullOrEmpty() && !array2[1].IsNullOrEmpty())
			{
				string text2 = array2[0].Trim();
				string text3 = array2[1].Trim();
				if (!text2.IsNullOrEmpty() && !text3.IsNullOrEmpty() && !_dictEventToBankName.ContainsKey(text2))
				{
					_dictEventToBankName.Add(text2, new EventInfo
					{
						eventName = text2,
						bankName = text3
					});
				}
			}
		}
	}

	public AudioLanguageData GetLanguageData(string language)
	{
		foreach (AudioLanguageData remoteLanguage in _remoteLanguageList)
		{
			if (remoteLanguage.Language == language)
			{
				return remoteLanguage;
			}
		}
		return new AudioLanguageData(language);
	}

	public bool SwitchAudioLanguage(string language)
	{
		if (!GetLanguageData(language).Valid)
		{
			return false;
		}
		AKRESULT aKRESULT = AkSoundEngine.SetCurrentLanguage(language);
		if (aKRESULT == AKRESULT.AK_Success)
		{
			UnloadSoundBankOfPrefix("Voice_", immediate: true);
			return true;
		}
		Debug.LogError($"Wwise set language:{language} AKRESULT:{aKRESULT}");
		return false;
	}

	public void DownloadAudioLanguage(string language, Action<AudioLanguageData> finish)
	{
		if (IsUpdating)
		{
			Debug.LogError("Please wait for the previous download to complete!");
			return;
		}
		AudioLanguageData languageData = GetLanguageData(language);
		GameMain.RunTask(Singleton<AssetsManager>.Get().DownloadRemoteBundleInfo(_remoteUri, (ResBundleInfo remoteBundle) =>
		{
			if (remoteBundle != null)
			{
				languageData.Updating = true;
				GameMain.RunTask(Singleton<AssetsManager>.Get().DownloadAudioRes(remoteBundle, languageData, (CheckBundleResult result) =>
				{
					if (result == CheckBundleResult.Downloaded)
					{
						if (languageData.Updating)
						{
							languageData.Updating = false;
						}
						else
						{
							DeleteAudioLanguage(language);
						}
						finish?.Invoke(languageData);
					}
				}));
			}
			else
			{
				finish?.Invoke(languageData);
			}
		}));
	}

	public void CancelAudioLanguageUpdate(string language = "")
	{
		if (string.IsNullOrEmpty(language))
		{
			foreach (AudioLanguageData remoteLanguage in _remoteLanguageList)
			{
				if (remoteLanguage.Updating)
				{
					remoteLanguage.Updating = false;
				}
			}
			return;
		}
		GetLanguageData(language).Updating = false;
	}

	public void DeleteAudioLanguage(string language)
	{
		if (string.IsNullOrEmpty(language))
		{
			return;
		}
		AudioLanguageData languageData = GetLanguageData(language);
		if (languageData.Updating)
		{
			languageData.Updating = false;
			return;
		}
		string path = Singleton<AssetsManager>.Get().GetLocalAudioPath() + "/" + language;
		if (Directory.Exists(path))
		{
			Directory.Delete(path, recursive: true);
			Singleton<AssetsManager>.Get().CheckLocalAudio();
		}
	}

	public void ResetAllLanguageState(ResBundleInfo remoteInfo)
	{
		if (remoteInfo == null)
		{
			_remoteUri = null;
			return;
		}
		_remoteUri = remoteInfo.Uri;
		List<string> list = new List<string>();
		string localAudioPath = Singleton<AssetsManager>.Get().GetLocalAudioPath();
		if (Directory.Exists(localAudioPath))
		{
			string[] directories = Directory.GetDirectories(localAudioPath, "*", SearchOption.TopDirectoryOnly);
			foreach (string path in directories)
			{
				list.Add(Path.GetFileName(path));
			}
		}
		_remoteLanguageList.Clear();
		string voice = Singleton<LocalizationManager>.Get().Voice;
		for (int j = 0; j < remoteInfo.audio.Length; j++)
		{
			string path2 = remoteInfo.audio[j].path;
			string text = path2.Substring(path2.IndexOf("/") + 1);
			int num = text.IndexOf("/");
			if (num >= 0)
			{
				string text2 = text.Substring(0, num);
				AudioLanguageData languageData = GetLanguageData(text2);
				languageData.RemoteLength += remoteInfo.audio[j].length;
				if (voice == text2 || list.Contains(text2))
				{
					languageData.Updating = true;
				}
				if (!_remoteLanguageList.Contains(languageData))
				{
					_remoteLanguageList.Add(languageData);
				}
			}
		}
	}

	public void CallBack_DownloadComplete()
	{
		foreach (AudioLanguageData remoteLanguage in _remoteLanguageList)
		{
			if (remoteLanguage.Updating)
			{
				remoteLanguage.Updating = false;
			}
		}
		SwitchAudioLanguage(Singleton<LocalizationManager>.Get().Voice);
	}
}
