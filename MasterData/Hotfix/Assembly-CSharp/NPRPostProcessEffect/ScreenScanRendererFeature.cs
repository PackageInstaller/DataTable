using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace NPRPostProcessEffect;

public class ScreenScanRendererFeature : ScriptableRendererFeature
{
	public sealed class ScreenScanRendererPass : ScriptableRenderPass
	{
		private RenderTargetIdentifier m_ColorAttachment;

		private RenderTargetIdentifier m_CameraDepthAttachment;

		private RenderTargetHandle m_Destination;

		private RenderTextureDescriptor m_Descriptor;

		private Material passMat;

		private ProfilingSampler m_ProfilingSampler;

		public static ScreenScanItem m_ScreenScan;

		private const string k_RenderPostProcessingTag = "Render ScreenScan Effects";

		private int passTemplecolorTex_Dst = Shader.PropertyToID("passTemplecolorTex_Dst");

		private int passTemplecolorTex_Bit = Shader.PropertyToID("passTemplecolorTex_Bit");

		public ScreenScanRendererPass(RenderPassEvent passEvent)
		{
			m_ProfilingSampler = new ProfilingSampler("Render ScreenScan Effects");
			renderPassEvent = passEvent;
			Shader shader = Shader.Find("NPR/ScreenScan");
			passMat = CoreUtils.CreateEngineMaterial(shader);
		}

		public void Setup(RenderTargetIdentifier source, RenderTargetIdentifier cameraDepth, RenderTargetHandle destination)
		{
			m_ColorAttachment = source;
			m_CameraDepthAttachment = cameraDepth;
			m_Destination = destination;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (!(passMat == null))
			{
				Render(context, ref renderingData);
			}
		}

		private void Render(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			VolumeStack stack = VolumeManager.instance.stack;
			if (m_ScreenScan == null)
			{
				m_ScreenScan = stack.GetComponent<ScreenScanItem>();
			}
			bool flag = m_ScreenScan.IsActive();
			m_Descriptor = renderingData.cameraData.cameraTargetDescriptor;
			if (flag)
			{
				CommandBuffer commandBuffer = CommandBufferPool.Get("Render ScreenScan Effects");
				using (new ProfilingScope(commandBuffer, m_ProfilingSampler))
				{
					Camera camera = renderingData.cameraData.camera;
					float num = camera.nearClipPlane * Mathf.Tan(MathF.PI / 180f * camera.fieldOfView * 0.5f);
					Vector3 vector = camera.transform.up * num;
					Vector3 vector2 = camera.transform.right * num * camera.aspect;
					Vector3 vector3 = camera.transform.forward * camera.nearClipPlane;
					Vector3 vector4 = vector3 - vector2 - vector;
					float num2 = vector4.magnitude / camera.nearClipPlane;
					vector4.Normalize();
					vector4 *= num2;
					Vector3 vector5 = vector3 + vector2 - vector;
					vector5.Normalize();
					vector5 *= num2;
					Vector3 vector6 = vector3 + vector2 + vector;
					vector6.Normalize();
					vector6 *= num2;
					Vector3 vector7 = vector3 - vector2 + vector;
					vector7.Normalize();
					vector7 *= num2;
					Matrix4x4 value = default;
					value.SetRow(0, vector4);
					value.SetRow(1, vector5);
					value.SetRow(2, vector6);
					value.SetRow(3, vector7);
					passMat.SetMatrix("Matrix", value);
					passMat.SetMatrix("CamToWorld", camera.cameraToWorldMatrix);
					passMat.SetVector(ShaderNprConstants._Params, new Vector4(m_ScreenScan.scanWidth.value, m_ScreenScan.scanSpacing.value, m_ScreenScan.scanSpeed.value, m_ScreenScan.scanRange.value));
					passMat.SetVector(ShaderNprConstants._Params2, new Vector4(m_ScreenScan.edgeSample.value, m_ScreenScan.normalSensitivity.value, m_ScreenScan.depthSensitivity.value, m_ScreenScan.scanRangeWidth.value));
					passMat.SetVector(ShaderNprConstants._Params3, new Vector4(m_ScreenScan.shapeMeshWidth.value, m_ScreenScan.smoothness.value, m_ScreenScan.scanRangeWidth2.value, 0f));
					passMat.SetColor(ShaderNprConstants._ColorX, m_ScreenScan.colorX.value);
					passMat.SetColor(ShaderNprConstants._ColorY, m_ScreenScan.colorY.value);
					passMat.SetColor(ShaderNprConstants._ColorZ, m_ScreenScan.colorZ.value);
					passMat.SetColor(ShaderNprConstants._ColorEdge, m_ScreenScan.colorEdge.value);
					passMat.SetColor(ShaderNprConstants._OutlineColor, m_ScreenScan.colorOutline.value);
					passMat.SetColor(ShaderNprConstants._OuterColor, m_ScreenScan.colorOuter.value);
					passMat.SetVector(ShaderNprConstants._Center, m_ScreenScan.center.value);
					passMat.SetTexture(ShaderNprConstants._ScanTex, m_ScreenScan.shapeTexture.value);
					CoreUtils.SetKeyword(passMat, "_USE_TEXTURE", m_ScreenScan.textureMode.value);
					commandBuffer.GetTemporaryRT(passTemplecolorTex_Dst, GetStereoCompatibleDescriptor());
					commandBuffer.Blit(m_ColorAttachment, passTemplecolorTex_Dst, passMat);
					commandBuffer.Blit(passTemplecolorTex_Dst, m_ColorAttachment);
					context.ExecuteCommandBuffer(commandBuffer);
					commandBuffer.ReleaseTemporaryRT(passTemplecolorTex_Dst);
					CommandBufferPool.Release(commandBuffer);
				}
			}
		}

		private RenderTextureDescriptor GetStereoCompatibleDescriptor()
		{
			return GetStereoCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, m_Descriptor.graphicsFormat, m_Descriptor.depthBufferBits);
		}

		private RenderTextureDescriptor GetStereoCompatibleDescriptor(int width, int height, GraphicsFormat format, int depthBufferBits = 0)
		{
			RenderTextureDescriptor descriptor = m_Descriptor;
			descriptor.depthBufferBits = depthBufferBits;
			descriptor.msaaSamples = 1;
			descriptor.width = width;
			descriptor.height = height;
			descriptor.graphicsFormat = format;
			return descriptor;
		}
	}

	public RenderPassEvent passEvent = RenderPassEvent.AfterRenderingTransparents;

	private ScreenScanRendererPass postPass;

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		RenderTargetIdentifier cameraColorTarget = renderer.cameraColorTarget;
		RenderTargetIdentifier cameraDepthTarget = renderer.cameraDepthTarget;
		RenderTargetHandle cameraTarget = RenderTargetHandle.CameraTarget;
		postPass.Setup(cameraColorTarget, cameraDepthTarget, cameraTarget);
		renderer.EnqueuePass(postPass);
	}

	public override void Create()
	{
		postPass = new ScreenScanRendererPass(passEvent);
	}
}
