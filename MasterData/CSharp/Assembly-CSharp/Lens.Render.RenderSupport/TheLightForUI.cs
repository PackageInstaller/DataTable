using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Render.RenderSupport;

[ExecuteAlways]
public class TheLightForUI : MonoBehaviour
{
	public Light myLight;

	public Vector3 lightRot = new Vector3(35f, 0f, 0f);

	public Color lightCol = Color.white;

	private WeatherFog fog;

	private void OnEnable()
	{
		base.gameObject.name = "Light UI";
		if (myLight == null)
		{
			GameObject gameObject = new GameObject("light");
			gameObject.transform.parent = transform;
			gameObject.transform.localPosition = Vector3.zero;
			myLight = gameObject.AddComponent<Light>();
			myLight.type = LightType.Directional;
			myLight.shadows = LightShadows.Soft;
		}
		SetWeatherMainLightMode(v: true);
		fog = RealWeather.GetWeatherModuleByGroup<WeatherFog>(EWeatherGroup.Scene) as WeatherFog;
		if (fog != null)
		{
			fog.enabled = false;
		}
	}

	private void OnDisable()
	{
		SetWeatherMainLightMode(v: false);
		if (fog != null)
		{
			fog.enabled = true;
			fog = null;
		}
	}

	private void Update()
	{
		myLight.transform.rotation = Quaternion.Euler(lightRot);
		myLight.color = lightCol;
		if (fog == null)
		{
			fog = RealWeather.GetWeatherModuleByGroup<WeatherFog>(EWeatherGroup.Scene) as WeatherFog;
			if (fog != null)
			{
				fog.enabled = false;
			}
		}
	}

	private void SetWeatherMainLightMode(bool v)
	{
		WeatherSun2Moon weatherSun2Moon = RealWeather.GetWeatherModuleByGroup<WeatherSun2Moon>(EWeatherGroup.Scene) as WeatherSun2Moon;
		if (weatherSun2Moon != null)
		{
			weatherSun2Moon.m_setting.useTimelineMode = v;
		}
	}
}
