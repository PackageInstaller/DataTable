namespace UnityEngine.Rendering.Universal
{
	public enum DepthOfFieldMode
	{
		Off,
		[InspectorName("Gaussian")]
		Gaussian,
		[InspectorName("Bokeh")]
		Bokeh,
		[InspectorName("BokehPro (高配，仅离线)")]
		BokehPro,
		[InspectorName("Simple (低配，移动端)")]
		Simple
	}
}
