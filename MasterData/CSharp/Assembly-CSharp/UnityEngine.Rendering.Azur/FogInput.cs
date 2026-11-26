using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class FogInput : FunctionInput
{
	[Header("高度雾参数")]
	[WeatherHelpBox("距离", "雾的浓度\n值越高，雾效距离越远，雾效浓度越低，可见度越高\n值越低，雾效距离越近，雾效浓度越高，可见度越低", 0f, 0f, 1f, 5000f)]
	public AnimationCurve distance = new AnimationCurve(new Keyframe(0f, 240f), new Keyframe(1f, 730f));

	[WeatherHelpBox("距离2(高处)", "一定高度以上的雾浓度\n当开启'Use Distance 2'时，影响基准高度以上的雾效\n值越高，雾效距离越远，雾效浓度越低，可见度越高\n值越低，雾效距离越近，雾效浓度越高，可见度越低", 0f, 0f, 1f, 5000f)]
	public AnimationCurve distance2 = new AnimationCurve(new Keyframe(0f, 240f), new Keyframe(1f, 730f));

	[WeatherHelpBox("基准高度", "世界空间下的基准高度\n在此高度以下，雾效是一个均匀的浓度\n在此高度以上，雾效浓度随着高度增加而衰减\n视觉理解就是，视角方向看到的高度越高，雾效浓度越低，这个值就是控制高度稀薄的阈值", 0f, 0f, 1f, 200f)]
	public AnimationCurve baseHeight = new AnimationCurve(new Keyframe(0f, 45.7f), new Keyframe(1f, 45.7f));

	[WeatherHelpBox("高度衰减", "雾效衰减指数\n数值越高，在基准高度之上的雾效浓度衰减越快\n视角看向的高度越高，雾效越稀薄", 0f, 0f, 1f, 800f)]
	public AnimationCurve expHeight = new AnimationCurve(new Keyframe(0f, 422.8f), new Keyframe(1f, 422.8f));

	[WeatherHelpBox("起始距离", "雾效可见性距离\n在相机到这个距离之内，不会产生雾效", 0f, 0f, 1f, 200f)]
	public AnimationCurve startDistance = new AnimationCurve(new Keyframe(0f, 10f), new Keyframe(1f, 10f));

	[Header("颜色参数")]
	[WeatherHelpBox("远处雾效颜色", "远处雾的颜色")]
	public Gradient fogColorFar = new Gradient();

	[WeatherHelpBox("近处雾效颜色", "近处雾的颜色")]
	public Gradient fogColorNear = new Gradient();

	[WeatherHelpBox("光源颜色倾向", "雾会受光源影响，在太阳所在区域的雾会有颜色倾向\n这里控制该区域颜色，可以和太阳光颜色保持一致")]
	public Gradient sunColor = new Gradient();

	[WeatherHelpBox("光源影响强度", "雾受光源影响的强度", 0f, 0f, 1f, 2f)]
	public AnimationCurve sunFogIntensity = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[Header("高度颜色混合过渡参数")]
	[WeatherHelpBox("基准高度偏移量", "以基准高度为基础的高度偏移量\n从基准高度+高度偏移量开始进行雾效高度上的颜色混合\n基准高度+高度偏移量以下为远处雾效颜色\n", 0f, 0f, 1f, 200f)]
	public AnimationCurve heightColorBaseOffset = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("高度区间偏移量", "以高度衰减为基础的高度区间偏移量\n数值越高，高度颜色混合的高度过渡范围越大\n（基准高度+高度偏移量）~（基准高度+高度偏移量+高度衰减+高度衰减区间偏移量）之间为高度雾颜色混合区间", 0f, 0f, 1f, 400f)]
	public AnimationCurve heightColorExpOffset = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("远处雾效低处颜色", "远处雾低处的颜色")]
	public Gradient fogHeightColorFar = new Gradient();

	[WeatherHelpBox("近处雾效低处颜色", "近处雾低处的颜色")]
	public Gradient fogHeightColorNear = new Gradient();

	[Header("天空球雾效参数")]
	[WeatherHelpBox("天空球雾效高度系数", "单独调整天空球上的雾效高度系数", 0f, 0f, 1f, 500f)]
	public AnimationCurve skyboxFogHeightFactor = new AnimationCurve(new Keyframe(0f, 422.8f), new Keyframe(1f, 150f));

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		FogOutput obj = output as FogOutput;
		obj.distance = distance.Evaluate(animTime);
		obj.distance2 = distance2.Evaluate(animTime);
		obj.baseHeight = baseHeight.Evaluate(animTime);
		obj.expHeight = expHeight.Evaluate(animTime);
		obj.heightColorBaseOffset = heightColorBaseOffset.Evaluate(animTime);
		obj.heightColorExpOffset = heightColorExpOffset.Evaluate(animTime);
		obj.fogColorFar = fogColorFar.Evaluate(animTime);
		obj.fogColorNear = fogColorNear.Evaluate(animTime);
		obj.fogHeightColorFar = fogHeightColorFar.Evaluate(animTime);
		obj.skyboxFogHeightFactor = skyboxFogHeightFactor.Evaluate(animTime);
		obj.fogHeightColorNear = fogHeightColorNear.Evaluate(animTime);
		obj.sunColor = sunColor.Evaluate(animTime);
		obj.sunFogIntensity = sunFogIntensity.Evaluate(animTime);
		obj.startDistance = startDistance.Evaluate(animTime);
	}
}
