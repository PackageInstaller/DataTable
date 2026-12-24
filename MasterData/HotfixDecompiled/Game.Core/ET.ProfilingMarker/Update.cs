namespace ET.ProfilingMarker
{
	public static class Update<T>
	{
		public static readonly ProfilerMarker Marker = new ProfilerMarker("ET.Update." + typeof(T).Name);
	}
}
