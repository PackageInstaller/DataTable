using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

internal class JCBLLFLFHJE : ScriptableRenderPass
{
	private string NPKCJGLOBCL;

	private float CFFHLJJNCAM;

	private EKDILKKOIAF BKKJMEFEDBL;

	private static Material ENCIBDOGENE;

	private FBLGOECNBDG.AJCBCAJMDHC LGJKCMMAHKO;

	private FBLGOECNBDG.AJCBCAJMDHC LKMJKHEMDKB;

	private FBLGOECNBDG.AJCBCAJMDHC AMNPPJHCCFB;

	private const string CMMGKAPHDDK = "Assets/ShaderLab/GF2URP/WaterSystem/KW_MaskDepthNormalPass.shader";

	private const int OCOINMOBGBD = 540;

	private int NKJNDCBCOFP = Shader.PropertyToID("KW_WaterMaskScatterNormals");

	private int HHOLPCFDFNB = Shader.PropertyToID("KW_WaterDepth");

	private int OMAEOIDINHM = Shader.PropertyToID("KW_WaterMaskScatterNormals_Blured");

	public JCBLLFLFHJE(string NPKCJGLOBCL, RenderPassEvent MGLCICBAKGH)
	{
		this.NPKCJGLOBCL = NPKCJGLOBCL;
		renderPassEvent = MGLCICBAKGH;
	}

	public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get(NPKCJGLOBCL);
		commandBuffer.Clear();
		ConfigureTarget(LGJKCMMAHKO.MNNBGKPBAKA, AMNPPJHCCFB.MNNBGKPBAKA);
		ConfigureClear(ClearFlag.All, Color.black);
		WaterSystem waterSystem = LGAKJCFHAAN.DBDKDPLJKEF();
		int shaderPass = ((!waterSystem.UseTesselation || SystemInfo.graphicsShaderLevel < 46) ? 1 : 0);
		commandBuffer.DrawMesh(waterSystem.currentWaterMesh, waterSystem.waterMeshGO.transform.localToWorldMatrix, ENCIBDOGENE, 0, shaderPass);
		commandBuffer.SetGlobalTexture(NKJNDCBCOFP, LGJKCMMAHKO.MNNBGKPBAKA);
		commandBuffer.SetGlobalTexture(HHOLPCFDFNB, AMNPPJHCCFB.MNNBGKPBAKA);
		BKKJMEFEDBL.FPMFNIFLCJH(3f, LGJKCMMAHKO, LKMJKHEMDKB, commandBuffer);
		commandBuffer.SetGlobalTexture(OMAEOIDINHM, LKMJKHEMDKB.MNNBGKPBAKA);
		LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		CommandBufferPool.Release(commandBuffer);
	}

	public void GCOIBHGFMOC()
	{
		if (BKKJMEFEDBL != null)
		{
			BKKJMEFEDBL.GCOIBHGFMOC();
		}
		FBLGOECNBDG.NCEJJOPECAA(ENCIBDOGENE);
	}

	public void EKAFLOPAEEJ(Camera OIJBBNILBJH)
	{
		WaterSystem waterSystem = LGAKJCFHAAN.DBDKDPLJKEF();
		CFFHLJJNCAM = ((waterSystem.UseUnderwaterEffect && waterSystem.UseHighQualityUnderwater) ? 0.5f : 0.25f);
		if ((float)OIJBBNILBJH.scaledPixelHeight * CFFHLJJNCAM > 540f)
		{
			float num = 540f / ((float)OIJBBNILBJH.scaledPixelHeight * CFFHLJJNCAM);
			CFFHLJJNCAM *= num;
		}
		if (ENCIBDOGENE == null || ENCIBDOGENE.shader.name == "Hidden/InternalErrorShader")
		{
			Shader shader = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/GF2URP/WaterSystem/KW_MaskDepthNormalPass.shader");
			if (shader == null)
			{
				Debug.LogError("着色器未找到: Assets/ShaderLab/GF2URP/WaterSystem/KW_MaskDepthNormalPass.shader");
			}
			ENCIBDOGENE = new Material(shader);
			ENCIBDOGENE.hideFlags = HideFlags.DontSave;
		}
		if (!waterSystem.waterSharedMaterials.Contains(ENCIBDOGENE))
		{
			waterSystem.waterSharedMaterials.Add(ENCIBDOGENE);
		}
	}

	public override void Configure(CommandBuffer FJIJPJEHALB, RenderTextureDescriptor DMJNMCJOIGK)
	{
		int fGCMPAFPBJP = (int)((float)DMJNMCJOIGK.width * CFFHLJJNCAM);
		int kLCPEBDGJAM = (int)((float)DMJNMCJOIGK.height * CFFHLJJNCAM);
		LGJKCMMAHKO = new FBLGOECNBDG.AJCBCAJMDHC(FJIJPJEHALB, "KW_MaskDepthNormalRenderPass._waterMaskRT", fGCMPAFPBJP, kLCPEBDGJAM, 0, RenderTextureFormat.ARGBHalf);
		LKMJKHEMDKB = new FBLGOECNBDG.AJCBCAJMDHC(FJIJPJEHALB, "KW_MaskDepthNormalRenderPass._waterMaskRT_Blured", fGCMPAFPBJP, kLCPEBDGJAM, 0, RenderTextureFormat.ARGBHalf);
		AMNPPJHCCFB = new FBLGOECNBDG.AJCBCAJMDHC(FJIJPJEHALB, "KW_MaskDepthNormalRenderPass._waterDepthRT", fGCMPAFPBJP, kLCPEBDGJAM, 24, RenderTextureFormat.Depth);
		if (BKKJMEFEDBL == null)
		{
			BKKJMEFEDBL = new EKDILKKOIAF();
		}
	}

	public override void FrameCleanup(CommandBuffer FJIJPJEHALB)
	{
		FJIJPJEHALB.ReleaseTemporaryRT(LGJKCMMAHKO.IHCHOJFOAAJ);
		FJIJPJEHALB.ReleaseTemporaryRT(LKMJKHEMDKB.IHCHOJFOAAJ);
		FJIJPJEHALB.ReleaseTemporaryRT(AMNPPJHCCFB.IHCHOJFOAAJ);
	}
}
