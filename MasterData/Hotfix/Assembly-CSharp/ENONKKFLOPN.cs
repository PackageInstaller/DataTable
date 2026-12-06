using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ENONKKFLOPN : ScriptableRenderPass
{
	private const string NEGBLONLHFO = "Instanced Grass Render Pass";

	private ProfilingSampler PHJHBCDFPOB = new ProfilingSampler("Instanced Grass Render Pass");

	private RenderTargetIdentifier[] MHGIKDGGBBA = new RenderTargetIdentifier[3]
	{
		BuiltinRenderTextureType.CameraTarget,
		0,
		0
	};

	private RenderTargetIdentifier PHKKFIKNDFO;

	private static CommandBuffer GODDNHACMEA;

	private static CommandBuffer BLHECMHEGDH;

	public override void Configure(CommandBuffer FJIJPJEHALB, RenderTextureDescriptor DMJNMCJOIGK)
	{
		ForwardRenderer forwardRenderer = renderer as ForwardRenderer;
		if (forwardRenderer.RenderType != CameraRenderType.Base)
		{
			return;
		}
		if (forwardRenderer.MobilePlatform)
		{
			MHGIKDGGBBA[0] = forwardRenderer.activeCameraColorAttachment.Identifier();
			MHGIKDGGBBA[1] = ((forwardRenderer.activeCameraColorAttachmentExt.Identifier() != BuiltinRenderTextureType.CameraTarget) ? forwardRenderer.activeCameraColorAttachmentExt.Identifier() : ((RenderTargetIdentifier)0));
			PHKKFIKNDFO = forwardRenderer.activeCameraDepthAttachment.Identifier();
			ConfigureTarget(MHGIKDGGBBA, PHKKFIKNDFO);
			return;
		}
		if (forwardRenderer != null)
		{
			PHKKFIKNDFO = forwardRenderer.activeCameraDepthAttachment.Identifier();
			MHGIKDGGBBA[0] = forwardRenderer.activeCameraColorAttachment.Identifier();
		}
		if (forwardRenderer != null && forwardRenderer.activeCameraColorAttachmentExt.Identifier() != BuiltinRenderTextureType.CameraTarget)
		{
			MHGIKDGGBBA[1] = forwardRenderer.activeCameraColorAttachmentExt.Identifier();
			if (SupportMotionVector)
			{
				MHGIKDGGBBA[2] = forwardRenderer.activeCameraMotionVectorAttchment.Identifier();
			}
		}
		ConfigureTarget(MHGIKDGGBBA, PHKKFIKNDFO);
	}

	public override void FrameCleanup(CommandBuffer FJIJPJEHALB)
	{
		m_ColorAttachments[0] = BuiltinRenderTextureType.CameraTarget;
		m_ColorAttachments[1] = 0;
		if (SupportMotionVector)
		{
			m_ColorAttachments[2] = 0;
		}
		m_DepthAttachment = BuiltinRenderTextureType.CameraTarget;
	}

	public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
	{
		CameraData cameraData = GJCEDKMLBNI.cameraData;
		if (!(cameraData.camera == Camera.main) && !cameraData.isSceneViewCamera)
		{
			return;
		}
		JIGFEFMMCMJ jIGFEFMMCMJ = JIGFEFMMCMJ.IMEHFOJFKKB;
		if (jIGFEFMMCMJ == null)
		{
			return;
		}
		if (jIGFEFMMCMJ.PIGEEBOOFGM)
		{
			if (renderPassEvent == RenderPassEvent.BeforeRenderingOpaques)
			{
				GODDNHACMEA = CommandBufferPool.Get("Draw Instanced Grass PreDepth");
				BLHECMHEGDH = CommandBufferPool.Get("Draw Instanced Grass");
				using (new ProfilingScope(GODDNHACMEA, PHJHBCDFPOB))
				{
					jIGFEFMMCMJ.DGFCIHCNDKP(BLHECMHEGDH, ref GJCEDKMLBNI.lightData, GODDNHACMEA);
				}
				LBAGFFMFJLC.ExecuteCommandBuffer(GODDNHACMEA);
				CommandBufferPool.Release(GODDNHACMEA);
			}
			else
			{
				LBAGFFMFJLC.ExecuteCommandBuffer(BLHECMHEGDH);
				CommandBufferPool.Release(BLHECMHEGDH);
			}
		}
		else
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get("Draw Instanced Grass");
			using (new ProfilingScope(commandBuffer, PHJHBCDFPOB))
			{
				jIGFEFMMCMJ.DGFCIHCNDKP(commandBuffer, ref GJCEDKMLBNI.lightData);
			}
			LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}
	}
}
