using System.Collections.Generic;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal;

public class ContourLineRenderPass : ScriptableRenderPass
{
	public class ContourLineCounter : RendererCounter
	{
		public GUIContent[] UberpostSampleModeOptions = new GUIContent[4]
		{
			new GUIContent("默认"),
			new GUIContent("9"),
			new GUIContent("5"),
			new GUIContent("ForceOff")
		};

		public int CurrentSCount { get; set; }

		public int UberpostSampleMode { get; set; }

		public void DebugGUI()
		{
			GUILayout.BeginVertical("box");
			GUILayout.Label("交互物描边");
			ForceOn = GUILayout.Toggle(ForceOn, "强制开启");
			rendererCounter.LogOn = GUILayout.Toggle(rendererCounter.LogOn, "输出计数器日志");
			MobileMode = GUILayout.Toggle(MobileMode, "移动平台预览");
			UberpostSampleMode = GUILayout.Toolbar(UberpostSampleMode, UberpostSampleModeOptions);
			GUILayout.Label($"当前UberPost描边采样次数: {CurrentSCount}");
			GUILayout.Label($"渲染状态: {Enable}");
			GUILayout.Label($"计数: {rendererCounter.Count}");
			GUILayout.EndVertical();
		}
	}

	private static ContourLineCounter rendererCounter;

	private int propID_RT_ContourLineMap = Shader.PropertyToID("_RT_ContourLineMap");

	private int propID_OutlineParams = Shader.PropertyToID("_OutlineParams");

	private int propID_ContourColor = Shader.PropertyToID("_ContourColor");

	private int propID_ContourInnerColor = Shader.PropertyToID("_ContourInnerColor");

	private static Color k_contourEdgeColor;

	private static Color k_contourInnerColor;

	private static float k_contourEdgeWidth;

	private static bool k_enableBreathingLamp;

	private static float k_breathSpeed;

	private RenderTextureDescriptor colorRTDescriptor;

	private RenderTargetHandle colorHandle;

	private List<ShaderTagId> lightModes = new List<ShaderTagId>
	{
		new ShaderTagId("Contour"),
		new ShaderTagId("ContourEnvSTD")
	};

	private ProfilingSampler profilingSamplerInit = new ProfilingSampler("ContourLine Pass Init");

	private ProfilingSampler profilingSampler = new ProfilingSampler("ContourLine Pass");

	private ProfilingSampler samplerContourTAA = new ProfilingSampler("ContourLine Blit TAA");

	public static ContourLineCounter RendererCounter
	{
		get
		{
			if (rendererCounter == null)
			{
				rendererCounter = new ContourLineCounter();
			}
			return rendererCounter;
		}
	}

	public float MobileRtScale { get; set; }

	public ContourLineRenderPass()
	{
		renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
		ResetContourColorAndWidth();
		MobileRtScale = 0.5f;
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		colorRTDescriptor = new RenderTextureDescriptor(cameraTextureDescriptor.width, cameraTextureDescriptor.height, GraphicsFormat.R8_UNorm, 0);
		colorRTDescriptor.msaaSamples = 1;
		colorHandle.Init("_RT_ContourLineMap");
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		if (!(renderer is ForwardRenderer forwardRenderer))
		{
			return;
		}
		CommandBuffer commandBuffer = CommandBufferPool.Get(profilingSampler.name);
		commandBuffer.Clear();
		if (RendererCounter.Enable)
		{
			float num = 1f;
			if (forwardRenderer.MobilePlatform || RendererCounter.MobileMode)
			{
				num *= MobileRtScale;
			}
			int width = Mathf.CeilToInt(num * (float)colorRTDescriptor.width);
			int height = Mathf.CeilToInt(num * (float)colorRTDescriptor.height);
			if (renderingData.cameraData.isSceneViewCamera)
			{
				width = renderingData.cameraData.camera.pixelWidth;
				height = renderingData.cameraData.camera.pixelHeight;
			}
			colorRTDescriptor.width = width;
			colorRTDescriptor.height = height;
			using (new ProfilingScope(commandBuffer, profilingSamplerInit))
			{
				commandBuffer.GetTemporaryRT(colorHandle.id, colorRTDescriptor);
				commandBuffer.SetRenderTarget(colorHandle.Identifier());
				commandBuffer.ClearRenderTarget(clearDepth: false, clearColor: true, Color.black);
				if (forwardRenderer.HasTAA)
				{
					commandBuffer.SetViewProjectionMatrices(renderingData.cameraData.viewMatrix, TemporalAntiAliasing.jitteredProjectMatrix);
				}
				else
				{
					commandBuffer.SetViewProjectionMatrices(renderingData.cameraData.viewMatrix, renderingData.cameraData.projectionMatrix);
				}
			}
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			using (new ProfilingScope(commandBuffer, profilingSampler))
			{
				DrawingSettings drawingSettings = CreateDrawingSettings(lightModes, ref renderingData, SortingCriteria.CommonOpaque);
				FilteringSettings filteringSettings = FilteringSettings.defaultValue;
				filteringSettings.renderingLayerMask = 2u;
				context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
			}
			commandBuffer.SetGlobalTexture(propID_RT_ContourLineMap, colorHandle.Identifier());
			if (forwardRenderer.MobilePlatform || RendererCounter.MobileMode)
			{
				UpdateContourColorAndWidth(commandBuffer, inUberPost: true, isMobileOrDebugMobile: true);
			}
			else if (forwardRenderer.HasTAA)
			{
				UpdateContourColorAndWidth(commandBuffer, inUberPost: false, isMobileOrDebugMobile: false);
				using (new ProfilingScope(commandBuffer, samplerContourTAA))
				{
					commandBuffer.SetRenderTarget(forwardRenderer.activeCameraColorAttachment.Identifier());
					commandBuffer.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
					commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, forwardRenderer.MatContourBlit, 0, 2);
				}
			}
			else
			{
				UpdateContourColorAndWidth(commandBuffer, inUberPost: true, isMobileOrDebugMobile: false);
			}
		}
		else
		{
			commandBuffer.SetGlobalVector(propID_OutlineParams, Vector4.zero);
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
		CheckAndReleaseRT(ref colorHandle);
		void CheckAndReleaseRT(ref RenderTargetHandle handle)
		{
			if (handle.id != RenderTargetHandle.CameraTarget.id)
			{
				cmd.ReleaseTemporaryRT(handle.id);
				handle = RenderTargetHandle.CameraTarget;
			}
		}
	}

