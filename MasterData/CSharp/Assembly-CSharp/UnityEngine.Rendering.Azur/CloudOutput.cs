using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class CloudOutput : FunctionOutput
{
	public CustomLayerCloud_Output customLayerCloud;

	[ColorUsage(true, true)]
	public Color lightColor;

	[ColorUsage(true, true)]
	public Color extinctionColor;

	private MaterialPropertyBlock propBlocks;

	private Material _lastSkyboxMat;

	private float _lastCover = float.NaN;

	private Color _lastLightColor;

	private Color _lastExtinctionColor;

	private readonly int _Alpha = Shader.PropertyToID("_Alpha");

	private readonly int _BrightColor = Shader.PropertyToID("_BrightColor");

	private readonly int _DarkColor = Shader.PropertyToID("_DarkColor");

	private readonly int _EdgeColor = Shader.PropertyToID("_EdgeColor");

	private readonly int _SunRadius = Shader.PropertyToID("_SunRadius");

	private readonly int _SunColor_Bright = Shader.PropertyToID("_SunColor_Bright");

	private readonly int _SunColor_Dark = Shader.PropertyToID("_SunColor_Dark");

	private readonly int _SunColor_Edge = Shader.PropertyToID("_SunColor_Edge");

	private readonly int _FogIntensity = Shader.PropertyToID("_FogIntensity");

	private readonly int _AlphaMultiply = Shader.PropertyToID("_AlphaMultiply");

	private readonly int _LightColor = Shader.PropertyToID("_LightColor");

	private readonly int _ExtinctionColor = Shader.PropertyToID("_ExtinctionColor");

	private readonly int _TintColor = Shader.PropertyToID("_TintColor");

	private readonly int _G_LightTransmitParas = Shader.PropertyToID("_G_LightTransmitParas");

	private readonly int cloudLayer0_FogIntensity = Shader.PropertyToID("_Cloud0FogIntensity");

	private readonly int cloudLayer1_FogIntensity = Shader.PropertyToID("_Cloud1FogIntensity");

	private readonly int cloudLayer1_AlphaMultiply = Shader.PropertyToID("_Cloud1AlphaMultiply");

	private int cloudLayer0_AlphaMultiply { get; } = Shader.PropertyToID("_Cloud0AlphaMultiply");

	public override void Mul(float mul)
	{
		customLayerCloud?.Mul(mul);
		lightColor *= mul;
		extinctionColor *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		CloudOutput cloudOutput = output as CloudOutput;
		customLayerCloud.Mix(cloudOutput.customLayerCloud, weight);
		lightColor += cloudOutput.lightColor * weight;
		extinctionColor += cloudOutput.extinctionColor * weight;
	}

	public override void Update(GameObject obj, FunctionSetting setting, WeatherTimes time, bool isNull)
	{
		if (setting is CloudSetting cloudSetting && customLayerCloud != null)
		{
			if (cloudSetting.customLayerHub0 != null)
			{
				UpdateCustomCloud(cloudSetting.customLayerHub0, customLayerCloud, customLayerCloud.alpha_0, customLayerCloud.fogIntensity_0);
			}
			if (cloudSetting.customLayerHub1 != null)
			{
				UpdateCustomCloud(cloudSetting.customLayerHub1, customLayerCloud, customLayerCloud.alpha_1, customLayerCloud.fogIntensity_1);
			}
			if (cloudSetting.customLayerHub2 != null)
			{
				UpdateCustomCloud(cloudSetting.customLayerHub2, customLayerCloud, customLayerCloud.alpha_2, customLayerCloud.fogIntensity_2);
			}
			Material skybox = RenderSettings.skybox;
			if (!(skybox == null))
			{
				skybox.SetFloat(cloudLayer0_AlphaMultiply, customLayerCloud.alpha_0);
				skybox.SetFloat(cloudLayer0_FogIntensity, customLayerCloud.fogIntensity_0);
				skybox.SetFloat(cloudLayer1_AlphaMultiply, customLayerCloud.alpha_1);
				skybox.SetFloat(cloudLayer1_FogIntensity, customLayerCloud.fogIntensity_1);
				skybox.SetVector(_LightColor, customLayerCloud.lightColor);
				skybox.SetVector(_ExtinctionColor, customLayerCloud.extinctionColor);
				skybox.SetVector(_TintColor, customLayerCloud.tintColor);
				Shader.SetGlobalVector(_G_LightTransmitParas, new Vector4(customLayerCloud.lightTransmitRange, customLayerCloud.lightTransmitIntensity, 0f, 0f));
			}
		}
	}

	private void UpdateCloud(LayerCloudHub cloudHub, LayerCloud_Output output, float alpha, LayerCloud_Setting setting, float fog)
	{
		if (!cloudHub.isActiveAndEnabled || cloudHub.matInstance == null)
		{
			return;
		}
		Material matInstance = cloudHub.matInstance;
		matInstance.SetFloat(_Alpha, alpha);
		matInstance.SetColor(_BrightColor, output.bright.linear);
		matInstance.SetColor(_DarkColor, output.dark.linear);
		matInstance.SetColor(_EdgeColor, output.edge.linear);
		matInstance.SetFloat(_SunRadius, output.sunRadius);
		matInstance.SetColor(_SunColor_Bright, output.sunBright.linear);
		matInstance.SetColor(_SunColor_Dark, output.sunDark.linear);
		matInstance.SetColor(_SunColor_Edge, output.sunEdge.linear);
		matInstance.SetFloat(_FogIntensity, fog);
		matInstance.renderQueue = 2999;
		if (cloudHub.extras == null)
		{
			return;
		}
		if (propBlocks == null)
		{
			propBlocks = new MaterialPropertyBlock();
		}
		Renderer[] extras;
		if (setting.useColorLinear != setting.lastColorLinear)
		{
			propBlocks.Clear();
			extras = cloudHub.extras;
			foreach (Renderer renderer in extras)
			{
				if ((bool)renderer)
				{
					renderer.AZSetPropertyBlock("CloudOutput", null);
				}
			}
			setting.lastColorLinear = setting.useColorLinear;
		}
		if (setting.useColorLinear)
		{
			propBlocks.SetFloat(_Alpha, alpha);
			propBlocks.SetVector(_BrightColor, output.bright.linear);
			propBlocks.SetVector(_DarkColor, output.dark.linear);
			propBlocks.SetVector(_EdgeColor, output.edge.linear);
			propBlocks.SetFloat(_SunRadius, output.sunRadius);
			propBlocks.SetVector(_SunColor_Bright, output.sunBright.linear);
			propBlocks.SetVector(_SunColor_Dark, output.sunDark.linear);
			propBlocks.SetVector(_SunColor_Edge, output.sunEdge.linear);
			propBlocks.SetFloat(_FogIntensity, fog);
		}
		else
		{
			propBlocks.SetFloat(_Alpha, alpha);
			propBlocks.SetColor(_BrightColor, output.bright.linear);
			propBlocks.SetColor(_DarkColor, output.dark.linear);
			propBlocks.SetColor(_EdgeColor, output.edge.linear);
			propBlocks.SetFloat(_SunRadius, output.sunRadius);
			propBlocks.SetColor(_SunColor_Bright, output.sunBright.linear);
			propBlocks.SetColor(_SunColor_Dark, output.sunDark.linear);
			propBlocks.SetColor(_SunColor_Edge, output.sunEdge.linear);
			propBlocks.SetFloat(_FogIntensity, fog);
		}
		extras = cloudHub.extras;
		foreach (Renderer renderer2 in extras)
		{
			if (!(renderer2 == null) && renderer2.enabled && renderer2.gameObject.activeInHierarchy)
			{
				renderer2.AZSetPropertyBlock("CloudOutput", propBlocks);
			}
		}
	}

	private void UpdateCustomCloud(CustomLayerCloudHub cloudHub, CustomLayerCloud_Output output, float alpha, float fog)
	{
		if (cloudHub.renderers == null)
		{
			return;
		}
		Renderer[] renderers = cloudHub.renderers;
		foreach (Renderer renderer in renderers)
		{
			if (renderer != null && renderer.enabled && renderer.gameObject.activeInHierarchy)
			{
				if (propBlocks == null)
				{
					propBlocks = new MaterialPropertyBlock();
				}
				renderer.AZGetPropertyBlock("CloudOutput", propBlocks);
				propBlocks.SetFloat(_AlphaMultiply, alpha);
				propBlocks.SetFloat(_FogIntensity, fog);
				propBlocks.SetVector(_LightColor, output.lightColor);
				propBlocks.SetVector(_ExtinctionColor, output.extinctionColor);
				propBlocks.SetVector(_TintColor, output.tintColor);
				renderer.AZSetPropertyBlock("CloudOutput", propBlocks);
			}
		}
	}
}
