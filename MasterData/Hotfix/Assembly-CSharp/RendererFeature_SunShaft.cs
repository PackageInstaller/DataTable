using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class RendererFeature_SunShaft : ScriptableRendererFeature
{
	[Serializable]
	public class Settings
	{
		public string passTag = "Feature_SunShaft";

		public RenderPassEvent Event = RenderPassEvent.AfterRenderingTransparents;

		public int passEventQueue;

		public SunShaftsResolution resolution = SunShaftsResolution.Normal;

		public ShaftsScreenBlendMode screenBlendMode;

		public Vector3 sunPos = new Vector3(0.5f, 0.5f, 0f);

		public int radialBlurIterations = 2;

		public Color sunColor = Color.white;

		public Color sunThreshold = new Color(0.87f, 0.74f, 0.65f);

		public float sunShaftBlurRadius = 2.5f;

		public float sunShaftIntensity = 1.15f;

		public float maxRadius = 0.75f;

		public bool useDepthTexture = true;

		public Shader sunShaftsShader;

		public Shader simpleClearShader;
	}

	public class RenderPass_SunShaft : ScriptableRenderPass
	{
		private Material sunShaftsMaterial;

		private Material simpleClearMaterial;

		private RenderTargetHandle m_TemporaryColorTexture;

		private string m_ProfilerTag;

		private ProfilingSampler m_ProfilingSampler;

		private static Vector3 sunPos;

		private static bool propertyOverride = false;

		private static SunShaftsResolution resolution = SunShaftsResolution.Normal;

		private static ShaftsScreenBlendMode screenBlendMode = ShaftsScreenBlendMode.Screen;

		private static int radialBlurIterations = 2;

		private static Color sunColor = Color.white;

		private static Color sunThreshold = new Color(0.87f, 0.74f, 0.65f);

		private static float sunShaftBlurRadius = 2.5f;

		private static float sunShaftIntensity = 1.15f;

		private static float blurMaxRadius = 0.75f;

		private static bool useDepthTexture = true;

		private Shader sunShaftsShader;

		private Shader simpleClearShader;

		private Settings sunShaftSetting;

		private RenderTargetIdentifier source { get; set; }

		private RenderTargetHandle destination { get; set; }

		public static void SetSunShaft(Vector3 lightPos, float intensity, Color lightColor, Color colorThreshold, int iteration, float blurRadius, SunShaftsResolution targetResolution = SunShaftsResolution.Normal, ShaftsScreenBlendMode blendMode = ShaftsScreenBlendMode.Screen, float maxRadius = 0.75f, bool useDepth = true)
		{
			propertyOverride = true;
			sunPos = lightPos;
			sunShaftIntensity = intensity;
			sunColor = lightColor;
			sunThreshold = colorThreshold;
			radialBlurIterations = iteration;
			sunShaftBlurRadius = blurRadius;
			blurMaxRadius = maxRadius;
			resolution = targetResolution;
			screenBlendMode = blendMode;
			useDepthTexture = useDepth;
		}

		public bool isSunShaftActive()
		{
			if (propertyOverride)
			{
				return sunShaftIntensity > 0f;
			}
			return sunShaftSetting.sunShaftIntensity > 0f;
		}

		public RenderPass_SunShaft(Settings settings)
		{
			m_ProfilerTag = settings.passTag;
			m_ProfilingSampler = new ProfilingSampler(m_ProfilerTag);
			renderPassEvent = settings.Event + settings.passEventQueue;
			if (sunShaftsMaterial == null && settings.sunShaftsShader != null)
			{
				sunShaftsMaterial = new Material(settings.sunShaftsShader);
			}
			if (simpleClearMaterial == null && settings.simpleClearShader != null)
			{
				simpleClearMaterial = new Material(settings.simpleClearShader);
			}
			sunShaftSetting = settings;
			m_TemporaryColorTexture.Init("_TemporaryColorTexture");
		}

		public void Setup(RenderTargetIdentifier source, RenderTargetHandle destination)
		{
			this.source = source;
			this.destination = destination;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (!isSunShaftActive() || simpleClearMaterial == null || sunShaftsMaterial == null)
			{
				return;
			}
			CommandBuffer commandBuffer = CommandBufferPool.Get(m_ProfilerTag);
			using (new ProfilingScope(commandBuffer, m_ProfilingSampler))
			{
				RenderSunShaft(commandBuffer, ref renderingData);
				context.ExecuteCommandBuffer(commandBuffer);
				CommandBufferPool.Release(commandBuffer);
			}
		}

		private void RenderSunShaft(CommandBuffer cmd, ref RenderingData renderingData)
		{
			bool flag = (propertyOverride ? useDepthTexture : sunShaftSetting.useDepthTexture);
			Camera camera = renderingData.cameraData.camera;
			if (flag)
			{
				camera.depthTextureMode |= DepthTextureMode.Depth;
			}
			int num = 4;
			switch (propertyOverride ? resolution : sunShaftSetting.resolution)
			{
			case SunShaftsResolution.Normal:
				num = 2;
				break;
			case SunShaftsResolution.High:
				num = 1;
				break;
			}
			Vector3 vector = (propertyOverride ? camera.WorldToViewportPoint(sunPos) : sunShaftSetting.sunPos);
			int width = Screen.width;
			int height = Screen.height;
			int width2 = width / num;
			int height2 = height / num;
			RenderTexture temporary = RenderTexture.GetTemporary(width2, height2, 0);
			float num2 = (propertyOverride ? sunShaftBlurRadius : sunShaftSetting.sunShaftBlurRadius);
			float w = (propertyOverride ? blurMaxRadius : sunShaftSetting.maxRadius);
			Color color = (propertyOverride ? sunThreshold : sunShaftSetting.sunThreshold);
			sunShaftsMaterial.SetVector("_BlurRadius4", new Vector4(1f, 1f, 0f, 0f) * num2);
			sunShaftsMaterial.SetVector("_SunPosition", new Vector4(vector.x, vector.y, vector.z, w));
			sunShaftsMaterial.SetVector("_SunThreshold", color);
			if (!flag)
			{
				RenderTextureFormat format = (camera.allowHDR ? RenderTextureFormat.DefaultHDR : RenderTextureFormat.Default);
				RenderTexture renderTexture = (RenderTexture.active = RenderTexture.GetTemporary(width, height, 0, format));
				GL.ClearWithSkybox(clearDepth: false, camera);
				sunShaftsMaterial.SetTexture("_Skybox", renderTexture);
				Blit(cmd, source, temporary, sunShaftsMaterial, 3);
				RenderTexture.ReleaseTemporary(renderTexture);
			}
			else
			{
				Blit(cmd, source, temporary, sunShaftsMaterial, 2);
			}
			DrawBorder(temporary, simpleClearMaterial);
			int value = (propertyOverride ? radialBlurIterations : sunShaftSetting.radialBlurIterations);
			value = Mathf.Clamp(value, 1, 4);
			float num3 = num2 * 0.0013020834f;
			sunShaftsMaterial.SetVector("_BlurRadius4", new Vector4(num3, num3, 0f, 0f));
			sunShaftsMaterial.SetVector("_SunPosition", new Vector4(vector.x, vector.y, vector.z, w));
			for (int i = 0; i < value; i++)
			{
				RenderTexture temporary3 = RenderTexture.GetTemporary(width2, height2, 0);
				Blit(cmd, temporary, temporary3, sunShaftsMaterial, 1);
				RenderTexture.ReleaseTemporary(temporary);
				num3 = num2 * (((float)i * 2f + 1f) * 6f) / 768f;
				sunShaftsMaterial.SetVector("_BlurRadius4", new Vector4(num3, num3, 0f, 0f));
				temporary = RenderTexture.GetTemporary(width2, height2, 0);
				Blit(cmd, temporary3, temporary, sunShaftsMaterial, 1);
				RenderTexture.ReleaseTemporary(temporary3);
				num3 = num2 * (((float)i * 2f + 2f) * 6f) / 768f;
				sunShaftsMaterial.SetVector("_BlurRadius4", new Vector4(num3, num3, 0f, 0f));
			}
			Color color2 = (propertyOverride ? sunColor : sunShaftSetting.sunColor);
			float num4 = (propertyOverride ? sunShaftIntensity : sunShaftSetting.sunShaftIntensity);
			if (vector.z >= 0f)
			{
				sunShaftsMaterial.SetVector("_SunColor", new Vector4(color2.r, color2.g, color2.b, color2.a) * num4);
			}
			else
			{
				sunShaftsMaterial.SetVector("_SunColor", Vector4.zero);
			}
			sunShaftsMaterial.SetTexture("_ColorBuffer", temporary);
			RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor.depthBufferBits = 0;
			cmd.GetTemporaryRT(m_TemporaryColorTexture.id, cameraTargetDescriptor, FilterMode.Point);
			ShaftsScreenBlendMode shaftsScreenBlendMode = (propertyOverride ? screenBlendMode : sunShaftSetting.screenBlendMode);
			Blit(cmd, source, m_TemporaryColorTexture.Identifier(), sunShaftsMaterial, (shaftsScreenBlendMode != ShaftsScreenBlendMode.Screen) ? 4 : 0);
			Blit(cmd, m_TemporaryColorTexture.Identifier(), source);
			RenderTexture.ReleaseTemporary(temporary);
		}

		public override void FrameCleanup(CommandBuffer cmd)
		{
			cmd.ReleaseTemporaryRT(m_TemporaryColorTexture.id);
		}

		protected void DrawBorder(RenderTexture dest, Material material)
		{
			RenderTexture.active = dest;
			bool flag = true;
			GL.PushMatrix();
			GL.LoadOrtho();
			for (int i = 0; i < material.passCount; i++)
			{
				material.SetPass(i);
				float y;
				float y2;
				if (flag)
				{
					y = 1f;
					y2 = 0f;
				}
				else
				{
					y = 0f;
					y2 = 1f;
				}
				float x = 0f + 1f / ((float)dest.width * 1f);
				float y3 = 0f;
				float y4 = 1f;
				GL.Begin(7);
				GL.TexCoord2(0f, y);
				GL.Vertex3(0f, y3, 0.1f);
				GL.TexCoord2(1f, y);
				GL.Vertex3(x, y3, 0.1f);
				GL.TexCoord2(1f, y2);
				GL.Vertex3(x, y4, 0.1f);
				GL.TexCoord2(0f, y2);
				GL.Vertex3(0f, y4, 0.1f);
				float x2 = 1f - 1f / ((float)dest.width * 1f);
				x = 1f;
				y3 = 0f;
				y4 = 1f;
				GL.TexCoord2(0f, y);
				GL.Vertex3(x2, y3, 0.1f);
				GL.TexCoord2(1f, y);
				GL.Vertex3(x, y3, 0.1f);
				GL.TexCoord2(1f, y2);
				GL.Vertex3(x, y4, 0.1f);
				GL.TexCoord2(0f, y2);
				GL.Vertex3(x2, y4, 0.1f);
				x = 1f;
				y3 = 0f;
				y4 = 0f + 1f / ((float)dest.height * 1f);
				GL.TexCoord2(0f, y);
				GL.Vertex3(0f, y3, 0.1f);
				GL.TexCoord2(1f, y);
				GL.Vertex3(x, y3, 0.1f);
				GL.TexCoord2(1f, y2);
				GL.Vertex3(x, y4, 0.1f);
				GL.TexCoord2(0f, y2);
				GL.Vertex3(0f, y4, 0.1f);
				x = 1f;
				y3 = 1f - 1f / ((float)dest.height * 1f);
				y4 = 1f;
				GL.TexCoord2(0f, y);
				GL.Vertex3(0f, y3, 0.1f);
				GL.TexCoord2(1f, y);
				GL.Vertex3(x, y3, 0.1f);
				GL.TexCoord2(1f, y2);
				GL.Vertex3(x, y4, 0.1f);
				GL.TexCoord2(0f, y2);
				GL.Vertex3(0f, y4, 0.1f);
				GL.End();
			}
			GL.PopMatrix();
		}
	}

	public Settings settings = new Settings();

	private RenderPass_SunShaft m_RenderPass;

	private static bool enableFeature = true;

	public static void SetActiveFeature(bool active)
	{
		enableFeature = active;
	}

	public static bool IsFeatureActive()
	{
		return enableFeature;
	}

	public override void Create()
	{
		m_RenderPass = new RenderPass_SunShaft(settings);
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (enableFeature)
		{
			RenderTargetIdentifier cameraColorTarget = renderer.cameraColorTarget;
			RenderTargetHandle cameraTarget = RenderTargetHandle.CameraTarget;
			m_RenderPass.Setup(cameraColorTarget, cameraTarget);
			renderer.EnqueuePass(m_RenderPass);
		}
	}
}
