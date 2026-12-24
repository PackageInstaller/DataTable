namespace VGame.ModelView.Profile.PlatformPerformance
{
	public enum PerformanceType
	{
		[InspectorName("GTAO（屏幕空间环境光遮蔽）")]
		GTAO = 0,
		[InspectorName("角色 AO（胶囊 AO）")]
		CapsuleAORenderFeature = 1,
		[InspectorName("角色自阴影")]
		PerObjectShadow = 2,
		[InspectorName("阴影等级（CSM）")]
		CSM = 3,
		[InspectorName("体积光")]
		VolumetricLight = 4,
		[InspectorName("体积雾")]
		VolumetricFog = 5,
		[InspectorName("超分辨率")]
		SuperResolution = 6,
		[InspectorName("渲染缩放")]
		RenderScale = 7,
		[InspectorName("分辨率")]
		Resolution = 8,
		[InspectorName("Shader LOD")]
		ShaderLOD = 9,
		[InspectorName("布料模拟")]
		MagicCloth = 10,
		[InspectorName("URP 管线等级")]
		URPLevel = 11,
		[InspectorName("高质量 Bloom")]
		HighQualityBloom = 12,
		[InspectorName("平面反射")]
		MirrorRender = 13,
		[InspectorName("屏幕空间反射")]
		SSRR = 14,
		[InspectorName("特效离屏渲染")]
		EffectOffTheScreenFeature = 15,
		[InspectorName("上采样等级")]
		UpSamplingLevel = 16,
		[InspectorName("AO 融合（GTAO + 胶囊 AO）")]
		AOFusion = 17,
		[InspectorName("体积光束（Godray）")]
		LightShaft = 18,
		[InspectorName("可变速率着色（VRS）")]
		VRS = 19,
		[InspectorName("景深（DOF）")]
		DepthOfField = 20,
		[InspectorName("角色脸部LOD")]
		CharFaceLod = 21,
		[InspectorName("目标帧率")]
		[System.ComponentModel.Description("目标帧率")]
		FPS = 22,
		[InspectorName("角色速度线")]
		[System.ComponentModel.Description("角色速度线")]
		DynamicSmear = 23,
		[InspectorName("额外光")]
		[System.ComponentModel.Description("额外光")]
		AdditionalLight = 24,
		[InspectorName("整机画质等级")]
		GradeLevel = 999
	}
}
