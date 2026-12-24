namespace ET.ProfilingMarker
{
	public static class FixedUpdate<T>
	{
		public static readonly ProfilerMarker Marker = new ProfilerMarker("ET.FixedUpdate." + typeof(T).Name);
	}
}
