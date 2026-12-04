using Luban.Serialization;

namespace cfg.common;

public sealed class SettingDefaultConfig : BeanBase
{
	public readonly string OptionName;

	public readonly int IsOpen;

	public readonly int XAxisSensitivity;

	public readonly int YAxisSensitivity;

	public readonly int AimSensitivity;

	public readonly int MirrorLookSensitivity;

	public readonly int GyroEnabled;

	public readonly int GyroSensitivityX;

	public readonly int GyroSensitivityY;

	public readonly int GyroXReverse;

	public readonly int GyroYReverse;

	public readonly int GyroSmooth;

	public readonly int GyroDeadZone;

	public readonly int GyroWpTypeEnabled;

	public readonly int GyroSensAR;

	public readonly int GyroSensSMG;

	public readonly int GyroSensSG;

	public readonly int GyroSensMG;

	public readonly int GyroSensP;

	public readonly int GyroSensSR;

	public readonly int PlayerHudEnabled;

	public readonly int BDStoreRecommandEnabled;

	public readonly int BDStoreQuickBuyEnabled;

	public readonly int BDStoreDoubleClickEnabled;

	public readonly int EnableAssistedAimS;

	public readonly int EnableAssistedAimM;

	public readonly int TouchAccSwitch;

	public readonly int TouchAcc;

	public readonly int TouchAccSensitivityX;

	public readonly int TouchAccSensitivityY;

	public readonly int EnableAutoShoot;

	public readonly int EnableAutoReload;

	public readonly int FixedJoyStick;

	public readonly int LayoutPrecept;

	public readonly int MasterVolume;

	public readonly int BGMVolume;

	public readonly int VFXVolume;

	public readonly int VOXVolume;

	public readonly int TrumpetVolume;

	public readonly int MicrophoneVolume;

	public readonly int TalkWheelVisible;

	public readonly int AimingMode;

	public readonly int SmartFireTarget;

	public readonly int SmartSwitchTargetMode;

	public readonly int SmartAimNonPlayer;

	public readonly int SmartAimAutoFire;

	public readonly int SmartAimAutoFireDelay;

	public readonly int AutoAimNonPlayer;

	public readonly int AutoAimYSensitivity;

	public readonly int AssistAimNonPlayer;

	public readonly int AssistAimAutoFire;

	public readonly int AssistAimAutoFireDelay;

	public readonly int AutoFireMode;

	public readonly int AutoAimLockType;

	public readonly int HelpAimLockPriority;

	public readonly int AutoAimLockPriority;

	public readonly int GuideMode;

	public readonly int HelpMode;

	public readonly int AutoAimFire;

	public readonly int AutoAimFireMix;

	public readonly int AutoAimFireAR;

	public readonly int AutoAimFireSMG;

	public readonly int AutoAimFireSG;

	public readonly int AutoAimFireMG;

	public readonly int AutoAimFireSR;

	public readonly int AutoAimFireP;

	public readonly int AutoReloadMode;

	public readonly int AutoReloadCustom;

	public readonly int AutoReloadAmmoPercent;

	public readonly int SafeAutoReloadDelay;

	public readonly int AutoReloadAR;

	public readonly int AutoReloadSMG;

	public readonly int AutoReloadSG;

	public readonly int AutoReloadMG;

	public readonly int AutoReloadSR;

	public readonly int AutoReloadP;

	public readonly int FireModeSG;

	public readonly int FireModeSR;

	public readonly int SubBtnFire;

	public readonly int SubBtnFireMode;

	public readonly int SubBtnFireRotView;

	public readonly int PriorityNonPlayerFireBtn;

	public readonly int AutoFireOnAim;

	public readonly int ReloadBreakAim;

	public readonly int AutoVault;

	public readonly int SmartAimQueueEnable;

	public readonly int BlockInputEnabled;

	public readonly int BlockInputArea;

	public readonly int BlockInputAreaB;

	public readonly int SprintEndReload;

	public readonly int ForbiddenFireEndReload;

	public const int __ID__ = -177025866;

