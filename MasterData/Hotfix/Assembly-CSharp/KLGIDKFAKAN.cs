using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class KLGIDKFAKAN : ScriptableRenderPass
{
	private string NPKCJGLOBCL;

	public FBLGOECNBDG.AJCBCAJMDHC GGAHGPOIACI;

	private Material BLCFEPAAJJG;

	private const string NGHMCBPFNKF = "Assets/ShaderLab/GF2URP/WaterSystem/KW_ScreenSpaceWaterMeshCombine.shader";

	public KLGIDKFAKAN(string NPKCJGLOBCL, RenderPassEvent MGLCICBAKGH)
	{
		this.NPKCJGLOBCL = NPKCJGLOBCL;
		renderPassEvent = MGLCICBAKGH;
	}

	public override void FrameCleanup(CommandBuffer FJIJPJEHALB)
	{
		FJIJPJEHALB.ReleaseTemporaryRT(GGAHGPOIACI.IHCHOJFOAAJ);
	}

	public override void Configure(CommandBuffer FJIJPJEHALB, RenderTextureDescriptor DMJNMCJOIGK)
	{
		WaterSystem waterSystem = LGAKJCFHAAN.DBDKDPLJKEF();
		int fGCMPAFPBJP = (int)((float)DMJNMCJOIGK.width * waterSystem.OffscreenRenderingResolution);
		int kLCPEBDGJAM = (int)((float)DMJNMCJOIGK.height * waterSystem.OffscreenRenderingResolution);
		GGAHGPOIACI = new FBLGOECNBDG.AJCBCAJMDHC(FJIJPJEHALB, "KW_OffscreenRenderingRenderPass._WaterOffscreenRT", fGCMPAFPBJP, kLCPEBDGJAM, 16, RenderTextureFormat.ARGBHalf, LGOKOBCIFAK: true, FilterMode.Bilinear, GPJGLHDDLHG: false, EBBEOJMKNPD: false, TextureDimension.Tex2D, (int)waterSystem.OffscreenRenderingAA);
		if (BLCFEPAAJJG == null)
		{
			BLCFEPAAJJG = FBLGOECNBDG.GKGLLNJPEDM("Assets/ShaderLab/GF2URP/WaterSystem/KW_ScreenSpaceWaterMeshCombine.shader");
		}
	}

	public void GCOIBHGFMOC()
	{
		FBLGOECNBDG.NCEJJOPECAA(BLCFEPAAJJG);
	}

	public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get(NPKCJGLOBCL);
		commandBuffer.Clear();
		WaterSystem waterSystem = LGAKJCFHAAN.DBDKDPLJKEF();
		CoreUtils.SetRenderTarget(commandBuffer, GGAHGPOIACI.MNNBGKPBAKA, ClearFlag.All);
		commandBuffer.DrawMesh(waterSystem.currentWaterMesh, waterSystem.waterMeshGO.transform.localToWorldMatrix, waterSystem.waterMaterial);
		commandBuffer.SetGlobalTexture("KW_ScreenSpaceWater", GGAHGPOIACI.MNNBGKPBAKA);
		RenderTexture renderTexture = (GJCEDKMLBNI.cameraData.targetTexture ? GJCEDKMLBNI.cameraData.targetTexture : GJCEDKMLBNI.cameraData.camera.targetTexture);
		Blit(commandBuffer, GGAHGPOIACI.MNNBGKPBAKA, renderTexture, BLCFEPAAJJG);
		LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		CommandBufferPool.Release(commandBuffer);
	}
}
