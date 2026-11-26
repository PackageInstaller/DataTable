using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class SkyLightGIInput : FunctionInput
{
	[WeatherHelpBox("天光GI强度", "天光GI强度", 0f, -15f, 1f, 30f)]
	public AnimationCurve skyLightIntensity = new AnimationCurve
	{
		keys = new Keyframe[2]
		{
			new Keyframe(0f, 3f),
			new Keyframe(1f, 3f)
		}
	};

	[WeatherHelpBox("天空盒颜色乘数", "旧版的天空盒颜色混合天光GI")]
	public AnimationCurve tintSkyboxColorIntensity = new AnimationCurve
	{
		keys = new Keyframe[2]
		{
			new Keyframe(0f, 0.5f),
			new Keyframe(1f, 0.5f)
		}
	};

	[WeatherHelpBox("金属补光强度", "金属暗部补光强度，亮部也会补一部分")]
	public float metallicBoostIntensity = 1f;

	[WeatherHelpBox("曝光强度", "天光GI曝光强度")]
	public float exposureIntensity = 0.5f;

	public override void Evaluate(FunctionOutput ouput, float animTime)
	{
		SkyLightGIOutput obj = ouput as SkyLightGIOutput;
		obj.skyLightIntensity = skyLightIntensity.Evaluate(animTime);
		obj.tintColorBlendIntensity = tintSkyboxColorIntensity.Evaluate(animTime);
		obj.metallicBoostIntensity = metallicBoostIntensity;
		obj.exposureIntensity = exposureIntensity;
	}
}
