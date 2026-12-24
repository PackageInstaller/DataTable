namespace ET.ProfilingMarker
{
	public static class Destroy<T>
	{
		public static readonly ProfilerMarker Marker = new ProfilerMarker("ET.Destroy." + typeof(T).Name);
	}
}
