using System.IO;
using UnityEngine;

public class GameAudioManger : HotBehaviour
{
	private FadeMusic _curBGM;

	private FadeMusic _oldBGM;

	private AudioSource _voiceAudio;

	private GameObject _gameAudioMangerObject;

	private PlayVoiceManager _voiceManager;

	private BattleSoundEffectManager _battleSoundEffectManager;

	private WwiseDicInit wDicInit;

	public static GameAudioManger Inst;

	private static string _bgmWhenShutDownMusic;

	private static string _voicingCharacter;

	private static string _lastvoicingCharacter;

	public bool IsChangeCard;

	public bool canPlayClickSoundEffect { get; private set; } = true;

	public static void InitCreate()
	{
		if (Inst == null)
		{
			Inst = GetGameAudioManger();
		}
		else
		{
			Debug.Log("音频系统已初始化");
		}
	}

	private static GameAudioManger GetGameAudioManger()
	{
		GameObject gameObject = new GameObject("GameAudioManger");
		GameAudioManger gameAudioManger = gameObject.AddHotComponent<GameAudioManger>();
		gameObject.AddComponent<AkInitializer>();
		Object.DontDestroyOnLoad(gameObject);
		gameAudioManger._gameAudioMangerObject = gameObject;
		gameAudioManger.Init();
		return gameAudioManger;
	}

	private void Init()
	{
		if (_curBGM == null)
		{
			_curBGM = FadeMusic.Create(_gameAudioMangerObject.transform);
		}
		if (_oldBGM == null)
		{
			_oldBGM = FadeMusic.Create(_gameAudioMangerObject.transform);
		}
		CreateWwiseInit();
		CreateVoiceAudio();
		CreateBattleSoundEffect();
		SetBGMVolume(float.Parse(Cookie.GetPublic("MusicVolume", "1")));
		SetVoiceVolume(float.Parse(Cookie.GetPublic("VoiceVolume", "1")));
		SetBattleSoundEffectVolume(float.Parse(Cookie.GetPublic("AudioVolume", "1")));
	}

	private void CreateWwiseInit()
	{
		GameObject gameObject = new GameObject("WwiseInitObj");
		Common.SetParent(gameObject.transform, _gameAudioMangerObject.transform);
		GameObject gameObject2 = new GameObject("BGMObj");
		Common.SetParent(gameObject2.transform, gameObject.transform);
		GameObject gameObject3 = new GameObject("VoiceObj");
		Common.SetParent(gameObject3.transform, gameObject.transform);
		AkBankManager.LoadBank("InitBank", decodeBank: false, saveDecodedBank: false);
	}

	private void JudgePlayBGM()
	{
		if (bool.Parse(Cookie.GetPublic("MusicSet", "true")))
		{
			PlayBGM();
		}
	}

	private void CreateVoiceAudio()
	{
		GameObject gameObject = new GameObject("VoicePlayer");
		Common.SetParent(gameObject.transform, _gameAudioMangerObject.transform);
		_voiceAudio = gameObject.AddComponent<AudioSource>();
		_voiceManager = new PlayVoiceManager(_voiceAudio);
	}

	private void CreateBattleSoundEffect()
	{
		GameObject gameObject = new GameObject("BattleSoundEffectPlayer");
		Common.SetParent(gameObject.transform, _gameAudioMangerObject.transform);
		_battleSoundEffectManager = new BattleSoundEffectManager(gameObject);
	}

	public void PlayBGM(string path = "home_bgm_01")
	{
		if (!bool.Parse(Cookie.GetPublic("MusicSet", "true")))
		{
			_bgmWhenShutDownMusic = path;
		}
		else
		{
			_curBGM.StartFadeIn(path);
		}
	}

	public void StopBGM()
	{
		_curBGM.StopMusic();
	}

	public void PauseBGM(string musicEvent)
	{
		_curBGM.PauseMusic(musicEvent);
	}

	public void ResumeBGN(string musicEvent)
	{
		_curBGM.ResumeMusic(musicEvent);
	}

	public void PlayStoryMusicEventByAction(string _eventAction, string _eventName)
	{
		if (bool.Parse(Cookie.GetPublic("MusicSet", "true")))
		{
			_curBGM.StoryMusicActionSelector(_eventAction, _eventName);
		}
	}

