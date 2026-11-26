using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

public class VTBlitITDemo : MonoBehaviour
{
	public Material TargetMaterial;

	public MeshFilter TargetFilter;

	public string PropertyName = "_MatrixParam";

	public int IndexX;

	public int IndexY;

	public bool TriggerCalculate;

	public bool TriggerBlit;

	public Vector4 Params;

	[Header("IT")]
	public Shader BlitShader;

	public int TexSize = 32;

	public RenderTexture IndirectionTex;

	public int PageMip;

	public int MipLevel;

	private Material renderPageMat;

	private Vector4[] renderPageData;

	private Matrix4x4[] renderPageTBS;

	private static readonly int _VirtualTextureUVTransform = Shader.PropertyToID("_VirtualTextureUVTransform");

	private void DoCalculate()
	{
		int num = IndirectionTex.width >> MipLevel;
		float num2 = 1f / (float)num;
		float num3 = (float)IndexX * num2;
		float num4 = (float)IndexY * num2;
		float num5 = num2 * 0.5f;
		num3 += num5;
		num4 += num5;
		num3 = num3 * 2f - 1f;
		num4 = num4 * 2f - 1f;
		Params.Set(num2, num2, num3, num4);
		TargetMaterial.SetVector(PropertyName, Params);
		ref Matrix4x4 reference = ref renderPageTBS[0];
		reference.m03 = num3;
		reference.m13 = num4;
		reference.m00 = num2;
		reference.m11 = num2;
	}

	private void Init()
	{
		TargetFilter.mesh = VTUtils.fullscreenMesh;
		renderPageData = new Vector4[1];
		renderPageData[0] = new Vector4(0.5f, 0.5f, 0.5f, 1f);
		renderPageTBS = new Matrix4x4[1];
		renderPageTBS[0] = Matrix4x4.identity;
		renderPageMat = new Material(BlitShader);
		renderPageMat.enableInstancing = true;
		IndirectionTex = RenderTexture.GetTemporary(TexSize, TexSize, 0, GraphicsFormat.R8G8B8A8_UNorm);
		IndirectionTex.useMipMap = true;
		IndirectionTex.autoGenerateMips = false;
		IndirectionTex.filterMode = FilterMode.Point;
	}

	private void OnEnable()
	{
		Init();
	}

	private void Update()
	{
		if (TriggerCalculate)
		{
			DoCalculate();
		}
		if (TriggerBlit)
		{
			DoBlit();
		}
	}

	private void DoBlit()
	{
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		materialPropertyBlock.SetVectorArray(_VirtualTextureUVTransform, renderPageData);
		CommandBuffer commandBuffer = CommandBufferPool.Get();
		commandBuffer.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		commandBuffer.SetRenderTarget(IndirectionTex, MipLevel);
		commandBuffer.DrawMeshInstanced(VTUtils.fullscreenMesh, 0, renderPageMat, 0, renderPageTBS, 1, materialPropertyBlock);
		Graphics.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Release();
	}
}
