using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace VolumetricFogAndMist2;

public class DepthRenderPrePassFeature : ScriptableRendererFeature
{
	public class HLKFFOOBNMD : ScriptableRenderPass
	{
		private const string EPKFDIEHLKL = "CustomDepthPrePass";

		private const string MEEEFCDODHF = "VF2_DEPTH_PREPASS";

		public static int BJEEFAMCJLI;

		private FilteringSettings EDBMPPBLIGN;

		private List<ShaderTagId> BJPIKKDIEBG = new List<ShaderTagId>();

		private RenderTargetHandle OCEIAFMMEAL;

		private Material NNLCMFILCBA;

		private void FANKBOKFOJC()
		{
			if (BJEEFAMCJLI != 0)
			{
				Shader.EnableKeyword("VF2_DEPTH_PREPASS");
			}
			else
			{
				Shader.DisableKeyword("VF2_DEPTH_PREPASS");
			}
		}

		public override void Configure(CommandBuffer FJIJPJEHALB, RenderTextureDescriptor DMJNMCJOIGK)
		{
			if (BJEEFAMCJLI != EDBMPPBLIGN.layerMask)
			{
				EDBMPPBLIGN = new FilteringSettings(RenderQueueRange.transparent, BJEEFAMCJLI);
				FANKBOKFOJC();
			}
			RenderTextureDescriptor desc = DMJNMCJOIGK;
			desc.colorFormat = RenderTextureFormat.Depth;
			desc.depthBufferBits = 32;
			desc.msaaSamples = 1;
			FJIJPJEHALB.GetTemporaryRT(OCEIAFMMEAL.id, desc, FilterMode.Point);
			FJIJPJEHALB.SetGlobalTexture("_CustomDepthTexture", OCEIAFMMEAL.Identifier());
			ConfigureTarget(OCEIAFMMEAL.Identifier());
			ConfigureClear(ClearFlag.All, Color.black);
		}

		public HLKFFOOBNMD()
		{
			OCEIAFMMEAL.Init("_CustomDepthTexture");
			BJPIKKDIEBG.Add(new ShaderTagId("SRPDefaultUnlit"));
			BJPIKKDIEBG.Add(new ShaderTagId("UniversalForward"));
			BJPIKKDIEBG.Add(new ShaderTagId("LightweightForward"));
			EDBMPPBLIGN = new FilteringSettings(RenderQueueRange.transparent, 0);
			Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
			if (shader != null)
			{
				NNLCMFILCBA = new Material(shader);
			}
			FANKBOKFOJC();
		}

		public override void FrameCleanup(CommandBuffer FJIJPJEHALB)
		{
			FJIJPJEHALB?.ReleaseTemporaryRT(OCEIAFMMEAL.id);
		}

		public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
		{
			if (BJEEFAMCJLI != 0)
			{
				CommandBuffer commandBuffer = CommandBufferPool.Get("CustomDepthPrePass");
				LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				SortingCriteria sortingCriteria = SortingCriteria.CommonTransparent;
				DrawingSettings drawingSettings = CreateDrawingSettings(BJPIKKDIEBG, ref GJCEDKMLBNI, sortingCriteria);
				drawingSettings.perObjectData = PerObjectData.None;
				drawingSettings.overrideMaterial = NNLCMFILCBA;
				LBAGFFMFJLC.DrawRenderers(GJCEDKMLBNI.cullResults, ref drawingSettings, ref EDBMPPBLIGN);
				LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
				CommandBufferPool.Release(commandBuffer);
			}
		}
	}

	private HLKFFOOBNMD m_ScriptablePass;

	public static bool installed;

	public override void Create()
	{
		m_ScriptablePass = new HLKFFOOBNMD
		{
			renderPassEvent = RenderPassEvent.AfterRenderingOpaques
		};
	}

	private void OnDestroy()
	{
		installed = false;
	}

	public override void AddRenderPasses(ScriptableRenderer PIKMELFJMGI, ref RenderingData GJCEDKMLBNI)
	{
		installed = true;
		PIKMELFJMGI.EnqueuePass(m_ScriptablePass);
	}
}