	public void StopStoryMusic(string _eventName, float _fadeoutTime)
	{
		if (bool.Parse(Cookie.GetPublic("MusicSet", "true")))
		{
			_curBGM.StopMusicByPlayingID(_eventName, _fadeoutTime);
		}
	}

	public void SetBGMVolume(float volume)
	{
		_curBGM.SetVolume(volume);
	}

	public void ShutDownMusic()
	{
		_curBGM.StopMusic();
		_bgmWhenShutDownMusic = FadeMusic.curBGMPlaying;
	}

	public void ResumeMusic()
	{
		_curBGM.StartFadeIn(_bgmWhenShutDownMusic);
		_bgmWhenShutDownMusic = null;
	}

	public void PlayResultMusic(int star, string eventName = "default")
	{
		if (star != 0)
		{
			string path = $"battle_win_{eventName}";
			PlayBGM(path);
		}
		else
		{
			string path2 = $"battle_fail_{eventName}";
			PlayBGM(path2);
		}
	}

	private void ClearBGM()
	{
		_curBGM.Clear();
	}

	public void LoadCharBattleSound(BaseUnitModel _model)
	{
		int cardId = _model.cardId;
		int skinId = _model.skinId;
		string armySoldierStr = _model.ArmySoldier.ToString();
		_battleSoundEffectManager.LoadBattleCharacterSkillBanks(cardId, skinId);
		_battleSoundEffectManager.LoadBattleCharacterBaseBanks(armySoldierStr);
	}

	public void UnloadCharBattleSound()
	{
		_battleSoundEffectManager.UnloadBattleCharBNK();
	}

	public void PlayAudioByName(string audioName)
	{
		if (string.IsNullOrEmpty(audioName))
		{
			Debug.LogWarning("音效名不正确");
		}
		else
		{
			_battleSoundEffectManager.Play(audioName);
		}
	}

	public void PlayUIAudioByName(string ui = "click_Play")
	{
		_battleSoundEffectManager.PlayUISound(ui);
	}

	public void PlayStorySound(string seAction, string effectAudio)
	{
		_battleSoundEffectManager.StorySoundActionSelector(seAction, effectAudio);
	}

	public void PlayVoice(int cardId, string voiceId, WMCallBackVoid callBackVoid, int skinId = 1)
	{
		_voiceManager.PlayVoice(cardId, voiceId, callBackVoid, skinId);
	}

	public void PlayVoiceByName(int cardId, string voiceName, WMCallBackVoid callBackVoid, WMCallBackFloat callBackFloat)
	{
		_voiceManager.PlayVoiceByName(cardId, voiceName, callBackVoid, callBackFloat);
	}

	public void StopVoice(bool isCallBack)
	{
		_voiceManager.StopVoice(isCallBack);
	}

	public void SetVoiceVolume(float volume)
	{
		_voiceManager.SetVolume(volume);
	}

	public string GetPlayingVoice()
	{
		return _voiceManager.GetPlayingVoice();
	}

	private void ClearVoice()
	{
		_voiceManager.Clear();
	}

	public void PlayBattleSoundEffect(BattleSoundEffectType type, int subType = -1)
	{
		if (type == BattleSoundEffectType.Weather)
		{
			canPlayClickSoundEffect = true;
		}
		_battleSoundEffectManager.Play(type, subType);
	}

	public void PlayBattleSoundEffect(BattleSoundEffectType type, GameObject gameobject, int subType = -1)
	{
		if (type == BattleSoundEffectType.Weather)
		{
			canPlayClickSoundEffect = true;
		}
		_battleSoundEffectManager.Play(type, gameobject, subType);
	}

	public void PlayBattleSoundEffectByTwoSubType(BattleSoundEffectType type, int subTypeA, int subTypeB)
	{
		if (type == BattleSoundEffectType.Weather)
		{
			canPlayClickSoundEffect = true;
		}
		_battleSoundEffectManager.PlayByTwoSubType(type, subTypeA, subTypeB);
	}

	public void StopBattleMoveSoundEffect()
	{
		_battleSoundEffectManager.StopMoveAudio();
	}

	public void StopBattleSoundEffect()
	{
		_battleSoundEffectManager.StopAllAudio();
		canPlayClickSoundEffect = false;
	}

	public void SetBattleSoundEffectVolume(float volume)
	{
		_battleSoundEffectManager.SetVolume(volume);
	}

