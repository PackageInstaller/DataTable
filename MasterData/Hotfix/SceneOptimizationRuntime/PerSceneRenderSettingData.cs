using System.Collections.Generic;
using BakeVFX;
using GrassToolRunTime;
using Koenigz.PerfectCulling;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal.Internal.CPURaster;

public class PerSceneRenderSettingData : MonoBehaviour
{
	[SerializeField]
	public bool fog;

	[SerializeField]
	public Material skybox;

	[SerializeField]
	public Light sun;

	[SerializeField]
	public float ambientIntensity;

	[SerializeField]
	public Color ambientLight;

	[SerializeField]
	public AmbientMode ambientMode;

	[SerializeField]
	public SphericalHarmonicsL2 ambientProbe;

	[SerializeField]
	public Texture customReflection;

	[SerializeField]
	public float flareStrength;

	[SerializeField]
	public Color fogColor;

	[SerializeField]
	public float fogDensity;

	[SerializeField]
	public FogMode fogMode;

	[SerializeField]
	public float haloStrength;

	[SerializeField]
	public int reflectionBounces;

	[SerializeField]
	public float reflectionIntensity;

	[SerializeField]
	public Color ambientEquatorColor;

	[SerializeField]
	public Color ambientGroundColor;

	[SerializeField]
	public Color ambientSkyColor;

	[SerializeField]
	public DefaultReflectionMode defaultReflectionMode;

	[SerializeField]
	public int defaultReflectionResolution;

	[SerializeField]
	public float flareFadeSpeed;

	[SerializeField]
	public float fogEndDistance;

	[SerializeField]
	public float fogStartDistance;

	[SerializeField]
	public Color subtractiveShadowColor;

	[SerializeField]
	public List<Texture2D> originalLightMap;

	[SerializeField]
	public List<Texture2D> originalShadowMask;

	[SerializeField]
	public List<Texture2D> originalDirectionMap;

	[SerializeField]
	public List<Texture2D> comPackLightMap;

	private void OnEnable()
	{
		if (!Application.isEditor || Application.isPlaying)
		{
			SetRenderData();
			SetComPackLightMap();
			Object.DontDestroyOnLoad(gameObject);
		}
		CheckDeviceCanRunAniso();
		EX_CPURasterizer.Link();
		GIT_InstanceManager.LinkGrassInstanceTool();
		PerfectCullingCamera.LinkOC();
		ReplaceByBakedVFX.LinkBakedVFX();
	}

	private void OnDisable()
	{
	}

	public void GetRenderData()
	{
		if (Application.isEditor)
		{
			fog = RenderSettings.fog;
			skybox = RenderSettings.skybox;
			sun = RenderSettings.sun;
			ambientIntensity = RenderSettings.ambientIntensity;
			ambientLight = RenderSettings.ambientLight;
			ambientMode = RenderSettings.ambientMode;
			ambientProbe = RenderSettings.ambientProbe;
			customReflection = RenderSettings.customReflectionTexture;
			flareStrength = RenderSettings.flareStrength;
			fogColor = RenderSettings.fogColor;
			fogDensity = RenderSettings.fogDensity;
			fogMode = RenderSettings.fogMode;
			haloStrength = RenderSettings.haloStrength;
			reflectionBounces = RenderSettings.reflectionBounces;
			reflectionIntensity = RenderSettings.reflectionIntensity;
			ambientEquatorColor = RenderSettings.ambientEquatorColor;
			ambientGroundColor = RenderSettings.ambientGroundColor;
			ambientSkyColor = RenderSettings.ambientSkyColor;
			defaultReflectionMode = RenderSettings.defaultReflectionMode;
			defaultReflectionResolution = RenderSettings.defaultReflectionResolution;
			flareFadeSpeed = RenderSettings.flareFadeSpeed;
			fogEndDistance = RenderSettings.fogEndDistance;
			fogStartDistance = RenderSettings.fogStartDistance;
			subtractiveShadowColor = RenderSettings.subtractiveShadowColor;
		}
	}

