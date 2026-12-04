using CSnap.Setting;
using cfg.common;

namespace CSnap.Client;

public class XGameSettingDefine
{
	private static XGameSettingDefine m_instance;

	public static SettingDefaultConfig DefaultConfig;

	public static XGameSettingDefine Instance
	{
		get
		{
			if (m_instance == null)
			{
				m_instance = new XGameSettingDefine();
			}
			return m_instance;
		}
	}

	public static string KXGame_InGameSelectedCharacterForCustomSettings => "XGame_InGameSelectedCharacterForCustomSetting";

	public static string KXGame_SelectedCharacterForCustomSettings => "XGame_SelectedCharacterForCustomSetting";

	public static string KXGame_RoleSelPanelPopType => "XGame_RoleSelPanelPopType";

	public static string KXGame_ForbiddenFireEndReload => "XGame_ForbiddenFireEndReload";

	public static string KXGame_SprintEndReload => "XGame_SprintEndReload";

	public static string KXGame_BlockInputArea => "XGame_BlockInputArea";

	public static string KXGame_BlockInputAreaB => "XGame_BlockInputAreaB";

	public static string KXGame_BlockInputEnabled => "XGame_BlockInputEnabled";

	public static string KXGame_XAxisSensitivity => "XGame_XAxisSensitivity";

	public static string KXGame_YAxisSensitivity => "XGame_YAxisSensitivity";

	public static string KXGame_AimSensitivity => "XGame_AimSensitivity";

	public static string KXGame_MirrorLookSensitivity => "XGame_MirrorLookSensitivity";

	public static string KXGame_PerspectiveRotationAccelerationType => "XGame_PerspectiveRotationAccelerationType";

	public static string KXGame_PerspectiveRotationAccelerationX => "XGame_PerspectiveRotationAccelerationX";

	public static string KXGame_PerspectiveRotationAccelerationY => "XGame_PerspectiveRotationAccelerationY";

	public static string KXGame_GyroEnabled => "XGame_GyroEnabled";

	public static string KXGame_GyroXSensitivity => "XGame_GyroXSensitivity";

	public static string KXGame_GyroYSensitivity => "XGame_GyroYSensitivity";

	public static string KXGame_GyroXReverse => "XGame_GyroXReverse";

	public static string KXGame_GyroYReverse => "XGame_GyroYReverse";

	public static string KXGame_GyroSmooth => "XGame_GyroSmooth";

	public static string KXGame_GyroDeadZone => "XGame_GyroDeadZone";

	public static string KXGame_GyroWpTypeEnabled => "XGame_GyroWpTypeEnabled";

	public static string KXGame_GyroSensAR => "XGame_GyroSensAR";

	public static string KXGame_GyroSensSMG => "XGame_GyroSensSMG";

	public static string KXGame_GyroSensSG => "XGame_GyroSensSG";

	public static string KXGame_GyroSensMG => "XGame_GyroSensMG";

	public static string KXGame_GyroSensP => "XGame_GyroSensP";

	public static string KXGame_GyroSensSR => "XGame_GyroSensSR";

	public static string KXGame_PlayerHudEnabled => "XGame_PlayerHudEnabled";

	public static string KXGame_BDStoreRecommandEnabled => "XGame_BDStoreRecommandEnabled";

	public static string KXGame_BDStoreQuickBuyEnabled => "XGame_BDStoreQuickBuyEnabled";

	public static string KXGame_BDStoreDoubleClickEnabled => "XGame_BDStoreDoubleClickEnabled";

	public static string KXGame_SkillReleasePosType => "XGame_SkillReleasePosType";

	public static string KXGame_HelpMode => "XGame_HelpMode";

	public static string KXGame_AimingMode => "XGame_AimingMode";

	public static string KXGame_SmartFireTarget => "XGame_SmartFireTarget";

	public static string KXGame_SmartSwitchTargetMode => "XGame_SmartSwitchTargetMode";

	public static string KXGame_SmartAimNonPlayer => "XGame_SmartAimNonPlayer";

	public static string KXGame_SmartAimAutoFire => "XGame_SmartAimAutoFire";

	public static string KXGame_SmartAimAutoFireDelay => "XGame_SmartAimAutoFireDelay";

	public static string KXGame_AutoAimNonPlayer => "XGame_AutoAimNonPlayer";

	public static string KXGame_AutoAimYSensitivity => "XGame_AutoAimYSensitivity";

	public static string KXGame_SmartAimQueueEnable => "XGame_SmartAimQueueEnable";

	public static string KXGame_AssistAimNonPlayer => "XGame_AssistAimNonPlayer";

	public static string KXGame_AssistAimAutoFire => "XGame_AssistAimAutoFire";

	public static string KXGame_AssistAimAutoFireDelay => "XGame_AssistAimAutoFireDelay";

	public static string KXGame_AutoAimLockType => "XGame_AutoAimLockType";

	public static string KXGame_SmartAimLockPriority => "XGame_SmartAimLockPriority";

	public static string KXGame_AutoAimLockPriority => "XGame_AutoAimLockPriority";

