using System;
using System.Collections.Generic;
using UnityEngine;

public class FadeMusic : HotBehaviour
{
	public enum StoryMusicActionType
	{
		play,
		stop,
		pause,
		resume,
		test
	}

	private float MaxVolume = 1f;

	private static int _tempId = 0;

	private WwiseAudioMgr wMgr = new WwiseAudioMgr();

	public static string curBGMPlaying;

	public static string curBGMPausing;

	public static uint curBGMPlayingID;

	public static GameObject BGMNormal = new GameObject("BGMNormal");

	public static string _wwiseBGMPlaying = null;

	private static Dictionary<string, uint> _wwiseBGMBankLoading = new Dictionary<string, uint>();

	public string soundPath { get; private set; }

	public static FadeMusic Create(Transform parent)
	{
		GameObject gameObject = new GameObject("bgm_" + _tempId++);
		Common.SetParent(gameObject.transform, parent);
		FadeMusic fadeMusic = gameObject.AddHotComponent<FadeMusic>();
		fadeMusic.Init();
		return fadeMusic;
	}

	private void Init()
	{
		_wwiseBGMBankLoading.Clear();
		_wwiseBGMPlaying = "false";
		MaxVolume = float.Parse(Cookie.GetPublic("MusicVolume", "1"));
	}

	public void StartFadeIn(string soundPath)
	{
		if (soundPath == null)
		{
			soundPath = "home_bgm_01";
		}
		if (soundPath.Contains(".mp3"))
		{
			soundPath = soundPath.Replace(".mp3", string.Empty);
		}
		if (curBGMPlaying != null && soundPath != curBGMPlaying)
		{
			wMgr.wPlayMusicEvent(curBGMPlaying + "_Stop", BGMNormal);
		}
		string text = soundPath;
		string text2 = text;
		if (!(curBGMPlaying == text2) || !(_wwiseBGMPlaying == "true"))
		{
			wMgr.wPlayMusicEventWhenStopUnload(text2 + "_Play", BGMNormal);
			_wwiseBGMPlaying = "true";
			curBGMPlaying = text2;
		}
	}

	public void StopMusic()
	{
		AkSoundEngine.PostEvent("BGM_BUS_Stop", BGMNormal);
		_wwiseBGMPlaying = "false";
		EditorDebug.Log("AudioBGM: STOP!!!");
		Clear();
	}

	public void PauseMusic(string musicEvent = "BGM_BUS_Pause")
	{
		if (!musicEvent.Contains("_Pause"))
		{
			EditorDebug.Log("AudioBGM: PauseFailed because there's no pause event");
			return;
		}
		AkSoundEngine.PostEvent(musicEvent, BGMNormal);
		_wwiseBGMPlaying = "false";
		EditorDebug.Log("AudioBGM: Pause!!!");
	}

	public void ResumeMusic(string musicEvent = "BGM_BUS_Pause")
	{
		if (!musicEvent.Contains("_Resume"))
		{
			EditorDebug.Log("AudioBGM: ResumeFailed because there's no resume event");
			return;
		}
		AkSoundEngine.PostEvent(musicEvent, BGMNormal);
		_wwiseBGMPlaying = "true";
		EditorDebug.Log("AudioBGM: Resume!!!");
	}

	public void SetVolume(float volume)
	{
		wMgr.wSetRTPC("Volume_Music_RTPC", volume);
	}

	public void Clear()
	{
		if (_wwiseBGMPlaying == "true")
		{
			wMgr.wPlayMusicEvent("BGM_BUS_Stop", BGMNormal);
			_wwiseBGMPlaying = "false";
		}
		foreach (KeyValuePair<string, uint> item in _wwiseBGMBankLoading)
		{
			AkBankManager.UnloadBank(item.Key);
		}
		EditorDebug.Log("AudioBGM: CLEAR!!!");
	}

	public void StoryMusicActionSelector(string _eventAction, string _eventName)
	{
		if (_eventName.Contains(".mp3"))
		{
			_eventName = _eventName.Replace(".mp3", string.Empty);
		}
		_eventAction = _eventAction.ToLower();
		StoryMusicActionType storyMusicActionType;
		try
		{
			storyMusicActionType = (StoryMusicActionType)Enum.Parse(typeof(StoryMusicActionType), _eventAction);
		}
		catch
		{
			EditorDebug.Log("no musicAction");
			return;
		}
		switch (storyMusicActionType)
		{
		case StoryMusicActionType.play:
			SMActionPlay(_eventName);
			break;
		case StoryMusicActionType.stop:
			SMActionStop(_eventName);
			break;
		case StoryMusicActionType.pause:
			SMActionPause(_eventName);
			break;
		case StoryMusicActionType.resume:
			SMActionResume(_eventName);
			break;
		case StoryMusicActionType.test:
			SMActionTest(_eventName);
			break;
		}
	}

	private void SMActionPlay(string _eventName)
	{
		if (curBGMPlaying != null && _eventName != curBGMPlaying)
		{
			wMgr.wPlaySoundEvent(curBGMPlaying + "_Stop", BGMNormal);
		}
		_wwiseBGMPlaying = "true";
		curBGMPlaying = _eventName;
		curBGMPlayingID = wMgr.wPlayMusicEventWhenStopUnload(_eventName + "_Play", BGMNormal) + 1;
	}

	private void SMActionStop(string _eventName)
	{
		if (_eventName == curBGMPlaying)
		{
			wMgr.wPlayMusicEvent(_eventName + "_Stop", BGMNormal);
			_wwiseBGMPlaying = "false";
		}
		else
		{
			wMgr.wPlayMusicEvent(_eventName + "_Stop", BGMNormal);
		}
	}

	private void SMActionPause(string _eventName)
	{
		if (_eventName == curBGMPlaying)
		{
			wMgr.wPlayMusicEvent(_eventName + "_Pause", BGMNormal);
			curBGMPausing = _eventName;
		}
		else
		{
			wMgr.wPlayMusicEvent(_eventName + "_Pause", BGMNormal);
		}
	}

	private void SMActionResume(string _eventName)
	{
		if (_eventName == curBGMPausing)
		{
			wMgr.wPlayMusicEvent(_eventName + "_Resume", BGMNormal);
			curBGMPausing = null;
		}
		else
		{
			wMgr.wPlayMusicEvent(_eventName + "_Resume", BGMNormal);
		}
	}

	private void SMActionTest(string _eventName)
	{
		AkBankManager.LoadBank(_eventName, decodeBank: false, saveDecodedBank: false);
		AkSoundEngine.PostEvent(_eventName + "_Play", BGMNormal, 1u, ClearForCallback, this);
		EditorDebug.Log(_eventName);
	}

	private void ClearForCallback(object in_cookie, AkCallbackType in_type, object in_info)
	{
		AkBankManager.UnloadBank("story_bgm_013");
		EditorDebug.Log("finish");
	}

	public void StopMusicByPlayingID(string _eventName, float _fadeoutTime)
	{
		if (_eventName == curBGMPlaying)
		{
			int in_uTransitionDuration = (int)_fadeoutTime * 1000;
			AkSoundEngine.StopPlayingID(curBGMPlayingID, in_uTransitionDuration);
			_wwiseBGMPlaying = "false";
		}
	}
}
