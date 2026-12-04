using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;

namespace Model;

public class SettingPageOperationConfig : SettingPageBaseConfig
{
	public override List<SettingWindowSubPageData> Init()
	{
		return new List<SettingWindowSubPageData>
		{
			new SettingWindowSubPageData
			{
				subPageNeedRoleShowPanel = true,
				subPageName = 30002uL,
				iconPath = "Assets/GameRes/UI/Common/Atlas/iconTab/Icon_Com_Tab_Quick.png",
				itemDataList = new List<SettingItemData>
				{
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30004uL
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_XAxisSensitivity,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_XAxisSensitivity(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_YAxisSensitivity,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_YAxisSensitivity(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30007uL
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AimSensitivity,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_AimSensitivity(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30008uL
					},
					new SettingItemData
					{
						Type = SettingItemType.DropDown,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_PerspectiveRotationAccelerationType,
						GetDropDownList = () => new List<string>
						{
							LocalizationManager.Instance.GetLanguage(30092uL),
							LocalizationManager.Instance.GetLanguage(30009uL),
							LocalizationManager.Instance.GetLanguage(30010uL)
						},
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_PerspectiveRotationAccelerationType(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_PerspectiveRotationAccelerationX,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_PerspectiveRotationAccelerationX(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_PerspectiveRotationAccelerationY,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_PerspectiveRotationAccelerationY(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30015uL
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_GyroEnabled,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_GyroEnabled(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_GyroXSensitivity,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_GyroXSensitivity(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_GyroYSensitivity,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_GyroYSensitivity(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_GyroXReverse,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_GyroXReverse(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_GyroYReverse,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_GyroYReverse(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_GyroSmooth,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_GyroSmooth(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_GyroDeadZone,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_GyroDeadZone(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_GyroWpTypeEnabled,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_GyroWpTypeEnabled(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_GyroSensAR,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_GyroSensAR(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_GyroSensSMG,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_GyroSensSMG(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_GyroSensSG,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_GyroSensSG(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_GyroSensMG,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_GyroSensMG(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_GyroSensP,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_GyroSensP(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_GyroSensSR,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_GyroSensSR(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30281uL
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_BlockInputEnabled,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_BlockInputEnabled(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_BlockInputArea,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_BlockInputArea(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_BlockInputAreaB,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_BlockInputAreaB(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30262uL
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_PlayerHudEnabled,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_PlayerHudEnabled(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 12062uL
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_BDStoreRecommandEnabled,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_BDStoreRecommandEnabled(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_BDStoreQuickBuyEnabled,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_BDStoreQuickBuyEnabled(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_BDStoreDoubleClickEnabled,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_BDStoreDoubleClickEnabled(data);
						}
					}
				}
			},
			new SettingWindowSubPageData
			{
				subPageNeedRoleShowPanel = true,
				subPageName = 30020uL,
				iconPath = "Assets/GameRes/UI/Common/Atlas/iconTab/Icon_Com_Tab_Quick.png",
				itemDataList = new List<SettingItemData>
				{
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30211uL
					},
					new SettingToggleItemData
					{
						Type = SettingItemType.ButtonGroup,
						buttonGroupCount = 2,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoAimFire,
						ToggleShowStrs = new List<ulong> { 30212uL, 30213uL },
						ExclusiveActionFirst = () => ModelFacade4All.GetModel<ModelSetting>().OnAutoAimFireValueChange(),
						ExclusiveActionSecond = () => ModelFacade4All.GetModel<ModelSetting>().OnAutoAimFireValueChange()
					},
					new SettingToggleItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoAimFireMix,
						OnValueChange = (int value) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_AutoAimFireMix(value);
						}
					},
					new SettingLayOutDataItemData
					{
						Type = SettingItemType.HLayout,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoAimFire_AR,
						baseDataList = new List<SettingItemData>
						{
							new SettingToggleItemComData
							{
								Type = SettingItemType.ButtonGroup,
								buttonGroupCount = 2,
								SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoAimFire_AR,
								TitleName = 30216uL,
								ToggleShowStrs = new List<ulong> { 30223uL, 30222uL },
								ExclusiveActionFirst = () => ModelFacade4All.GetModel<ModelSetting>().AutoAimFire_AR_HipFire(),
								ExclusiveActionSecond = () => ModelFacade4All.GetModel<ModelSetting>().AutoAimFire_AR_AimFire()
							},
							new SettingToggleItemComData
							{
								Type = SettingItemType.ButtonGroup,
								buttonGroupCount = 2,
								SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoAimFire_SMG,
								TitleName = 30217uL,
								ToggleShowStrs = new List<ulong> { 30223uL, 30222uL },
								ExclusiveActionFirst = () => ModelFacade4All.GetModel<ModelSetting>().AutoAimFire_SMG_HipFire(),
								ExclusiveActionSecond = () => ModelFacade4All.GetModel<ModelSetting>().AutoAimFire_SMG_AimFire()
							}
						}
					},
					new SettingLayOutDataItemData
					{
						Type = SettingItemType.HLayout,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoAimFire_SG,
						baseDataList = new List<SettingItemData>
						{
							new SettingToggleItemComData
							{
								Type = SettingItemType.ButtonGroup,
								buttonGroupCount = 2,
								SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoAimFire_SG,
								TitleName = 30218uL,
								ToggleShowStrs = new List<ulong> { 30223uL, 30222uL },
								ExclusiveActionFirst = () => ModelFacade4All.GetModel<ModelSetting>().AutoAimFire_SG_HipFire(),
								ExclusiveActionSecond = () => ModelFacade4All.GetModel<ModelSetting>().AutoAimFire_SG_AimFire()
							},
							new SettingToggleItemComData
							{
								Type = SettingItemType.ButtonGroup,
								buttonGroupCount = 2,
								SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoAimFire_MG,
								TitleName = 30219uL,
								ToggleShowStrs = new List<ulong> { 30223uL, 30222uL },
								ExclusiveActionFirst = () => ModelFacade4All.GetModel<ModelSetting>().AutoAimFire_MG_HipFire(),
								ExclusiveActionSecond = () => ModelFacade4All.GetModel<ModelSetting>().AutoAimFire_MG_AimFire()
							}
						}
					},
					new SettingLayOutDataItemData
					{
						Type = SettingItemType.HLayout,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoAimFire_SR,
						baseDataList = new List<SettingItemData>
						{
							new SettingToggleItemComData
							{
								Type = SettingItemType.ButtonGroup,
								buttonGroupCount = 2,
								SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoAimFire_SR,
								TitleName = 30220uL,
								ToggleShowStrs = new List<ulong> { 30223uL, 30222uL },
								ExclusiveActionFirst = () => ModelFacade4All.GetModel<ModelSetting>().AutoAimFire_SR_HipFire(),
								ExclusiveActionSecond = () => ModelFacade4All.GetModel<ModelSetting>().AutoAimFire_SR_AimFire()
							},
							new SettingToggleItemComData
							{
								Type = SettingItemType.ButtonGroup,
								buttonGroupCount = 2,
								SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoAimFire_P,
								TitleName = 30221uL,
								ToggleShowStrs = new List<ulong> { 30223uL, 30222uL },
								ExclusiveActionFirst = () => ModelFacade4All.GetModel<ModelSetting>().AutoAimFire_P_HipFire(),
								ExclusiveActionSecond = () => ModelFacade4All.GetModel<ModelSetting>().AutoAimFire_P_AimFire()
							}
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30224uL
					},
					new SettingToggleItemData
					{
						Type = SettingItemType.ButtonGroup,
						buttonGroupCount = 4,
						TitleName = 30225uL,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AimingMode,
						ExclusiveActionFirst = () => ModelFacade4All.GetModel<ModelSetting>().OnAimModeChanged(),
						ExclusiveActionSecond = () => ModelFacade4All.GetModel<ModelSetting>().OnAimModeChanged(),
						ExclusiveActionThird = () => ModelFacade4All.GetModel<ModelSetting>().OnAimModeChanged(),
						ExclusiveActionFourth = () => ModelFacade4All.GetModel<ModelSetting>().OnAimModeChanged(),
						ToggleShowStrs = new List<ulong> { 30226uL, 30227uL, 30228uL, 30229uL }
					},
					new SettingToggleItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_SmartFireTarget,
						TitleName = 30233uL,
						OnValueChange = (int value) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnSmartFireTargetValueChange(value);
						}
					},
					new SettingToggleItemData
					{
						Type = SettingItemType.ButtonGroup,
						TitleName = 30152uL,
						buttonGroupCount = 3,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_SmartAimLockPriority,
						ExclusiveActionFirst = () => ModelFacade4All.GetModel<ModelSetting>().OnSmartAimLockPriorityChanged(),
						ExclusiveActionSecond = () => ModelFacade4All.GetModel<ModelSetting>().OnSmartAimLockPriorityChanged(),
						ExclusiveActionThird = () => ModelFacade4All.GetModel<ModelSetting>().OnSmartAimLockPriorityChanged(),
						ToggleShowStrs = new List<ulong> { 30157uL, 30158uL, 30159uL }
					},
					new SettingToggleItemData
					{
						Type = SettingItemType.ButtonGroup,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_SmartAimQueueEnable,
						TitleName = 30160uL,
						buttonGroupCount = 3,
						ToggleShowStrs = new List<ulong> { 30161uL, 30162uL, 30163uL },
						ExclusiveActionFirst = () => ModelFacade4All.GetModel<ModelSetting>().OnSmartQueueValueChange(),
						ExclusiveActionSecond = () => ModelFacade4All.GetModel<ModelSetting>().OnSmartQueueValueChange(),
						ExclusiveActionThird = () => ModelFacade4All.GetModel<ModelSetting>().OnSmartQueueValueChange()
					},
					new SettingToggleItemData
					{
						Type = SettingItemType.ButtonGroup,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_SmartSwitchTargetMode,
						TitleName = 30236uL,
						buttonGroupCount = 2,
						ToggleShowStrs = new List<ulong> { 30009uL, 30010uL },
						ExclusiveActionFirst = () => ModelFacade4All.GetModel<ModelSetting>().OnSmartSwitchTargetModeSpeed(),
						ExclusiveActionSecond = () => ModelFacade4All.GetModel<ModelSetting>().OnSmartSwitchTargetModeSpeed()
					},
					new SettingToggleItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoAimYSensitivity,
						TitleName = 30245uL,
						OnValueChange = (int value) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnAutoAimYSensitivityValueChange(value);
						}
					},
					new SettingToggleItemData
					{
						Type = SettingItemType.ButtonGroup,
						TitleName = 30156uL,
						buttonGroupCount = 3,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoAimLockPriority,
						ExclusiveActionFirst = () => ModelFacade4All.GetModel<ModelSetting>().OnAutoAimPriorityChanged(),
						ExclusiveActionSecond = () => ModelFacade4All.GetModel<ModelSetting>().OnAutoAimPriorityChanged(),
						ExclusiveActionThird = () => ModelFacade4All.GetModel<ModelSetting>().OnAutoAimPriorityChanged(),
						ToggleShowStrs = new List<ulong> { 30157uL, 30158uL, 30159uL }
					},
					new SettingToggleItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AssistAimAutoFire,
						TitleName = 30249uL,
						OnValueChange = (int value) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnAssistAimAutoFireValueChange(value);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30251uL
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_SubBtnFire,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_SubBtnFire(data);
						}
					},
					new SettingToggleItemData
					{
						Type = SettingItemType.ButtonGroup,
						buttonGroupCount = 2,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_SubBtnFireMode,
						ExclusiveActionFirst = () => ModelFacade4All.GetModel<ModelSetting>().ExclusiveAction_KXGame_SubBtnFireMode(),
						ExclusiveActionSecond = () => ModelFacade4All.GetModel<ModelSetting>().ExclusiveAction_KXGame_SubBtnFireMode(),
						ToggleShowStrs = new List<ulong> { 30111uL, 30112uL }
					},
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30288uL
					},
					new SettingToggleItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_PriorityNonPlayerFireBtn,
						TitleName = 30289uL,
						OnValueChange = (int value) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnPriorityNonPlayerFireBtnValueChange(value);
						}
					},
					new SettingToggleItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_SmartAimNonPlayer,
						TitleName = 30290uL,
						OnValueChange = (int value) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnSmartAimNonPlayerValueChange(value);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30024uL
					},
					new SettingToggleItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoReloadMode,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_AutoReloadMode(data);
						}
					},
					new SettingToggleItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoReloadCustom,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_AutoReloadCustom(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoReloadAmmoPercent,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_AutoReloadAmmoPercent(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Slider,
						TitleName = 30285uL,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_SafeAutoReloadDelay,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_SafeAutoReloadDelay(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoReload_AR,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_AutoReload_AR(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoReload_SMG,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_AutoReload_SMG(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoReload_SG,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_AutoReload_SG(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoReload_MG,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_AutoReload_MG(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoReload_SR,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_AutoReload_SR(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutoReload_P,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_AutoReload_P(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_ForbiddenFireEndReload,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_ForbiddenFireEndReload(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_SprintEndReload,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_SprintEndReload(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30029uL
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_AutomaticCrossing,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_AutomaticCrossing(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30080uL,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_GuideMode
					},
					new SettingItemData
					{
						Type = SettingItemType.Toggle,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_GuideMode,
						OnValueChange = (int data) =>
						{
							ModelFacade4All.GetModel<ModelSetting>().OnValueChange_KXGame_GuideMode(data);
						}
					},
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30268uL
					},
					new SettingToggleItemData
					{
						Type = SettingItemType.ButtonGroup,
						TipsName = 30272uL,
						SourcePlayerPrefsName = XGameSettingDefine.KXGame_SkillReleasePosType,
						buttonGroupCount = 2,
						ToggleShowStrs = new List<ulong> { 30270uL, 30271uL },
						ExclusiveActionFirst = () => ModelFacade4All.GetModel<ModelSetting>().OnSkillReleasePosChange(),
						ExclusiveActionSecond = () => ModelFacade4All.GetModel<ModelSetting>().OnSkillReleasePosChange()
					}
				}
			},
			new SettingWindowSubPageData
			{
				subPageName = 30033uL,
				iconPath = "Assets/GameRes/UI/Common/Atlas/iconTab/Icon_Com_Tab_Quick.png",
				itemDataList = new List<SettingItemData>
				{
					new SettingItemData
					{
						Type = SettingItemType.TitleName,
						TitleName = 30034uL
					},
					new SettingLayOutDataItemData
					{
						Type = SettingItemType.HLayout,
						baseDataList = new List<SettingItemData>
						{
							new SettingOperationLayoutItemData
							{
								layOutIndex = -1,
								contentStr = 30066uL,
								Type = SettingItemType.OperationLayoutList,
								SourcePlayerPrefsName = XGameSettingDefine.KXOperationLayoutPlanPrefs,
								BooleanValue = (MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(XGameSettingDefine.KXOperationLayoutPlanPrefs, getDefault: false) == -1)
							},
							new SettingOperationLayoutItemData
							{
								layOutIndex = -2,
								contentStr = 30200uL,
								Type = SettingItemType.OperationLayoutList,
								SourcePlayerPrefsName = XGameSettingDefine.KXOperationLayoutPlanPrefs,
								BooleanValue = (MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(XGameSettingDefine.KXOperationLayoutPlanPrefs, getDefault: false) == -2)
							}
						}
					}
				}
			}
		};
	}
}
