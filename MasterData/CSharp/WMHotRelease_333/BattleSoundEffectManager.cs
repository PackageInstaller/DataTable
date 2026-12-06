using System;
using System.Collections.Generic;
using UnityEngine;

public class BattleSoundEffectManager
{
	public enum StorySoundActionType
	{
		play,
		stop,
		pause,
		resume,
		test
	}

	private FadeMusic _weatherSound;

	private GameObject _parentGo;

	private GameObject AmbSound = new GameObject("Ambience");

	private GameObject UISound = new GameObject("UI");

	public GameObject BattleSound = new GameObject("Battle");

	private UnitAudioForAnimator _unitAudioForAni;

	private WwiseAudioMgr wMgr = new WwiseAudioMgr();

	private GameObject SFXObj;

	public static string _wwiseWeatherAudio = null;

	public static string _wwiseWeatherBnk = null;

	public static string _wwiseUIAudio = null;

	public static string _wwiseUIBnk = null;

	public static string _wwiseCommonAudio = null;

	public static string _wwiseCommonBnk = null;

	public static string _wwiseMoveAudio = null;

	private bool _isClosing;

	private Dictionary<string, WwiseDicInit.SoundConfigXML> _soundConfig = WwiseDicInit.configs;

	private static Dictionary<string, uint> _battleCharacterSoundBanksLoading = new Dictionary<string, uint>();

	public BattleSoundEffectManager(GameObject parentGo)
	{
		_parentGo = parentGo;
		_isClosing = !bool.Parse(Cookie.GetPublic("AudioSet", "true"));
		float num = float.Parse(Cookie.GetPublic("AudioVolume", "1"));
		LoadBattleBanks();
		Common.SetParent(AmbSound.transform, _parentGo.transform);
		Common.SetParent(UISound.transform, _parentGo.transform);
		Common.SetParent(BattleSound.transform, _parentGo.transform);
	}

	public void Play(string audioName)
	{
		wMgr.wPlaySoundEvent(audioName, _parentGo);
	}

	public void PlayUISound(string ui = "click_Play")
	{
		wMgr.wPlaySoundEvent(ui, UISound);
	}

	public void Play(BattleSoundEffectType type, int subType)
	{
		if (!_isClosing || type == BattleSoundEffectType.Weather)
		{
		}
		if (_isClosing)
		{
			return;
		}
		switch (type)
		{
		case BattleSoundEffectType.Click:
			PlayClickAudio();
			return;
		case BattleSoundEffectType.Weather:
			PlayWeatherAudio(subType);
			return;
		case BattleSoundEffectType.Move:
			PlayMoveAudio(subType);
			return;
		case BattleSoundEffectType.Attack:
			LoadAttackAudio(subType);
			return;
		case BattleSoundEffectType.BeHit:
			LoadBeHitAudio(subType);
			return;
		case BattleSoundEffectType.Defeat:
			LoadDefeatAudio(subType);
			return;
		}
		if (WMUtilPlatform.IsEditor)
		{
			EditorDebug.LogError("没有这个战斗音效类型:", type.ToString());
		}
	}

	public void Play(BattleSoundEffectType type, GameObject gameobject, int subType)
	{
		if (!_isClosing || type == BattleSoundEffectType.Weather)
		{
		}
		if (_isClosing)
		{
			return;
		}
		switch (type)
		{
		case BattleSoundEffectType.Weather:
			PlayWeatherAudio(subType);
			return;
		case BattleSoundEffectType.Move:
			PlayMoveAudio(gameobject, subType);
			return;
		case BattleSoundEffectType.Attack:
			LoadAttackAudio(subType);
			return;
		case BattleSoundEffectType.BeHit:
			LoadBeHitAudio(subType);
			return;
		}
		if (WMUtilPlatform.IsEditor)
		{
			EditorDebug.LogError("没有这个战斗音效类型:", type.ToString());
		}
	}

	public void PlayByTwoSubType(BattleSoundEffectType type, int subTypeA, int subTypeB)
	{
		if (!_isClosing || type == BattleSoundEffectType.Weather)
		{
		}
		if (!_isClosing)
		{
			if (type == BattleSoundEffectType.Move)
			{
				PlayMoveAudio(subTypeA, subTypeB);
			}
			else if (WMUtilPlatform.IsEditor)
			{
				EditorDebug.LogError("没有这个战斗音效类型:", type.ToString());
			}
		}
	}