	public SettingDefaultConfig(ByteBuf _buf)
	{
		OptionName = _buf.ReadString();
		IsOpen = _buf.ReadInt();
		XAxisSensitivity = _buf.ReadInt();
		YAxisSensitivity = _buf.ReadInt();
		AimSensitivity = _buf.ReadInt();
		MirrorLookSensitivity = _buf.ReadInt();
		GyroEnabled = _buf.ReadInt();
		GyroSensitivityX = _buf.ReadInt();
		GyroSensitivityY = _buf.ReadInt();
		GyroXReverse = _buf.ReadInt();
		GyroYReverse = _buf.ReadInt();
		GyroSmooth = _buf.ReadInt();
		GyroDeadZone = _buf.ReadInt();
		GyroWpTypeEnabled = _buf.ReadInt();
		GyroSensAR = _buf.ReadInt();
		GyroSensSMG = _buf.ReadInt();
		GyroSensSG = _buf.ReadInt();
		GyroSensMG = _buf.ReadInt();
		GyroSensP = _buf.ReadInt();
		GyroSensSR = _buf.ReadInt();
		PlayerHudEnabled = _buf.ReadInt();
		BDStoreRecommandEnabled = _buf.ReadInt();
		BDStoreQuickBuyEnabled = _buf.ReadInt();
		BDStoreDoubleClickEnabled = _buf.ReadInt();
		EnableAssistedAimS = _buf.ReadInt();
		EnableAssistedAimM = _buf.ReadInt();
		TouchAccSwitch = _buf.ReadInt();
		TouchAcc = _buf.ReadInt();
		TouchAccSensitivityX = _buf.ReadInt();
		TouchAccSensitivityY = _buf.ReadInt();
		EnableAutoShoot = _buf.ReadInt();
		EnableAutoReload = _buf.ReadInt();
		FixedJoyStick = _buf.ReadInt();
		LayoutPrecept = _buf.ReadInt();
		MasterVolume = _buf.ReadInt();
		BGMVolume = _buf.ReadInt();
		VFXVolume = _buf.ReadInt();
		VOXVolume = _buf.ReadInt();
		TrumpetVolume = _buf.ReadInt();
		MicrophoneVolume = _buf.ReadInt();
		TalkWheelVisible = _buf.ReadInt();
		AimingMode = _buf.ReadInt();
		SmartFireTarget = _buf.ReadInt();
		SmartSwitchTargetMode = _buf.ReadInt();
		SmartAimNonPlayer = _buf.ReadInt();
		SmartAimAutoFire = _buf.ReadInt();
		SmartAimAutoFireDelay = _buf.ReadInt();
		AutoAimNonPlayer = _buf.ReadInt();
		AutoAimYSensitivity = _buf.ReadInt();
		AssistAimNonPlayer = _buf.ReadInt();
		AssistAimAutoFire = _buf.ReadInt();
		AssistAimAutoFireDelay = _buf.ReadInt();
		AutoFireMode = _buf.ReadInt();
		AutoAimLockType = _buf.ReadInt();
		HelpAimLockPriority = _buf.ReadInt();
		AutoAimLockPriority = _buf.ReadInt();
		GuideMode = _buf.ReadInt();
		HelpMode = _buf.ReadInt();
		AutoAimFire = _buf.ReadInt();
		AutoAimFireMix = _buf.ReadInt();
		AutoAimFireAR = _buf.ReadInt();
		AutoAimFireSMG = _buf.ReadInt();
		AutoAimFireSG = _buf.ReadInt();
		AutoAimFireMG = _buf.ReadInt();
		AutoAimFireSR = _buf.ReadInt();
		AutoAimFireP = _buf.ReadInt();
		AutoReloadMode = _buf.ReadInt();
		AutoReloadCustom = _buf.ReadInt();
		AutoReloadAmmoPercent = _buf.ReadInt();
		SafeAutoReloadDelay = _buf.ReadInt();
		AutoReloadAR = _buf.ReadInt();
		AutoReloadSMG = _buf.ReadInt();
		AutoReloadSG = _buf.ReadInt();
		AutoReloadMG = _buf.ReadInt();
		AutoReloadSR = _buf.ReadInt();
		AutoReloadP = _buf.ReadInt();
		FireModeSG = _buf.ReadInt();
		FireModeSR = _buf.ReadInt();
		SubBtnFire = _buf.ReadInt();
		SubBtnFireMode = _buf.ReadInt();
		SubBtnFireRotView = _buf.ReadInt();
		PriorityNonPlayerFireBtn = _buf.ReadInt();
		AutoFireOnAim = _buf.ReadInt();
		ReloadBreakAim = _buf.ReadInt();
		AutoVault = _buf.ReadInt();
		SmartAimQueueEnable = _buf.ReadInt();
		BlockInputEnabled = _buf.ReadInt();
		BlockInputArea = _buf.ReadInt();
		BlockInputAreaB = _buf.ReadInt();
		SprintEndReload = _buf.ReadInt();
		ForbiddenFireEndReload = _buf.ReadInt();
	}

