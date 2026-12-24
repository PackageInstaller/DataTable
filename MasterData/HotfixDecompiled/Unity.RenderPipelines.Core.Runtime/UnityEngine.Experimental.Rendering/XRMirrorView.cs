namespace UnityEngine.Experimental.Rendering
{
	internal static class XRMirrorView
	{
		private static readonly MaterialPropertyBlock s_MirrorViewMaterialProperty = new MaterialPropertyBlock();

		private static readonly ProfilingSampler k_MirrorViewProfilingSampler = new ProfilingSampler("XR Mirror View");

		private static readonly int k_SourceTex = Shader.PropertyToID("_SourceTex");

		private static readonly int k_SourceTexArraySlice = Shader.PropertyToID("_SourceTexArraySlice");

		private static readonly int k_ScaleBias = Shader.PropertyToID("_ScaleBias");

		private static readonly int k_ScaleBiasRt = Shader.PropertyToID("_ScaleBiasRt");

		private static readonly int k_SRGBRead = Shader.PropertyToID("_SRGBRead");

		private static readonly int k_SRGBWrite = Shader.PropertyToID("_SRGBWrite");

		private static readonly int k_MaxNits = Shader.PropertyToID("_MaxNits");

		private static readonly int k_SourceMaxNits = Shader.PropertyToID("_SourceMaxNits");

		private static readonly int k_SourceHDREncoding = Shader.PropertyToID("_SourceHDREncoding");

		private static readonly int k_ColorTransform = Shader.PropertyToID("_ColorTransform");
	}
}
