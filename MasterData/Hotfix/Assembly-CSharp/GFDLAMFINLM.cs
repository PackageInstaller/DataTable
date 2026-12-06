using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class GFDLAMFINLM : ScriptableRenderPass
{
	public bool HNPJIALBMIN = true;

	private static GFDLAMFINLM HIBKCGELMJI;

	private int MHDJPLAIOPF = 2048;

	private float JKJBHBPHLOA = 1f;

	private RenderTargetHandle NKOLJOJMDND;

	private Transform CMPKMJFCKJD;

	private float LFEPIMPAENN = 1.5f;

	private Transform ENJPIBJLPMO;

	private LayerMask MEDEAHFHCGD;

	private Material JFHODMIFPNM;

	private static readonly int BFNKLJBEKCN = Shader.PropertyToID("_CharShadowOffset");

	public static GFDLAMFINLM IMEHFOJFKKB => HIBKCGELMJI;

	public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
	{
		NPOFNCBCBEF(LBAGFFMFJLC, GJCEDKMLBNI);
	}

	public override void FrameCleanup(CommandBuffer FJIJPJEHALB)
	{
		FJIJPJEHALB.ReleaseTemporaryRT(NKOLJOJMDND.id);
	}

	public override void Configure(CommandBuffer FJIJPJEHALB, RenderTextureDescriptor DMJNMCJOIGK)
	{
		NKNEIOMHCII();
		if (JEKKLONAJKK())
		{
			FJIJPJEHALB.GetTemporaryRT(desc: new RenderTextureDescriptor(MHDJPLAIOPF, MHDJPLAIOPF, RenderTextureFormat.Shadowmap, 16), nameID: NKOLJOJMDND.id, filter: FilterMode.Bilinear);
			FJIJPJEHALB.SetGlobalTexture("_ToonCharSelfShadowMapRT", NKOLJOJMDND.Identifier());
			ConfigureTarget(NKOLJOJMDND.Identifier());
			ConfigureClear(ClearFlag.Depth, Color.black);
		}
	}

	private void NPOFNCBCBEF(ScriptableRenderContext LBAGFFMFJLC, RenderingData GJCEDKMLBNI)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get("RenderCharSelfShadowMap");
		if (JEKKLONAJKK())
		{
			Camera camera = GJCEDKMLBNI.cameraData.camera;
			Vector3 position = CMPKMJFCKJD.position;
			Matrix4x4 matrix4x = Matrix4x4.TRS(position - ENJPIBJLPMO.forward * LFEPIMPAENN, Quaternion.identity, new Vector3(1f, 1f, -1f)) * ENJPIBJLPMO.worldToLocalMatrix;
			Vector3 vector = (Matrix4x4.Scale(new Vector3(1f, 1f, -1f)) * matrix4x).MultiplyPoint(position);
			float left = vector.x - LFEPIMPAENN;
			float right = vector.x + LFEPIMPAENN;
			float bottom = vector.y - LFEPIMPAENN;
			float top = vector.y + LFEPIMPAENN;
			float zNear = vector.z - LFEPIMPAENN;
			float zFar = vector.z + LFEPIMPAENN;
			Matrix4x4 proj = Matrix4x4.Ortho(left, right, bottom, top, zNear, zFar);
			commandBuffer.SetViewProjectionMatrices(matrix4x, proj);
			LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
			ShaderTagId shaderTagId = new ShaderTagId("ShadowCaster");
			DrawingSettings drawingSettings = CreateDrawingSettings(shaderTagId, ref GJCEDKMLBNI, SortingCriteria.CommonOpaque);
			FilteringSettings filteringSettings = new FilteringSettings(RenderQueueRange.opaque, MEDEAHFHCGD);
			LBAGFFMFJLC.DrawRenderers(GJCEDKMLBNI.cullResults, ref drawingSettings, ref filteringSettings);
			commandBuffer.Clear();
			commandBuffer.SetViewProjectionMatrices(camera.worldToCameraMatrix, camera.projectionMatrix);
			commandBuffer.SetGlobalTexture(NKOLJOJMDND.id, new RenderTargetIdentifier(NKOLJOJMDND.id));
			LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			Matrix4x4 value = GL.GetGPUProjectionMatrix(proj, renderIntoTexture: true) * matrix4x;
			commandBuffer.SetGlobalFloat(BFNKLJBEKCN, 0f);
			commandBuffer.SetGlobalMatrix("_ToonSelfShadowWorldToClip", value);
			commandBuffer.SetGlobalVector("_ToonSelfShadowParam", new Vector4(1f / (float)MHDJPLAIOPF, 1f / (float)MHDJPLAIOPF, MHDJPLAIOPF, MHDJPLAIOPF));
			commandBuffer.SetGlobalFloat("_ToonSelfShadowDepthBias", JKJBHBPHLOA * 0.005f);
			UniversalRenderPipelineAsset universalRenderPipelineAsset = (UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset;
			commandBuffer.SetGlobalFloat(BFNKLJBEKCN, 0.7f / universalRenderPipelineAsset.shadowDistance);
		}
		commandBuffer.SetGlobalInt("_ToonReceiveSelfShadow", HNPJIALBMIN ? 1 : 0);
		LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	private bool JEKKLONAJKK()
	{
		if (HNPJIALBMIN && CMPKMJFCKJD != null)
		{
			return ENJPIBJLPMO != null;
		}
		return false;
	}

	public GFDLAMFINLM()
	{
		HIBKCGELMJI = this;
		NKOLJOJMDND = default;
		NKOLJOJMDND.Init("_ToonCharSelfShadowMapRT");
	}

	private void NKNEIOMHCII()
	{
		MHDJPLAIOPF = Singleton<LMKBKKJGADD>.Instance.BMEAHKHMPPF;
		CMPKMJFCKJD = Singleton<LMKBKKJGADD>.Instance.KABOOAPMLON;
		ENJPIBJLPMO = Singleton<LMKBKKJGADD>.Instance.KJJLCHAONHG;
		LFEPIMPAENN = Singleton<LMKBKKJGADD>.Instance.NODCBLPLCPH;
		MEDEAHFHCGD = Singleton<LMKBKKJGADD>.Instance.DNMDGHJFAMB;
		JKJBHBPHLOA = Singleton<LMKBKKJGADD>.Instance.NJNJAOOHACN;
	}
}
