using Lens.Gameplay.Modules.Azur;
using UnityEngine.Rendering.Azur.Quality;

namespace UnityEngine.Rendering.Azur;

public static class AzurQualityIDs
{
	public static QualityAgent<AzurCommonSettings> Azur { get; private set; }

	public static QualityAgent<AzurLodSettings> Lod { get; private set; }

	public static QualityAgent<AzurCharacterLodSettings> CharacterLod { get; private set; }

	public static QualityAgent<AzurTextureSettings> Texture { get; private set; }

	public static QualityAgent<AzurWeatherSettings> Weather { get; private set; }

	public static QualityAgent<AOIQualityAgent> AOI { get; private set; }

	public static QualityAgent<PathFinder.PathFindingSetting> PathFinding { get; private set; }

	public static QualityAgent<AzurIKSettings> IK { get; private set; }

	public static QualityAgent<BattleUIAgent> BattleUI { get; private set; }

	public static QualityAgent<WaterAgent> Water { get; private set; }

	public static QualityAgent<EffectQualitySettingAgent> EffectQuality { get; private set; }

	public static QualityAgent<MotionRTQualitySettings> MotionRT { get; private set; }

	public static QualityAgent<AzurWeatherBloomSettings> WeatherBloom { get; private set; }

	public static QualityAgent<HLODAgent> HLOD { get; private set; }

	public static void InitQualityData()
	{
		Azur = AzurQuality.RegisterAgent<AzurCommonSettings>("AZUR", -1);
		Lod = AzurQuality.RegisterAgent<AzurLodSettings>("LOD");
		CharacterLod = AzurQuality.RegisterAgent<AzurCharacterLodSettings>("Character LOD");
		Texture = AzurQuality.RegisterAgent<AzurTextureSettings>("Texture");
		Weather = AzurQuality.RegisterAgent<AzurWeatherSettings>("Weather");
		AOI = AzurQuality.RegisterAgent<AOIQualityAgent>("AOI");
		PathFinding = AzurQuality.RegisterAgent<PathFinder.PathFindingSetting>("寻路加载设置");
		IK = AzurQuality.RegisterAgent<AzurIKSettings>("IK和MagicCloth设置");
		BattleUI = AzurQuality.RegisterAgent<BattleUIAgent>("3C设置");
		Water = AzurQuality.RegisterAgent<WaterAgent>("Water");
		EffectQuality = AzurQuality.RegisterAgent<EffectQualitySettingAgent>("特效质量设置");
		MotionRT = AzurQuality.RegisterAgent<MotionRTQualitySettings>("MotionRT");
		WeatherBloom = AzurQuality.RegisterAgent<AzurWeatherBloomSettings>("WeatherBloom");
		HLOD = AzurQuality.RegisterAgent<HLODAgent>("HLOD");
	}
}
