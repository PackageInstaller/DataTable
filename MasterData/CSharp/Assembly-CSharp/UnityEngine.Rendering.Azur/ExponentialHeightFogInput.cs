using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class ExponentialHeightFogInput : FunctionInput
{
	[Header("主雾层")]
	[WeatherHelpBox("雾密度", "主雾层的密度，值越高雾越浓", 0f, 0f, 1f, 5f)]
	public AnimationCurve fogDensity = new AnimationCurve(new Keyframe(0f, 2f), new Keyframe(1f, 2f));

	[WeatherHelpBox("移动端雾比例", "移动端雾密度相对于主曲线的比例，1表示保持原值", 0f, 0f, 1f, 2f)]
	public AnimationCurve mobileFogRatio = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("雾高度衰减", "雾密度随高度增加的衰减速率", 0f, 0.001f, 1f, 200f)]
	public AnimationCurve fogHeightFalloff = new AnimationCurve(new Keyframe(0f, 20f), new Keyframe(1f, 20f));

	[WeatherHelpBox("雾高度", "雾层的世界空间高度", 0f, -10000f, 1f, 20000f)]
	public AnimationCurve fogHeight = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[Header("第二雾层")]
	[WeatherHelpBox("第二雾层密度", "第二雾层的密度，0表示关闭", 0f, 0f, 1f, 5f)]
	public AnimationCurve secondFogDensity = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("第二雾层高度衰减", "第二雾层密度随高度增加的衰减速率", 0f, 0.001f, 1f, 200f)]
	public AnimationCurve secondFogHeightFalloff = new AnimationCurve(new Keyframe(0f, 20f), new Keyframe(1f, 20f));

	[WeatherHelpBox("第二雾层高度偏移", "第二雾层相对于主雾层高度的偏移", 0f, -10000f, 1f, 20000f)]
	public AnimationCurve secondFogHeightOffset = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[Header("散射颜色")]
	[WeatherHelpBox("雾散射颜色", "雾的散射颜色")]
	public Gradient fogInscatteringColor = new Gradient();

	[Header("高度颜色混合")]
	[WeatherHelpBox("启用高度颜色混合", "是否启用基于高度的雾颜色混合", 0f, 0f, 1f, 1f)]
	public AnimationCurve enableHeightColorBlend = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("近低处雾颜色", "低海拔区域的近处雾颜色")]
	public Gradient heightFogColor = new Gradient();

	[WeatherHelpBox("远低雾颜色", "低海拔区域的远处雾颜色")]
	public Gradient heightFogColor2 = new Gradient();

	[WeatherHelpBox("远高处雾颜色", "高海拔远处雾颜色")]
	public Gradient fogColor2 = new Gradient();

	[WeatherHelpBox("高度混合基准", "高度颜色混合的基准偏移高度", 0f, -10000f, 1f, 20000f)]
	public AnimationCurve heightColorBase = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("高度混合范围", "高度颜色混合的过渡范围", 0f, 0.01f, 1f, 10000f)]
	public AnimationCurve heightColorRange = new AnimationCurve(new Keyframe(0f, 100f), new Keyframe(1f, 100f));

	[WeatherHelpBox("距离混合中心", "远近颜色混合的中心距离", 0f, 0f, 1f, 10000f)]
	public AnimationCurve colorBlendCenter = new AnimationCurve(new Keyframe(0f, 500f), new Keyframe(1f, 500f));

	[WeatherHelpBox("距离混合半径", "远近颜色混合的过渡半径", 0f, 0f, 1f, 5000f)]
	public AnimationCurve colorBlendRadius = new AnimationCurve(new Keyframe(0f, 100f), new Keyframe(1f, 100f));

	[Header("远景雾层")]
	[WeatherHelpBox("远景雾层密度", "远景雾层的密度，0表示关闭", 0f, 0f, 1f, 5f)]
	public AnimationCurve thirdFogDensity = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("远景雾层高度衰减", "远景雾层密度随高度增加的衰减速率", 0f, 0.001f, 1f, 200f)]
	public AnimationCurve thirdFogHeightFalloff = new AnimationCurve(new Keyframe(0f, 20f), new Keyframe(1f, 20f));

	[WeatherHelpBox("远景雾层高度偏移", "远景雾层相对于主雾层高度的偏移", 0f, -1000f, 1f, 1000f)]
	public AnimationCurve thirdFogHeightOffset = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("远景雾层颜色", "远景雾层的高处混合颜色")]
	public Gradient thirdFogColor = new Gradient();

	[WeatherHelpBox("远景雾层低处颜色", "远景雾层低海拔区域的雾颜色")]
	public Gradient thirdHeightFogColor = new Gradient();

	[WeatherHelpBox("远景雾层高度混合基准", "远景雾层高度颜色混合的基准高度", 0f, -10000f, 1f, 20000f)]
	public AnimationCurve thirdHeightColorBase = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("远景雾层高度混合范围", "远景雾层高度颜色混合的过渡范围", 0f, 0.01f, 1f, 10000f)]
	public AnimationCurve thirdHeightColorRange = new AnimationCurve(new Keyframe(0f, 100f), new Keyframe(1f, 100f));

	[WeatherHelpBox("远景雾层混合中心", "远景雾层混合的中心距离", 0f, 0f, 1f, 10000f)]
	public AnimationCurve thirdBlendCenter = new AnimationCurve(new Keyframe(0f, 500f), new Keyframe(1f, 500f));

	[WeatherHelpBox("远景雾层混合半径", "远景雾层混合的过渡半径", 0f, 0f, 1f, 5000f)]
	public AnimationCurve thirdBlendRadius = new AnimationCurve(new Keyframe(0f, 100f), new Keyframe(1f, 100f));

	[Header("Mie散射")]
	[WeatherHelpBox("太阳雾颜色", "Mie散射的太阳颜色")]
	public Gradient mieSunColor = new Gradient();

	[WeatherHelpBox("太阳雾强度", "Mie散射的太阳强度", 0f, 0f, 1f, 10f)]
	public AnimationCurve mieSunFogIntensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("简单雾强度", "简单雾模式的强度", 0f, 0f, 1f, 10f)]
	public AnimationCurve mieSimpleIntensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[Header("距离")]
	[WeatherHelpBox("起始距离", "雾效开始的距离", 0f, 0f, 1f, 1000000f)]
	public AnimationCurve startDistance = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("距离宽度", "在起始距离多远处达到最大浓度", 0f, 0f, 1f, 1000000f)]
	public AnimationCurve rangeWidth = new AnimationCurve(new Keyframe(0f, 50f), new Keyframe(1f, 50f));

	[WeatherHelpBox("雾裁剪距离", "超过此距离后雾效被裁剪，0表示不裁剪", 0f, 0f, 1f, 1000000f)]
	public AnimationCurve fogCutoffDistance = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("雾最大不透明度", "雾效的最大不透明度", 0f, 0f, 1f, 1f)]
	public AnimationCurve fogMaxOpacity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[Header("Skybox光学深度")]
	[WeatherHelpBox("Skybox雾高度衰减", "Skybox方向雾密度的指数高度衰减", 0f, 0.1f, 1f, 500f)]
	public AnimationCurve mieSkyBoxHeight = new AnimationCurve(new Keyframe(0f, 50f), new Keyframe(1f, 50f));

	[WeatherHelpBox("Skybox雾距离", "Skybox方向雾的距离参数，值越小雾越浓", 0f, 0.001f, 1f, 10000f)]
	public AnimationCurve mieSkyBoxDistance = new AnimationCurve(new Keyframe(0f, 100f), new Keyframe(1f, 100f));

	[Header("高空雾层混合")]
	[WeatherHelpBox("高空切换高度", "相机高度超过此值后向高空参数过渡", 0f, 0f, 1f, 100000f)]
	public AnimationCurve fogLayerTransitionHeight = new AnimationCurve(new Keyframe(0f, 10000f), new Keyframe(1f, 10000f));

	[WeatherHelpBox("高空切换过渡宽度", "高空参数切换的过渡带宽度", 0f, 0f, 1f, 10000f)]
	public AnimationCurve fogLayerTransitionWidth = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("高空主雾层密度", "高空主雾层的密度", 0f, 0f, 1f, 5f)]
	public AnimationCurve highFogDensity0 = new AnimationCurve(new Keyframe(0f, 2f), new Keyframe(1f, 2f));

	[WeatherHelpBox("高空主雾层高度衰减", "高空主雾层密度随高度增加的衰减速率", 0f, 0.001f, 1f, 200f)]
	public AnimationCurve highFogHeightFalloff0 = new AnimationCurve(new Keyframe(0f, 20f), new Keyframe(1f, 20f));

	[WeatherHelpBox("高空第二雾层密度", "高空第二雾层的密度", 0f, 0f, 1f, 5f)]
	public AnimationCurve highFogDensity1 = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("高空第二雾层高度衰减", "高空第二雾层密度随高度增加的衰减速率", 0f, 0.001f, 1f, 200f)]
	public AnimationCurve highFogHeightFalloff1 = new AnimationCurve(new Keyframe(0f, 20f), new Keyframe(1f, 20f));

	[WeatherHelpBox("高空远景雾层密度", "高空远景雾层的密度", 0f, 0f, 1f, 5f)]
	public AnimationCurve highFogDensity2 = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("高空远景雾层高度衰减", "高空远景雾层密度随高度增加的衰减速率", 0f, 0.001f, 1f, 200f)]
	public AnimationCurve highFogHeightFalloff2 = new AnimationCurve(new Keyframe(0f, 20f), new Keyframe(1f, 20f));

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		ExponentialHeightFogOutput obj = output as ExponentialHeightFogOutput;
		obj.fogDensity = fogDensity.Evaluate(animTime);
		obj.mobileFogRatio = mobileFogRatio.Evaluate(animTime);
		obj.fogHeightFalloff = fogHeightFalloff.Evaluate(animTime);
		obj.fogHeight = fogHeight.Evaluate(animTime);
		obj.secondFogDensity = secondFogDensity.Evaluate(animTime);
		obj.secondFogHeightFalloff = secondFogHeightFalloff.Evaluate(animTime);
		obj.secondFogHeightOffset = secondFogHeightOffset.Evaluate(animTime);
		obj.thirdFogDensity = thirdFogDensity.Evaluate(animTime);
		obj.thirdFogHeightFalloff = thirdFogHeightFalloff.Evaluate(animTime);
		obj.thirdFogHeightOffset = thirdFogHeightOffset.Evaluate(animTime);
		obj.thirdFogColor = thirdFogColor.Evaluate(animTime);
		obj.thirdHeightFogColor = thirdHeightFogColor.Evaluate(animTime);
		obj.thirdHeightColorBase = thirdHeightColorBase.Evaluate(animTime);
		obj.thirdHeightColorRange = thirdHeightColorRange.Evaluate(animTime);
		obj.thirdBlendCenter = thirdBlendCenter.Evaluate(animTime);
		obj.thirdBlendRadius = thirdBlendRadius.Evaluate(animTime);
		obj.fogInscatteringColor = fogInscatteringColor.Evaluate(animTime);
		obj.mieSunColor = mieSunColor.Evaluate(animTime);
		obj.mieSunFogIntensity = mieSunFogIntensity.Evaluate(animTime);
		obj.mieSimpleIntensity = mieSimpleIntensity.Evaluate(animTime);
		obj.enableHeightColorBlend = enableHeightColorBlend.Evaluate(animTime);
		obj.fogColor2 = fogColor2.Evaluate(animTime);
		obj.heightFogColor = heightFogColor.Evaluate(animTime);
		obj.heightFogColor2 = heightFogColor2.Evaluate(animTime);
		obj.heightColorBase = heightColorBase.Evaluate(animTime);
		obj.heightColorRange = heightColorRange.Evaluate(animTime);
		obj.colorBlendCenter = colorBlendCenter.Evaluate(animTime);
		obj.colorBlendRadius = colorBlendRadius.Evaluate(animTime);
		obj.startDistance = startDistance.Evaluate(animTime);
		obj.rangeWidth = rangeWidth.Evaluate(animTime);
		obj.fogCutoffDistance = fogCutoffDistance.Evaluate(animTime);
		obj.fogMaxOpacity = fogMaxOpacity.Evaluate(animTime);
		obj.mieSkyBoxHeight = mieSkyBoxHeight.Evaluate(animTime);
		obj.mieSkyBoxDistance = mieSkyBoxDistance.Evaluate(animTime);
		obj.fogLayerTransitionHeight = fogLayerTransitionHeight.Evaluate(animTime);
		obj.fogLayerTransitionWidth = fogLayerTransitionWidth.Evaluate(animTime);
		obj.highFogDensity0 = highFogDensity0.Evaluate(animTime);
		obj.highFogHeightFalloff0 = highFogHeightFalloff0.Evaluate(animTime);
		obj.highFogDensity1 = highFogDensity1.Evaluate(animTime);
		obj.highFogHeightFalloff1 = highFogHeightFalloff1.Evaluate(animTime);
		obj.highFogDensity2 = highFogDensity2.Evaluate(animTime);
		obj.highFogHeightFalloff2 = highFogHeightFalloff2.Evaluate(animTime);
	}
}