	private void PlayClickAudio(string ui = "click_Play")
	{
		wMgr.wPlaySoundEvent(ui, UISound);
	}

	private void PlayWeatherAudio(int weather)
	{
	}

	private void PlayMoveAudio(int armySoldier)
	{
		string text = "move_" + armySoldier;
		wMgr.wPlaySoundEvent(text + "_Play", _parentGo);
		_wwiseMoveAudio = text;
	}

	private void PlayMoveAudio(int subTypeA, int subTypeB)
	{
		string text = "drv_" + ArmyTypeAudioData.ArmyType[subTypeA] + ArmyTypeAudioData.ArmySoldier[subTypeB];
		wMgr.wPlaySoundEvent(text + "_Play", _parentGo);
		_wwiseMoveAudio = text;
	}

	private void PlayMoveAudio(GameObject gameobject, int armySoldier)
	{
		string text = "move_" + armySoldier;
		wMgr.wPlaySoundEvent(text + "_Play", gameobject);
		_wwiseMoveAudio = text;
	}

	public void StopMoveAudio()
	{
		if (_wwiseMoveAudio != null)
		{
			AkSoundEngine.PostEvent(_wwiseMoveAudio + "_Stop", _parentGo);
			_wwiseMoveAudio = null;
		}
	}

	private void LoadAttackAudio(int armySoldier)
	{
	}

	private void LoadBeHitAudio(int armySoldier)
	{
	}

	private void LoadDefeatAudio(int unitForces)
	{
		string text = ((!UnitForcesManager.Inst.IsPlayerFriend((UnitForces)unitForces)) ? "defeat_enemy" : "defeat_our");
		if (text != null)
		{
			wMgr.wPlaySoundEvent(text + "_Play", UISound);
		}
	}

	public void StorySoundActionSelector(string _eventAction, string _eventName)
	{
		if (_eventName.Contains(".mp3"))
		{
			_eventName = _eventName.Replace(".mp3", string.Empty);
		}
		_eventAction = _eventAction.ToLower();
		StorySoundActionType storySoundActionType;
		try
		{
			storySoundActionType = (StorySoundActionType)Enum.Parse(typeof(StorySoundActionType), _eventAction);
		}
		catch
		{
			EditorDebug.Log("no musicAction");
			return;
		}
		switch (storySoundActionType)
		{
		case StorySoundActionType.play:
			SMActionPlay(_eventName);
			break;
		case StorySoundActionType.stop:
			SMActionStop(_eventName);
			break;
		case StorySoundActionType.pause:
			SMActionPause(_eventName);
			break;
		case StorySoundActionType.resume:
			SMActionResume(_eventName);
			break;
		case StorySoundActionType.test:
			SMActionTest(_eventName);
			break;
		}
	}

	private void SMActionPlay(string _eventName)
	{
		wMgr.wPlayStorySoundAndVoiceEvent(_eventName + "_Play", _parentGo);
	}

	private void SMActionStop(string _eventName)
	{
		wMgr.wPlayStorySoundAndVoiceEvent(_eventName + "_Stop", _parentGo);
	}

	private void SMActionPause(string _eventName)
	{
		wMgr.wPlayStorySoundAndVoiceEvent(_eventName + "_Pause", _parentGo);
	}

	private void SMActionResume(string _eventName)
	{
		wMgr.wPlayStorySoundAndVoiceEvent(_eventName + "_Resume", _parentGo);
	}

	private void SMActionTest(string _eventName)
	{
		AkBankManager.LoadBank(_eventName, decodeBank: false, saveDecodedBank: false);
		AkSoundEngine.PostEvent(_eventName + "_Play", _parentGo, 1u, ClearForCallback, this);
		EditorDebug.Log(_eventName);
	}

	private void ClearForCallback(object in_cookie, AkCallbackType in_type, object in_info)
	{
		AkBankManager.UnloadBank("story_bgm_013");
		EditorDebug.Log("finish");
	}

	public void StopAllAudio()
	{
		wMgr.wPlaySoundEvent("Volume_SFX_Stop");
	}

	public void StopAllStorySoundAndVoice(string eventSustain = null)
	{
		wMgr.wStopAndUnloadStorySoundAndVoiceBanks(eventSustain);
	}

	public void SetVolume(float volume)
	{
		if (_isClosing)
		{
			wMgr.wSetRTPC("Volume_SFX_RTPC", 0f);
		}
		else
		{
			wMgr.wSetRTPC("Volume_SFX_RTPC", volume);
		}
	}

