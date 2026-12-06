using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

internal class CPEKDMEPNHG : ScriptableRenderPass
{
	private float CFFHLJJNCAM;

	private string NPKCJGLOBCL;

	private Material GOAGNIBACJO;

	private const string OLNJLHEENEP = "Assets/ShaderLab/GF2URP/WaterSystem/URP/KW_BlitToDepthTexture_URP.shader";

	public override void Configure(CommandBuffer FJIJPJEHALB, RenderTextureDescriptor DMJNMCJOIGK)
	{
		_ = DMJNMCJOIGK.width;
		_ = CFFHLJJNCAM;
		_ = DMJNMCJOIGK.height;
		_ = CFFHLJJNCAM;
	}

	public override void FrameCleanup(CommandBuffer FJIJPJEHALB)
	{
	}

	public void EKAFLOPAEEJ()
	{
		CFFHLJJNCAM = 0.5f;
		if (GOAGNIBACJO == null)
		{
			GOAGNIBACJO = FBLGOECNBDG.GKGLLNJPEDM("Assets/ShaderLab/GF2URP/WaterSystem/URP/KW_BlitToDepthTexture_URP.shader");
		}
	}

	public void GCOIBHGFMOC()
	{
		FBLGOECNBDG.NCEJJOPECAA(GOAGNIBACJO);
	}

	public CPEKDMEPNHG(string NPKCJGLOBCL, RenderPassEvent MGLCICBAKGH)
	{
		this.NPKCJGLOBCL = NPKCJGLOBCL;
		renderPassEvent = MGLCICBAKGH;
	}

	public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get(NPKCJGLOBCL);
		commandBuffer.Clear();
		RenderTargetIdentifier source = new RenderTargetIdentifier("_CameraDepthAttachment");
		RenderTargetIdentifier destination = new RenderTargetIdentifier("_CameraDepthTexture");
		Blit(commandBuffer, source, destination, GOAGNIBACJO);
		LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		CommandBufferPool.Release(commandBuffer);
	}
}
