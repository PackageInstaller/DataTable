namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public class PerfSingleConfig
	{
		public static System.Collections.Generic.SortedDictionary<string, string> PropertyShowName;

		public UpscalingFilterSelection UpsamplerLevel;

		public float RenderScale;

		public UnityEngine.Rendering.Universal.RenderManager.BloomLevel BloomLevel;

		public UnityEngine.Rendering.Universal.RenderManager.URPLevel URPLevel;

		public MsaaQuality MSAALevel;

		public bool PostProcessingEnable;

		public bool HBAOEnable;

		public bool SSAOEnable;

		public bool UIBlurEnable;

		public bool PlanarReflectionEnable;

		public bool CharMaskRenderFeatureEnable;

		static PerfSingleConfig()
		{
			System.Collections.Generic.SortedDictionary<string, string> sortedDictionary = new System.Collections.Generic.SortedDictionary<string, string>();
			((System.Collections.Generic.SortedDictionary<string, string>)(sortedDictionary)).Add((string)("UpsamplerLevel"), (string)("上采样等级"));
			((System.Collections.Generic.SortedDictionary<string, string>)(sortedDictionary)).Add((string)("RenderScale"), (string)("URP RenderScale"));
			((System.Collections.Generic.SortedDictionary<string, string>)(sortedDictionary)).Add((string)("BloomLevel"), (string)("Bloom 等级"));
			((System.Collections.Generic.SortedDictionary<string, string>)(sortedDictionary)).Add((string)("URPLevel"), (string)("画质等级"));
			((System.Collections.Generic.SortedDictionary<string, string>)(sortedDictionary)).Add((string)("MSAALevel"), (string)("抗锯齿等级"));
			((System.Collections.Generic.SortedDictionary<string, string>)(sortedDictionary)).Add((string)("PostProcessingEnable"), (string)("后处理"));
			((System.Collections.Generic.SortedDictionary<string, string>)(sortedDictionary)).Add((string)("HBAOEnable"), (string)("HBAO"));
			((System.Collections.Generic.SortedDictionary<string, string>)(sortedDictionary)).Add((string)("SSAOEnable"), (string)("SSAO"));
			((System.Collections.Generic.SortedDictionary<string, string>)(sortedDictionary)).Add((string)("UIBlurEnable"), (string)("UIBlur"));
			((System.Collections.Generic.SortedDictionary<string, string>)(sortedDictionary)).Add((string)("PlanarReflectionEnable"), (string)("平面反射"));
			((System.Collections.Generic.SortedDictionary<string, string>)(sortedDictionary)).Add((string)("CharMaskRenderFeatureEnable"), (string)("CharMaskRenderFeature"));
			PropertyShowName = sortedDictionary;
		}
	}
}
