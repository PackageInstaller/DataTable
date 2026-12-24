namespace Cfg.Setting
{
	public enum EPerformanceType
	{
		[OriginalName("EPerformanceType_GTAO")]
		Gtao = 0,
		[OriginalName("EPerformanceType_PerObjectShadow")]
		PerObjectShadow = 2,
		[OriginalName("EPerformanceType_CSM")]
		Csm = 3,
		[OriginalName("EPerformanceType_VolumetricLight")]
		VolumetricLight = 4,
		[OriginalName("EPerformanceType_VolumetricFog")]
		VolumetricFog = 5,
		[OriginalName("EPerformanceType_SuperResolution")]
		SuperResolution = 6,
		[OriginalName("EPerformanceType_Resolution")]
		Resolution = 8,
		[OriginalName("EPerformanceType_ShaderLOD")]
		ShaderLod = 9,
		[OriginalName("EPerformanceType_MagicCloth")]
		MagicCloth = 10,
		[OriginalName("EPerformanceType_HighQualityBloom")]
		HighQualityBloom = 12,
		[OriginalName("EPerformanceType_MirrorRender")]
		MirrorRender = 13,
		[OriginalName("EPerformanceType_SSRR")]
		Ssrr = 14,
		[OriginalName("EPerformanceType_EffectOffTheScreenFeature")]
		EffectOffTheScreenFeature = 15,
		[OriginalName("EPerformanceType_GradeLevel")]
		GradeLevel = 999
	}
}
