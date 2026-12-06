using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ENPLACGGBHP : ScriptableRenderPass
{
	private SortingCriteria JHOOMPDIGFP;

	private Material PJFHMDAJACC;

	private FilteringSettings HMLIEPABCFM;

	private RenderStateBlock BCFIEACIOFG;

	private List<ShaderTagId> LFDEFBCALPC = new List<ShaderTagId>
	{
		new ShaderTagId("UniversalForward"),
		new ShaderTagId("SRPDefaultUnlit"),
		new ShaderTagId("GFCharForward"),
		new ShaderTagId("GFCharHairTransE"),
		new ShaderTagId("GFCharHairTrans"),
		new ShaderTagId("GFCharTransAdd"),
		new ShaderTagId("GFOutline")
	};

	private List<ShaderTagId> BOIIMLAINEN = new List<ShaderTagId>
	{
		new ShaderTagId("UniversalForward"),
		new ShaderTagId("SRPDefaultUnlit"),
		new ShaderTagId("RGBSeparateR"),
		new ShaderTagId("RGBSeparateG"),
		new ShaderTagId("RGBSeparateB"),
		new ShaderTagId("ObjTransOutline"),
		new ShaderTagId("GFCharTransBack")
	};

	public ENPLACGGBHP(SortingCriteria IBKDFJHFAJC, RenderQueueRange HHLIIKLJDJC, Material GIMEOCGOEAA)
	{
		JHOOMPDIGFP = IBKDFJHFAJC;
		PJFHMDAJACC = GIMEOCGOEAA;
		HMLIEPABCFM = new FilteringSettings(HHLIIKLJDJC);
		BCFIEACIOFG = new RenderStateBlock(RenderStateMask.Nothing);
	}

	public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
	{
		bool flag = HMLIEPABCFM.renderQueueRange == RenderQueueRange.opaque;
		DrawingSettings drawingSettings = CreateDrawingSettings(flag ? LFDEFBCALPC : BOIIMLAINEN, ref GJCEDKMLBNI, JHOOMPDIGFP);
		if (!GJCEDKMLBNI.cameraData.isSceneViewCamera)
		{
			drawingSettings.overrideMaterial = PJFHMDAJACC;
		}
		string name = (flag ? "Overdraw Opaque Render Pass" : "Overdraw Transparent Render Pass");
		CommandBuffer commandBuffer = CommandBufferPool.Get(name);
		ProfilingSampler sampler = new ProfilingSampler(name);
		using (new ProfilingScope(commandBuffer, sampler))
		{
			LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			LBAGFFMFJLC.DrawRenderers(GJCEDKMLBNI.cullResults, ref drawingSettings, ref HMLIEPABCFM, ref BCFIEACIOFG);
		}
		LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}
}
