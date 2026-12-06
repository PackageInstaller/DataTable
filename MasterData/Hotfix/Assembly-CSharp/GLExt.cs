using System.Reflection;
using Framework.Helper;
using GameLogic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class GLExt
{
	public static ScriptableRendererData GetScriptableRendererData(this Camera camera)
	{
		int num = 0;
		if (camera != null)
		{
			UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
			num = (int)universalAdditionalCameraData.GetType().GetField("m_RendererIndex", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(universalAdditionalCameraData);
		}
		UniversalRenderPipelineAsset universalRenderPipelineAsset = (UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset;
		if (num == -1)
		{
			num = (int)universalRenderPipelineAsset.GetType().GetField("m_DefaultRendererIndex", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(universalRenderPipelineAsset);
		}
		ScriptableRendererData[] array = (ScriptableRendererData[])universalRenderPipelineAsset.GetType().GetField("m_RendererDataList", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(universalRenderPipelineAsset);
		if (array == null)
		{
			return null;
		}
		return array[num];
	}

	public static void SetRenderFeatureActive(this Camera camera, string name, bool active)
	{
		if (name.IsNullOrEmpty())
		{
			return;
		}
		foreach (ScriptableRendererFeature rendererFeature in camera.GetScriptableRendererData().rendererFeatures)
		{
			if (rendererFeature != null && rendererFeature.name == name)
			{
				rendererFeature.SetActive(active);
			}
		}
	}

	public static ScriptableRendererFeature GetScriptableRendererFeature(this Camera camera, string name)
	{
		foreach (ScriptableRendererFeature rendererFeature in camera.GetScriptableRendererData().rendererFeatures)
		{
			if (rendererFeature.name == name)
			{
				return rendererFeature;
			}
		}
		return null;
	}

	public static void AddRenderingLayerMask(this Renderer renderer, uint mask)
	{
		renderer.renderingLayerMask |= mask;
	}

	public static void AddRenderingLayerMask(this Renderer renderer, RenderingLayerMask mask)
	{
		renderer.AddRenderingLayerMask((uint)mask);
	}

	public static void RemoveRenderingLayerMask(this Renderer renderer, uint mask)
	{
		renderer.renderingLayerMask &= ~mask;
	}

	public static void RemoveRenderingLayerMask(this Renderer renderer, RenderingLayerMask mask)
	{
		renderer.RemoveRenderingLayerMask((uint)mask);
	}

	public static bool IsRenderingLayerMaskValid(this Renderer renderer, uint mask)
	{
		return (renderer.renderingLayerMask & mask) == mask;
	}

	public static bool IsRenderingLayerMaskValid(this Renderer renderer, RenderingLayerMask mask)
	{
		return renderer.IsRenderingLayerMaskValid((uint)mask);
	}

	public static Color Gamma(this Color col)
	{
		return new Color(Mathf.LinearToGammaSpace(col.r), Mathf.LinearToGammaSpace(col.g), Mathf.LinearToGammaSpace(col.b), Mathf.LinearToGammaSpace(col.a));
	}

	public static Color Linear(this Color col)
	{
		return new Color(Mathf.GammaToLinearSpace(col.r), Mathf.GammaToLinearSpace(col.g), Mathf.GammaToLinearSpace(col.b), Mathf.GammaToLinearSpace(col.a));
	}

	public static CommonModel GetModel(this ModelMgr mgr, string basePath, ModelType modelType, bool playStage, string stageAction = null)
	{
		return mgr.GetModel(basePath, (int)modelType, playStage, stageAction);
	}

	public static void SetModelImageConvert2SRGB(this ModelImageMgr mgr, bool active)
	{
		mgr.modelCamera.SetRenderFeatureActive("PPAfterRenderingTransparentsSRGB", active);
	}
}
