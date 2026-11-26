using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class SkyLightGIOutput : FunctionOutput
{
	[Tooltip("天空盒GI强度")]
	public float skyLightIntensity;

	[Tooltip("天空盒颜色乘数")]
	public float tintColorBlendIntensity;

	[Tooltip("金属补光强度")]
	public float metallicBoostIntensity;

	[Tooltip("曝光强度")]
	public float exposureIntensity;

	public override void Mul(float mul)
	{
		skyLightIntensity *= mul;
		tintColorBlendIntensity *= mul;
		metallicBoostIntensity *= mul;
		exposureIntensity *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		SkyLightGIOutput skyLightGIOutput = output as SkyLightGIOutput;
		skyLightIntensity += skyLightGIOutput.skyLightIntensity * weight;
		tintColorBlendIntensity += skyLightGIOutput.tintColorBlendIntensity * weight;
		metallicBoostIntensity += skyLightGIOutput.metallicBoostIntensity * weight;
		exposureIntensity += skyLightGIOutput.exposureIntensity * weight;
	}
}
