using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class DBEDGKJEINK : ScriptableRenderPass
{
	private string NPKCJGLOBCL;

	private float CFFHLJJNCAM;

	private bool KGJLECLDEAA;

	private int KAJDJECDIJM;

	private int CBFHJJKFJKA;

	private Material GBCMEBGINIK;

	private Material DMGNHKPCNGG;

	private FBLGOECNBDG.AJCBCAJMDHC JNPLALGHIGI;

	private FBLGOECNBDG.AJCBCAJMDHC AHHCCEBHBPB;

	private ComputeShader HBDHEOANKFB;

	private const int LHDLIOBHIDP = 8;

	private const int MINHIOMLPFG = 8;

	public DBEDGKJEINK(string NPKCJGLOBCL, RenderPassEvent MGLCICBAKGH)
	{
		this.NPKCJGLOBCL = NPKCJGLOBCL;
		renderPassEvent = MGLCICBAKGH;
	}

	private int JOHGJODGCLE(int KLCPEBDGJAM)
	{
		return Mathf.CeilToInt(CFFHLJJNCAM * (float)KLCPEBDGJAM / 8f) * 8;
	}

	public void GCOIBHGFMOC()
	{
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(HBDHEOANKFB);
		FBLGOECNBDG.OHPHKOCAHFB(GBCMEBGINIK, DMGNHKPCNGG);
	}

	private bool IDGPOJNKBBA()
	{
		if (KGJLECLDEAA)
		{
			return false;
		}
		if (!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RInt))
		{
			return false;
		}
		_ = SystemInfo.graphicsDeviceType;
		_ = 16;
		return false;
	}

	public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
	{
		WaterSystem waterSystem = LGAKJCFHAAN.DBDKDPLJKEF();
		CommandBuffer commandBuffer = CommandBufferPool.Get(NPKCJGLOBCL);
		commandBuffer.Clear();
		int num = KAJDJECDIJM / 8;
		int num2 = CBFHJJKFJKA / 8;
		int threadGroupsZ = 1;
		commandBuffer.SetComputeVectorParam(HBDHEOANKFB, Shader.PropertyToID("_RTSize"), new Vector2(KAJDJECDIJM, CBFHJJKFJKA));
		commandBuffer.SetComputeFloatParam(HBDHEOANKFB, Shader.PropertyToID("_HorizontalPlaneHeightWS"), waterSystem.transform.position.y);
		commandBuffer.SetComputeFloatParam(HBDHEOANKFB, Shader.PropertyToID("_DepthHolesFillDistance"), waterSystem.SSR_DepthHolesFillDistance);
		Camera camera = GJCEDKMLBNI.cameraData.camera;
		Matrix4x4 val = GL.GetGPUProjectionMatrix(camera.projectionMatrix, renderIntoTexture: true) * camera.worldToCameraMatrix;
		commandBuffer.SetComputeMatrixParam(HBDHEOANKFB, "_VPMatrix", val);
		if (IDGPOJNKBBA())
		{
			ConfigureTarget(JNPLALGHIGI.MNNBGKPBAKA);
			int kernelIndex = HBDHEOANKFB.FindKernel("NonMobilePathClear");
			commandBuffer.SetComputeTextureParam(HBDHEOANKFB, kernelIndex, "HashRT", AHHCCEBHBPB.MNNBGKPBAKA);
			commandBuffer.SetComputeTextureParam(HBDHEOANKFB, kernelIndex, "ColorRT", JNPLALGHIGI.MNNBGKPBAKA);
			commandBuffer.DispatchCompute(HBDHEOANKFB, kernelIndex, num, num2, threadGroupsZ);
			int kernelIndex2 = HBDHEOANKFB.FindKernel("NonMobilePathRenderHashRT");
			commandBuffer.SetComputeTextureParam(HBDHEOANKFB, kernelIndex2, "HashRT", AHHCCEBHBPB.MNNBGKPBAKA);
			commandBuffer.SetComputeTextureParam(HBDHEOANKFB, kernelIndex2, "ColorRT", JNPLALGHIGI.MNNBGKPBAKA);
			commandBuffer.SetComputeTextureParam(HBDHEOANKFB, kernelIndex2, "_CameraDepthTexture", new RenderTargetIdentifier("_CameraDepthTexture"));
			commandBuffer.DispatchCompute(HBDHEOANKFB, kernelIndex2, num, num2, threadGroupsZ);
			int kernelIndex3 = HBDHEOANKFB.FindKernel("NonMobilePathResolveColorRT");
			commandBuffer.SetComputeTextureParam(HBDHEOANKFB, kernelIndex3, "_CameraColorTexture", new RenderTargetIdentifier("_CameraColorTexture"));
			commandBuffer.SetComputeTextureParam(HBDHEOANKFB, kernelIndex3, "ColorRT", JNPLALGHIGI.MNNBGKPBAKA);
			commandBuffer.SetComputeTextureParam(HBDHEOANKFB, kernelIndex3, "HashRT", AHHCCEBHBPB.MNNBGKPBAKA);
			commandBuffer.DispatchCompute(HBDHEOANKFB, kernelIndex3, num, num2, threadGroupsZ);
		}
		else
		{
			ConfigureTarget(JNPLALGHIGI.MNNBGKPBAKA);
			int kernelIndex4 = HBDHEOANKFB.FindKernel("MobilePathSinglePassColorRTDirectResolve");
			commandBuffer.SetComputeTextureParam(HBDHEOANKFB, kernelIndex4, "ColorRT", JNPLALGHIGI.MNNBGKPBAKA);
			commandBuffer.SetComputeTextureParam(HBDHEOANKFB, kernelIndex4, "PosWSyRT", AHHCCEBHBPB.MNNBGKPBAKA);
			commandBuffer.SetComputeTextureParam(HBDHEOANKFB, kernelIndex4, "_CameraColorTexture", new RenderTargetIdentifier("_CameraColorTexture"));
			commandBuffer.SetComputeTextureParam(HBDHEOANKFB, kernelIndex4, "_CameraDepthTexture", new RenderTargetIdentifier("_CameraDepthTexture"));
			commandBuffer.DispatchCompute(HBDHEOANKFB, kernelIndex4, num, num2, threadGroupsZ);
			int kernelIndex5 = HBDHEOANKFB.FindKernel("FillHoles");
			commandBuffer.SetComputeTextureParam(HBDHEOANKFB, kernelIndex5, "ColorRT", JNPLALGHIGI.MNNBGKPBAKA);
			commandBuffer.SetComputeTextureParam(HBDHEOANKFB, kernelIndex5, "PackedDataRT", AHHCCEBHBPB.MNNBGKPBAKA);
			commandBuffer.DispatchCompute(HBDHEOANKFB, kernelIndex5, Mathf.CeilToInt((float)num / 2f), Mathf.CeilToInt((float)num2 / 2f), threadGroupsZ);
		}
		commandBuffer.SetGlobalTexture("KW_ScreenSpaceReflectionTex", JNPLALGHIGI.MNNBGKPBAKA);
		LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		CommandBufferPool.Release(commandBuffer);
	}

	public override void Configure(CommandBuffer FJIJPJEHALB, RenderTextureDescriptor DMJNMCJOIGK)
	{
		KAJDJECDIJM = GJLDBFFJMPD(DMJNMCJOIGK.width, DMJNMCJOIGK.height);
		CBFHJJKFJKA = JOHGJODGCLE(DMJNMCJOIGK.height);
		bool isPlaying = Application.isPlaying;
		JNPLALGHIGI = new FBLGOECNBDG.AJCBCAJMDHC(FJIJPJEHALB, "KW_ScreenSpaceReflectionRenderPass._reflectionRT", KAJDJECDIJM, CBFHJJKFJKA, 0, RenderTextureFormat.ARGBHalf, LGOKOBCIFAK: true, FilterMode.Bilinear, GPJGLHDDLHG: true, isPlaying);
		AHHCCEBHBPB = new FBLGOECNBDG.AJCBCAJMDHC(FJIJPJEHALB, "KW_ScreenSpaceReflectionRenderPass._reflectionHash", KAJDJECDIJM, CBFHJJKFJKA, 0, IDGPOJNKBBA() ? RenderTextureFormat.RInt : RenderTextureFormat.RFloat, LGOKOBCIFAK: true, FilterMode.Bilinear, GPJGLHDDLHG: true);
		if (HBDHEOANKFB == null)
		{
			HBDHEOANKFB = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<ComputeShader>("Assets/ShaderLab/GF2URP/WaterSystem/URP/SSPR_Projection_URP.compute");
		}
	}

	public override void FrameCleanup(CommandBuffer FJIJPJEHALB)
	{
		FJIJPJEHALB.ReleaseTemporaryRT(JNPLALGHIGI.IHCHOJFOAAJ);
		FJIJPJEHALB.ReleaseTemporaryRT(AHHCCEBHBPB.IHCHOJFOAAJ);
	}

	private int GJLDBFFJMPD(int FGCMPAFPBJP, int KLCPEBDGJAM)
	{
		float num = (float)FGCMPAFPBJP / (float)KLCPEBDGJAM;
		return Mathf.CeilToInt((float)JOHGJODGCLE(KLCPEBDGJAM) * num / 8f) * 8;
	}

	public void EKAFLOPAEEJ()
	{
		WaterSystem waterSystem = LGAKJCFHAAN.DBDKDPLJKEF();
		CFFHLJJNCAM = waterSystem.ReflectionTextureScale;
	}
}
