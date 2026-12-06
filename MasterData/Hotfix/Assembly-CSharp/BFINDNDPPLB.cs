using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

internal class BFINDNDPPLB : ScriptableRenderPass
{
	private float CFFHLJJNCAM;

	private string NPKCJGLOBCL;

	private EKDILKKOIAF BKKJMEFEDBL;

	private FBLGOECNBDG.AJCBCAJMDHC NIMFLKBMHPP;

	private FBLGOECNBDG.AJCBCAJMDHC MMOMAENPLFM;

	private int LFFHKAGMCCJ = Shader.PropertyToID("_CameraDepthTextureBeforeWaterZWrite_Blured");

	public BFINDNDPPLB(string NPKCJGLOBCL, RenderPassEvent MGLCICBAKGH)
	{
		this.NPKCJGLOBCL = NPKCJGLOBCL;
		renderPassEvent = MGLCICBAKGH;
	}

	public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get(NPKCJGLOBCL);
		commandBuffer.Clear();
		ConfigureTarget(NIMFLKBMHPP.MNNBGKPBAKA);
		RenderTargetIdentifier source = new RenderTargetIdentifier("_CameraDepthTexture");
		commandBuffer.Blit(source, NIMFLKBMHPP.MNNBGKPBAKA);
		BKKJMEFEDBL.FPMFNIFLCJH(3f, NIMFLKBMHPP, MMOMAENPLFM, commandBuffer);
		commandBuffer.SetGlobalTexture(LFFHKAGMCCJ, MMOMAENPLFM.MNNBGKPBAKA);
		LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		CommandBufferPool.Release(commandBuffer);
	}

	public override void Configure(CommandBuffer FJIJPJEHALB, RenderTextureDescriptor DMJNMCJOIGK)
	{
		int fGCMPAFPBJP = (int)((float)DMJNMCJOIGK.width * CFFHLJJNCAM);
		int kLCPEBDGJAM = (int)((float)DMJNMCJOIGK.height * CFFHLJJNCAM);
		NIMFLKBMHPP = new FBLGOECNBDG.AJCBCAJMDHC(FJIJPJEHALB, "KW_DepthCopyRenderPass.depthRT", fGCMPAFPBJP, kLCPEBDGJAM, 0, RenderTextureFormat.RFloat);
		MMOMAENPLFM = new FBLGOECNBDG.AJCBCAJMDHC(FJIJPJEHALB, "KW_DepthCopyRenderPass.depthRT_blured", fGCMPAFPBJP, kLCPEBDGJAM, 0, RenderTextureFormat.RFloat);
		if (BKKJMEFEDBL == null)
		{
			BKKJMEFEDBL = new EKDILKKOIAF();
		}
	}

	public void EKAFLOPAEEJ()
	{
		CFFHLJJNCAM = 0.25f;
	}

	public void GCOIBHGFMOC()
	{
		if (BKKJMEFEDBL != null)
		{
			BKKJMEFEDBL.GCOIBHGFMOC();
		}
	}

	public override void FrameCleanup(CommandBuffer FJIJPJEHALB)
	{
		FJIJPJEHALB.ReleaseTemporaryRT(NIMFLKBMHPP.IHCHOJFOAAJ);
		FJIJPJEHALB.ReleaseTemporaryRT(MMOMAENPLFM.IHCHOJFOAAJ);
	}
}