	public static string KXGame_RemoteLeverType => "XGame_RemoteLeverType";

	public static string KXGame_AutomaticCrossing => "XGame_AutomaticCrossing";

	public static string KXGame_GuideMode => "XGame_GuideMode";

	public static string KXGame_QualitySetting => "XGame_QualitySetting";

	public static string KXGame_FrameSetting => "XGame_Battle_FPS_Level";

	public static string KXGame_PersonalInformation => "XGame_PersonalInformation";

	public static string KXGame_HistoricalRecord => "XGame_HistoricalRecord";

	public static string KXGame_AutoAimFire => "XGame_AutoAimFire";

	public static string KXGame_AutoAimFireMix => "XGame_AutoAimFireMix";

	public static string KXGame_AutoAimFire_AR => "XGame_AutoAimFire_AR";

	public static string KXGame_AutoAimFire_SMG => "XGame_AutoAimFire_SMG";

	public static string KXGame_AutoAimFire_SG => "XGame_AutoAimFire_SG";

	public static string KXGame_AutoAimFire_MG => "XGame_AutoAimFire_MG";

	public static string KXGame_AutoAimFire_SR => "XGame_AutoAimFire_SR";

	public static string KXGame_AutoAimFire_P => "XGame_AutoAimFire_P";

	public static string KXGame_AutoReloadMode => "XGame_AutoReloadMode";

	public static string KXGame_AutoReloadCustom => "XGame_AutoReloadCustom";

	public static string KXGame_AutoReload_AR => "XGame_AutoReload_AR";

	public static string KXGame_AutoReload_SMG => "XGame_AutoReload_SMG";

	public static string KXGame_AutoReload_SG => "XGame_AutoReload_SG";

	public static string KXGame_AutoReload_MG => "XGame_AutoReload_MG";

	public static string KXGame_AutoReload_SR => "XGame_AutoReload_SR";

	public static string KXGame_AutoReload_P => "XGame_AutoReload_P";

	public static string KXGame_AutoReloadAmmoPercent => "XGame_AutoReloadAmmoPercent";

	public static string KXGame_SafeAutoReloadDelay => "XGame_SafeAutoReloadDelay";

	public static string KXGame_FireMode_SG => "XGame_FireMode_SG";

	public static string KXGame_FireMode_SR => "XGame_FireMode_SR";

	public static string KXGame_SubBtnFire => "XGame_SubBtnFire";

	public static string KXGame_SubBtnFireMode => "XGame_SubBtnFireMode";

	public static string KXGame_SubBtnFireRotView => "XGame_SubBtnFireRotView";

	public static string KXGame_PriorityNonPlayerFireBtn => "XGame_PriorityNonPlayerFireBtn";

	public static string KXGame_AutoFireOnAim => "XGame_AutoFireOnAim";

	public static string KXGame_ReloadBreakAim => "XGame_ReloadBreakAim";

	public static string KXOperationLayoutPlanPrefs => "XGame_OperationLayoutPlan";

	public static string KXGamePlayerTextLanguage => RuntimeSetting<LocalizationSetting>.inst.languagePlayerPrefsName;

	public static string KXGame_BtnCustomerService => "XGame_BtnCustomerService";

	public static string KXGame_RoleSkinAnim => "XGame_RoleSkinAnim";

	public static string KXGame_WeaponSkinAnim => "XGame_WeaponSkinAnim";

	public static string KXGame_DownLoadNetType => "XGame_DownLoadNetType";

	public static string KXGame_SubcontractingDownloadType => "XGame_SubcontractingDownloadType";

	public static string KXGame_AutoDownloadBaseResources => "XGame_AutoDownloadBaseResources";

	public static string KXMasterVolumeVPrefs => "XGame_PlayerSoundMasterValue";

	public static string KXBGMVolumeVPrefs => "XGame_PlayerSoundBGMValue";

	public static string KXVfxVolumeVPrefs => "XGame_PlayerSoundVFXValue";

	public static string KXVoxVolumeVPrefs => "XGame_PlayerSoundVOXValue";

	public static string KXTrumpetVolumeVPrefs => "XGame_PlayerSoundTrumpetValue";

	public static string KXMicrophoneVolumeVPrefs => "XGame_PlayerSoundMicrophoneValue";

	public static string KXMasterIsMutePrefs => "XGame_PlayerSoundMasterIsMute";

	public static string KXBGMIsMutePrefs => "XGame_PlayerSoundBGMIsMute";

	public static string KXVfxIsMutePrefs => "XGame_PlayerSoundVFXIsMute";

	public static string KXVoxIsMutePrefs => "XGame_PlayerSoundVOXIsMute";

	public static string KXTrumpetIsMutePrefs => "XGame_PlayerSoundTrumpetIsMute";

	public static string KXMicrophoneIsMutePrefs => "XGame_PlayerSoundMicrophoneIsMute";

	public static string KXGame_XGuideFunctionRoleDetails => "XGame_XGuideFunctionRoleDetails";

	public static string KXGame_XGuideFunctionRoom => "XGame_XGuideFunctionRoom";
}
