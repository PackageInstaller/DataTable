namespace VGame.ModelView.Profile.PlatformPerformance
{
	public enum SuperResolutionQualityScaleLevel
	{
		[InspectorName("NativeAA (1x)")]
		x1 = 0,
		[InspectorName("UltraQuality (1.2x)")]
		x1_2 = 1,
		[InspectorName("UltraQuality+ (1.3x)")]
		x1_3 = 6,
		[InspectorName("Quality (1.5x)")]
		x1_5 = 2,
		[InspectorName("Balanced (1.7x)")]
		x1_7 = 3,
		[InspectorName("Performance (2x)")]
		x2 = 4,
		[InspectorName("UltraPerformance (3x)")]
		x3 = 5
	}
}
