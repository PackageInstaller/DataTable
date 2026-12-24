namespace ET.ProfilingMarker
{
	public static class Awake<T>
	{
		public static readonly ProfilerMarker Marker = new ProfilerMarker("ET.Awake." + typeof(T).Name);
	}
}
