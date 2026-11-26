using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Utility;

[ExecuteInEditMode]
public class LightingSettingUtility : MonoBehaviour
{
	[HideInInspector]
	[SerializeField]
	private Material skybox;

	[HideInInspector]
	[SerializeField]
	private Light sun;

	[HideInInspector]
	[SerializeField]
	private Color subtractiveShadowColor;

	[HideInInspector]
	[SerializeField]
	private Color ambientLight;

	[HideInInspector]
	[SerializeField]
	private Color ambientSkyColor;

	[HideInInspector]
	[SerializeField]
	private Color ambientEquatorColor;

	[HideInInspector]
	[SerializeField]
	private Color ambientGroundColor;

	[HideInInspector]
	[SerializeField]
	private AmbientMode ambientMode;

	[HideInInspector]
	[SerializeField]
	private float ambientIntensity;

	[HideInInspector]
	[SerializeField]
	private bool fog;

	[HideInInspector]
	[SerializeField]
	private Color fogColor;

	[HideInInspector]
	[SerializeField]
	private FogMode fogMode;

	[HideInInspector]
	[SerializeField]
	private float fogStartDistance;

	[HideInInspector]
	[SerializeField]
	private float fogEndDistance;

	[HideInInspector]
	[SerializeField]
	private float fogDensity;

	[HideInInspector]
	[SerializeField]
	private float haloStrength;

	[HideInInspector]
	[SerializeField]
	private float flareFadeSpeed;

	[HideInInspector]
	[SerializeField]
	private float flareStrength;

	private static readonly int _G_MainLightColor = Shader.PropertyToID("_G_MainLightColor");

	private static readonly int _G_MainLightPos = Shader.PropertyToID("_G_MainLightPos");

	private void OnEnable()
	{
		if (Application.isPlaying)
		{
			RenderSettings.skybox = skybox;
			RenderSettings.sun = sun;
			RenderSettings.subtractiveShadowColor = subtractiveShadowColor;
			RenderSettings.ambientMode = ambientMode;
			RenderSettings.ambientLight = ambientLight;
			RenderSettings.ambientSkyColor = ambientSkyColor;
			RenderSettings.ambientEquatorColor = ambientEquatorColor;
			RenderSettings.ambientGroundColor = ambientGroundColor;
			RenderSettings.ambientIntensity = ambientIntensity;
			RenderSettings.fog = fog;
			RenderSettings.fogColor = fogColor;
			RenderSettings.fogMode = fogMode;
			RenderSettings.fogStartDistance = fogStartDistance;
			RenderSettings.fogEndDistance = fogEndDistance;
			RenderSettings.fogDensity = fogDensity;
			RenderSettings.haloStrength = haloStrength;
			RenderSettings.flareStrength = flareStrength;
			RenderSettings.flareFadeSpeed = flareFadeSpeed;
			if (sun != null)
			{
				Shader.SetGlobalColor(_G_MainLightColor, sun.color.linear * sun.intensity);
				Shader.SetGlobalVector(_G_MainLightPos, sun.transform.forward);
			}
		}
	}

	private void Update()
	{
		if (!Application.isPlaying)
		{
			skybox = RenderSettings.skybox;
			sun = RenderSettings.sun;
			subtractiveShadowColor = RenderSettings.subtractiveShadowColor;
			ambientMode = RenderSettings.ambientMode;
			ambientLight = RenderSettings.ambientLight;
			ambientSkyColor = RenderSettings.ambientSkyColor;
			ambientEquatorColor = RenderSettings.ambientEquatorColor;
			ambientGroundColor = RenderSettings.ambientGroundColor;
			ambientIntensity = RenderSettings.ambientIntensity;
			fog = RenderSettings.fog;
			fogColor = RenderSettings.fogColor;
			fogMode = RenderSettings.fogMode;
			fogStartDistance = RenderSettings.fogStartDistance;
			fogEndDistance = RenderSettings.fogEndDistance;
			fogDensity = RenderSettings.fogDensity;
			haloStrength = RenderSettings.haloStrength;
			flareFadeSpeed = RenderSettings.flareFadeSpeed;
			flareStrength = RenderSettings.flareStrength;
		}
	}

	private void OnDisable()
	{
	}
}
