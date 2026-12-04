using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CSnap.Performance;

internal static class FeatureUtil
{
	internal static void SetMainLightShadowQuality(int value, UniversalRenderPipelineAsset pipeline)
	{
	}

	internal static void SetAdditionalLightRenderType(int value, UniversalRenderPipelineAsset pipeline)
	{
		if (value != 1)
		{
			_ = 2;
		}
	}

	internal static void SetAdditionalLightNum(int value, UniversalRenderPipelineAsset pipeline)
	{
		pipeline.maxAdditionalLightsCount = value;
	}

	internal static void SetAdditionalLightShadowQuality(int value, UniversalRenderPipelineAsset pipeline)
	{
	}

	internal static void SetSoftShadow(int value, UniversalRenderPipelineAsset pipeline)
	{
	}

	internal static void SetFPS(int value)
	{
		if (Application.targetFrameRate != value)
		{
			QualityUtils.Log($"SetFPS pipeline: {GraphicsSettings.currentRenderPipeline.name}, FPS: {value}");
			Application.targetFrameRate = value;
		}
	}

	internal static void SetShaderLOD(int nNewShaderLevel, UniversalRenderPipelineAsset pipeline)
	{
		if (nNewShaderLevel != Shader.globalMaximumLOD)
		{
			Shader.globalMaximumLOD = nNewShaderLevel;
			QualityUtils.Log($"QualityLevelSetting::ApplyShaderLevel shaderLevel: {nNewShaderLevel}");
		}
	}
}
