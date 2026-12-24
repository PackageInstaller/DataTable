namespace UnityEngine.Rendering
{
	[GenerateHLSL(PackingRules.Exact, true, false, false, 1, false, false, false, -1, "./Packages/com.unity.render-pipelines.core@14.0.9/Runtime/PostProcessing/HDROutputDefines.cs")]
	public enum HDREncoding
	{
		Linear = 3,
		PQ = 2,
		Gamma22 = 4,
		sRGB = 0
	}
}
