using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Rendering;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class SettingModuleData : IReusableClass
{
	private PlayerPreferenceString playerPrefsGameData = new PlayerPreferenceString("Game_SettingGame", string.Empty);

	private PlayerPreferenceString playerPrefsAudioData = new PlayerPreferenceString("Game_SettingAudio", string.Empty);

	public SettingGameData gameData { get; private set; } = SettingGameData.Default;

	private int targetFrameRate
	{
		get
		{
			if (gameData.highFrame != OpenStateType.Open)
			{
				return 30;
			}
			return 60;
		}
	}

	public bool isAutoPlayStory => gameData.storyAutoPlay == OpenStateType.Open;

	public bool isUseDefaultNameInStory => gameData.storyDefaultName == OpenStateType.Open;

	public PCDisplayMode selectDisplayMode { get; set; }

	public int storyPlaySpeed => gameData.storyPlaySpeed switch
	{
		StoryPlaySpeedType.Fast => 2, 
		StoryPlaySpeedType.FastMore => 4, 
		_ => 1, 
	};

	public bool freeJoystick => gameData.freeJoystick == OpenStateType.Open;

	public SettingAudioData audioData { get; private set; } = SettingAudioData.Default;

	uint IReusableClass.MaxStore => 1u;

	private PCDisplayMode GetCurrentDisplayMode()
	{
		return Screen.fullScreenMode switch
		{
			FullScreenMode.ExclusiveFullScreen => PCDisplayMode.FullScreen, 
			FullScreenMode.Windowed => PCDisplayMode.Window, 
			FullScreenMode.FullScreenWindow => PCDisplayMode.BorderlessWindow, 
			_ => PCDisplayMode.FullScreen, 
		};
	}

	public void Initialize()
	{
		InitializeGameData();
		InitializeAudioData();
		OnInitialize();
	}

	private void InitializeGameData()
	{
		if (!string.IsNullOrEmpty(playerPrefsGameData.Value))
		{
			gameData = JsonHelper.DeserializeJson<SettingGameData>(playerPrefsGameData.Value);
		}
		else
		{
			SettingGameData settingGameData = SettingGameData.Default;
			settingGameData.SetQuality(GetCurrentDeviceQuality());
			gameData = settingGameData;
		}
		SettingGameData settingGameData2 = gameData;
		gameData = ClampGameQuality(gameData);
		if (settingGameData2 != gameData)
		{
			SaveGameJsonData();
		}
		selectDisplayMode = GetCurrentDisplayMode();
	}

	private void InitializeAudioData()
	{
		if (!string.IsNullOrEmpty(playerPrefsAudioData.Value))
		{
			audioData = JsonHelper.DeserializeJson<SettingAudioData>(playerPrefsAudioData.Value);
		}
	}

	private void OnInitialize()
	{
		ResetGameData();
		ResetAudioData();
	}

	private void ResetGameData()
	{
		ManagerCenter.Render.SetLODLevel((int)gameData.quality);
		GameRenderLOD.LockFrame(targetFrameRate);
	}

	private SettingGameData ClampGameQuality(SettingGameData data)
	{
		int quality = Mathf.Clamp((int)data.quality, 0, GetMaxQualityIndex());
		data.SetQuality((GameQualityType)quality);
		return data;
	}

	private GameQualityType GetCurrentDeviceQuality()
	{
		return (GameQualityType)Mathf.Clamp((int)ManagerCenter.Render.GetCurrentLODLevel(), 0, GetMaxQualityIndex());
	}

	private int GetMaxQualityIndex()
	{
		if (!Singleton<SettingModule>.Instance.IsPcPattern())
		{
			return 2;
		}
		return 3;
	}

	private void ResetAudioData()
	{
		SetVolume(AudioVolumeType.Bgm, audioData.bgm);
		SetVolume(AudioVolumeType.Sfx, audioData.sfx);
		SetVolume(AudioVolumeType.Voice, audioData.voice);
	}

	private void SetVolume(AudioVolumeType type, int value)
	{
		ManagerCenter.Audio.SetVolume(type, Mathf.Clamp01((float)value / 100f));
	}

	public void SaveGameData(SettingGameData data)
	{
		data = ClampGameQuality(data);
		if (gameData != data)
		{
			gameData = data;
			SaveGameJsonData();
			ResetGameData();
		}
	}

	private void SaveGameJsonData()
	{
		playerPrefsGameData.Value = JsonHelper.SerializeObject(gameData);
	}

	public void SetStoryIsAutoPlay(bool isAutoPlay)
	{
		SettingGameData data = gameData;
		data.storyAutoPlay = ((!isAutoPlay) ? OpenStateType.Close : OpenStateType.Open);
		SaveGameData(data);
	}

	public void SetStoryAutoSpeed(int speed)
	{
		int num = Math.Clamp(speed, 1, 4);
		SettingGameData data = gameData;
		data.storyPlaySpeed = num switch
		{
			2 => StoryPlaySpeedType.Fast, 
			1 => StoryPlaySpeedType.Normal, 
			_ => StoryPlaySpeedType.FastMore, 
		};
		SaveGameData(data);
	}

	public void SaveAudioData(SettingAudioData data)
	{
		if (audioData != data)
		{
			audioData = data;
			SaveAudioJsonData();
			ResetAudioData();
		}
	}

	private void SaveAudioJsonData()
	{
		playerPrefsAudioData.Value = JsonHelper.SerializeObject(audioData);
	}

	private void OnReset()
	{
		gameData = SettingGameData.Default;
		audioData = SettingAudioData.Default;
		selectDisplayMode = PCDisplayMode.FullScreen;
	}

	void IReusableClass.OnReset()
	{
		OnReset();
	}

	public void Put2Pool()
	{
		ClassPool.PutAutoType(this);
	}

	public static SettingModuleData NewFromPool()
	{
		return ClassPool<SettingModuleData>.Get();
	}
}
