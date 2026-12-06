using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class OHJAIHPDJBD : ScriptableRenderPass
{
	private RenderTargetHandle CPFMCLAGOKB;

	private RenderTargetHandle AIIDJOKMENO;

	public OHJAIHPDJBD(RenderTargetHandle IMJEPJKHLDA, RenderTargetHandle IHGGDAAAJIO)
	{
		CPFMCLAGOKB = IMJEPJKHLDA;
		AIIDJOKMENO = IHGGDAAAJIO;
		renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
	}

	public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get("Blit");
		ProfilingSampler sampler = new ProfilingSampler("Overdraw Blit Pass");
		using (new ProfilingScope(commandBuffer, sampler))
		{
			commandBuffer.Blit(CPFMCLAGOKB.Identifier(), AIIDJOKMENO.Identifier(), Vector2.one, Vector2.zero);
		}
		LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}
}
