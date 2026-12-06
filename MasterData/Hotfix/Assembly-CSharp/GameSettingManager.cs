using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

public class GameSettingManager : IDisposable
{
	public static readonly Vector2 RIGHTHAND_KEYPOS_SWITCH = new Vector2(-32f, -654f);

	public static readonly Vector2 RIGHTHAND_KEYPOS_SWITCH2 = new Vector2(242f, -654f);

	public static readonly Vector2 RIGHTHAND_KEYPOS_OUGI = new Vector2(414f, -229f);

	public static readonly Vector2 RIGHTHAND_KEYPOS_SKILL = new Vector2(417f, -419f);

	public static readonly Vector2 RIGHTHAND_KEYPOS_PLAYER = new Vector2(-24f, -815f);

	public static readonly Vector2 RIGHTHAND_KEYPOS_LOCK = new Vector2(414f, 60f);

	public static readonly Vector2 KEYPOS_FORBID_AREA = new Vector2(1756f, 695f);

	public GraphicProfile.QualityLevel CurrentGraphicQuality { get; private set; }

	public bool MainVolMute { get; private set; }

	public float MainVol { get; private set; } = 1f;

	public bool BGMVolMute { get; private set; }

	public float BGMVol { get; private set; } = 1f;

	public bool NormalChannelVolMute { get; private set; }

	public float NormalChannelVol { get; private set; } = 1f;

	public bool VoiceChannelVolMute { get; private set; }

	public bool NoneVoice => Singleton<LocalizationManager>.Get().Voice == "None";

	public float VoiceChannelVol { get; private set; } = 1f;

	public float UIChannelVol { get; private set; } = 1f;

	public bool CameraAutoAssist { get; private set; } = true;

	public float CameraManualRotFactor { get; private set; }

	public float CameraDistanceFactor { get; private set; }

	public int PlayerControlType { get; private set; }

	public bool MirrorReflect { get; private set; }

	public bool AutoMiss { get; private set; }

	public bool AutoEntrance { get; private set; } = true;

	public bool AutoOugi { get; private set; } = true;

	public bool AutoSpecial { get; private set; } = true;

	public bool AutoCast
	{
		get
		{
			return true;
		}
		private set
		{
		}
	}

	public bool UseHandLock { get; private set; }

	public int HandMode { get; private set; }

	public int DamageTextModel { get; private set; }

	public void Dispose()
	{
	}

