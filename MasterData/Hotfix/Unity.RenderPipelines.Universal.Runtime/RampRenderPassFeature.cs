using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class RampRenderPassFeature : ScriptableRendererFeature
{
	private class CustomRenderPass : ScriptableRenderPass
	{
		public bool mainLightAdjustment = true;

		public bool disableStylization;

		public Texture2D diffuseRampMap;

		public Texture2D specularRampMap;

		public Texture2D fresnelRampMap;

		public Texture2D skinRampMap;

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get();
			commandBuffer.SetGlobalTexture(_DiffRampMapID, diffuseRampMap);
			commandBuffer.SetGlobalTexture(_SpecRampMapID, specularRampMap);
			commandBuffer.SetGlobalTexture(_FresRampMapID, fresnelRampMap);
			commandBuffer.SetGlobalTexture(_SkinRampMapID, skinRampMap);
			if (mainLightAdjustment && !disableStylization)
			{
				Shader.EnableKeyword(_MAINLIGHT_COSINE_WEIGHT);
			}
			else
			{
				Shader.DisableKeyword(_MAINLIGHT_COSINE_WEIGHT);
			}
			if (disableStylization)
			{
				Shader.DisableKeyword(_RAMPMAP_GLOBAL);
			}
			else
			{
				Shader.EnableKeyword(_RAMPMAP_GLOBAL);
			}
			context.ExecuteCommandBuffer(commandBuffer);
		}
	}

	private const int k_RAMP_WIDTH = 256;

	private static readonly int _DiffRampMapID = Shader.PropertyToID("_DiffRampMap");

	private static readonly int _SpecRampMapID = Shader.PropertyToID("_SpecRampMap");

	private static readonly int _FresRampMapID = Shader.PropertyToID("_FresRampMap");

	private static readonly int _SkinRampMapID = Shader.PropertyToID("_SkinRampMap");

	private static readonly string _RAMPMAP_GLOBAL = "_RAMPMAP_GLOBAL";

	private static readonly string _MAINLIGHT_COSINE_WEIGHT = "_MAINLIGHT_COSINE_WEIGHT";

	public Gradient diffuseRamp = new Gradient
	{
		colorKeys = new GradientColorKey[5]
		{
			new GradientColorKey(new Color(0f, 0f, 0f, 1f), 0f),
			new GradientColorKey(new Color(0.1325607f, 0.1827038f, 0.2389254f, 1f), 0.1353018f),
			new GradientColorKey(new Color(0.130162f, 0.185853f, 45f / 106f, 1f), 0.2264744f),
			new GradientColorKey(new Color(0.6895499f, 0.6999187f, 0.7471686f, 1f), 0.3382315f),
			new GradientColorKey(new Color(1f, 1f, 1f, 1f), 1f)
		}
	};

	public Gradient skinRamp = new Gradient
	{
		colorKeys = new GradientColorKey[5]
		{
			new GradientColorKey(new Color(0.227f, 0.1329899f, 0.1284041f, 1f), 0f),
			new GradientColorKey(new Color(0.255f, 0.1493939f, 0.1442424f, 1f), 0.09706264f),
			new GradientColorKey(new Color(0.482f, 0.1612591f, 0.143636f, 1f), 0.1676509f),
			new GradientColorKey(new Color(0.5450981f, 0.4613433f, 0.4251765f, 1f), 0.2794079f),
			new GradientColorKey(new Color(1f, 1f, 1f, 1f), 1f)
		}
	};

	public Gradient specularRamp = new Gradient
	{
		colorKeys = new GradientColorKey[4]
		{
			new GradientColorKey(new Color(0f, 0f, 0f, 1f), 0.1558862f),
			new GradientColorKey(new Color(0.723f, 0.2816883f, 0f, 1f), 0.4470588f),
			new GradientColorKey(new Color(0.78f, 0.552266f, 0.06084f, 1f), 0.6235294f),
			new GradientColorKey(new Color(1f, 1f, 1f, 1f), 1f)
		}
	};

	public Gradient fresnelRamp = new Gradient
	{
		colorKeys = new GradientColorKey[4]
		{
			new GradientColorKey(new Color(0f, 0f, 0f, 1f), 0.3941253f),
			new GradientColorKey(new Color(0.1294118f, 0.3627368f, 0.4235294f, 1f), 0.4617685f),
			new GradientColorKey(new Color(0.688f, 0.9631401f, 1f, 1f), 0.5499962f),
			new GradientColorKey(new Color(1f, 1f, 1f, 1f), 1f)
		}
	};

	private Texture2D m_DiffuseRampMap;

	private Texture2D m_SpecularRampMap;

	private Texture2D m_FresnelRampMap;

	private Texture2D m_SkinRampMap;

	private CustomRenderPass m_ScriptablePass;

	public bool mainLightAdjustment;

	public bool disableStylization;

	public override void Create()
	{
		m_ScriptablePass = new CustomRenderPass();
		m_ScriptablePass.renderPassEvent = (RenderPassEvent)299;
		Object.DestroyImmediate(m_DiffuseRampMap);
		Object.DestroyImmediate(m_SpecularRampMap);
		Object.DestroyImmediate(m_FresnelRampMap);
		Object.DestroyImmediate(m_SkinRampMap);
		UdpateRampTextures(ref m_DiffuseRampMap, diffuseRamp);
		UdpateRampTextures(ref m_SpecularRampMap, specularRamp);
		UdpateRampTextures(ref m_FresnelRampMap, fresnelRamp);
		UdpateRampTextures(ref m_SkinRampMap, skinRamp);
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		UdpateRampTextures(ref m_DiffuseRampMap, diffuseRamp);
		UdpateRampTextures(ref m_SpecularRampMap, specularRamp);
		UdpateRampTextures(ref m_FresnelRampMap, fresnelRamp);
		UdpateRampTextures(ref m_SkinRampMap, skinRamp);
		m_ScriptablePass.diffuseRampMap = m_DiffuseRampMap;
		m_ScriptablePass.specularRampMap = m_SpecularRampMap;
		m_ScriptablePass.fresnelRampMap = m_FresnelRampMap;
		m_ScriptablePass.skinRampMap = m_SkinRampMap;
		m_ScriptablePass.mainLightAdjustment = mainLightAdjustment;
		m_ScriptablePass.disableStylization = disableStylization;
		Shader.EnableKeyword(_RAMPMAP_GLOBAL);
		renderer.EnqueuePass(m_ScriptablePass);
	}

	public static void UdpateRampTextures(ref Texture2D rampTexture, Gradient rampGradient)
	{
		if (rampTexture == null || rampTexture.width != 256)
		{
			rampTexture = new Texture2D(256, 1, GraphicsFormat.R8G8B8A8_UNorm, TextureCreationFlags.None);
			for (int i = 0; i < 256; i++)
			{
				float time = (float)i / 255f;
				Color color = rampGradient.Evaluate(time);
				rampTexture.SetPixel(i, 0, color);
			}
			rampTexture.Apply(updateMipmaps: false, makeNoLongerReadable: false);
		}
	}
}
