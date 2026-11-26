using Azur.Gameplay.Log;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Setting;

public static class SettingItemFactory
{
	public static SettingItemBase CreateSettingItem(SettingType settingType)
	{
		TDOptionData data = TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData((int)settingType);
		SettingItemBase settingItemBase = null;
		if (data.optionType == 7)
		{
			settingItemBase = new SettingItem_ChangeKey();
		}
		else
		{
			settingItemBase = ((data.optionType != 11) ? FactorySettingData(settingType) : new SettingItem_ChangeKeyGamepad());
		}
		settingItemBase?.SetType(settingType);
		settingItemBase?.OnInit();
		return settingItemBase;
	}

	private static SettingItemBase FactorySettingData(SettingType settingType)
	{
		switch (settingType)
		{
		case SettingType.CameraSpeed:
			return new SettingItem_CameraSpeed();
		case SettingType.UiOffset:
			return null;
		case SettingType.UiLayout:
			return null;
		case SettingType.SoftCamera:
			return new SettingItem_SoftCamera();
		case SettingType.Frame:
			return new SettingItem_Frame();
		case SettingType.Image:
			return new SettingItem_Image();
		case SettingType.RenderAccuracy:
			return new SettingItem_RenderAccuracy();
		case SettingType.Shadow:
			return new SettingItem_Shadow();
		case SettingType.Module:
			return new SettingItem_Module();
		case SettingType.AntiAliasing:
			return new SettingItem_AntiAliasing();
		case SettingType.Bgm:
			return new SettingItem_Bgm();
		case SettingType.Se:
			return new SettingItem_Se();
		case SettingType.Cv:
			return new SettingItem_Cv();
		case SettingType.Mute:
			return new SettingItem_Mute();
		case SettingType.PhysicalPush:
			return new SettingItem_PhysicalPush();
		case SettingType.Language:
			return new SettingItem_Language();
		case SettingType.CDK:
			return new SettingItem_CDK();
		case SettingType.UserAgreement:
			return new SettingItem_UserAgreement();
		case SettingType.SmallMap:
			return new SettingItem_SmallMap();
		case SettingType.ResourceSet:
			return new SettingItem_ResourceSet();
		case SettingType.OutStuck:
			return new SettingItem_OutStuck();
		case SettingType.LogoutCurAccount:
			return new SettingItem_LogoutCurAccount();
		case SettingType.Text:
			return new SettingItem_Text();
		case SettingType.Resolution:
			return new SettingItem_Resolution();
		case SettingType.IndicatorHud:
			return new SettingItem_IndicatorHud();
		case SettingType.VSync:
			return new SettingItem_VSync();
		case SettingType.BattleCameraAlign:
			return new SettingItem_BattleCameraAlign();
		case SettingType.UltimateSkillAnim:
			return new SettingItem_UltimateSkillAnim();
		case SettingType.PetSkillAnim:
			return new SettingItem_PetSkillAnim();
		case SettingType.PetSummonCamera:
			return new SettingItem_PetSummonCamera();
		case SettingType.BreakCamera:
			return new SettingItem_BreakCamera();
		case SettingType.SwitchCamera:
			return new SettingItem_SwitchCamera();
		case SettingType.PetTogetherSkillCamera:
			return new SettingItem_PetTogetherSkillCamera();
		case SettingType.PrivacyAgreement:
			return new SettingItem_PrivacyAgreement();
		case SettingType.ChildAgreement:
			return new SettingItem_ChildAgreement();
		case SettingType.UserInfo:
			return new SettingItem_UserInfo();
		case SettingType.ThirdInfo:
			return new SettingItem_ThirdInfo();
		case SettingType.UserCenter:
			return new SettingItem_UserCenter();
		case SettingType.FormationPetConfirm:
			return new SettingItem_FormationPetConfirm();
		case SettingType.CloseAccount:
			return new SettingItem_CloseAccount();
		case SettingType.ColorPreview:
			return new SettingItem_ColorPreview();
		case SettingType.Bright:
			return new SettingItem_Bright();
		case SettingType.Saturation:
			return new SettingItem_Saturation();
		case SettingType.Contrast:
			return new SettingItem_Contrast();
		case SettingType.Dlss:
			return null;
		case SettingType.DlssLevel:
			return new SettingItem_DlssLevel();
		case SettingType.WindowMode:
			return new SettingItem_WindowMode();
		case SettingType.NpcDensityLevel:
			return null;
		case SettingType.DamageTextSize:
			return new SettingItem_DamageTextSize();
		case SettingType.TextureQuality:
			return new SettingItem_TextureQuality();
		case SettingType.SuperResolution:
			return new SettingItem_SuperResolution();
		case SettingType.GuideLine:
			return new SettingItem_GuideLine();
		case SettingType.CustomerService:
			return new SettingItem_CustomerService();
		case SettingType.HeroShadowQuality:
			return new SettingItem_HeroShadowQuality();
		case SettingType.GIQuality:
			return new SettingItem_GIQuality();
		case SettingType.AOQuality:
			return new SettingItem_AOQuality();
		case SettingType.ReflectQuality:
			return new SettingItem_ReflectQuality();
		case SettingType.DepthOfField:
			return new SettingItem_DepthOfField();
		case SettingType.Bloom:
			return new SettingItem_Bloom();
		case SettingType.SkinAccuracy:
			return null;
		case SettingType.BossShow:
			return new SettingItem_BossShow();
		case SettingType.AOI:
			return new SettingItem_AOI();
		case SettingType.GraphicsMemory:
			return new SettingItem_GraphicsMemory();
		case SettingType.HeroSkillOpacity:
			return new SettingItem_HeroSkillOpacity();
		case SettingType.KiboSkillOpacity:
			return new SettingItem_KiboSkillOpacity();
		case SettingType.AllySkillOpacity:
			return new SettingItem_AllySkillOpacity();
		case SettingType.EnemySkillOpacity:
			return new SettingItem_EnemySkillOpacity();
		case SettingType.GrassQuality:
			return new SettingItem_GrassQuality();
		case SettingType.LightShaft:
			return new SettingItem_LightShaft();
		case SettingType.Para:
			return new SettingItem_Para();
		case SettingType.LensFlare:
			return new SettingItem_LensFlare();
		case SettingType.UVDistort:
			return new SettingItem_UVDistort();
		case SettingType.RetileHlod:
			return new SettingItem_RetileHlod();
		case SettingType.ShadowType:
			return new SettingItem_ShadowType();
		case SettingType.CameraDirectionAssist:
			return new SettingItem_CameraDirectionAssist();
		case SettingType.MultiPlayerNum:
			return new SettingItem_MultiPlayerNum();
		case SettingType.KiboDuelInvite:
			return new SettingItem_KiboDuelInvite();
		case SettingType.DeviceLoad:
			return new SettingItem_DeviceLoad();
		case SettingType.FrameMobile:
			return new SettingItem_FrameMobile();
		case SettingType.MangedBattleAutoReceive:
			return new SettingItem_AutoReceive();
		case SettingType.HasPreDownload:
			return new SettingItem_PreDownload();
		case SettingType.FinishPreDownload:
			return new SettingItem_PreDownloadEnd();
		case SettingType.HeroDamageTextOpacity:
			return new SettingItem_HeroDamageTextOpacity();
		case SettingType.KiboDamageTextOpacity:
			return new SettingItem_KiboDamageTextOpacity();
		case SettingType.AllyDamageTextOpacity:
			return new SettingItem_AllyDamageTextOpacity();
		case SettingType.EnemyDamageTextOpacity:
			return new SettingItem_EnemyDamageTextOpacity();
		case SettingType.OpenMultiPlayerPetModel:
			return new SettingItem_OpenMultiPlayerPetModel();
		case SettingType.OpenMultiPlayerEffect:
			return new SettingItem_OpenMultiPlayerEffect();
		case SettingType.MultiPlayerDensityLevel:
			return new SettingItem_MultiPlayerDensityLevel();
		case SettingType.EffectQuality:
			return new SettingItem_EffectQuality();
		case SettingType.EnemySearchType:
			return new SettingItem_EnemySearchType();
		case SettingType.MountFastTakeType:
			return new SettingItem_MountFastTakeType();
		case SettingType.ChallengeAutoBattle:
			return new SettingItem_AutoBattleReward();
		case SettingType.NightPublish:
			return new SettingItem_NightPublish();
		case SettingType.PrivacyList:
			return new SettingItem_PrivacyList();
		case SettingType.AutoQuality:
			return new SettingItem_AutoQuality();
		case SettingType.AudioOutputType:
			return new SettingItem_AudioOutputType();
		case SettingType.UploadLog:
			return new SettingItem_UploadLog();
		case SettingType.PadVibrationIntensity:
			return new SettingItem_PadVibrationIntensity();
		case SettingType.PadDeadZone:
			return new SettingItem_PadDeadZone();
		case SettingType.PadCameraHorizontalFlip:
			return new SettingItem_PadCameraHorizontalFlip();
		case SettingType.PadCameraVerticalFlip:
			return new SettingItem_PadCameraVerticalFlip();
		case SettingType.PadHideHUDShortcutText:
			return new SettingItem_PadHideHUDShortcutText();
		case SettingType.PadSubmitCancelSwitch:
			return new SettingItem_ChangeKeyGamepad();
		case SettingType.PadDisplay:
			return new SettingItem_PadDisplay();
		case SettingType.KiboCatchAimAssist:
			return new SettingItem_KiboCatchAimAssist();
		case SettingType.KiboCatchAimAssistStrength:
			return new SettingItem_KiboCatchAimAssistStrength();
		case SettingType.GamepadSound:
			return new SettingItem_GamepadSound();
		default:
			MJLog.LogError("[Option]SettingType对应item未定义 {0} (提示用error,不会阻断)", settingType, ELogModule.Lua);
			return null;
		}
	}
}