	public void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__GraphicLevelChange>(Callback_GraphicLevelChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__MainVolMute>(Callback_MainVolMute);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__MainVolChange>(Callback_MainVolChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__BGMVolMute>(Callback_BGMVolMute);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__BGMVolChange>(Callback_BGMVolChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__NormalVolMute>(Callback_NormalVolMute);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__VoiceVolMute>(Callback_VoiceVolMute);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__AudioChannelVolChange>(Callback_AudioChannelVolChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__HandModeChange>(Callback_HandModeChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__AutoMissSet>(CallBack_SetAutoMiss);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__AutoEntranceSet>(CallBack_SetAutoEntrance);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__AutoOugiSet>(CallBack_SetAutoOugi);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__AutoSpecialSet>(CallBack_SetAutoSpecial);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__AutoCastSet>(CallBack_SetAutoCast);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__UseHandLock>(CallBack_SetUseHandLock);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__SetDamageModel>(CallBack_SetDamageModel);
		InitCache();
		SetDefaultCache();
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			Callback_MainVolChange(MainVol);
			MonoSingleton<WwiseAudioMgr>.Get().SetBGMVolume(BGMVol * (float)((!BGMVolMute) ? 1 : 0));
			MonoSingleton<WwiseAudioMgr>.Get().SetSFXVolume("Bus_Sound", NormalChannelVol * (float)((!NormalChannelVolMute) ? 1 : 0));
			MonoSingleton<WwiseAudioMgr>.Get().SetSFXVolume("Bus_Voice", VoiceChannelVol * (float)((!VoiceChannelVolMute) ? 1 : 0) * (float)((!NoneVoice) ? 1 : 0));
			MonoSingleton<WwiseAudioMgr>.Get().SetSFXVolume("Bus_UI", NormalChannelVol * (float)((!NormalChannelVolMute) ? 1 : 0));
		}
	}

	public void Term()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__GraphicLevelChange>(Callback_GraphicLevelChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__MainVolMute>(Callback_MainVolMute);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__MainVolChange>(Callback_MainVolChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__BGMVolMute>(Callback_BGMVolMute);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__BGMVolChange>(Callback_BGMVolChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__NormalVolMute>(Callback_NormalVolMute);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__VoiceVolMute>(Callback_VoiceVolMute);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__AudioChannelVolChange>(Callback_AudioChannelVolChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__HandModeChange>(Callback_HandModeChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__AutoMissSet>(CallBack_SetAutoMiss);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__AutoEntranceSet>(CallBack_SetAutoEntrance);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__AutoOugiSet>(CallBack_SetAutoOugi);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__AutoSpecialSet>(CallBack_SetAutoSpecial);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__SetDamageModel>(CallBack_SetDamageModel);
	}

	public void Save()
	{
		UpdateSettingCache();
	}

	private void SetDefaultCache()
	{
		if (!PlayerPrefs.GetString("GameSettingInited").Equals("3"))
		{
			PlayerPrefs.SetString("GameSettingInited", "3");
			AutoMiss = true;
			AutoEntrance = true;
			AutoOugi = true;
			AutoSpecial = true;
			AutoCast = true;
			UseHandLock = false;
			DamageTextModel = 0;
			NormalChannelVol = 1f;
			MainVol = 1f;
			BGMVol = 1f;
			VoiceChannelVol = 1f;
			HandMode = 1;
			Save();
		}
	}

	private void InitCache()
	{
		CurrentGraphicQuality = (GraphicProfile.QualityLevel)GetPlayerPrefabSettingInt("graphic_level");
		BGMVol = GetPlayerPrefabSettingFloat("vol_bgm");
		NormalChannelVol = GetPlayerPrefabSettingFloat("vol_normal_eff");
		VoiceChannelVol = GetPlayerPrefabSettingFloat("vol_voice_eff");
		UIChannelVol = GetPlayerPrefabSettingFloat("vol_ui_eff");
		CameraManualRotFactor = GetPlayerPrefabSettingFloat("control_camera_rot_factor");
		PlayerControlType = GetPlayerPrefabSettingInt("player_control_type");
		MainVolMute = GetPlayerPrefabSettingInt("vol_main_mute") == 1;
		BGMVolMute = GetPlayerPrefabSettingInt("vol_bgm_mute") == 1;
		NormalChannelVolMute = GetPlayerPrefabSettingInt("vol_normal_mute") == 1;
		VoiceChannelVolMute = GetPlayerPrefabSettingInt("vol_voice_mute") == 1;
		AutoMiss = GetPlayerPrefabSettingInt("auto_miss") == 1;
		AutoEntrance = GetPlayerPrefabSettingInt("auto_entrance") == 1;
		AutoOugi = GetPlayerPrefabSettingInt("auto_ougi") == 1;
		AutoSpecial = GetPlayerPrefabSettingInt("auto_special") == 1;
		AutoCast = GetPlayerPrefabSettingInt("auto_cast") == 1;
		UseHandLock = GetPlayerPrefabSettingInt("use_hand_lock") == 1;
		DamageTextModel = GetPlayerPrefabSettingInt("damage_model");
		CameraDistanceFactor = GetPlayerPrefabSettingFloat("float_field1");
		HandMode = GetPlayerPrefabSettingInt("hand_mode");
		string playerPrefabSettingString = GetPlayerPrefabSettingString("graphic_customData");
		if (!string.IsNullOrEmpty(playerPrefabSettingString) && MonoSingleton<RenderMgr>.Valid())
		{
			string[] array = playerPrefabSettingString.Split('/');
			if (array.Length == 6)
			{
				GraphicProfile.QualitySetting customQualitySetting = MonoSingleton<RenderMgr>.Get().GetCustomQualitySetting();
				customQualitySetting.resolution = (GraphicProfile.CommonLevel)int.Parse(array[0]);
				customQualitySetting.effectLevel = (GraphicProfile.CommonLevel)int.Parse(array[1]);
				customQualitySetting.msaa = (GraphicProfile.CommonLevel)int.Parse(array[2]);
				customQualitySetting.paa = array[3] == $"{true}";
				customQualitySetting.hdr = array[4] == $"{true}";
				customQualitySetting.highFrameRate = array[5] == $"{true}";
			}
		}
		if (CurrentGraphicQuality == GraphicProfile.QualityLevel.Unknown)
		{
			CurrentGraphicQuality = MonoSingleton<RenderMgr>.Get().RecommendGraphicLevel;
			if (CurrentGraphicQuality == GraphicProfile.QualityLevel.Unknown)
			{
				CurrentGraphicQuality = GraphicProfile.QualityLevel.High;
			}
		}
		if (MonoSingleton<VGMain>.Valid() && MonoSingleton<VGMain>.Get().InDevPlay)
		{
			CurrentGraphicQuality = GraphicProfile.QualityLevel.High;
		}
		if (MonoSingleton<RenderMgr>.Valid())
		{
			MonoSingleton<RenderMgr>.Get().ApplyGraphicSetting(CurrentGraphicQuality);
			ApplyEffectLevel();
		}
	}

	private void UpdateSettingCache()
	{
		SetPlayerPrefabSetting("graphic_level", (int)CurrentGraphicQuality);
		SetPlayerPrefabSetting("vol_main", MainVol);
		SetPlayerPrefabSetting("vol_bgm", BGMVol);
		SetPlayerPrefabSetting("vol_normal_eff", NormalChannelVol);
		SetPlayerPrefabSetting("vol_voice_eff", VoiceChannelVol);
		SetPlayerPrefabSetting("vol_ui_eff", UIChannelVol);
		SetPlayerPrefabSetting("control_camera_rot_factor", CameraManualRotFactor);
		SetPlayerPrefabSetting("player_control_type", PlayerControlType);
		SetPlayerPrefabSetting("vol_main_mute", MainVolMute ? 1 : 0);
		SetPlayerPrefabSetting("vol_bgm_mute", BGMVolMute ? 1 : 0);
		SetPlayerPrefabSetting("vol_normal_mute", NormalChannelVolMute ? 1 : 0);
		SetPlayerPrefabSetting("vol_voice_mute", VoiceChannelVolMute ? 1 : 0);
		SetPlayerPrefabSetting("auto_miss", AutoMiss ? 1 : 0);
		SetPlayerPrefabSetting("auto_entrance", AutoEntrance ? 1 : 0);
		SetPlayerPrefabSetting("auto_ougi", AutoOugi ? 1 : 0);
		SetPlayerPrefabSetting("auto_special", AutoSpecial ? 1 : 0);
		SetPlayerPrefabSetting("auto_cast", AutoCast ? 1 : 0);
		SetPlayerPrefabSetting("use_hand_lock", UseHandLock ? 1 : 0);
		SetPlayerPrefabSetting("damage_model", DamageTextModel);
		SetPlayerPrefabSetting("float_field1", CameraDistanceFactor);
		SetPlayerPrefabSetting("hand_mode", HandMode);
		if (MonoSingleton<RenderMgr>.Valid())
		{
			GraphicProfile.QualitySetting customQualitySetting = MonoSingleton<RenderMgr>.Get().GetCustomQualitySetting();
			if (customQualitySetting != null)
			{
				string value = $"{(int)customQualitySetting.resolution}/{(int)customQualitySetting.effectLevel}/{(int)customQualitySetting.msaa}/{customQualitySetting.paa}/{customQualitySetting.hdr}/{customQualitySetting.highFrameRate}";
				SetPlayerPrefabSetting("graphic_customData", value);
			}
		}
	}

	private void ApplyEffectLevel()
	{
		GraphicProfile.CommonLevel effectlevel = ((CurrentGraphicQuality == GraphicProfile.QualityLevel.Custom) ? MonoSingleton<RenderMgr>.Get().GetCustomQualitySetting().effectLevel : MonoSingleton<RenderMgr>.Get().GetDefinedQualitySetting(CurrentGraphicQuality).effectLevel);
		MonoSingleton<EffectMgr>.Get().Effectlevel = effectlevel;
	}

	private void SetPlayerPrefabSetting(string key, string value)
	{
		PlayerPrefs.SetString(key, value);
	}

	private void SetPlayerPrefabSetting(string key, int value)
	{
		PlayerPrefs.SetString(key, value.ToString());
	}

	private void SetPlayerPrefabSetting(string key, float value)
	{
		PlayerPrefs.SetString(key, value.ToString());
	}

	private string GetPlayerPrefabSettingString(string key)
	{
		return PlayerPrefs.GetString(key);
	}

	private float GetPlayerPrefabSettingFloat(string key)
	{
		return PlayerPrefs.GetString(key).ToFloat();
	}

	private int GetPlayerPrefabSettingInt(string key)
	{
		return PlayerPrefs.GetString(key).ToInt();
	}

	private void Callback_GraphicLevelChange(GraphicProfile.QualityLevel level)
	{
		CurrentGraphicQuality = level;
		MonoSingleton<RenderMgr>.Get().ApplyGraphicSetting(level);
		ApplyEffectLevel();
	}

	private void Callback_MainVolMute(bool enable)
	{
		MainVolMute = enable;
		float mainVolume = MainVol * (float)((!MainVolMute) ? 1 : 0);
		MonoSingleton<WwiseAudioMgr>.Get().SetMainVolume(mainVolume);
	}

	private void Callback_MainVolChange(float vol)
	{
		MainVol = vol;
		float mainVolume = MainVol * (float)((!MainVolMute) ? 1 : 0);
		MonoSingleton<WwiseAudioMgr>.Get().SetMainVolume(mainVolume);
	}

	private void Callback_BGMVolMute(bool enable)
	{
		BGMVolMute = enable;
		float bGMVolume = BGMVol * (float)((!BGMVolMute) ? 1 : 0);
		MonoSingleton<WwiseAudioMgr>.Get().SetBGMVolume(bGMVolume);
	}

	private void Callback_BGMVolChange(float vol)
	{
		BGMVol = vol;
		MonoSingleton<WwiseAudioMgr>.Get().SetBGMVolume(vol);
	}

	private void Callback_NormalVolMute(bool enable)
	{
		NormalChannelVolMute = enable;
		float vol = NormalChannelVol * (float)((!NormalChannelVolMute) ? 1 : 0);
		MonoSingleton<WwiseAudioMgr>.Get().SetSFXVolume("Bus_Sound", vol);
		MonoSingleton<WwiseAudioMgr>.Get().SetSFXVolume("Bus_UI", vol);
	}

	private void Callback_VoiceVolMute(bool enable)
	{
		VoiceChannelVolMute = enable;
		float vol = VoiceChannelVol * (float)((!VoiceChannelVolMute) ? 1 : 0) * (float)((!NoneVoice) ? 1 : 0);
		MonoSingleton<WwiseAudioMgr>.Get().SetSFXVolume("Bus_Voice", vol);
	}

	private void Callback_AudioChannelVolChange(string rtpcParam, float vol)
	{
		switch (rtpcParam)
		{
		case "Bus_Sound":
			NormalChannelVol = vol;
			MonoSingleton<WwiseAudioMgr>.Get().SetSFXVolume(rtpcParam, vol);
			break;
		case "Bus_Voice":
			VoiceChannelVol = vol * (float)((!VoiceChannelVolMute) ? 1 : 0);
			MonoSingleton<WwiseAudioMgr>.Get().SetSFXVolume(rtpcParam, VoiceChannelVol * (float)((!NoneVoice) ? 1 : 0));
			break;
		case "Bus_UI":
			UIChannelVol = vol;
			MonoSingleton<WwiseAudioMgr>.Get().SetSFXVolume(rtpcParam, vol);
			break;
		default:
			MonoSingleton<WwiseAudioMgr>.Get().SetSFXVolume(rtpcParam, vol);
			break;
		}
	}

	private void Callback_HandModeChange(int value)
	{
		HandMode = value;
	}

	private void CallBack_SetAutoMiss(bool isAuto)
	{
		AutoMiss = isAuto;
	}

	private void CallBack_SetAutoEntrance(bool isAuto)
	{
		AutoEntrance = isAuto;
	}

	private void CallBack_SetAutoOugi(bool isAuto)
	{
		AutoOugi = isAuto;
	}

	private void CallBack_SetAutoSpecial(bool isAuto)
	{
		AutoSpecial = isAuto;
	}

	private void CallBack_SetAutoCast(bool isAuto)
	{
		AutoCast = isAuto;
	}

	private void CallBack_SetUseHandLock(bool isUse)
	{
		UseHandLock = isUse;
	}

	private void CallBack_SetDamageModel(int model)
	{
		DamageTextModel = model;
	}
}