	public static SettingDefaultConfig DeserializeSettingDefaultConfig(ByteBuf _buf)
	{
		return new SettingDefaultConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -177025866;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ OptionName:" + OptionName + ",IsOpen:" + IsOpen + ",XAxisSensitivity:" + XAxisSensitivity + ",YAxisSensitivity:" + YAxisSensitivity + ",AimSensitivity:" + AimSensitivity + ",MirrorLookSensitivity:" + MirrorLookSensitivity + ",GyroEnabled:" + GyroEnabled + ",GyroSensitivityX:" + GyroSensitivityX + ",GyroSensitivityY:" + GyroSensitivityY + ",GyroXReverse:" + GyroXReverse + ",GyroYReverse:" + GyroYReverse + ",GyroSmooth:" + GyroSmooth + ",GyroDeadZone:" + GyroDeadZone + ",GyroWpTypeEnabled:" + GyroWpTypeEnabled + ",GyroSensAR:" + GyroSensAR + ",GyroSensSMG:" + GyroSensSMG + ",GyroSensSG:" + GyroSensSG + ",GyroSensMG:" + GyroSensMG + ",GyroSensP:" + GyroSensP + ",GyroSensSR:" + GyroSensSR + ",PlayerHudEnabled:" + PlayerHudEnabled + ",BDStoreRecommandEnabled:" + BDStoreRecommandEnabled + ",BDStoreQuickBuyEnabled:" + BDStoreQuickBuyEnabled + ",BDStoreDoubleClickEnabled:" + BDStoreDoubleClickEnabled + ",EnableAssistedAimS:" + EnableAssistedAimS + ",EnableAssistedAimM:" + EnableAssistedAimM + ",TouchAccSwitch:" + TouchAccSwitch + ",TouchAcc:" + TouchAcc + ",TouchAccSensitivityX:" + TouchAccSensitivityX + ",TouchAccSensitivityY:" + TouchAccSensitivityY + ",EnableAutoShoot:" + EnableAutoShoot + ",EnableAutoReload:" + EnableAutoReload + ",FixedJoyStick:" + FixedJoyStick + ",LayoutPrecept:" + LayoutPrecept + ",MasterVolume:" + MasterVolume + ",BGMVolume:" + BGMVolume + ",VFXVolume:" + VFXVolume + ",VOXVolume:" + VOXVolume + ",TrumpetVolume:" + TrumpetVolume + ",MicrophoneVolume:" + MicrophoneVolume + ",TalkWheelVisible:" + TalkWheelVisible + ",AimingMode:" + AimingMode + ",SmartFireTarget:" + SmartFireTarget + ",SmartSwitchTargetMode:" + SmartSwitchTargetMode + ",SmartAimNonPlayer:" + SmartAimNonPlayer + ",SmartAimAutoFire:" + SmartAimAutoFire + ",SmartAimAutoFireDelay:" + SmartAimAutoFireDelay + ",AutoAimNonPlayer:" + AutoAimNonPlayer + ",AutoAimYSensitivity:" + AutoAimYSensitivity + ",AssistAimNonPlayer:" + AssistAimNonPlayer + ",AssistAimAutoFire:" + AssistAimAutoFire + ",AssistAimAutoFireDelay:" + AssistAimAutoFireDelay + ",AutoFireMode:" + AutoFireMode + ",AutoAimLockType:" + AutoAimLockType + ",HelpAimLockPriority:" + HelpAimLockPriority + ",AutoAimLockPriority:" + AutoAimLockPriority + ",GuideMode:" + GuideMode + ",HelpMode:" + HelpMode + ",AutoAimFire:" + AutoAimFire + ",AutoAimFireMix:" + AutoAimFireMix + ",AutoAimFireAR:" + AutoAimFireAR + ",AutoAimFireSMG:" + AutoAimFireSMG + ",AutoAimFireSG:" + AutoAimFireSG + ",AutoAimFireMG:" + AutoAimFireMG + ",AutoAimFireSR:" + AutoAimFireSR + ",AutoAimFireP:" + AutoAimFireP + ",AutoReloadMode:" + AutoReloadMode + ",AutoReloadCustom:" + AutoReloadCustom + ",AutoReloadAmmoPercent:" + AutoReloadAmmoPercent + ",SafeAutoReloadDelay:" + SafeAutoReloadDelay + ",AutoReloadAR:" + AutoReloadAR + ",AutoReloadSMG:" + AutoReloadSMG + ",AutoReloadSG:" + AutoReloadSG + ",AutoReloadMG:" + AutoReloadMG + ",AutoReloadSR:" + AutoReloadSR + ",AutoReloadP:" + AutoReloadP + ",FireModeSG:" + FireModeSG + ",FireModeSR:" + FireModeSR + ",SubBtnFire:" + SubBtnFire + ",SubBtnFireMode:" + SubBtnFireMode + ",SubBtnFireRotView:" + SubBtnFireRotView + ",PriorityNonPlayerFireBtn:" + PriorityNonPlayerFireBtn + ",AutoFireOnAim:" + AutoFireOnAim + ",ReloadBreakAim:" + ReloadBreakAim + ",AutoVault:" + AutoVault + ",SmartAimQueueEnable:" + SmartAimQueueEnable + ",BlockInputEnabled:" + BlockInputEnabled + ",BlockInputArea:" + BlockInputArea + ",BlockInputAreaB:" + BlockInputAreaB + ",SprintEndReload:" + SprintEndReload + ",ForbiddenFireEndReload:" + ForbiddenFireEndReload + ",}";
	}
}