	private void UpdateContourColorAndWidth(CommandBuffer cmd, bool inUberPost, bool isMobileOrDebugMobile)
	{
		Color color = k_contourEdgeColor;
		Color color2 = k_contourInnerColor;
		float num = k_contourEdgeWidth;
		if (k_enableBreathingLamp)
		{
			float num2 = Mathf.Abs(1f - Time.time * k_breathSpeed % 2f);
			color.a *= num2;
			color2.a *= num2 * 0.5f;
		}
		cmd.SetGlobalVector(propID_ContourColor, color);
		cmd.SetGlobalVector(propID_ContourInnerColor, color2);
		float num3 = (float)colorRTDescriptor.width / (float)colorRTDescriptor.height;
		Vector4 zero = Vector4.zero;
		zero.x = 0.00052083336f * num;
		zero.y = 0.00052083336f * num3 * num;
		zero.z = (inUberPost ? 1f : 0f);
		if (isMobileOrDebugMobile)
		{
			switch (RendererCounter.UberpostSampleMode)
			{
			case 0:
				if (isMobileOrDebugMobile && QualitySettings.GetQualityLevel() >= 2)
				{
					zero.w = 0f;
					RendererCounter.CurrentSCount = 5;
				}
				else
				{
					zero.z = 1f;
					RendererCounter.CurrentSCount = 9;
				}
				break;
			case 1:
				zero.w = 1f;
				RendererCounter.CurrentSCount = 9;
				break;
			case 2:
				zero.w = 0f;
				RendererCounter.CurrentSCount = 5;
				break;
			case 3:
				zero.z = 0f;
				RendererCounter.CurrentSCount = 0;
				break;
			}
		}
		else
		{
			zero.w = 1f;
		}
		cmd.SetGlobalVector(propID_OutlineParams, zero);
	}

	public static void SetContourColorAndWidth(float width, Color edge, Color inner, bool enableBreathingLamp, float breathSpeed)
	{
		k_contourInnerColor = inner;
		k_contourEdgeColor = edge;
		k_contourEdgeWidth = width;
		k_enableBreathingLamp = enableBreathingLamp;
		k_breathSpeed = breathSpeed;
	}

	public static void SetContourColor(Color edge, Color inner)
	{
		k_contourEdgeColor = edge;
		k_contourInnerColor = inner;
	}

	public static void SetContourColor(Color edge)
	{
		k_contourEdgeColor = edge;
	}

	public static void SetContourWidth(float width)
	{
		k_contourEdgeWidth = width;
	}

	private static void ResetContourColorAndWidth()
	{
		k_contourEdgeColor = new Color(0f, 0.4056f, 0.3656f, 0.4313f);
		k_contourInnerColor = new Color(0.4784f, 0.52f, 0.52f, 0.1019f);
		k_contourEdgeWidth = 2.43f;
		k_enableBreathingLamp = true;
		k_breathSpeed = 1.8f;
	}
}
