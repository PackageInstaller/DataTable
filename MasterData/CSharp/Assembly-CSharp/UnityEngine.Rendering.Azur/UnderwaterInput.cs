using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class UnderwaterInput : FunctionInput
{
	[Header("水下参数")]
	[WeatherHelpBox("水面基准高度(世界空间)", "世界空间下的，水面基准高度\n相机在此高度之上时，没有水面效果", 0f, 0f, -100f, 1000f)]
	public AnimationCurve surfaceHeight = new AnimationCurve(new Keyframe(0f, 20f), new Keyframe(1f, 20f));

	[WeatherHelpBox("水下可见度", "控制水下雾效，影响可见度\n通过控制fog Distance影响可见度\n值越大可见距离越远", 0f, 0f, 1f, 1000f)]
	public AnimationCurve fogDistance = new AnimationCurve(new Keyframe(0f, 100f), new Keyframe(1f, 100f));

	[WeatherHelpBox("水下可见度衰减指数", "水下雾效衰减指数\n指数越高，在基准高度之上的雾效浓度衰减越快，可见度越远\n视觉理解就是，视角方向看到的高度越高，当超过基准高度时，随高度增加，可见度越远", 0f, 0f, 1f, 100f)]
	public AnimationCurve fogExpHeight = new AnimationCurve(new Keyframe(0f, 20f), new Keyframe(1f, 20f));

	[WeatherHelpBox("整体水下整体可见度", "默认为0", 0f, 0f, 1f, 100f)]
	public AnimationCurve fogOffset = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("整体水下整体可见度", "默认为0", 0f, 0f, 1f, 1f)]
	public AnimationCurve fogAbsorb = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	[WeatherHelpBox("光源聚集度", "控制水下光亮部分向光源位置的聚集程度\n", 0f, 0f, 1f, 1f)]
	public AnimationCurve anisotropy = new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 0.5f));

	[WeatherHelpBox("水下光束近处亮度", "控制光亮部位朝着光源方向部分区域的亮度", 0f, 0f, 1f, 10f)]
	public AnimationCurve phaseW0 = new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 0.5f));

	[WeatherHelpBox("水下光束远处亮度", "控制光亮部位远离光源方向部分区域的亮度", 0f, 0f, 1f, 10f)]
	public AnimationCurve phaseW1 = new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 0.5f));

	[WeatherHelpBox("水下光束高度", "控制水下光照范围在高度上的 变化", 0f, 0f, 1f, 1f)]
	public AnimationCurve rayBrightParam = new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 0.5f));

	[WeatherHelpBox("水下光束范围", "控制水下光照范围大小", 0f, 0f, 1f, 1f)]
	public AnimationCurve angleBrightParam = new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 0.5f));

	[WeatherHelpBox("水下受光颜色", "控制受被主平行光照亮部分的颜色")]
	public Gradient brightColor = new Gradient();

	[WeatherHelpBox("水下未受光颜色", "控制未被主平行光照亮部分的颜色")]
	public Gradient darkColor = new Gradient();

	[WeatherHelpBox("水下远处颜色", "控制水下远处颜色")]
	public Gradient farColor = new Gradient();

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		UnderwaterOutput obj = output as UnderwaterOutput;
		obj.fogDistance = fogDistance.Evaluate(animTime);
		obj.fogExpHeight = fogExpHeight.Evaluate(animTime);
		obj.fogOffset = fogOffset.Evaluate(animTime);
		obj.fogAbsorb = fogAbsorb.Evaluate(animTime);
		obj.anisotropy = anisotropy.Evaluate(animTime);
		obj.phaseW0 = phaseW0.Evaluate(animTime);
		obj.phaseW1 = phaseW1.Evaluate(animTime);
		obj.surfaceHeight = surfaceHeight.Evaluate(animTime);
		obj.rayBrightParam = rayBrightParam.Evaluate(animTime);
		obj.angleBrightParam = angleBrightParam.Evaluate(animTime);
		obj.brightColor = brightColor.Evaluate(animTime);
		obj.darkColor = darkColor.Evaluate(animTime);
		obj.farColor = farColor.Evaluate(animTime);
	}
}
