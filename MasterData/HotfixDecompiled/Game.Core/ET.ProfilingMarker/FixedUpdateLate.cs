namespace ET.ProfilingMarker
{
	public static class FixedUpdateLate<T>
	{
		public static readonly ProfilerMarker Marker = new ProfilerMarker("ET.FixedUpdateLate." + typeof(T).Name);
	}
}