	public void OpenAudio()
	{
		if (_isClosing)
		{
			_isClosing = false;
			wMgr.wSetRTPC("Volume_SFX_RTPC", float.Parse(Cookie.GetPublic("AudioVolume", "1")));
		}
	}

	public void CloseAudio()
	{
		if (!_isClosing)
		{
			_isClosing = true;
		}
		wMgr.wSetRTPC("Volume_SFX_RTPC", 0f);
	}

	private void LoadBattleBanks()
	{
		AkBankManager.LoadBank("Common", decodeBank: false, saveDecodedBank: false);
	}

	public void LoadBattleCharacterSkillBanks(int cardId, int skinId)
	{
		string text = $"skill_{cardId}_{skinId}";
		string text2 = $"skill_{cardId}_{1}";
		bool flag = _battleCharacterSoundBanksLoading.ContainsKey(text2);
		if (_battleCharacterSoundBanksLoading.ContainsKey(text) && flag)
		{
			EditorDebug.LogFormat("AudioBank: <{0}>bank已被加载", text);
			return;
		}
		if (!WwiseDicInit.wBankToID.ContainsKey(text))
		{
			if (skinId == 1)
			{
				EditorDebug.LogFormat("AudioBank: <{0}>无此bank", text);
				return;
			}
			if (!WwiseDicInit.wBankToID.ContainsKey(text2))
			{
				EditorDebug.LogFormat("AudioBank: <{0}>无此bank且无基础bank", text);
				return;
			}
		}
		AKRESULT aKRESULT = AkSoundEngine.LoadBank(text2, out var out_bankID);
		if (aKRESULT == AKRESULT.AK_Success)
		{
			_battleCharacterSoundBanksLoading.Add(text, out_bankID);
			EditorDebug.LogFormat("AudioBank: <{0}>基础bank成功加载", text2);
		}
		else
		{
			EditorDebug.LogFormat("AudioBank: <{1}>基础bank因<{0}>未成功加载", aKRESULT, text2);
		}
		if (skinId == 1)
		{
			return;
		}
		AKRESULT aKRESULT2 = AkSoundEngine.LoadBank(text, out var out_bankID2);
		if (aKRESULT2 == AKRESULT.AK_Success)
		{
			if (_battleCharacterSoundBanksLoading.ContainsKey(text))
			{
				_battleCharacterSoundBanksLoading.set_Item(text, out_bankID2);
			}
			else
			{
				_battleCharacterSoundBanksLoading.Add(text, out_bankID2);
			}
			EditorDebug.LogFormat("AudioBank: <{0}>bank成功加载", text);
		}
		else
		{
			EditorDebug.LogFormat("AudioBank: <{1}>bank因<{0}>未成功加载", aKRESULT2, text);
		}
	}

	public void LoadBattleCharacterBaseBanks(string armySoldierStr)
	{
		string text = $"base_{armySoldierStr}";
		if (_battleCharacterSoundBanksLoading.ContainsKey(text))
		{
			EditorDebug.LogFormat("AudioBank: <{0}>bank已被加载", text);
			return;
		}
		if (!WwiseDicInit.wBankToID.ContainsKey(text))
		{
			EditorDebug.LogFormat("AudioBank: <{0}>无此bank", text);
			return;
		}
		AKRESULT aKRESULT = AkSoundEngine.LoadBank(text, out var out_bankID);
		if (aKRESULT == AKRESULT.AK_Success)
		{
			_battleCharacterSoundBanksLoading.Add(text, out_bankID);
			EditorDebug.LogFormat("AudioBank: <{0}>bank成功加载", text);
		}
		else
		{
			EditorDebug.LogFormat("AudioBank: bank因<{0}>未成功加载", aKRESULT, text);
		}
	}

	public void UnloadBattleCharBNK()
	{
		foreach (KeyValuePair<string, uint> item in _battleCharacterSoundBanksLoading)
		{
			WwiseBank.UnloadBattleCharBNK(item);
			EditorDebug.LogFormat(item.Key);
		}
		_battleCharacterSoundBanksLoading.Clear();
		UnitAudioForAnimator.akGameObjectsClear();
	}

	public void Clear()
	{
		AkBankManager.UnloadBank("Weather");
		AkBankManager.UnloadBank("Common");
		UnitAudioForAnimator.akGameObjectsClear();
	}
}
