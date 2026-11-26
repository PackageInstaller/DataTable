using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering.Azur;

namespace Render.RenderSupport.MiniMapBaker;

public class MiniMapBakerCamera : MonoBehaviour
{
	private struct BakeRendererOverrides
	{
		public bool clusterEnabled;

		public int maxLightsCount;

		public bool enableCookies;

		public bool enableDynamicCookieLight;

		public bool pointLightEnabled;

		public bool spotLightEnabled;

		public bool mainLightShadowsOn;

		public bool shadowResolveEnabled;

		public bool softShadowsEnabled;

		public AzurRendererData currentRendererData;

		public float renderScale;

		public bool terrainTintEnabled;

		public Texture terrainTintMapArray;

		public Vector4 terrainTintMapGridParams;

		public Vector4 terrainTintMapGridSize;

		public float farClipPlane;

		public float lodBias;

		public bool cloudShadowEnabled;

		public WeatherCloudShadow cloudShadow;

		public WeatherExponentialHeightFog heightFog;

		public bool heightFogEnabled;

		public static BakeRendererOverrides Save(AzurRendererData data, Camera camera)
		{
			BakeRendererOverrides result = new BakeRendererOverrides
			{
				clusterEnabled = data.MultiLightSettings.clusterEnabled,
				maxLightsCount = data.MultiLightSettings.maxLightsCount,
				enableCookies = data.MultiLightSettings.enableCookies,
				enableDynamicCookieLight = data.punctualLightSettings.enableDynamicCookieLight,
				pointLightEnabled = data.punctualLightSettings.pointLightEnabled,
				spotLightEnabled = data.punctualLightSettings.spotLightEnabled,
				mainLightShadowsOn = data.shadowCasterSettings.mainLightShadowsOn,
				shadowResolveEnabled = data.mainLightShadowResolveSettings.enabled,
				softShadowsEnabled = data.mainLightShadowResolveSettings.enableSoftShadows,
				currentRendererData = AzurPipelineQualityIDs.CurrentRendererData,
				renderScale = UniversalRenderPipeline.renderScale,
				terrainTintEnabled = Shader.IsKeywordEnabled("_TERRAIN_TINT"),
				terrainTintMapArray = Shader.GetGlobalTexture(TintMapArrayId),
				terrainTintMapGridParams = Shader.GetGlobalVector(TintMapGridParamsId),
				terrainTintMapGridSize = Shader.GetGlobalVector(TintMapGridSizeId),
				farClipPlane = camera.farClipPlane,
				lodBias = QualitySettings.lodBias
			};
			RealWeatherController.TryGetModuleByType<WeatherCloudShadow>(out result.cloudShadow);
			RealWeatherController.TryGetModuleByType<WeatherExponentialHeightFog>(out result.heightFog);
			result.cloudShadowEnabled = result.cloudShadow != null && result.cloudShadow.m_setting.isEnable;
			result.heightFogEnabled = result.heightFog != null && result.heightFog.m_setting.useExponentialHeightFog;
			return result;
		}

		public void ApplyForBake(AzurRendererData data, AovOutputSettings aovSettings, Camera camera)
		{
			data.MultiLightSettings.clusterEnabled = false;
			data.MultiLightSettings.enableCookies = false;
			data.punctualLightSettings.enableDynamicCookieLight = false;
			if (data.MultiLightSettings.maxLightsCount <= 0)
			{
				data.MultiLightSettings.maxLightsCount = 1;
			}
			data.punctualLightSettings.pointLightEnabled = false;
			data.punctualLightSettings.spotLightEnabled = false;
			data.shadowCasterSettings.mainLightShadowsOn = aovSettings.shadowOn;
			data.mainLightShadowResolveSettings.enabled = aovSettings.shadowOn;
			data.mainLightShadowResolveSettings.enableSoftShadows = aovSettings.softShadowOn;
			camera.farClipPlane = Mathf.Max(camera.farClipPlane, 10000f);
			QualitySettings.lodBias = Mathf.Max(QualitySettings.lodBias, 10000f);
			Shader.DisableKeyword("_ENABLE_CLOUD_SHADOW");
			if (cloudShadow != null)
			{
				cloudShadow.m_setting.isEnable = false;
			}
			if (heightFog != null)
			{
				heightFog.m_setting.useExponentialHeightFog = false;
				heightFog.UpdateVolume();
			}
		}

		public void ApplyTerrainTint()
		{
			if (terrainTintEnabled)
			{
				Shader.EnableKeyword("_TERRAIN_TINT");
			}
			else
			{
				Shader.DisableKeyword("_TERRAIN_TINT");
			}
			Shader.SetGlobalTexture(TintMapArrayId, terrainTintMapArray);
			Shader.SetGlobalVector(TintMapGridParamsId, terrainTintMapGridParams);
			Shader.SetGlobalVector(TintMapGridSizeId, terrainTintMapGridSize);
		}

