using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class KHEODGOBDML : ScriptableRenderPass
{
	private ShaderTagId FMJLHOOLLBD;

	private ShaderTagId FBOKMFHGLNC;

	private FilteringSettings EDBMPPBLIGN;

	private float FPJCBOLGABG;

	private float JKJBHBPHLOA;

	private float GBGAIJPJCDJ;

	private Material PLHNDNAFKGP;

	private RenderTargetHandle OOBJPELFILM;

	private RenderTargetHandle OFEKGCBDNMJ;

	public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
	{
		Camera camera = GJCEDKMLBNI.cameraData.camera;
		Vector3 vector = -camera.transform.forward;
		CommandBuffer commandBuffer = CommandBufferPool.Get("Dual Shadow Map Render Pass");
		RenderTextureDescriptor cameraTargetDescriptor = GJCEDKMLBNI.cameraData.cameraTargetDescriptor;
		cameraTargetDescriptor.colorFormat = RenderTextureFormat.Depth;
		cameraTargetDescriptor.depthBufferBits = 24;
		cameraTargetDescriptor.msaaSamples = 1;
		commandBuffer.GetTemporaryRT(OOBJPELFILM.id, cameraTargetDescriptor, FilterMode.Point);
		commandBuffer.GetTemporaryRT(OFEKGCBDNMJ.id, cameraTargetDescriptor, FilterMode.Point);
		commandBuffer.SetGlobalTexture("_DualDepthTexture1", OOBJPELFILM.Identifier());
		commandBuffer.SetGlobalTexture("_DualDepthTexture2", OFEKGCBDNMJ.Identifier());
		commandBuffer.SetGlobalVector("_LightDirection", new Vector4(vector.x, vector.y, vector.z, 0f));
		commandBuffer.SetGlobalVector("_ShadowBias", KBJMJFOPEHC(camera.projectionMatrix, FPJCBOLGABG, JKJBHBPHLOA, GBGAIJPJCDJ, GDBLMOOAINA: false));
		commandBuffer.SetRenderTarget(OOBJPELFILM.Identifier());
		commandBuffer.ClearRenderTarget(clearDepth: true, clearColor: true, clearColor);
		LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		DrawingSettings drawingSettings = CreateDrawingSettings(FMJLHOOLLBD, ref GJCEDKMLBNI, GJCEDKMLBNI.cameraData.defaultOpaqueSortFlags);
		drawingSettings.perObjectData = PerObjectData.None;
		if (PLHNDNAFKGP != null)
		{
			drawingSettings.overrideMaterial = PLHNDNAFKGP;
			drawingSettings.overrideMaterialPassIndex = 1;
		}
		LBAGFFMFJLC.DrawRenderers(GJCEDKMLBNI.cullResults, ref drawingSettings, ref EDBMPPBLIGN);
		commandBuffer.SetRenderTarget(OFEKGCBDNMJ.Identifier());
		commandBuffer.ClearRenderTarget(clearDepth: true, clearColor: true, clearColor);
		LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		DrawingSettings drawingSettings2 = CreateDrawingSettings(FBOKMFHGLNC, ref GJCEDKMLBNI, GJCEDKMLBNI.cameraData.defaultOpaqueSortFlags);
		drawingSettings2.perObjectData = PerObjectData.None;
		if (PLHNDNAFKGP != null)
		{
			drawingSettings2.overrideMaterial = PLHNDNAFKGP;
			drawingSettings2.overrideMaterialPassIndex = 2;
		}
		LBAGFFMFJLC.DrawRenderers(GJCEDKMLBNI.cullResults, ref drawingSettings2, ref EDBMPPBLIGN);
		CommandBufferPool.Release(commandBuffer);
	}

	private Matrix4x4 ILDKBKLLKNM(Vector3[] DHABCBGKOMO)
	{
		int num = 0;
		for (int i = 1; i < 3; i++)
		{
			if (DHABCBGKOMO[i].magnitude > DHABCBGKOMO[num].magnitude)
			{
				num = i;
			}
		}
		Vector3[] array = new Vector3[3]
		{
			DHABCBGKOMO[0],
			default,
			default
		};
		for (int j = 0; j < 2; j++)
		{
			Vector3 zero = Vector3.zero;
			int index = ((j >= num) ? (j + 1) : j);
			zero.set_Item(index, 1f);
			array[j + 1] = (zero - DHABCBGKOMO[0] * Vector3.Dot(zero, DHABCBGKOMO[0])).normalized;
		}
		if (Vector3.Dot(Vector3.Cross(array[2], array[0]), array[1]) < 0f)
		{
			array[1] = -array[1];
		}
		return new Matrix4x4(new Vector4(array[0].x, array[0].y, array[0].z, 0f), new Vector4(array[1].x, array[1].y, array[1].z, 0f), new Vector4(array[2].x, array[2].y, array[2].z, 0f), new Vector4(0f, 0f, 0f, 1f));
	}

	public override void FrameCleanup(CommandBuffer FJIJPJEHALB)
	{
		FJIJPJEHALB.ReleaseTemporaryRT(OOBJPELFILM.id);
		FJIJPJEHALB.ReleaseTemporaryRT(OFEKGCBDNMJ.id);
	}

	public KHEODGOBDML(LayerMask BJEEFAMCJLI, float DCNCFAJCECO, float DNLBNAHDOAC, float GGHBABNPGJC, Material EHDBLCOKLBN)
	{
		FMJLHOOLLBD = new ShaderTagId("SSTShadowCaster");
		FBOKMFHGLNC = new ShaderTagId("DualShadowCaster");
		EDBMPPBLIGN = new FilteringSettings(RenderQueueRange.opaque, BJEEFAMCJLI);
		FPJCBOLGABG = DCNCFAJCECO;
		JKJBHBPHLOA = DNLBNAHDOAC;
		GBGAIJPJCDJ = GGHBABNPGJC;
		PLHNDNAFKGP = EHDBLCOKLBN;
		OOBJPELFILM.Init("_DualDepthTexture1");
		OFEKGCBDNMJ.Init("_DualDepthTexture2");
	}

	public Vector4 KBJMJFOPEHC(Matrix4x4 ECHDABBNOOO, float DCNCFAJCECO, float DNLBNAHDOAC, float GGHBABNPGJC, bool GDBLMOOAINA)
	{
		float num = 2f / ECHDABBNOOO.m00 / DCNCFAJCECO;
		DNLBNAHDOAC = (0f - DNLBNAHDOAC) * num;
		GGHBABNPGJC = (0f - GGHBABNPGJC) * num;
		if (GDBLMOOAINA)
		{
			DNLBNAHDOAC *= 2.5f;
			GGHBABNPGJC *= 2.5f;
		}
		return new Vector4(DNLBNAHDOAC, GGHBABNPGJC, 0f, 0f);
	}
}
