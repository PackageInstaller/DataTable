namespace ET.ProfilingMarker
{
	public static class Event<T>
	{
		public static readonly ProfilerMarker Marker = new ProfilerMarker("ET.Event." + typeof(T).Name);
	}
}
