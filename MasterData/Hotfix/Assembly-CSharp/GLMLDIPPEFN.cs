using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class GLMLDIPPEFN : ScriptableRenderPass
{
	private RenderTargetHandle OMJECEGBMFL;

	private CommandBuffer BECKALBDEEP;

	private ComputeShader KMJHAEAKAKA;

	private ComputeBuffer KLMPOPAKMCF;

	private ComputeBuffer DNFBAEOAKJI;

	private int[] OPNMFNJGDBN;

	private int[] OEDMLILHDPN;

	private int[] OIHEBFFCMIC;

	private long NNDOFCJMPIJ;

	private long MJIKEGFNGDG;

	private float BBOOJKMAPMM = 1f;

	private const int PNLOOAHCJEM = 32;

	private const int HGHLNGKKOGM = 128;

	private const int IDHLALAOHHP = 16384;

	public GLMLDIPPEFN(RenderTargetHandle EBDHNCEOOKJ)
	{
		OMJECEGBMFL = EBDHNCEOOKJ;
		renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
		BECKALBDEEP = CommandBufferPool.Get("Overdraw Calculator Pass");
		KMJHAEAKAKA = Resources.Load<ComputeShader>("OverdrawCalculator");
		OPNMFNJGDBN = new int[16384];
		for (int i = 0; i < OPNMFNJGDBN.Length; i++)
		{
			OPNMFNJGDBN[i] = 0;
		}
		OEDMLILHDPN = new int[16384];
		OIHEBFFCMIC = new int[16384];
		KLMPOPAKMCF = new ComputeBuffer(OEDMLILHDPN.Length, 4);
		DNFBAEOAKJI = new ComputeBuffer(OIHEBFFCMIC.Length, 4);
	}

	public float FFJAPMOKCHA()
	{
		return BBOOJKMAPMM;
	}

	public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
	{
		RenderTextureDescriptor cameraTargetDescriptor = GJCEDKMLBNI.cameraData.cameraTargetDescriptor;
		ProfilingSampler sampler = new ProfilingSampler("Overdraw Calculator");
		using (new ProfilingScope(BECKALBDEEP, sampler))
		{
			BECKALBDEEP.Clear();
			KLMPOPAKMCF.GetData(OEDMLILHDPN);
			DNFBAEOAKJI.GetData(OIHEBFFCMIC);
			KLMPOPAKMCF.SetData(OPNMFNJGDBN);
			DNFBAEOAKJI.SetData(OPNMFNJGDBN);
			int kernelIndex = KMJHAEAKAKA.FindKernel("CSMain");
			BECKALBDEEP.SetComputeIntParam(KMJHAEAKAKA, "BufferSizeX", 128);
			BECKALBDEEP.SetComputeTextureParam(KMJHAEAKAKA, kernelIndex, "Overdraw", OMJECEGBMFL.Identifier());
			BECKALBDEEP.SetComputeBufferParam(KMJHAEAKAKA, kernelIndex, "Cover", KLMPOPAKMCF);
			BECKALBDEEP.SetComputeBufferParam(KMJHAEAKAKA, kernelIndex, "Fragments", DNFBAEOAKJI);
			int threadGroupsX = cameraTargetDescriptor.width / 32;
			int threadGroupsY = cameraTargetDescriptor.height / 32;
			BECKALBDEEP.DispatchCompute(KMJHAEAKAKA, kernelIndex, threadGroupsX, threadGroupsY, 1);
			LBAGFFMFJLC.ExecuteCommandBuffer(BECKALBDEEP);
		}
		NNDOFCJMPIJ = 0L;
		MJIKEGFNGDG = 0L;
		for (int i = 0; i < OIHEBFFCMIC.Length; i++)
		{
			NNDOFCJMPIJ += OEDMLILHDPN[i];
			MJIKEGFNGDG += OIHEBFFCMIC[i];
		}
		BBOOJKMAPMM = Mathf.Max(1f, (float)MJIKEGFNGDG / (float)NNDOFCJMPIJ);
	}
}
