namespace VGame.ModelView.Profile.PlatformPerformance
{
	public enum AdpfMode
	{
		[InspectorName("关闭")]
		Off,
		[InspectorName("常开")]
		Always,
		[InspectorName("发热后开启")]
		ThermalOnly
	}
}