	public void SetRenderData()
	{
		RenderSettings.fog = fog;
		RenderSettings.skybox = skybox;
		RenderSettings.sun = sun;
		RenderSettings.ambientIntensity = ambientIntensity;
		RenderSettings.ambientLight = ambientLight;
		RenderSettings.ambientMode = ambientMode;
		RenderSettings.ambientProbe = ambientProbe;
		RenderSettings.customReflectionTexture = customReflection;
		RenderSettings.flareStrength = flareStrength;
		RenderSettings.fogColor = fogColor;
		RenderSettings.fogDensity = fogDensity;
		RenderSettings.fogMode = fogMode;
		RenderSettings.haloStrength = haloStrength;
		RenderSettings.reflectionBounces = reflectionBounces;
		RenderSettings.reflectionIntensity = reflectionIntensity;
		RenderSettings.ambientEquatorColor = ambientEquatorColor;
		RenderSettings.ambientGroundColor = ambientGroundColor;
		RenderSettings.ambientSkyColor = ambientSkyColor;
		RenderSettings.defaultReflectionMode = defaultReflectionMode;
		RenderSettings.defaultReflectionResolution = defaultReflectionResolution;
		RenderSettings.flareFadeSpeed = flareFadeSpeed;
		RenderSettings.fogEndDistance = fogEndDistance;
		RenderSettings.fogStartDistance = fogStartDistance;
		RenderSettings.subtractiveShadowColor = subtractiveShadowColor;
	}

	public void GetLightMap()
	{
		if (originalLightMap == null)
		{
			originalLightMap = new List<Texture2D>();
		}
		if (originalShadowMask == null)
		{
			originalShadowMask = new List<Texture2D>();
		}
		if (originalDirectionMap == null)
		{
			originalDirectionMap = new List<Texture2D>();
		}
		LightmapData[] lightmaps = LightmapSettings.lightmaps;
		foreach (LightmapData lightmapData in lightmaps)
		{
			originalLightMap.Add(lightmapData.lightmapColor);
			originalShadowMask.Add(lightmapData.shadowMask);
			originalDirectionMap.Add(lightmapData.lightmapDir);
		}
	}

	public void SetComPackLightMap()
	{
		Shader.EnableKeyword("_USE_COMPACKED_LIGHTMAP");
		_ = LightmapSettings.lightmaps;
		if (comPackLightMap.Count != 0)
		{
			LightmapData[] array = new LightmapData[comPackLightMap.Count];
			for (int i = 0; i < comPackLightMap.Count; i++)
			{
				array[i] = new LightmapData();
				array[i].lightmapColor = comPackLightMap.get_Item(i);
			}
			LightmapSettings.lightmaps = array;
			Debug.Log("Lightmap texture replaced successfully.");
		}
	}

	public void RevertLightMap()
	{
		DisableComPackLightMapKeyWord();
		if (originalLightMap.Count <= 0 || LightmapSettings.lightmaps.Length == 0)
		{
			return;
		}
		LightmapData[] array = new LightmapData[comPackLightMap.Count];
		for (int i = 0; i < comPackLightMap.Count; i++)
		{
			array[i] = new LightmapData();
			if (null != originalLightMap.get_Item(i))
			{
				array[i].lightmapColor = originalLightMap.get_Item(i);
			}
			if (null != originalShadowMask.get_Item(i))
			{
				array[i].shadowMask = originalShadowMask.get_Item(i);
			}
			if (null != originalDirectionMap.get_Item(i))
			{
				array[i].lightmapDir = originalDirectionMap.get_Item(i);
			}
		}
		LightmapSettings.lightmaps = array;
	}

	public void CheckDeviceCanRunAniso()
	{
		if (SystemInfo.supportsAnisotropicFilter)
		{
			Shader.EnableKeyword("_USE_ANISO_FILTER_SAMPLE");
		}
		else
		{
			Shader.DisableKeyword("_USE_ANISO_FILTER_SAMPLE");
		}
	}

	public static void DisableComPackLightMapKeyWord()
	{
		Shader.DisableKeyword("_USE_COMPACKED_LIGHTMAP");
	}
}
