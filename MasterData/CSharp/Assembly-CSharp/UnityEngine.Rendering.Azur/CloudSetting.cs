using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class CloudSetting : FunctionSetting
{
	private static readonly int RotateSpeed = Shader.PropertyToID("_RotateSpeed");

	private static readonly int NoiseSpeed = Shader.PropertyToID("_NoiseSpeed");

	private static readonly int SunCover = Shader.PropertyToID("_SunCover");

	public const int LayerCloudRenderQueue = 2999;

	public bool separateSunCover;

	public bool customLayerUseFog = true;

	[Header("Custom Layer Cloud")]
	public CustomLayerCloud_Setting customLayer_0 = new CustomLayerCloud_Setting();

	public CustomLayerCloud_Setting customLayer_1 = new CustomLayerCloud_Setting();

	public CustomLayerCloud_Setting customLayer_2 = new CustomLayerCloud_Setting();

	public CustomLayerCloudHub customLayerHub0;

	public CustomLayerCloudHub customLayerHub1;

	public CustomLayerCloudHub customLayerHub2;

	public override void Update(GameObject obj, WeatherTimes weatherTimes)
	{
		if (customLayer_0.active)
		{
			UpdateCustomLayerCloudMaterial(customLayer_0, customLayerHub0);
		}
		if (customLayer_1.active)
		{
			UpdateCustomLayerCloudMaterial(customLayer_1, customLayerHub1);
		}
		if (customLayer_2.active)
		{
			UpdateCustomLayerCloudMaterial(customLayer_2, customLayerHub2);
		}
	}

	public void UpdateCustomLayerCloudMaterial(CustomLayerCloud_Setting setting, CustomLayerCloudHub hub)
	{
		hub.layerRoot.Rotate(0f, TimeDefine.DeltaTime * setting.rotateSpeed * 0.1f, 0f);
		for (int i = 0; i < hub.renderers.Length; i++)
		{
			Renderer renderer = hub.renderers[i];
			if (!renderer.enabled || !renderer.gameObject.activeInHierarchy)
			{
				continue;
			}
			Material material = hub.GetMaterial(i);
			if (!(material == null))
			{
				if (customLayerUseFog)
				{
					material.EnableKeyword("_FOG_ON");
				}
				else
				{
					material.DisableKeyword("_FOG_ON");
				}
				material.SetInt(SunCover, separateSunCover ? 1 : 0);
				material.renderQueue = 2999;
			}
		}
	}
}