	public void OpenBattleSoundEffect()
	{
		_battleSoundEffectManager.OpenAudio();
	}

	public void CloseBattleSoundEffect()
	{
		_battleSoundEffectManager.CloseAudio();
	}

	public void OpenBattleVoice()
	{
		_voiceManager.OpenVoiceBT();
	}

	public void CloseBattleVoice()
	{
		_voiceManager.CloseVoiceBT();
	}

	private void ClearBattleSoundEffect()
	{
		_battleSoundEffectManager.Clear();
	}

	public void ClearAll()
	{
		StopBGM();
		StopVoice(isCallBack: false);
		StopBattleSoundEffect();
	}

	public void ClearStoryAll(string eventSustain = null)
	{
		_battleSoundEffectManager.StopAllStorySoundAndVoice(eventSustain);
	}

	public void OnDestroy()
	{
		Inst = null;
	}

	public void AddBasePath()
	{
		if (WMUtilPlatform.IsEditor)
		{
			string text = ((WMUtilPlatform.OSPlatform != WMOSPlatform.IOS) ? "Windows" : "iOS");
			string in_pszBasePath = Application.dataPath + "/ResourcesHot/Audio/GeneratedSoundBanks/" + text;
			string in_pszBasePath2 = Application.dataPath + "/ResourcesHot/Audio/GeneratedSoundBanks/" + text + "/Japanese";
			AkSoundEngine.AddBasePath(in_pszBasePath);
			AkSoundEngine.AddBasePath(in_pszBasePath2);
		}
		else
		{
			string text2 = null;
			string text3 = null;
			if (WMUtilPlatform.OSPlatform == WMOSPlatform.ANDROID)
			{
				text3 = Application.streamingAssetsPath + "/Audio/GeneratedSoundBanks/Android";
				text2 = Application.persistentDataPath + "/Audio/Android";
			}
			else if (WMUtilPlatform.OSPlatform == WMOSPlatform.IOS)
			{
				text3 = Application.streamingAssetsPath + "/Audio/GeneratedSoundBanks/iOS";
				text2 = Application.persistentDataPath + "/Audio/iOS";
				if (Directory.Exists(text2))
				{
					Debug.LogError("Audio.iOS is Exists");
				}
				else
				{
					Debug.LogError("Audio.iOS is not Exists");
				}
				DirectoryInfo directoryInfo = new DirectoryInfo(text2);
				if (directoryInfo.GetFiles().Length <= 0)
				{
					Debug.LogError("Audio.iOS Directory is empty");
				}
				else
				{
					Debug.LogError("Audio.iOS Directory is not empty");
					Debug.LogError(GetFileCount(directoryInfo));
				}
			}
			else if (WMUtilPlatform.OSPlatform == WMOSPlatform.WIN)
			{
				text3 = Application.streamingAssetsPath + "/Audio/GeneratedSoundBanks/Windows";
				text2 = Application.persistentDataPath + "/Audio/Windows";
			}
			string addPath = text2 + "/Japanese";
			CreateAddPath(text3, isFull: true);
			CreateAddPath(text3 + "/Japanese", isFull: true);
			CreateAddPath(text2, isFull: false);
			CreateAddPath(addPath, isFull: false);
		}
		AkBankManager.LoadBank("UI", decodeBank: false, saveDecodedBank: false);
	}

	private int GetFileCount(DirectoryInfo directoryInfo)
	{
		int num = directoryInfo.GetFiles().Length;
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		DirectoryInfo[] array = directories;
		foreach (DirectoryInfo directoryInfo2 in array)
		{
			num += GetFileCount(directoryInfo2);
		}
		return num;
	}

	private void CreateBasePath(string basePath)
	{
		AkSoundEngine.SetBasePath(basePath);
	}

	private void CreateAddPath(string addPath, bool isFull)
	{
		if (!isFull && !Directory.Exists(addPath))
		{
			Directory.CreateDirectory(addPath);
		}
		AkSoundEngine.AddBasePath(addPath);
	}

	public void LoadCharInfrasSound(CardBaseModel _model)
	{
		int cardId = _model.CardId;
		int skinId = _model.SkinId;
		string armySoldierStr = _model.ArmySoldier.ToString();
		_battleSoundEffectManager.LoadBattleCharacterSkillBanks(cardId, skinId);
		_battleSoundEffectManager.LoadBattleCharacterBaseBanks(armySoldierStr);
	}
}
