#define LOG_WARNING
#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Setting;
using CustomGamePlay;
using Main.Client;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class GameSettingManager : CSnap.Core.MonoSingleton<GameSettingManager>
{
	public enum ESettingScope
	{
		CommonOnly,
		CommonAndRole,
		RoleOnly
	}

	public class SyncKeyInfo
	{
		public int RoleId;

		public string PrefsKey;
	}

	public enum HelpAimModeEnum
	{
		NormalAim,
		HelpAim,
		AutoAim,
		SmartAim
	}

	public enum SmartSwitchTargetModeEnum
	{
		Speed,
		Distance
	}

	public enum AutoVaultMode
	{
		None,
		AutoVault
	}

	public enum HelpFireMode
	{
		ManualFiring,
		AutoFiring
	}

	public enum HelpAutoAimLockType
	{
		Switching,
		Single
	}

	public enum EAutoAimFireType
	{
		Recommend,
		Custom
	}

	private const string MasterStatesName = "Bus_State";

	public const string MasterRtpcName = "Option_Masterbus_Percent";

	public const string BGMRtpcName = "Option_Music_Volume_Percent";

	public const string VfxRtpcName = "Option_SFX_Volume_Percent";

	public const string VoxRtpcName = "Option_Dialogue_Volume_Percent";

	private static int _masterVolumeV;

	private static int _bgmVolumeV;

	private static int _vfxVolumeV;

	private static int _voxVolumeV;

	private static int _trumpetVolumeV;

	private static int _microphoneVolumeV;

	public static Dictionary<string, List<SyncKeyInfo>> _cachedNeedSyncKeyDict = new Dictionary<string, List<SyncKeyInfo>>();

	private static SettingDefaultConfig DefaultConfig;

	private static string _userLocalId;

	public static bool IsOpenSettingWindowsPanel;

	private Dictionary<string, Func<bool, int?, int>> allSettingData = new Dictionary<string, Func<bool, int?, int>>();

	private Dictionary<string, Action<int, int>> allAnalyticsSettingFunc = new Dictionary<string, Action<int, int>>();

	public static int MasterVolumeV
	{
		get
		{
			string kXMasterVolumeVPrefs = XGameSettingDefine.KXMasterVolumeVPrefs;
			if (PlayerPrefs.HasKey(kXMasterVolumeVPrefs))
			{
				_masterVolumeV = PlayerPrefs.GetInt(kXMasterVolumeVPrefs);
			}
			else
			{
				_masterVolumeV = GetDefaultSettingData().MasterVolume;
				PlayerPrefs.SetInt(kXMasterVolumeVPrefs, _masterVolumeV);
			}
			return _masterVolumeV;
		}
		set
		{
			_masterVolumeV = value;
			PlayerPrefs.SetInt(XGameSettingDefine.KXMasterVolumeVPrefs, _masterVolumeV);
			AudioManager.Instance.SetRTPCValue("Option_Masterbus_Percent", _masterVolumeV);
		}
	}

	public static int BgmVolumeV
	{
		get
		{
			string kXBGMVolumeVPrefs = XGameSettingDefine.KXBGMVolumeVPrefs;
			if (PlayerPrefs.HasKey(kXBGMVolumeVPrefs))
			{
				_bgmVolumeV = PlayerPrefs.GetInt(kXBGMVolumeVPrefs);
			}
			else
			{
				_bgmVolumeV = GetDefaultSettingData().BGMVolume;
				PlayerPrefs.SetInt(kXBGMVolumeVPrefs, _bgmVolumeV);
			}
			return _bgmVolumeV;
		}
		set
		{
			_bgmVolumeV = value;
			PlayerPrefs.SetInt(XGameSettingDefine.KXBGMVolumeVPrefs, _bgmVolumeV);
			AudioManager.Instance.SetRTPCValue("Option_Music_Volume_Percent", _bgmVolumeV);
		}
	}

	public static int VfxVolumeV
	{
		get
		{
			string kXVfxVolumeVPrefs = XGameSettingDefine.KXVfxVolumeVPrefs;
			if (PlayerPrefs.HasKey(kXVfxVolumeVPrefs))
			{
				_vfxVolumeV = PlayerPrefs.GetInt(kXVfxVolumeVPrefs);
			}
			else
			{
				_vfxVolumeV = GetDefaultSettingData().VFXVolume;
				PlayerPrefs.GetInt(kXVfxVolumeVPrefs, _vfxVolumeV);
			}
			return _vfxVolumeV;
		}
		set
		{
			_vfxVolumeV = value;
			PlayerPrefs.SetInt(XGameSettingDefine.KXVfxVolumeVPrefs, _vfxVolumeV);
			AudioManager.Instance.SetRTPCValue("Option_SFX_Volume_Percent", _vfxVolumeV);
		}
	}

	public static int VoxVolumeV
	{
		get
		{
			string kXVoxVolumeVPrefs = XGameSettingDefine.KXVoxVolumeVPrefs;
			if (PlayerPrefs.HasKey(kXVoxVolumeVPrefs))
			{
				_voxVolumeV = PlayerPrefs.GetInt(kXVoxVolumeVPrefs);
			}
			else
			{
				_voxVolumeV = GetDefaultSettingData().VOXVolume;
				PlayerPrefs.SetInt(kXVoxVolumeVPrefs, _voxVolumeV);
			}
			return _voxVolumeV;
		}
		set
		{
			_voxVolumeV = value;
			PlayerPrefs.SetInt(XGameSettingDefine.KXVoxVolumeVPrefs, _voxVolumeV);
			AudioManager.Instance.SetRTPCValue("Option_Dialogue_Volume_Percent", _voxVolumeV);
		}
	}

	public static int TrumpetVolumeV
	{
		get
		{
			string kXTrumpetVolumeVPrefs = XGameSettingDefine.KXTrumpetVolumeVPrefs;
			if (PlayerPrefs.HasKey(kXTrumpetVolumeVPrefs))
			{
				_trumpetVolumeV = PlayerPrefs.GetInt(kXTrumpetVolumeVPrefs);
			}
			else
			{
				_trumpetVolumeV = GetDefaultSettingData().TrumpetVolume;
				PlayerPrefs.SetInt(kXTrumpetVolumeVPrefs, _trumpetVolumeV);
			}
			return _trumpetVolumeV;
		}
		set
		{
			_trumpetVolumeV = value;
			PlayerPrefs.SetInt(XGameSettingDefine.KXTrumpetVolumeVPrefs, _trumpetVolumeV);
			CSnap.Core.MonoSingleton<GMESDKManager>.Instance.SetSpeakerVolume((!GetTrumpetSoundMuteState()) ? _trumpetVolumeV : 0);
		}
	}

	public static int MicrophoneVolumeV
	{
		get
		{
			string kXMicrophoneVolumeVPrefs = XGameSettingDefine.KXMicrophoneVolumeVPrefs;
			if (PlayerPrefs.HasKey(kXMicrophoneVolumeVPrefs))
			{
				_microphoneVolumeV = PlayerPrefs.GetInt(kXMicrophoneVolumeVPrefs);
			}
			else
			{
				_microphoneVolumeV = GetDefaultSettingData().MicrophoneVolume;
				PlayerPrefs.SetInt(kXMicrophoneVolumeVPrefs, _microphoneVolumeV);
			}
			return _microphoneVolumeV;
		}
		set
		{
			_microphoneVolumeV = value;
			PlayerPrefs.SetInt(XGameSettingDefine.KXMicrophoneVolumeVPrefs, _microphoneVolumeV);
			CSnap.Core.MonoSingleton<GMESDKManager>.Instance.SetMicVolume((!GetMicrophoneSoundMuteState()) ? _microphoneVolumeV : 0);
		}
	}

	public static string UserLocalId
	{
		get
		{
			if (_userLocalId == null)
			{
				_userLocalId = PlayerPrefs.GetString("LocalUserId", string.Empty);
			}
			return _userLocalId;
		}
		set
		{
			_userLocalId = value;
		}
	}

	public int s_SprintEndReload
	{
		get
		{
			return GetSprintEndReload();
		}
		set
		{
			SetSprintEndReload(value);
		}
	}

	public int s_ForbiddenFireEndReload
	{
		get
		{
			return GetForbiddenFireEndReload();
		}
		set
		{
			SetForbiddenFireEndReload(value);
		}
	}

	public int s_BlockInputEnabled
	{
		get
		{
			return GetBlockInputEnabled();
		}
		set
		{
			SetBlockInputEnabled(value);
		}
	}

	public int s_BlockInputArea
	{
		get
		{
			return GetBlockInputArea();
		}
		set
		{
			SetBlockInputArea(value);
		}
	}

	public int s_BlockInputAreaB
	{
		get
		{
			return GetBlockInputAreaB();
		}
		set
		{
			SetBlockInputAreaB(value);
		}
	}

	public int s_HelpMode
	{
		get
		{
			return GetHelpMode();
		}
		set
		{
			SetHelpMode(value);
		}
	}

	public int s_AimingMode
	{
		get
		{
			return GetAimingMode();
		}
		set
		{
			SetAimingMode(value);
		}
	}

	public int SmartFireTarget
	{
		get
		{
			return GetSmartFireTarget();
		}
		set
		{
			SetSmartFireTarget(value);
		}
	}

	public int SmartSwitchTargetMode
	{
		get
		{
			return GetSmartSwitchTargetMode();
		}
		set
		{
			SetSmartSwitchTargetMode(value);
		}
	}

	public int SmartAimNonPlayer
	{
		get
		{
			return GetSmartAimNonPlayer();
		}
		set
		{
			SetSmartAimNonPlayer(value);
		}
	}

	public int SmartAimAutoFire
	{
		get
		{
			return GetSmartAimAutoFire();
		}
		set
		{
			SetSmartAimAutoFire(value);
		}
	}

	public int SmartAimAutoFireDelay
	{
		get
		{
			return GetSmartAimAutoFireDelay();
		}
		set
		{
			SetSmartAimAutoFireDelay(value);
		}
	}

	public int AutoAimNonPlayer
	{
		get
		{
			return GetAutoAimNonPlayer();
		}
		set
		{
			SetAutoAimNonPlayer(value);
		}
	}

	public int AutoAimYSensitivity
	{
		get
		{
			return GetAutoAimYSensitivity();
		}
		set
		{
			SetAutoAimYSensitivity(value);
		}
	}

	public int SmartAimQueueEnable
	{
		get
		{
			return GetSmartAimQueueEnable();
		}
		set
		{
			SetSmartAimQueueEnable(value);
		}
	}

	public int AssistAimNonPlayer
	{
		get
		{
			return GetAssistAimNonPlayer();
		}
		set
		{
			SetAssistAimNonPlayer(value);
		}
	}

	public int AssistAimAutoFire
	{
		get
		{
			return GetAssistAimAutoFire();
		}
		set
		{
			SetAssistAimAutoFire(value);
		}
	}

	public int AssistAimAutoFireDelay
	{
		get
		{
			return GetAssistAimAutoFireDelay();
		}
		set
		{
			SetAssistAimAutoFireDelay(value);
		}
	}

	public int s_AutoVaultMode
	{
		get
		{
			return GetAutoVaultMode();
		}
		set
		{
			SetAutoVaultMode(value);
		}
	}

	public int s_AutoAimLockType
	{
		get
		{
			return GetAutoAimLockType();
		}
		set
		{
			SetAutoAimLockType(value);
		}
	}

	public int s_SmartAimPriority
	{
		get
		{
			return GetSmartAimPriority();
		}
		set
		{
			SetSmartAimPriority(value);
		}
	}

	public int s_AutoAimPriority
	{
		get
		{
			return GetAutoAimPriority();
		}
		set
		{
			SetAutoAimPriority(value);
		}
	}

	public int s_AimFireType
	{
		get
		{
			return GetAimFireType();
		}
		set
		{
			SetAimFireType(value);
		}
	}

	public int AutoAimFireMix
	{
		get
		{
			return GetAutoAimFireMix();
		}
		set
		{
			SetAutoAimFireMix(value);
		}
	}

	public int s_AutoAimFire_AR
	{
		get
		{
			return GetAutoAimFire_AR();
		}
		set
		{
			SetAutoAimFire_AR(value);
		}
	}

	public int s_AutoAimFire_SMG
	{
		get
		{
			return GetAutoAimFire_SMG();
		}
		set
		{
			SetAutoAimFire_SMG(value);
		}
	}

	public int s_AutoAimFire_SG
	{
		get
		{
			return GetAutoAimFire_SG();
		}
		set
		{
			SetAutoAimFire_SG(value);
		}
	}

	public int s_AutoAimFire_MG
	{
		get
		{
			return GetAutoAimFire_MG();
		}
		set
		{
			SetAutoAimFire_MG(value);
		}
	}

	public int s_AutoAimFire_SR
	{
		get
		{
			return GetAutoAimFire_SR();
		}
		set
		{
			SetAutoAimFire_SR(value);
		}
	}

	public int s_AutoAimFire_P
	{
		get
		{
			return GetAutoAimFire_P();
		}
		set
		{
			SetAutoAimFire_P(value);
		}
	}

	public int s_AutoReloadMode
	{
		get
		{
			return GetAutoReloadMode();
		}
		set
		{
			SetAutoReloadMode(value);
		}
	}

	public int s_AutoReloadCustom
	{
		get
		{
			return GetAutoReloadCustom();
		}
		set
		{
			SetAutoReloadCustom(value);
		}
	}

	public int s_AutoReloadAmmoPercent
	{
		get
		{
			return GetAutoReloadAmmoPercent();
		}
		set
		{
			SetAutoReloadAmmoPercent(value);
		}
	}

	public int s_SafeAutoReloadDelay
	{
		get
		{
			return GetSafeAutoReloadDelay();
		}
		set
		{
			SetSafeAutoReloadDelay(value);
		}
	}

	public int s_AutoReload_AR
	{
		get
		{
			return GetAutoReload_AR();
		}
		set
		{
			SetAutoReload_AR(value);
		}
	}

	public int s_AutoReload_SMG
	{
		get
		{
			return GetAutoReload_SMG();
		}
		set
		{
			SetAutoReload_SMG(value);
		}
	}

	public int s_AutoReload_SG
	{
		get
		{
			return GetAutoReload_SG();
		}
		set
		{
			SetAutoReload_SG(value);
		}
	}

	public int s_AutoReload_MG
	{
		get
		{
			return GetAutoReload_MG();
		}
		set
		{
			SetAutoReload_MG(value);
		}
	}

	public int s_AutoReload_SR
	{
		get
		{
			return GetAutoReload_SR();
		}
		set
		{
			SetAutoReload_SR(value);
		}
	}

	public int s_AutoReload_P
	{
		get
		{
			return GetAutoReload_P();
		}
		set
		{
			SetAutoReload_P(value);
		}
	}

	public int s_SkillReleasePosType
	{
		get
		{
			return GetSkillReleasePosType();
		}
		set
		{
			SetSkillReleasePosType(value);
		}
	}

	public int s_FireMode_SG
	{
		get
		{
			return GetFireMode_SG();
		}
		set
		{
			SetFireMode_SG(value);
		}
	}

	public int s_FireMode_SR
	{
		get
		{
			return GetFireMode_SR();
		}
		set
		{
			SetFireMode_SR(value);
		}
	}

	public int s_SubBtnFire
	{
		get
		{
			return GetSubBtnFire();
		}
		set
		{
			SetSubBtnFire(value);
		}
	}

	public int s_SubBtnFireMode
	{
		get
		{
			return GetSubBtnFireMode();
		}
		set
		{
			SetSubBtnFireMode(value);
		}
	}

	public int SubBtnFireRotView
	{
		get
		{
			return GetSubBtnFireRotView();
		}
		set
		{
			SetSubBtnFireRotView(value);
		}
	}

	public int PriorityNonPlayerFireBtn
	{
		get
		{
			return GetPriorityNonPlayerFireBtn();
		}
		set
		{
			SetPriorityNonPlayerFireBtn(value);
		}
	}

	public int s_AutoFireOnAim
	{
		get
		{
			return GetAutoFireOnAim();
		}
		set
		{
			SetAutoFireOnAim(value);
		}
	}

	public int s_ReloadBreakAim
	{
		get
		{
			return GetReloadBreakAim();
		}
		set
		{
			SetReloadBreakAim(value);
		}
	}

	public int s_GyroEnabled
	{
		get
		{
			return GetGyroEnabled();
		}
		set
		{
			SetGyroEnabled(value);
		}
	}

	public int s_GyroXSensitivity
	{
		get
		{
			return GetGyroXSensitivity();
		}
		set
		{
			SetGyroXSensitivity(value);
		}
	}

	public int s_GyroYSensitivity
	{
		get
		{
			return GetGyroYSensitivity();
		}
		set
		{
			SetGyroYSensitivity(value);
		}
	}

	public int s_GyroXReverse
	{
		get
		{
			return GetGyroXReverse();
		}
		set
		{
			SetGyroXReverse(value);
		}
	}

	public int s_GyroYReverse
	{
		get
		{
			return GetGyroYReverse();
		}
		set
		{
			SetGyroYReverse(value);
		}
	}

	public int s_GyroSmooth
	{
		get
		{
			return GetGyroSmooth();
		}
		set
		{
			SetGyroSmooth(value);
		}
	}

	public int s_GyroDeadZone
	{
		get
		{
			return GetGyroDeadZone();
		}
		set
		{
			SetGyroDeadZone(value);
		}
	}

	public int s_GyroWpTypeEnabled
	{
		get
		{
			return GetGyroWpTypeEnabled();
		}
		set
		{
			SetGyroWpTypeEnabled(value);
		}
	}

	public int s_GyroSensAR
	{
		get
		{
			return GetGyroSensAR();
		}
		set
		{
			SetGyroSensAR(value);
		}
	}

	public int s_GyroSensSMG
	{
		get
		{
			return GetGyroSensSMG();
		}
		set
		{
			SetGyroSensSMG(value);
		}
	}

	public int s_GyroSensSG
	{
		get
		{
			return GetGyroSensSG();
		}
		set
		{
			SetGyroSensSG(value);
		}
	}

	public int s_GyroSensMG
	{
		get
		{
			return GetGyroSensMG();
		}
		set
		{
			SetGyroSensMG(value);
		}
	}

	public int s_GyroSensP
	{
		get
		{
			return GetGyroSensP();
		}
		set
		{
			SetGyroSensP(value);
		}
	}

	public int s_GyroSensSR
	{
		get
		{
			return GetGyroSensSR();
		}
		set
		{
			SetGyroSensSR(value);
		}
	}

	public int s_PlayerHudEnabled
	{
		get
		{
			return GetPlayerHudEnabled();
		}
		set
		{
			SetPlayerHudEnabled(value);
		}
	}

	public int s_BDStoreRecommandEnabled
	{
		get
		{
			return GetBDStoreRecommandEnabled();
		}
		set
		{
			SetBDStoreRecommandEnabled(value);
		}
	}

	public int s_BDStoreQuickBuyEnabled
	{
		get
		{
			return GetBDStoreQuickBuyEnabled();
		}
		set
		{
			SetBDStoreQuickBuyEnabled(value);
		}
	}

	public int s_BDStoreDoubleClickEnabled
	{
		get
		{
			return GetBDStoreDoubleClickEnabled();
		}
		set
		{
			SetBDStoreDoubleClickEnabled(value);
		}
	}

	public void AllSoundVolumeReset()
	{
		MasterVolumeV = GetDefaultSettingData().MasterVolume;
		BgmVolumeV = GetDefaultSettingData().BGMVolume;
		VfxVolumeV = GetDefaultSettingData().VFXVolume;
		VoxVolumeV = GetDefaultSettingData().VOXVolume;
		TrumpetVolumeV = GetDefaultSettingData().TrumpetVolume;
		MicrophoneVolumeV = GetDefaultSettingData().MicrophoneVolume;
	}

	private void InitRTPCVolume()
	{
		MasterVolumeV = MasterVolumeV;
		BgmVolumeV = BgmVolumeV;
		VfxVolumeV = VfxVolumeV;
		VoxVolumeV = VoxVolumeV;
		TrumpetVolumeV = TrumpetVolumeV;
		MicrophoneVolumeV = MicrophoneVolumeV;
	}

	public void InitAudio()
	{
		InitRTPCVolume();
		SetBGMSoundMuteState();
		SetVFXSoundMuteState();
		SetVoxSoundMuteState();
		SetMasterAudioSoundMuteState();
		SetTrumpetSoundMuteState();
		SetMicrophoneSoundMuteState();
	}

	public static bool GetBGMSoundMuteState()
	{
		string kXBGMIsMutePrefs = XGameSettingDefine.KXBGMIsMutePrefs;
		if (PlayerPrefs.HasKey(kXBGMIsMutePrefs))
		{
			return PlayerPrefs.GetInt(kXBGMIsMutePrefs) == 1;
		}
		PlayerPrefs.SetInt(kXBGMIsMutePrefs, 0);
		return false;
	}

	public static bool GetVfxSoundMuteState()
	{
		string kXVfxIsMutePrefs = XGameSettingDefine.KXVfxIsMutePrefs;
		if (PlayerPrefs.HasKey(kXVfxIsMutePrefs))
		{
			return PlayerPrefs.GetInt(kXVfxIsMutePrefs) == 1;
		}
		PlayerPrefs.SetInt(kXVfxIsMutePrefs, 0);
		return false;
	}

	public static bool GetVoxSoundMuteState()
	{
		string kXVoxIsMutePrefs = XGameSettingDefine.KXVoxIsMutePrefs;
		if (PlayerPrefs.HasKey(kXVoxIsMutePrefs))
		{
			return PlayerPrefs.GetInt(kXVoxIsMutePrefs) == 1;
		}
		PlayerPrefs.SetInt(kXVoxIsMutePrefs, 0);
		return false;
	}

	public static bool GetTrumpetSoundMuteState()
	{
		string kXTrumpetIsMutePrefs = XGameSettingDefine.KXTrumpetIsMutePrefs;
		if (PlayerPrefs.HasKey(kXTrumpetIsMutePrefs))
		{
			return PlayerPrefs.GetInt(kXTrumpetIsMutePrefs) == 1;
		}
		PlayerPrefs.SetInt(kXTrumpetIsMutePrefs, 0);
		return false;
	}

	public static bool GetMicrophoneSoundMuteState()
	{
		string kXMicrophoneIsMutePrefs = XGameSettingDefine.KXMicrophoneIsMutePrefs;
		if (PlayerPrefs.HasKey(kXMicrophoneIsMutePrefs))
		{
			return PlayerPrefs.GetInt(kXMicrophoneIsMutePrefs) == 1;
		}
		PlayerPrefs.SetInt(kXMicrophoneIsMutePrefs, 0);
		return false;
	}

	public static bool GetMasterAudioSoundMuteState()
	{
		string kXMasterIsMutePrefs = XGameSettingDefine.KXMasterIsMutePrefs;
		if (PlayerPrefs.HasKey(kXMasterIsMutePrefs))
		{
			return PlayerPrefs.GetInt(kXMasterIsMutePrefs) == 1;
		}
		PlayerPrefs.SetInt(kXMasterIsMutePrefs, 0);
		return false;
	}

	public void SetBGMSoundMuteState()
	{
		SetBGMSoundMuteState(GetBGMSoundMuteState());
	}

	public static void SetBGMSoundMuteState(bool mute)
	{
		AudioManager.Instance.PostBGMEvent(mute ? "mute_music_bus" : "unmute_music_bus");
		PlayerPrefs.SetInt(XGameSettingDefine.KXBGMIsMutePrefs, mute ? 1 : 0);
	}

	public void SetVFXSoundMuteState()
	{
		SetVFXSoundMuteState(GetVfxSoundMuteState());
	}

	public static void SetVFXSoundMuteState(bool mute)
	{
		AudioManager.Instance.PostVFXEvent(mute ? "mute_sfx_bus" : "unmute_sfx_bus");
		PlayerPrefs.SetInt(XGameSettingDefine.KXVfxIsMutePrefs, mute ? 1 : 0);
	}

	public void SetVoxSoundMuteState()
	{
		SetVoxSoundMuteState(GetVoxSoundMuteState());
	}

	public static void SetVoxSoundMuteState(bool mute)
	{
		AudioManager.Instance.PostVOXEvent(mute ? "mute_dialogue_bus" : "unmute_dialogue_bus");
		PlayerPrefs.SetInt(XGameSettingDefine.KXVoxIsMutePrefs, mute ? 1 : 0);
	}

	public void SetTrumpetSoundMuteState()
	{
		SetTrumpetSoundMuteState(GetTrumpetSoundMuteState());
	}

	public static void SetTrumpetSoundMuteState(bool mute)
	{
		CSnap.Core.MonoSingleton<GMESDKManager>.Instance.SetSpeakerVolume((!mute) ? TrumpetVolumeV : 0);
		PlayerPrefs.SetInt(XGameSettingDefine.KXTrumpetIsMutePrefs, mute ? 1 : 0);
	}

	public void SetMicrophoneSoundMuteState()
	{
		SetMicrophoneSoundMuteState(GetMicrophoneSoundMuteState());
	}

	public static void SetMicrophoneSoundMuteState(bool mute)
	{
		CSnap.Core.MonoSingleton<GMESDKManager>.Instance.SetMicVolume((!mute) ? MicrophoneVolumeV : 0);
		PlayerPrefs.SetInt(XGameSettingDefine.KXMicrophoneIsMutePrefs, mute ? 1 : 0);
	}

	public void SetMasterAudioSoundMuteState()
	{
		SetMasterAudioSoundMuteState(GetMasterAudioSoundMuteState());
	}

	public static void SetMasterAudioSoundMuteState(bool mute)
	{
		AudioManager.Instance.SetState("Bus_State", mute ? "mute" : "unmute");
		PlayerPrefs.SetInt(XGameSettingDefine.KXMasterIsMutePrefs, mute ? 1 : 0);
	}

	public static void SetPlayerPrefsValue(string prefs, int value)
	{
		if (_cachedNeedSyncKeyDict != null && _cachedNeedSyncKeyDict.TryGetValue(prefs, out var value2) && value2 != null)
		{
			foreach (SyncKeyInfo item in value2)
			{
				PlayerPrefs.SetInt(item.PrefsKey, value);
			}
		}
		PlayerPrefs.SetInt(prefs, value);
	}

	public static void SetPlayerPrefsValue(string sourcePrefs, int? roleId, int value, List<SyncKeyInfo> forceSetKeyInfo)
	{
		string playerPrefsWithUserId = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BDStoreQuickBuyEnabled, roleId);
		if (forceSetKeyInfo != null)
		{
			foreach (SyncKeyInfo item in forceSetKeyInfo)
			{
				PlayerPrefs.SetInt(CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(sourcePrefs, item.RoleId), value);
			}
		}
		PlayerPrefs.SetInt(playerPrefsWithUserId, value);
	}

	public static void RefreshCachedSyncKeyList(string sourcePrefs)
	{
		string playerPrefsWithUserId = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(sourcePrefs, 0);
		List<SyncKeyInfo> needSyncKeyList = GetNeedSyncKeyList(sourcePrefs);
		if (!_cachedNeedSyncKeyDict.ContainsKey(playerPrefsWithUserId))
		{
			_cachedNeedSyncKeyDict.Add(playerPrefsWithUserId, needSyncKeyList);
		}
		else
		{
			_cachedNeedSyncKeyDict.set_Item(playerPrefsWithUserId, needSyncKeyList);
		}
	}

	public static List<SyncKeyInfo> GetNeedSyncKeyList(string sourcePrefs)
	{
		if (GetPrefsSettingScope(sourcePrefs) != ESettingScope.CommonAndRole)
		{
			return null;
		}
		List<SyncKeyInfo> list = new List<SyncKeyInfo>();
		int settingInitialValue = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(sourcePrefs, getDefault: false, 0);
		foreach (RoleBaseConfig data in PbConfigManager.GetTables().TbRoleBase.DataList)
		{
			int id = data.Id;
			if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(sourcePrefs, getDefault: false, id) == settingInitialValue)
			{
				string playerPrefsWithUserId = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(sourcePrefs, id);
				SyncKeyInfo syncKeyInfo = new SyncKeyInfo();
				syncKeyInfo.PrefsKey = playerPrefsWithUserId;
				syncKeyInfo.RoleId = id;
				list.Add(syncKeyInfo);
			}
		}
		return list;
	}

	public static bool CommonHasPrefsConfig(string prefs)
	{
		return CommonHasSettingScope(GetPrefsSettingScope(prefs));
	}

	public static bool RoleHasPrefsConfig(string prefs)
	{
		return RoleHasSettingScope(GetPrefsSettingScope(prefs));
	}

	public static bool RoleAndCommonHasPrefsConfig(string prefs)
	{
		return GetPrefsSettingScope(prefs) == ESettingScope.CommonAndRole;
	}

	public static bool CommonHasSettingScope(ESettingScope settingScope)
	{
		if ((uint)settingScope > 1u)
		{
			_ = 2;
			return false;
		}
		return true;
	}

	public static bool RoleHasSettingScope(ESettingScope settingScope)
	{
		switch (settingScope)
		{
		case ESettingScope.CommonOnly:
			return false;
		case ESettingScope.CommonAndRole:
		case ESettingScope.RoleOnly:
			return true;
		default:
			return false;
		}
	}

	public static ESettingScope GetPrefsSettingScope(string prefs)
	{
		if (!string.IsNullOrEmpty(prefs))
		{
			SettingStaticConfig settingStaticConfig = PbConfigManager.GetTables().TbSettingStaticConfig.Get(prefs);
			if (settingStaticConfig != null)
			{
				return (ESettingScope)settingStaticConfig.SettingScope;
			}
		}
		return ESettingScope.CommonOnly;
	}

	public static SettingDefaultConfig GetSettingDefaultConfig(string prefsDefine, int? targetRoleId)
	{
		if (!string.IsNullOrEmpty(prefsDefine))
		{
			ESettingScope prefsSettingScope = GetPrefsSettingScope(prefsDefine);
			if (prefsSettingScope == ESettingScope.RoleOnly || prefsSettingScope == ESettingScope.CommonAndRole)
			{
				if (targetRoleId.HasValue && targetRoleId != 0 && prefsSettingScope == ESettingScope.CommonAndRole)
				{
					CSnapLogInstance.WarningAdditional("[GameSettingManager]CommonAndRole config <" + prefsDefine + "> try getSettingDefault?");
				}
				int num = targetRoleId ?? PlayerPrefs.GetInt(XGameSettingDefine.KXGame_SelectedCharacterForCustomSettings, 0);
				if (num != 0)
				{
					return GetRoleDefaultSettingData(num);
				}
			}
		}
		return GetDefaultSettingData();
	}

	public void AllSettingDefaultInit()
	{
		allSettingData.set_Item(XGameSettingDefine.KXGame_ForbiddenFireEndReload, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_ForbiddenFireEndReload, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_ForbiddenFireEndReload, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_ForbiddenFireEndReload, roleId).ForbiddenFireEndReload;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_SprintEndReload, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SprintEndReload, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_SprintEndReload, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_SprintEndReload, roleId).SprintEndReload;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_BlockInputEnabled, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BlockInputEnabled, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_BlockInputEnabled, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_BlockInputEnabled, roleId).BlockInputEnabled;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_BlockInputArea, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BlockInputArea, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_BlockInputArea, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_BlockInputArea, roleId).BlockInputArea;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_BlockInputAreaB, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BlockInputAreaB, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_BlockInputAreaB, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_BlockInputAreaB, roleId).BlockInputAreaB;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_XAxisSensitivity, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_XAxisSensitivity, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_XAxisSensitivity, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_XAxisSensitivity, roleId).XAxisSensitivity;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_YAxisSensitivity, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_YAxisSensitivity, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_YAxisSensitivity, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_YAxisSensitivity, roleId).YAxisSensitivity;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AimSensitivity, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AimSensitivity, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AimSensitivity, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AimSensitivity, roleId).AimSensitivity;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_MirrorLookSensitivity, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_MirrorLookSensitivity, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_MirrorLookSensitivity, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_MirrorLookSensitivity, roleId).AimSensitivity;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationType, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationType, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationType, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationType, roleId).TouchAcc;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationX, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string text = allSettingData.get_Item(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationType)(arg1: false, roleId) + GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationX, roleId);
				if (PlayerPrefs.HasKey(text))
				{
					return PlayerPrefs.GetInt(text);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationX, text, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationX, roleId).TouchAccSensitivityX;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationY, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string text = allSettingData.get_Item(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationType)(arg1: false, roleId) + GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationY, roleId);
				if (PlayerPrefs.HasKey(text))
				{
					return PlayerPrefs.GetInt(text);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationY, text, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationY, roleId).TouchAccSensitivityY;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_GyroEnabled, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroEnabled, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_GyroEnabled, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroEnabled, roleId).GyroEnabled;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_GyroXSensitivity, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroXSensitivity, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_GyroXSensitivity, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroXSensitivity, roleId).GyroSensitivityX;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_GyroYSensitivity, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroYSensitivity, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_GyroYSensitivity, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroYSensitivity, roleId).GyroSensitivityY;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_GyroXReverse, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroXReverse, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_GyroXReverse, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroXReverse, roleId).GyroXReverse;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_GyroYReverse, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroYReverse, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_GyroYReverse, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroYReverse, roleId).GyroYReverse;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_GyroSmooth, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSmooth, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_GyroSmooth, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroSmooth, roleId).GyroSmooth;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_GyroDeadZone, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroDeadZone, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_GyroDeadZone, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroDeadZone, roleId).GyroDeadZone;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_GyroWpTypeEnabled, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroWpTypeEnabled, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_GyroWpTypeEnabled, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroWpTypeEnabled, roleId).GyroWpTypeEnabled;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_GyroSensAR, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensAR, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_GyroSensAR, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroSensAR, roleId).GyroSensAR;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_GyroSensSMG, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensSMG, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_GyroSensSMG, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroSensSMG, roleId).GyroSensSMG;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_GyroSensSG, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensSG, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_GyroSensSG, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroSensSG, roleId).GyroSensSG;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_GyroSensMG, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensMG, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_GyroSensMG, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroSensMG, roleId).GyroSensMG;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_GyroSensP, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensP, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_GyroSensP, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroSensP, roleId).GyroSensP;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_GyroSensSR, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensSR, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_GyroSensSR, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroSensSR, roleId).GyroSensSR;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_PlayerHudEnabled, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_PlayerHudEnabled, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_PlayerHudEnabled, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_PlayerHudEnabled, roleId).PlayerHudEnabled;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_BDStoreRecommandEnabled, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BDStoreRecommandEnabled, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_BDStoreRecommandEnabled, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_BDStoreRecommandEnabled, roleId).BDStoreRecommandEnabled;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_BDStoreQuickBuyEnabled, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BDStoreQuickBuyEnabled, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_BDStoreQuickBuyEnabled, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_BDStoreQuickBuyEnabled, roleId).BDStoreQuickBuyEnabled;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_BDStoreDoubleClickEnabled, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BDStoreDoubleClickEnabled, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_BDStoreDoubleClickEnabled, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_BDStoreDoubleClickEnabled, roleId).BDStoreDoubleClickEnabled;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_SkillReleasePosType, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SkillReleasePosType, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_SkillReleasePosType, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return 0;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_HelpMode, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_HelpMode, roleId).HelpMode : GetHelpMode(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AimingMode, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_AimingMode, roleId).AimingMode : GetAimingMode(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_SmartFireTarget, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_SmartFireTarget, roleId).SmartFireTarget : GetSmartFireTarget(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_SmartSwitchTargetMode, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_SmartSwitchTargetMode, roleId).SmartSwitchTargetMode : GetSmartSwitchTargetMode(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_SmartAimNonPlayer, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_SmartAimNonPlayer, roleId).SmartAimNonPlayer : GetSmartAimNonPlayer(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_SmartAimAutoFire, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_SmartAimAutoFire, roleId).SmartAimAutoFire : GetSmartAimAutoFire(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_SmartAimAutoFireDelay, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_SmartAimAutoFireDelay, roleId).SmartAimAutoFireDelay : GetSmartAimAutoFireDelay(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoAimNonPlayer, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimNonPlayer, roleId).AutoAimNonPlayer : GetAutoAimNonPlayer(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoAimYSensitivity, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimYSensitivity, roleId).AutoAimYSensitivity : GetAutoAimYSensitivity(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_SmartAimQueueEnable, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_SmartAimQueueEnable, roleId).SmartAimQueueEnable : GetSmartAimQueueEnable(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AssistAimNonPlayer, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_AssistAimNonPlayer, roleId).AssistAimNonPlayer : GetAssistAimNonPlayer(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AssistAimAutoFire, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_AssistAimAutoFire, roleId).AssistAimAutoFire : GetAssistAimAutoFire(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AssistAimAutoFireDelay, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_AssistAimAutoFireDelay, roleId).AssistAimAutoFireDelay : GetAssistAimAutoFireDelay(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoAimLockType, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimLockType, roleId).AutoAimLockType : GetAutoAimLockType(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_SmartAimLockPriority, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_SmartAimLockPriority, roleId).HelpAimLockPriority : GetSmartAimPriority(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoAimLockPriority, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimLockPriority, roleId).AutoAimLockPriority : GetAutoAimPriority(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_RemoteLeverType, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_RemoteLeverType, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_RemoteLeverType, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_RemoteLeverType, roleId).EnableAutoShoot;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutomaticCrossing, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutomaticCrossing, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutomaticCrossing, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutomaticCrossing, roleId).AutoVault;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_GuideMode, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GuideMode, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_GuideMode, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GuideMode, roleId).GuideMode;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_QualitySetting, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_QualitySetting, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_QualitySetting, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return 1;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_FrameSetting, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_FrameSetting, roleId);
			if (getDefault)
			{
				return 1;
			}
			if (PlayerPrefs.HasKey(playerPrefsWithUserId))
			{
				return PlayerPrefs.GetInt(playerPrefsWithUserId);
			}
			int result;
			return (!TrySetValue(XGameSettingDefine.KXGame_FrameSetting, playerPrefsWithUserId, roleId, out result)) ? 1 : result;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_PersonalInformation, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_PersonalInformation, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_PersonalInformation, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return 1;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_HistoricalRecord, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_HistoricalRecord, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_HistoricalRecord, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return 1;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoAimFire, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoAimFire, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimFire, roleId).AutoAimFire;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoAimFireMix, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimFireMix, roleId).AutoAimFireMix : GetAutoAimFireMix(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoAimFire_AR, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_AR, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoAimFire_AR, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimFire_AR, roleId).AutoAimFireAR;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoAimFire_SMG, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_SMG, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoAimFire_SMG, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimFire_SMG, roleId).AutoAimFireSMG;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoAimFire_SG, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_SG, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoAimFire_SG, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimFire_SG, roleId).AutoAimFireSG;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoAimFire_MG, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_MG, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoAimFire_MG, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimFire_MG, roleId).AutoAimFireMG;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoAimFire_SR, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_SR, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoAimFire_SR, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimFire_SR, roleId).AutoAimFireSR;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoAimFire_P, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_P, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoAimFire_P, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimFire_P, roleId).AutoAimFireP;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoReloadMode, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReloadMode, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoReloadMode, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReloadMode, roleId).AutoReloadMode;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoReloadCustom, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReloadCustom, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoReloadCustom, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReloadCustom, roleId).AutoReloadCustom;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoReload_AR, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_AR, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoReload_AR, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReload_AR, roleId).AutoReloadAR;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoReload_SMG, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_SMG, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoReload_SMG, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReload_SMG, roleId).AutoReloadSMG;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoReload_SG, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_SG, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoReload_SG, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReload_SG, roleId).AutoReloadSG;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoReload_MG, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_MG, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoReload_MG, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReload_MG, roleId).AutoReloadMG;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoReload_SR, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_SR, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoReload_SR, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReload_SR, roleId).AutoReloadSR;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoReload_P, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_P, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoReload_P, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReload_P, roleId).AutoReloadP;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoReloadAmmoPercent, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReloadAmmoPercent, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoReloadAmmoPercent, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReloadAmmoPercent, roleId).AutoReloadAmmoPercent;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_SafeAutoReloadDelay, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_SafeAutoReloadDelay, roleId).SafeAutoReloadDelay : GetSafeAutoReloadDelay(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_FireMode_SG, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_FireMode_SG, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_FireMode_SG, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_FireMode_SG, roleId).FireModeSG;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_FireMode_SR, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_FireMode_SR, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_FireMode_SR, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_FireMode_SR, roleId).FireModeSG;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_SubBtnFire, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SubBtnFire, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_SubBtnFire, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_SubBtnFire, roleId).SubBtnFire;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_SubBtnFireMode, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SubBtnFireMode, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_SubBtnFireMode, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_SubBtnFireMode, roleId).SubBtnFireMode;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_SubBtnFireRotView, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_SubBtnFireRotView, roleId).SubBtnFireRotView : GetSubBtnFireRotView(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_PriorityNonPlayerFireBtn, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXGame_PriorityNonPlayerFireBtn, roleId).PriorityNonPlayerFireBtn : GetPriorityNonPlayerFireBtn(roleId)));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoFireOnAim, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoFireOnAim, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoFireOnAim, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoFireOnAim, roleId).AutoFireOnAim;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_ReloadBreakAim, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_ReloadBreakAim, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_ReloadBreakAim, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return GetSettingDefaultConfig(XGameSettingDefine.KXGame_ReloadBreakAim, roleId).ReloadBreakAim;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXMasterVolumeVPrefs, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXMasterVolumeVPrefs, roleId).MasterVolume : MasterVolumeV));
		allSettingData.set_Item(XGameSettingDefine.KXBGMVolumeVPrefs, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXBGMVolumeVPrefs, roleId).BGMVolume : BgmVolumeV));
		allSettingData.set_Item(XGameSettingDefine.KXVfxVolumeVPrefs, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXVfxVolumeVPrefs, roleId).VFXVolume : VfxVolumeV));
		allSettingData.set_Item(XGameSettingDefine.KXVoxVolumeVPrefs, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXVoxVolumeVPrefs, roleId).VOXVolume : VoxVolumeV));
		allSettingData.set_Item(XGameSettingDefine.KXTrumpetVolumeVPrefs, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXTrumpetVolumeVPrefs, roleId).TrumpetVolume : TrumpetVolumeV));
		allSettingData.set_Item(XGameSettingDefine.KXMicrophoneVolumeVPrefs, (Func<bool, int?, int>)((bool getDefault, int? roleId) => getDefault ? GetSettingDefaultConfig(XGameSettingDefine.KXMicrophoneVolumeVPrefs, roleId).MicrophoneVolume : MicrophoneVolumeV));
		allSettingData.set_Item(XGameSettingDefine.KXGamePlayerTextLanguage, (Func<bool, int?, int>)((bool getDefault, int? roleId) => (!getDefault && PlayerPrefs.HasKey(XGameSettingDefine.KXGamePlayerTextLanguage)) ? PlayerPrefs.GetInt(XGameSettingDefine.KXGamePlayerTextLanguage) : LanguageTypeEnum.languageList.IndexOf(LocalizationManager.GetSystemSelectedLanguage())));
		allSettingData.set_Item(XGameSettingDefine.KXOperationLayoutPlanPrefs, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXOperationLayoutPlanPrefs, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXOperationLayoutPlanPrefs, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return -1;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXMasterIsMutePrefs, (Func<bool, int?, int>)((bool getDefault, int? roleId) => (!getDefault && PlayerPrefs.HasKey(XGameSettingDefine.KXMasterIsMutePrefs)) ? PlayerPrefs.GetInt(XGameSettingDefine.KXMasterIsMutePrefs) : 0));
		allSettingData.set_Item(XGameSettingDefine.KXBGMIsMutePrefs, (Func<bool, int?, int>)((bool getDefault, int? roleId) => (!getDefault && PlayerPrefs.HasKey(XGameSettingDefine.KXBGMIsMutePrefs)) ? PlayerPrefs.GetInt(XGameSettingDefine.KXBGMIsMutePrefs) : 0));
		allSettingData.set_Item(XGameSettingDefine.KXVfxIsMutePrefs, (Func<bool, int?, int>)((bool getDefault, int? roleId) => (!getDefault && PlayerPrefs.HasKey(XGameSettingDefine.KXVfxIsMutePrefs)) ? PlayerPrefs.GetInt(XGameSettingDefine.KXVfxIsMutePrefs) : 0));
		allSettingData.set_Item(XGameSettingDefine.KXVoxIsMutePrefs, (Func<bool, int?, int>)((bool getDefault, int? roleId) => (!getDefault && PlayerPrefs.HasKey(XGameSettingDefine.KXVoxIsMutePrefs)) ? PlayerPrefs.GetInt(XGameSettingDefine.KXVoxIsMutePrefs) : 0));
		allSettingData.set_Item(XGameSettingDefine.KXTrumpetIsMutePrefs, (Func<bool, int?, int>)((bool getDefault, int? roleId) => (!getDefault && PlayerPrefs.HasKey(XGameSettingDefine.KXTrumpetIsMutePrefs)) ? PlayerPrefs.GetInt(XGameSettingDefine.KXTrumpetIsMutePrefs) : 0));
		allSettingData.set_Item(XGameSettingDefine.KXMicrophoneIsMutePrefs, (Func<bool, int?, int>)((bool getDefault, int? roleId) => (!getDefault && PlayerPrefs.HasKey(XGameSettingDefine.KXMicrophoneIsMutePrefs)) ? PlayerPrefs.GetInt(XGameSettingDefine.KXMicrophoneIsMutePrefs) : 0));
		allSettingData.set_Item(XGameSettingDefine.KXGame_RoleSkinAnim, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_RoleSkinAnim, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_RoleSkinAnim, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return 0;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_WeaponSkinAnim, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_WeaponSkinAnim, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_WeaponSkinAnim, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return 0;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_DownLoadNetType, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_DownLoadNetType, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_DownLoadNetType, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return 1;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_SubcontractingDownloadType, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SubcontractingDownloadType, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_SubcontractingDownloadType, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return 0;
		}));
		allSettingData.set_Item(XGameSettingDefine.KXGame_AutoDownloadBaseResources, (Func<bool, int?, int>)((bool getDefault, int? roleId) =>
		{
			if (!getDefault)
			{
				string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoDownloadBaseResources, roleId);
				if (PlayerPrefs.HasKey(playerPrefsWithUserId))
				{
					return PlayerPrefs.GetInt(playerPrefsWithUserId);
				}
				if (TrySetValue(XGameSettingDefine.KXGame_AutoDownloadBaseResources, playerPrefsWithUserId, roleId, out var result))
				{
					return result;
				}
			}
			return 1;
		}));
	}

	private bool TrySetValue(string sourceKey, string prefsKey, int? roleId, out int result)
	{
		result = 0;
		if (!roleId.HasValue || roleId == 0)
		{
			return false;
		}
		if (RoleAndCommonHasPrefsConfig(sourceKey))
		{
			int settingInitialValue = GetSettingInitialValue(sourceKey, getDefault: false, 0);
			PlayerPrefs.SetInt(prefsKey, settingInitialValue);
			result = settingInitialValue;
			return true;
		}
		return false;
	}

	public void DataAnalytics()
	{
		allAnalyticsSettingFunc.set_Item(XGameSettingDefine.KXGame_FrameSetting, (Action<int, int>)((int oldValue, int newValue) =>
		{
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_SettingFPS(oldValue, newValue);
		}));
		allAnalyticsSettingFunc.set_Item(XGameSettingDefine.KXGame_QualitySetting, (Action<int, int>)((int oldValue, int newValue) =>
		{
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_SettingGF(oldValue, newValue);
		}));
	}

	protected override void Init()
	{
		GetDefaultSettingData();
		AllSettingDefaultInit();
	}

	public void AfterLogin()
	{
		InitAudio();
	}

	protected override void Dispose()
	{
		_userLocalId = "";
		DefaultConfig = null;
		allSettingData.Clear();
		allAnalyticsSettingFunc.Clear();
	}

	public void SetUserId(string userId)
	{
		_userLocalId = userId;
	}

	public string GetPlayerPrefsWithUserId(string prefs, int? targetRoleId = null, bool forceChangeGlobalSetting = false)
	{
		if (RoleHasPrefsConfig(prefs) && !forceChangeGlobalSetting)
		{
			int num = 0;
			if (targetRoleId.HasValue)
			{
				num = targetRoleId.Value;
			}
			else
			{
				num = ((!IsOpenSettingWindowsPanel) ? PlayerPrefs.GetInt(XGameSettingDefine.KXGame_InGameSelectedCharacterForCustomSettings, 0) : PlayerPrefs.GetInt(XGameSettingDefine.KXGame_SelectedCharacterForCustomSettings, 0));
			}
			if (num != 0)
			{
				return BaseGetPlayerPrefsWithUserId(prefs + num);
			}
		}
		return BaseGetPlayerPrefsWithUserId(prefs);
	}

	public string GetCurrentRolePlayerPrefsWithUserId(string prefs)
	{
		if (RoleHasPrefsConfig(prefs))
		{
			int num = PlayerPrefs.GetInt(XGameSettingDefine.KXGame_InGameSelectedCharacterForCustomSettings, 0);
			if (num != 0)
			{
				return BaseGetPlayerPrefsWithUserId(prefs + num);
			}
		}
		return BaseGetPlayerPrefsWithUserId(prefs);
	}

	private static string BaseGetPlayerPrefsWithUserId(string prefs)
	{
		if (UserLocalId != "")
		{
			return prefs + UserLocalId;
		}
		return prefs;
	}

	public static bool SetPlayerPrefsWithUserId(string prefs, int val)
	{
		PlayerPrefs.SetInt(CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(prefs), val);
		return true;
	}

	public static void RefreshQualitySettingWithUserId(bool force = false)
	{
		RefreshSettingWithUserId(XGameSettingDefine.KXGame_QualitySetting, force);
		RefreshSettingWithUserId(XGameSettingDefine.KXGame_FrameSetting, force);
	}

	private static void RefreshSettingWithUserId(string prefKey, bool force = false)
	{
		int num = PlayerPrefs.GetInt(CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(prefKey), -1);
		int num2 = PlayerPrefs.GetInt(prefKey, -1);
		if ((num < 0 && num2 > 0) | force)
		{
			SetPlayerPrefsWithUserId(prefKey, num2);
		}
	}

	public static SettingDefaultConfig GetRoleDefaultSettingData(int roleId)
	{
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		SettingDefaultConfig settingDefaultConfig = null;
		if (roleBaseConfig != null)
		{
			string defaultConfigKey = roleBaseConfig.DefaultConfigKey;
			if (defaultConfigKey != "")
			{
				settingDefaultConfig = PbConfigManager.GetTables().TbSettingDefaultConfig.Get(defaultConfigKey);
			}
		}
		return settingDefaultConfig ?? GetDefaultSettingData();
	}

	public static SettingDefaultConfig GetDefaultSettingData()
	{
		return DefaultConfig ?? PbConfigManager.GetTables().TbSettingDefaultConfig.Get("Default");
	}

	public bool HaveInitialValue(string key)
	{
		return allSettingData.ContainsKey(key);
	}

	public bool TryGetCurrentRolePrefsValue(string sourcePrefsKey, out int prefsValue)
	{
		prefsValue = 0;
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 6)
		{
			return false;
		}
		int value = PlayerPrefs.GetInt(XGameSettingDefine.KXGame_InGameSelectedCharacterForCustomSettings, 0);
		prefsValue = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(sourcePrefsKey, getDefault: false, value);
		return true;
	}

	public int GetSettingInitialValue(string key, bool getDefault, int? roleId = null)
	{
		if (allSettingData.TryGetValue(key, out var value))
		{
			return value(getDefault, roleId);
		}
		CSnapLogInstance.Error("[GameSettingManager] 该key并未注册初始化值函数!!请到GameSettingManager.Config AllSettingInit里添加函数 key:" + key);
		return 0;
	}

	public void DataAnalytics(string key, int oldValue, int newValue)
	{
		if (allAnalyticsSettingFunc.ContainsKey(key))
		{
			allAnalyticsSettingFunc.get_Item(key)(oldValue, newValue);
		}
	}

	public void DataAnalyticsSnap()
	{
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_SettingLan_FPS_GF_Snap(RuntimeSetting<LocalizationSetting>.inst.languageSelectType, GetSettingInitialValue(XGameSettingDefine.KXGame_FrameSetting, getDefault: false), GetSettingInitialValue(XGameSettingDefine.KXGame_QualitySetting, getDefault: false));
	}

	public int GetAutoAimFireMix(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFireMix, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoAimFireMix, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimFireMix, roleId)?.AutoAimFireMix).Value;
	}

	public int GetSprintEndReload(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SprintEndReload, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_SprintEndReload, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_SprintEndReload, roleId).SprintEndReload;
	}

	public void SetSprintEndReload(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SprintEndReload, roleId), value);
	}

	public int GetForbiddenFireEndReload(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_ForbiddenFireEndReload, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_ForbiddenFireEndReload, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_ForbiddenFireEndReload, roleId).ForbiddenFireEndReload;
	}

	public void SetForbiddenFireEndReload(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_ForbiddenFireEndReload, roleId), value);
	}

	public int GetBlockInputEnabled(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BlockInputEnabled, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_BlockInputEnabled, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_BlockInputEnabled, roleId).BlockInputEnabled;
	}

	public void SetBlockInputEnabled(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BlockInputEnabled, roleId), value);
	}

	public int GetBlockInputArea(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BlockInputArea, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_BlockInputArea, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_BlockInputArea, roleId).BlockInputArea;
	}

	public void SetBlockInputArea(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BlockInputArea, roleId), value);
	}

	public int GetBlockInputAreaB(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BlockInputAreaB, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_BlockInputAreaB, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_BlockInputAreaB, roleId).BlockInputArea;
	}

	public void SetBlockInputAreaB(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BlockInputAreaB, roleId), value);
	}

	public int GetHelpMode(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_HelpMode, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_HelpMode, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_HelpMode, roleId)?.HelpMode).Value;
	}

	public void SetHelpMode(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_HelpMode, roleId), value);
		PlayerPrefs.SetInt(XGameSettingDefine.KXGame_HelpMode, value);
	}

	public int GetAimingMode(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AimingMode, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AimingMode, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AimingMode, roleId)?.AimingMode).Value;
	}

	public void SetAimingMode(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AimingMode, roleId), value);
	}

	public void SetAimingMode(int value, bool forceChangeGlobalSetting, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AimingMode, roleId, forceChangeGlobalSetting), value);
	}

	public int GetSmartFireTarget(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SmartFireTarget, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_SmartFireTarget, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_SmartFireTarget, roleId)?.SmartFireTarget).Value;
	}

	public void SetSmartFireTarget(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SmartFireTarget, roleId), value);
	}

	public int GetSmartSwitchTargetMode(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SmartSwitchTargetMode, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_SmartSwitchTargetMode, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_SmartSwitchTargetMode, roleId)?.SmartSwitchTargetMode).Value;
	}

	public void SetSmartSwitchTargetMode(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SmartSwitchTargetMode, roleId), value);
	}

	public int GetSmartAimNonPlayer(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SmartAimNonPlayer, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_SmartAimNonPlayer, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_SmartAimNonPlayer, roleId)?.SmartAimNonPlayer).Value;
	}

	public void SetSmartAimNonPlayer(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SmartAimNonPlayer, roleId), value);
	}

	public int GetSmartAimAutoFire(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SmartAimAutoFire, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_SmartAimAutoFire, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_SmartAimAutoFire, roleId)?.SmartAimAutoFire).Value;
	}

	public void SetSmartAimAutoFire(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SmartAimAutoFire, roleId), value);
	}

	public int GetSmartAimAutoFireDelay(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SmartAimAutoFireDelay, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_SmartAimAutoFireDelay, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_SmartAimAutoFireDelay, roleId)?.SmartAimAutoFireDelay).Value;
	}

	public void SetSmartAimAutoFireDelay(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SmartAimAutoFireDelay, roleId), value);
	}

	public int GetAutoAimNonPlayer(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimNonPlayer, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoAimNonPlayer, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimNonPlayer, roleId)?.AutoAimNonPlayer).Value;
	}

	public void SetAutoAimNonPlayer(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimNonPlayer, roleId), value);
	}

	public int GetAutoAimYSensitivity(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimYSensitivity, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoAimYSensitivity, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimYSensitivity, roleId)?.AutoAimYSensitivity).Value;
	}

	public void SetAutoAimYSensitivity(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimYSensitivity, roleId), value);
	}

	public int GetSmartAimQueueEnable(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SmartAimQueueEnable, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_SmartAimQueueEnable, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_SmartAimQueueEnable, roleId)?.SmartAimQueueEnable).Value;
	}

	public void SetSmartAimQueueEnable(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SmartAimQueueEnable, roleId), value);
	}

	public int GetAssistAimNonPlayer(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AssistAimNonPlayer, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AssistAimNonPlayer, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AssistAimNonPlayer, roleId)?.AssistAimNonPlayer).Value;
	}

	public void SetAssistAimNonPlayer(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AssistAimNonPlayer, roleId), value);
	}

	public int GetAssistAimAutoFire(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AssistAimAutoFire, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AssistAimAutoFire, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AssistAimAutoFire, roleId)?.AssistAimAutoFire).Value;
	}

	public void SetAssistAimAutoFire(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AssistAimAutoFire, roleId), value);
	}

	public int GetAssistAimAutoFireDelay(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AssistAimAutoFireDelay, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AssistAimAutoFireDelay, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AssistAimAutoFireDelay, roleId)?.AssistAimAutoFireDelay).Value;
	}

	public void SetAssistAimAutoFireDelay(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AssistAimAutoFireDelay, roleId), value);
	}

	public bool AimBtnVisible()
	{
		return true;
	}

	public bool SubFireBtnVisible(int modeId)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_PriorityNonPlayerFireBtn, out var prefsValue) && prefsValue != 0 && CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AimingMode, out var prefsValue2) && (prefsValue2 == 2 || prefsValue2 == 3))
		{
			ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(modeId);
			if (modeSceneConfig != null && modeSceneConfig.MinionMode)
			{
				return true;
			}
		}
		return false;
	}

	public bool SubFireBtnVisible(World world)
	{
		int modeId = LevelUtils.GetModeId(world);
		return SubFireBtnVisible(modeId);
	}

	public int GetAutoVaultMode(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutomaticCrossing, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutomaticCrossing, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutomaticCrossing, roleId)?.AutoVault).Value;
	}

	public void SetAutoVaultMode(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutomaticCrossing, roleId), value);
	}

	public int GetAutoAimLockType(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimLockType, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoAimLockType, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimLockType, roleId)?.AutoAimLockType).Value;
	}

	public void SetAutoAimLockType(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimLockType, roleId), value);
	}

	public int GetSmartAimPriority(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SmartAimLockPriority, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_SmartAimLockPriority, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_SmartAimLockPriority, roleId)?.HelpAimLockPriority).Value;
	}

	public void SetSmartAimPriority(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SmartAimLockPriority, roleId), value);
	}

	public int GetAutoAimPriority(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimLockPriority, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoAimLockPriority, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimLockPriority, roleId)?.AutoAimLockPriority).Value;
	}

	public void SetAutoAimPriority(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimLockPriority, roleId), value);
	}

	public int GetAimFireType(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoAimFire, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimFire, roleId)?.AutoAimFire).Value;
	}

	public void SetAimFireType(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire, roleId), value);
	}

	public void SetAutoAimFireMix(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFireMix, roleId), value);
	}

	public int GetAutoAimFire_AR(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_AR, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoAimFire_AR, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimFire_AR, roleId)?.AutoAimFireAR).Value;
	}

	public void SetAutoAimFire_AR(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_AR, roleId), value);
	}

	public int GetAutoAimFire_SMG(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_SMG, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoAimFire_SMG, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimFire_SMG, roleId)?.AutoAimFireSMG).Value;
	}

	public void SetAutoAimFire_SMG(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_SMG, roleId), value);
	}

	public int GetAutoAimFire_SG(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_SG, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoAimFire_SG, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimFire_SG, roleId)?.AutoAimFireSG).Value;
	}

	public void SetAutoAimFire_SG(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_SG, roleId), value);
	}

	public int GetAutoAimFire_MG(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_MG, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoAimFire_MG, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimFire_MG, roleId)?.AutoAimFireMG).Value;
	}

	public void SetAutoAimFire_MG(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_MG, roleId), value);
	}

	public int GetAutoAimFire_SR(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_SR, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoAimFire_SR, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimFire_SR, roleId)?.AutoAimFireSR).Value;
	}

	public void SetAutoAimFire_SR(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_SR, roleId), value);
	}

	public int GetAutoAimFire_P(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_P, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoAimFire_P, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoAimFire_P, roleId)?.AutoAimFireP).Value;
	}

	public void SetAutoAimFire_P(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoAimFire_P, roleId), value);
	}

	public int GetAutoReloadMode(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReloadMode, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoReloadMode, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReloadMode, roleId)?.AutoReloadMode).Value;
	}

	public void SetAutoReloadMode(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReloadMode, roleId), value);
	}

	public int GetAutoReloadCustom(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReloadCustom, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoReloadCustom, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReloadCustom, roleId)?.AutoReloadCustom).Value;
	}

	public void SetAutoReloadCustom(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReloadCustom, roleId), value);
	}

	public int GetAutoReloadAmmoPercent(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReloadAmmoPercent, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoReloadAmmoPercent, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReloadAmmoPercent, roleId)?.AutoReloadAmmoPercent).Value;
	}

	public void SetAutoReloadAmmoPercent(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReloadAmmoPercent, roleId), value);
	}

	public int GetSafeAutoReloadDelay(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SafeAutoReloadDelay, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_SafeAutoReloadDelay, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_SafeAutoReloadDelay, roleId)?.SafeAutoReloadDelay).Value;
	}

	public void SetSafeAutoReloadDelay(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SafeAutoReloadDelay, roleId), value);
	}

	public int GetAutoReload_AR(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_AR, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoReload_AR, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReload_AR, roleId)?.AutoReloadAR).Value;
	}

	public void SetAutoReload_AR(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_AR, roleId), value);
	}

	public int GetAutoReload_SMG(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_SMG, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoReload_SMG, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReload_SMG, roleId)?.AutoReloadSMG).Value;
	}

	public void SetAutoReload_SMG(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_SMG, roleId), value);
	}

	public int GetAutoReload_SG(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_SG, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoReload_SG, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReload_SG, roleId)?.AutoReloadSG).Value;
	}

	public void SetAutoReload_SG(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_SG, roleId), value);
	}

	public int GetAutoReload_MG(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_MG, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoReload_MG, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReload_MG, roleId)?.AutoReloadMG).Value;
	}

	public void SetAutoReload_MG(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_MG, roleId), value);
	}

	public int GetAutoReload_SR(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_SR, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoReload_SR, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReload_SR, roleId)?.AutoReloadSR).Value;
	}

	public void SetAutoReload_SR(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_SR, roleId), value);
	}

	public int GetAutoReload_P(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_P, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoReload_P, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return (GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoReload_P, roleId)?.AutoReloadP).Value;
	}

	public void SetAutoReload_P(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoReload_P, roleId), value);
	}

	public int GetSkillReleasePosType(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SkillReleasePosType, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_SkillReleasePosType, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return 0;
	}

	public void SetSkillReleasePosType(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SkillReleasePosType, roleId), value);
	}

	public int GetFireMode_SG(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_FireMode_SG, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_FireMode_SG, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_FireMode_SG, roleId).FireModeSG;
	}

	public void SetFireMode_SG(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_FireMode_SG, roleId), value);
	}

	public int GetFireMode_SR(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_FireMode_SR, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_FireMode_SR, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_FireMode_SR, roleId).FireModeSR;
	}

	public void SetFireMode_SR(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_FireMode_SR, roleId), value);
	}

	public int GetSubBtnFire(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SubBtnFire, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_SubBtnFire, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_SubBtnFire, roleId).SubBtnFire;
	}

	public void SetSubBtnFire(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SubBtnFire, roleId), value);
	}

	public int GetSubBtnFireMode(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SubBtnFireMode, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_SubBtnFireMode, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_SubBtnFireMode, roleId).SubBtnFireMode;
	}

	public void SetSubBtnFireMode(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SubBtnFireMode, roleId), value);
	}

	public int GetSubBtnFireRotView(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SubBtnFireRotView, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_SubBtnFireRotView, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_SubBtnFireRotView, roleId).SubBtnFireRotView;
	}

	public void SetSubBtnFireRotView(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_SubBtnFireRotView, roleId), value);
	}

	public int GetPriorityNonPlayerFireBtn(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_PriorityNonPlayerFireBtn, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_PriorityNonPlayerFireBtn, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_PriorityNonPlayerFireBtn, roleId).PriorityNonPlayerFireBtn;
	}

	public void SetPriorityNonPlayerFireBtn(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_PriorityNonPlayerFireBtn, roleId), value);
	}

	public int GetAutoFireOnAim(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoFireOnAim, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_AutoFireOnAim, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_AutoFireOnAim, roleId).AutoFireOnAim;
	}

	public void SetAutoFireOnAim(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_AutoFireOnAim, roleId), value);
	}

	public int GetReloadBreakAim(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_ReloadBreakAim, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_ReloadBreakAim, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_ReloadBreakAim, roleId).ReloadBreakAim;
	}

	public void SetReloadBreakAim(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_ReloadBreakAim, roleId), value);
	}

	public int GetGyroEnabled(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroEnabled, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_GyroEnabled, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroEnabled, roleId).GyroEnabled;
	}

	public void SetGyroEnabled(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroEnabled, roleId), value);
	}

	public int GetGyroXSensitivity(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroXSensitivity, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_GyroXSensitivity, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroXSensitivity, roleId).GyroSensitivityX;
	}

	public void SetGyroXSensitivity(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroXSensitivity, roleId), value);
	}

	public int GetGyroYSensitivity(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroYSensitivity, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_GyroYSensitivity, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroYSensitivity, roleId).GyroSensitivityY;
	}

	public void SetGyroYSensitivity(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroYSensitivity, roleId), value);
	}

	public int GetGyroXReverse(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroXReverse, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_GyroXReverse, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroXReverse, roleId).GyroXReverse;
	}

	public void SetGyroXReverse(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroXReverse, roleId), value);
	}

	public int GetGyroYReverse(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroYReverse, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_GyroYReverse, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroYReverse, roleId).GyroYReverse;
	}

	public void SetGyroYReverse(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroYReverse, roleId), value);
	}

	public int GetGyroSmooth(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSmooth, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_GyroSmooth, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroSmooth, roleId).GyroSmooth;
	}

	public void SetGyroSmooth(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSmooth, roleId), value);
	}

	public int GetGyroDeadZone(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroDeadZone, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_GyroDeadZone, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroDeadZone, roleId).GyroDeadZone;
	}

	public void SetGyroDeadZone(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroDeadZone, roleId), value);
	}

	public int GetGyroWpTypeEnabled(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroWpTypeEnabled, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_GyroWpTypeEnabled, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroWpTypeEnabled, roleId).GyroWpTypeEnabled;
	}

	public void SetGyroWpTypeEnabled(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroWpTypeEnabled, roleId), value);
	}

	public int GetGyroSensAR(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensAR, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_GyroSensAR, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroSensAR, roleId).GyroSensAR;
	}

	public void SetGyroSensAR(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensAR, roleId), value);
	}

	public int GetGyroSensSMG(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensSMG, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_GyroSensSMG, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroSensSMG, roleId).GyroSensSMG;
	}

	public void SetGyroSensSMG(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensSMG, roleId), value);
	}

	public int GetGyroSensSG(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensSG, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_GyroSensSG, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroSensSG, roleId).GyroSensSG;
	}

	public void SetGyroSensSG(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensSG, roleId), value);
	}

	public int GetGyroSensMG(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensMG, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_GyroSensMG, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroSensMG, roleId).GyroSensMG;
	}

	public void SetGyroSensMG(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensMG, roleId), value);
	}

	public int GetGyroSensP(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensP, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_GyroSensP, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroSensP, roleId).GyroSensP;
	}

	public void SetGyroSensP(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensP, roleId), value);
	}

	public int GetGyroSensSR(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensSR, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_GyroSensSR, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_GyroSensSR, roleId).GyroSensSR;
	}

	public void SetGyroSensSR(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_GyroSensSR, roleId), value);
	}

	public int GetPlayerHudEnabled(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_PlayerHudEnabled, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_PlayerHudEnabled, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_PlayerHudEnabled, roleId).PlayerHudEnabled;
	}

	public void SetPlayerHudEnabled(int value, int? roleId = null)
	{
		PlayerPrefs.SetInt(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_PlayerHudEnabled, roleId), value);
	}

	public int GetBDStoreRecommandEnabled(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BDStoreRecommandEnabled, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_BDStoreRecommandEnabled, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_BDStoreRecommandEnabled, roleId).BDStoreRecommandEnabled;
	}

	public void SetBDStoreRecommandEnabled(int value, int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BDStoreRecommandEnabled, roleId);
		PlayerPrefs.SetInt(playerPrefsWithUserId, value);
		if (value == 0)
		{
			_cachedNeedSyncKeyDict.TryGetValue(playerPrefsWithUserId, out var value2);
			SetPlayerPrefsValue(XGameSettingDefine.KXGame_BDStoreQuickBuyEnabled, roleId, value, value2);
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
			{
				Signals.Get<BattleStoreQuickBuySwitchSignal>().Dispatch();
			}
		}
	}

	public int GetBDStoreQuickBuyEnabled(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BDStoreQuickBuyEnabled, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_BDStoreQuickBuyEnabled, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_BDStoreQuickBuyEnabled, roleId).BDStoreQuickBuyEnabled;
	}

	public void SetBDStoreQuickBuyEnabled(int value, int? roleId = null)
	{
		SetPlayerPrefsValue(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BDStoreQuickBuyEnabled, roleId), value);
	}

	public int GetBDStoreDoubleClickEnabled(int? roleId = null)
	{
		string playerPrefsWithUserId = GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BDStoreDoubleClickEnabled, roleId);
		if (PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			return PlayerPrefs.GetInt(playerPrefsWithUserId);
		}
		if (TrySetValue(XGameSettingDefine.KXGame_BDStoreDoubleClickEnabled, playerPrefsWithUserId, roleId, out var result))
		{
			return result;
		}
		return GetSettingDefaultConfig(XGameSettingDefine.KXGame_BDStoreDoubleClickEnabled, roleId).BDStoreDoubleClickEnabled;
	}

	public void SetBDStoreDoubleClickEnabled(int value, int? roleId = null)
	{
		SetPlayerPrefsValue(GetPlayerPrefsWithUserId(XGameSettingDefine.KXGame_BDStoreDoubleClickEnabled, roleId), value);
	}
}
