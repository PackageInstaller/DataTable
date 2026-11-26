using Lens.Framework.Core;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

public class MotionBlurManager : Singleton<MotionBlurManager>
{
	private bool m_IsSetuped;

	private MotionBlurRenderFeature m_Feature;

	private ScriptableRenderer m_Renderer;

	private ScriptableRenderer Renderer
	{
		get
		{
			if (m_Renderer == null && UniversalRenderPipeline.asset != null)
			{
				m_Renderer = UniversalRenderPipeline.asset.scriptableRenderer;
			}
			return m_Renderer;
		}
	}

	public override void Dispose()
	{
		RemoveFeature();
		base.Dispose();
	}

	public static void AddFeature(MotionBlurRenderFeature feature)
	{
		if (Singleton<MotionBlurManager>.p_instance == null || Singleton<MotionBlurManager>.p_instance.m_Feature == feature)
		{
			return;
		}
		ScriptableRenderer renderer = Singleton<MotionBlurManager>.p_instance.Renderer;
		if (renderer != null)
		{
			RemoveFeature();
			if (feature != null)
			{
				renderer.AddFeature(feature);
				Singleton<MotionBlurManager>.p_instance.m_Feature = feature;
			}
		}
	}

	public static void RemoveFeature()
	{
		if (Singleton<MotionBlurManager>.p_instance != null && !(Singleton<MotionBlurManager>.p_instance.m_Feature == null))
		{
			ScriptableRenderer renderer = Singleton<MotionBlurManager>.p_instance.Renderer;
			if (renderer != null)
			{
				renderer.RemoveFeature(Singleton<MotionBlurManager>.p_instance.m_Feature);
				Singleton<MotionBlurManager>.p_instance.m_Feature = null;
			}
		}
	}

	public static void SetProps(MotionBlurParamsV3 props)
	{
		if (Singleton<MotionBlurManager>.p_instance != null && !(Singleton<MotionBlurManager>.p_instance.m_Feature == null))
		{
			Singleton<MotionBlurManager>.p_instance.m_Feature.SetProps(props);
		}
	}

	public static void SetLayerMask(LayerMask layerMask)
	{
		if (Singleton<MotionBlurManager>.p_instance != null && !(Singleton<MotionBlurManager>.p_instance.m_Feature == null))
		{
			Singleton<MotionBlurManager>.p_instance.m_Feature.LayerMask = layerMask;
		}
	}
}