		public void Restore(AzurRendererData data, Camera camera)
		{
			data.MultiLightSettings.clusterEnabled = clusterEnabled;
			data.MultiLightSettings.maxLightsCount = maxLightsCount;
			data.MultiLightSettings.enableCookies = enableCookies;
			data.punctualLightSettings.enableDynamicCookieLight = enableDynamicCookieLight;
			data.punctualLightSettings.pointLightEnabled = pointLightEnabled;
			data.punctualLightSettings.spotLightEnabled = spotLightEnabled;
			data.shadowCasterSettings.mainLightShadowsOn = mainLightShadowsOn;
			data.mainLightShadowResolveSettings.enabled = shadowResolveEnabled;
			data.mainLightShadowResolveSettings.enableSoftShadows = softShadowsEnabled;
			camera.farClipPlane = farClipPlane;
			QualitySettings.lodBias = lodBias;
			if (cloudShadow != null)
			{
				cloudShadow.m_setting.isEnable = cloudShadowEnabled;
			}
			if (heightFog != null)
			{
				heightFog.m_setting.useExponentialHeightFog = heightFogEnabled;
				heightFog.UpdateVolume();
			}
			if (cloudShadowEnabled)
			{
				Shader.EnableKeyword("_ENABLE_CLOUD_SHADOW");
			}
			else
			{
				Shader.DisableKeyword("_ENABLE_CLOUD_SHADOW");
			}
			UniversalRenderPipeline.renderScale = renderScale;
			if (currentRendererData != null && currentRendererData != data)
			{
				AzurPipelineQualityIDs.InitQualityData(currentRendererData);
			}
			ApplyTerrainTint();
		}
	}

	public Camera bakeCam;

	public AzurRendererData rendererData;

	public AovOutputSettings aovOutputSettings = new AovOutputSettings();

	public int pixelWidth = 1024;

	public int pixelHeight = 1024;

	private const string TerrainTintKeyword = "_TERRAIN_TINT";

	private const string CloudShadowKeyword = "_ENABLE_CLOUD_SHADOW";

	private const float MinBakeFarClipPlane = 10000f;

	private const float MinBakeLodBias = 10000f;

	private static readonly int TintMapArrayId = Shader.PropertyToID("_TintMapArray");

	private static readonly int TintMapGridParamsId = Shader.PropertyToID("_TintMapGridParams");

	private static readonly int TintMapGridSizeId = Shader.PropertyToID("_TintMapGridSize");

	private float[][] contourWidth = new float[2][]
	{
		new float[2] { 5f, 2f },
		new float[2] { 0.5f, 0.5f }
	};

	public void Capture(Dictionary<AovOutputType, RenderTexture> aovDestinations)
	{
		if (!bakeCam)
		{
			bakeCam = GetComponent<Camera>();
		}
		if (!bakeCam || aovDestinations == null)
		{
			return;
		}
		if (rendererData == null)
		{
			Debug.LogError("RendererData is null");
			return;
		}
		BakeRendererOverrides bakeRendererOverrides = BakeRendererOverrides.Save(rendererData, bakeCam);
		bakeRendererOverrides.ApplyForBake(rendererData, aovOutputSettings, bakeCam);
		AovFeature aovFeature = null;
		foreach (ScriptableRendererFeature rendererFeature in rendererData.rendererFeatures)
		{
			if (rendererFeature is AovFeature aovFeature2)
			{
				aovFeature = aovFeature2;
				aovFeature.Setup(aovOutputSettings, aovDestinations);
				aovFeature.SetActive(active: true);
				break;
			}
		}
		if (!aovFeature)
		{
			aovFeature = ScriptableObject.CreateInstance<AovFeature>();
			aovFeature.Setup(aovOutputSettings, aovDestinations);
			aovFeature.Create();
			rendererData.rendererFeatures.Add(aovFeature);
		}
		try
		{
			AzurPipelineQualityIDs.InitQualityData(rendererData);
			bakeRendererOverrides.ApplyForBake(rendererData, aovOutputSettings, bakeCam);
			rendererData.azurGtaoSettings.Agent.ChangeQuality(aovOutputSettings.aoOn ? EAzurQuality.High : EAzurQuality.Disabled);
			rendererData.azurTaaSettings.usePC_TAA = false;
			UniversalRenderPipeline.renderScale = 1f;
			bakeCam.GetComponent<UniversalAdditionalCameraData>().SetCustomRendererData(rendererData);
			bakeRendererOverrides.ApplyTerrainTint();
			int width = pixelWidth;
			int height = pixelHeight;
			if (aovDestinations.TryGetValue(AovOutputType.Final, out var value))
			{
				width = value.width;
				height = value.height;
			}
			RenderTexture temporary = RenderTexture.GetTemporary(width, height, 32, GraphicsFormat.R32G32B32A32_SFloat);
			bakeCam.targetTexture = temporary;
			bakeCam.Render();
			bakeCam.targetTexture = null;
			RenderTexture.ReleaseTemporary(temporary);
		}
		finally
		{
			bakeRendererOverrides.Restore(rendererData, bakeCam);
		}
	}

	public void SetContoursParams(float contoursSpacing, int widthIdx)
	{
		ContoursFeature contoursFeature = null;
		foreach (ScriptableRendererFeature rendererFeature in rendererData.rendererFeatures)
		{
			if (rendererFeature is ContoursFeature contoursFeature2)
			{
				contoursFeature = contoursFeature2;
				contoursFeature.spacing = contoursSpacing;
				contoursFeature.threshold = contourWidth[widthIdx][0];
				contoursFeature.width = contourWidth[widthIdx][1];
				contoursFeature.SetActive(active: true);
				break;
			}
		}
		if (!contoursFeature)
		{
			contoursFeature = ScriptableObject.CreateInstance<ContoursFeature>();
			contoursFeature.spacing = contoursSpacing;
			contoursFeature.threshold = contourWidth[widthIdx][0];
			contoursFeature.width = contourWidth[widthIdx][1];
			contoursFeature.Create();
			rendererData.rendererFeatures.Add(contoursFeature);
		}
	}
}
