namespace ET.ProfilingMarker
{
	public static class LateUpdate<T>
	{
		public static readonly ProfilerMarker Marker = new ProfilerMarker("ET.LateUpdate." + typeof(T).Name);
	}
}
