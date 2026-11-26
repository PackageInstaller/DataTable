using UnityEngine;

namespace Lens.UIOutline.UIFX;

internal static class UnityShaderProp
{
	public static readonly int TextureAddSample = Shader.PropertyToID("_TextureSampleAdd");

	public static readonly int ScreenParams = Shader.PropertyToID("_ScreenParams");

	public static readonly int UIVertexColorAlwaysGammaSpace = Shader.PropertyToID("_UIVertexColorAlwaysGammaSpace");

	public static readonly int Stencil = Shader.PropertyToID("_Stencil");

	public static readonly int StencilComp = Shader.PropertyToID("_StencilComp");

	public static readonly int StencilOp = Shader.PropertyToID("_StencilOp");

	public static readonly int StencilWriteMask = Shader.PropertyToID("_StencilWriteMask");

	public static readonly int StencilReadMask = Shader.PropertyToID("_StencilReadMask");

	public static readonly int BlendSrc = Shader.PropertyToID("_BlendSrc");

	public static readonly int BlendDst = Shader.PropertyToID("_BlendDst");

	public static void ResetStencilProperties(Material material)
	{
		material.SetFloat(Stencil, 0f);
		material.SetFloat(StencilComp, 8f);
		material.SetFloat(StencilOp, 0f);
		material.SetFloat(StencilReadMask, 255f);
		material.SetFloat(StencilWriteMask, 255f);
	}

	public static void CopyStencilProperties(Material src, Material dst)
	{
		dst.SetFloat(Stencil, src.GetFloat(Stencil));
		dst.SetFloat(StencilComp, src.GetFloat(StencilComp));
		dst.SetFloat(StencilOp, src.GetFloat(StencilOp));
		dst.SetFloat(StencilReadMask, src.GetFloat(StencilReadMask));
		dst.SetFloat(StencilWriteMask, src.GetFloat(StencilWriteMask));
	}
}
