namespace UnityEngine
{
	[IgnoredByDeepProfiler]
	[NativeHeader("Modules/UI/Canvas.h")]
	[StaticAccessor("UI::SystemProfilerApi", StaticAccessorType.DoubleColon)]
	public static class UISystemProfilerApi
	{
		public enum SampleType
		{
			Layout,
			Render
		}

		[MethodImpl((MethodImplOptions)4096)]
		public static extern void BeginSample(SampleType type);

		[MethodImpl((MethodImplOptions)4096)]
		public static extern void EndSample(SampleType type);

		[MethodImpl((MethodImplOptions)4096)]
		public static extern void AddMarker(string name, Object obj);
	}
}
