using System.Threading.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class VTRenderPagePass : ScriptableRenderPass
{
	public static ConcurrentQueue<PageTexture> LoadedData;

	private Texture2DArray[] m_Tex2DArrays;

	private ProfilingSampler m_ProfilerTag;

	public static RenderTexture m_PageRTUsed;

	public static bool HasAdded;

	private Material m_RenderPageMaterial;

	private readonly int m_NewPageNumID = Shader.PropertyToID("_NewPageNum");

	private readonly int m_NewPageDataID = Shader.PropertyToID("_NewPageData");

	private Vector4[] m_NewPageData;

	public VTRenderPagePass(RenderPassEvent evt, int width, int height, int arrayLength, int layerNum, int pageRTSize)
	{
		m_Tex2DArrays = new Texture2DArray[layerNum];
		m_ProfilerTag = new ProfilingSampler("VTRenderPagePass");
		for (int i = 0; i < layerNum; i++)
		{
			m_Tex2DArrays[i] = new Texture2DArray(width, height, arrayLength, TextureFormat.ASTC_6x6, mipChain: false);
		}
		m_PageRTUsed = new RenderTexture(pageRTSize, pageRTSize, 0, RenderTextureFormat.ARGBHalf);
		m_PageRTUsed.filterMode = FilterMode.Point;
		m_PageRTUsed.useMipMap = false;
		Shader.SetGlobalTexture("_MainTextureArray", m_Tex2DArrays[0]);
		Shader.SetGlobalTexture("_PageTex", m_PageRTUsed);
		m_RenderPageMaterial = new Material(Shader.Find("TerrainVT/Shader_RenderPageTexture"));
		m_RenderPageMaterial.SetTexture("_MainTex", m_PageRTUsed);
		m_RenderPageMaterial.SetInt("_AllTileNum", pageRTSize);
		m_NewPageData = new Vector4[4];
		LoadedData = new ConcurrentQueue<PageTexture>();
		renderPassEvent = evt;
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get();
		using (new ProfilingScope(commandBuffer, m_ProfilerTag))
		{
			int num = 0;
			for (int i = 0; i < 4; i++)
			{
				if (!LoadedData.TryDequeue(out var value))
				{
					break;
				}
				for (int j = 0; j < m_Tex2DArrays.Length; j++)
				{
					num++;
					commandBuffer.CopyTexture(value.Textures[j], 0, 0, m_Tex2DArrays[j], value.Index, 0);
				}
				m_NewPageData[i] = new Vector4(value.ZeroX, value.ZeroY, value.Size, value.normalizeIndex);
			}
			if (num > 0)
			{
				m_RenderPageMaterial.SetVectorArray(m_NewPageDataID, m_NewPageData);
				m_RenderPageMaterial.SetInt(m_NewPageNumID, num);
				commandBuffer.SetRenderTarget(m_PageRTUsed, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
				commandBuffer.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
				commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, m_RenderPageMaterial);
			}
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
		HasAdded = false;
	}
}
