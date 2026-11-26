using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class WindInput : FunctionInput
{
	[Header("风场参数")]
	[WeatherHelpBox("风力强度", "全局风场的风力强度", 0f, 0f, 1f, 20f)]
	public AnimationCurve windPower = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 0.5f), new Keyframe(1f, 0f));

	[WeatherHelpBox("弯曲强度", "风场弯曲强度\n和全局风场的风力强度相乘", 0f, 0f, 1f, 20f)]
	public AnimationCurve bendPower = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.5f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("颤动强度", "风场颤动强度\n和全局风场的风力强度相乘", 0f, 0f, 1f, 20f)]
	public AnimationCurve flutterPower = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.5f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("扰动强度", "风场随机扰动的强度\n参数越高, 物体摆动的随机性越强", 0f, 0f, 1f, 200f)]
	public AnimationCurve globalNoiseScale = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[WeatherHelpBox("扰动频率", "风场随机扰动的频率\n参数越高, 物体摆动的变化越快", 0f, 0f, 1f, 200f)]
	public AnimationCurve globalNoiseSpeed = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public override void Evaluate(FunctionOutput output, float animTime)
	{
		WindOutput obj = output as WindOutput;
		obj.windPower = windPower.Evaluate(animTime);
		obj.bendPower = bendPower.Evaluate(animTime);
		obj.flutterPower = flutterPower.Evaluate(animTime);
		obj.globalNoiseScale = globalNoiseScale.Evaluate(animTime);
		obj.globalNoiseSpeed = globalNoiseSpeed.Evaluate(animTime);
	}
}
