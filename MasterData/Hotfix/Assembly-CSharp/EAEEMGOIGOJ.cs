using SceneProfiler.Overdraw.Runtime;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class EAEEMGOIGOJ : ScriptableRenderer
{
	private ENPLACGGBHP OADDCBAIION;

	private ENPLACGGBHP MGHGNFHMHCG;

	private GLMLDIPPEFN JGODGGJFNFD;

	private OHJAIHPDJBD PADHBIBIIIK;

	private RenderTargetHandle BHKPHIHKBFG;

	private RenderTargetHandle HMAAAGDJGDL;

	private RenderTargetHandle IEOFEIPHFDC;

	private int JGHCNLAGMFK = 32;

	public override void Setup(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
	{
		HMAAAGDJGDL = BHKPHIHKBFG;
		IEOFEIPHFDC = RenderTargetHandle.CameraTarget;
		IDLGDNAFDIL(LBAGFFMFJLC, ref GJCEDKMLBNI.cameraData.cameraTargetDescriptor);
		ConfigureCameraTarget(HMAAAGDJGDL.Identifier(), IEOFEIPHFDC.Identifier());
		EnqueuePass(OADDCBAIION);
		EnqueuePass(MGHGNFHMHCG);
		EnqueuePass(JGODGGJFNFD);
		EnqueuePass(PADHBIBIIIK);
	}

	public float FFJAPMOKCHA()
	{
		if (JGODGGJFNFD != null)
		{
			return JGODGGJFNFD.FFJAPMOKCHA();
		}
		return 1f;
	}

	private void IDLGDNAFDIL(ScriptableRenderContext LBAGFFMFJLC, ref RenderTextureDescriptor PIJAIFNMPPK)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get();
		ProfilingSampler sampler = new ProfilingSampler("Create Camera Render Target");
		using (new ProfilingScope(commandBuffer, sampler))
		{
			bool flag = IEOFEIPHFDC == RenderTargetHandle.CameraTarget;
			RenderTextureDescriptor desc = PIJAIFNMPPK;
			desc.useMipMap = false;
			desc.autoGenerateMips = false;
			desc.depthBufferBits = (flag ? JGHCNLAGMFK : 0);
			commandBuffer.GetTemporaryRT(HMAAAGDJGDL.id, desc, FilterMode.Bilinear);
			RenderTextureDescriptor desc2 = PIJAIFNMPPK;
			desc2.useMipMap = false;
			desc2.autoGenerateMips = false;
			desc2.colorFormat = RenderTextureFormat.Depth;
			desc2.depthBufferBits = JGHCNLAGMFK;
			commandBuffer.GetTemporaryRT(IEOFEIPHFDC.id, desc2, FilterMode.Point);
		}
		LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	public override void FinishRendering(CommandBuffer FJIJPJEHALB)
	{
		if (HMAAAGDJGDL != RenderTargetHandle.CameraTarget)
		{
			FJIJPJEHALB.ReleaseTemporaryRT(HMAAAGDJGDL.id);
			HMAAAGDJGDL = RenderTargetHandle.CameraTarget;
		}
		if (IEOFEIPHFDC != RenderTargetHandle.CameraTarget)
		{
			FJIJPJEHALB.ReleaseTemporaryRT(IEOFEIPHFDC.id);
			IEOFEIPHFDC = RenderTargetHandle.CameraTarget;
		}
	}

	private void ICMIKDIKMMN(ScriptableRenderContext LBAGFFMFJLC, ref CameraData PGNGAOJMPEF)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get("Set Render Target");
		CoreUtils.SetRenderTarget(commandBuffer, HMAAAGDJGDL.Identifier(), RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare, IEOFEIPHFDC.Identifier(), RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare, ClearFlag.All, Color.black);
		LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		CommandBufferPool.Release(commandBuffer);
	}

	public EAEEMGOIGOJ(ScriptableRendererData DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
		BHKPHIHKBFG.Init("_OverdrawAttachment");
		OADDCBAIION = new ENPLACGGBHP(SortingCriteria.CommonOpaque, RenderQueueRange.opaque, (DMLAAAJAFLL as OverdrawRendererData).OverdrawOpaque);
		MGHGNFHMHCG = new ENPLACGGBHP(SortingCriteria.CommonTransparent, RenderQueueRange.transparent, (DMLAAAJAFLL as OverdrawRendererData).OverdrawTransparent);
		JGODGGJFNFD = new GLMLDIPPEFN(BHKPHIHKBFG);
		PADHBIBIIIK = new OHJAIHPDJBD(BHKPHIHKBFG, RenderTargetHandle.CameraTarget);
	}
}
