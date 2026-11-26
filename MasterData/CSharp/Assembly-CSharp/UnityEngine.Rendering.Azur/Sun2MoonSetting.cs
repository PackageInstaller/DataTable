using System;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class Sun2MoonSetting : FunctionSetting
{
	[NonSerialized]
	public bool useTimelineMode;

	[Tooltip("限制最小光照和阴影强度, 防止光照和阴影强度为0时效果消失")]
	public bool useMinimumLightShadowIntensity = true;

	[SerializeField]
	public LightShadows shadow;

	public Light sun;

	public Light moon;

	public Light light;

	public float lightIntensity;

	public float shadowIntensity;

	public float dirLerp;

	[Header("Indie LightDir")]
	public bool useIndieLight;

	public Vector3 indieLightRotation = new Vector3(0f, 0f, 0f);

	private readonly int _G_SunDir = Shader.PropertyToID("_G_SunDir");

	private readonly int _G_SunDir2 = Shader.PropertyToID("_G_SunDir2");

	private readonly int _G_MoonDir = Shader.PropertyToID("_G_MoonDir");

	public override void Update(GameObject controller, WeatherTimes weatherTimes)
	{
		if ((object)light == null)
		{
			Transform transform = ((controller.transform.childCount > 0) ? controller.transform.GetChild(0) : null);
			if ((object)transform == null)
			{
				GameObject gameObject = new GameObject("Sun2Moon");
				gameObject.transform.SetParent(controller.transform);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				gameObject.transform.localScale = Vector3.one;
				light = gameObject.AddComponent<Light>();
			}
			else if (!transform.TryGetComponent<Light>(out light))
			{
				light = transform.gameObject.AddComponent<Light>();
			}
			light.type = LightType.Directional;
		}
		if ((object)sun == null)
		{
			Transform parent = controller.transform.parent;
			if ((object)parent != null)
			{
				parent = parent.Find("Sun");
				parent = parent.Find("Sun");
				sun = parent.GetComponent<Light>();
			}
		}
		if ((object)moon == null)
		{
			Transform parent2 = controller.transform.parent;
			if ((object)parent2 != null)
			{
				parent2 = parent2.Find("Moon");
				parent2 = parent2.Find("Moon");
				moon = parent2.GetComponent<Light>();
			}
		}
	}

	public void ApplyOutput(WeatherTimes weatherTimes)
	{
		if (useIndieLight)
		{
			light.transform.rotation = Quaternion.Euler(indieLightRotation);
		}
		else if ((object)sun != null && (object)moon != null)
		{
			Quaternion rotation = sun.transform.rotation;
			Quaternion rotation2 = Quaternion.Slerp(moon.transform.rotation, rotation, dirLerp);
			light.transform.rotation = rotation2;
			indieLightRotation = rotation2.eulerAngles;
		}
		if (useMinimumLightShadowIntensity)
		{
			light.intensity = math.max(lightIntensity, 0.001f);
			light.shadowStrength = math.max(shadowIntensity, 0.001f);
		}
		else
		{
			light.intensity = lightIntensity;
			light.shadowStrength = shadowIntensity;
		}
		if (weatherTimes.isSun2Moon && !useTimelineMode)
		{
			light.enabled = true;
			light.shadows = shadow;
			RenderSettings.sun = light;
			Vector4 vector = -Shader.GetGlobalVector(_G_SunDir);
			Vector3 vector2 = Vector3.Slerp(-Shader.GetGlobalVector(_G_MoonDir), vector, dirLerp);
			Shader.SetGlobalVector(_G_SunDir2, -vector2);
			UniversalRenderPipeline.Tod = dirLerp > 0.5f;
		}
		else
		{
			light.shadows = LightShadows.None;
			light.enabled = false;
		}
		weatherTimes.SetTimelineMode(useTimelineMode);
	}
}
