namespace ET.ProfilingMarker
{
	public static class EvtMarker<T>
	{
		public static readonly ProfilerMarker Marker = new ProfilerMarker("ET.EvtPublish." + typeof(T).Name);
	}
}
