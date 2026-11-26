using System.Collections.Generic;

namespace Lens.Gameplay.Setting;

public static class SettingConst
{
	public static class SdkAgreementType
	{
		public const string childAgreement = "children_privacy";

		public const string privacyAgreement = "privacy";

		public const string userAgreement = "user_agreement";

		public const string thirdInfo = "privacy_sdk";
	}

	public const string wwiseSoundGroup_bgm = "RTPC_System_Volume_Music";

	public const string wwiseSoundGroup_worldSe = "RTPC_System_Volume_SFX";

	public const string wwiseSoundGroup_uiSe = "RTPC_System_Volume_SFX_System";

	public const string wwiseSoundGroup_controller = "RTPC_Controller_Speaker";

	public const string wwiseSoundGroup_cv = "RTPC_System_Volume_VO";

	public const string wwiseSoundGroup_all = "RTPC_System_Volume_ALL";

	public const string wwiseSoundGroup_motion = "RTPC_Motion";

	public static Dictionary<string, int> mailLanguage = new Dictionary<string, int>
	{
		{ "chs", 1 },
		{ "en", 2 },
		{ "jp", 3 },
		{ "kr", 4 },
		{ "cht", 5 }
	};

	public static Dictionary<int, string> audioLanguage = new Dictionary<int, string>
	{
		{ 1, "chs" },
		{ 2, "jp" },
		{ 3, "en" },
		{ 4, "kr" }
	};

	public static HashSet<SettingType> ignoreDefault = new HashSet<SettingType>
	{
		SettingType.WindowMode,
		SettingType.Resolution
	};

	public static Dictionary<SettingType, string> deviceLoadSetting = new Dictionary<SettingType, string>
	{
		{
			SettingType.FrameMobile,
			"TargetFrameRate"
		},
		{
			SettingType.Shadow,
			"ShadowQuality"
		},
		{
			SettingType.Module,
			"ModelQuality"
		},
		{
			SettingType.AntiAliasing,
			"Antialiasing"
		},
		{
			SettingType.TextureQuality,
			"TextureQuality"
		},
		{
			SettingType.HeroShadowQuality,
			"CharacterShadow"
		},
		{
			SettingType.GrassQuality,
			"GrassQuality"
		},
		{
			SettingType.DepthOfField,
			"DepthOfField"
		},
		{
			SettingType.GIQuality,
			"GI"
		},
		{
			SettingType.EffectQuality,
			"EffectQuality"
		},
		{
			SettingType.AOI,
			"AOI"
		},
		{
			SettingType.Bloom,
			"Bloom"
		}
	};
}
