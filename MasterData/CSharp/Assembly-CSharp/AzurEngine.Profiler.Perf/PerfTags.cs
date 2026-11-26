namespace AzurEngine.Profiler.Perf;

public static class PerfTags
{
	public static class BigWorld
	{
		public static readonly PerfTag GPUTerrainLateUpdate = new PerfTag("GPUTerrainLateUpdate");

		public static readonly PerfTag CullingStreamingLateUpdate = new PerfTag("CullingStreamingLateUpdate");

		public static readonly PerfTag ColliderStreamingLateUpdate = new PerfTag("ColliderStreamingLateUpdate");

		public static readonly PerfTag ReflectionStreamingLateUpdate = new PerfTag("ReflectionStreamingLateUpdate");

		public static readonly PerfTag GiStreamingLateUpdate = new PerfTag("GiStreamingLateUpdate");

		public static readonly PerfTag StreamixLateUpdate = new PerfTag("StreamixLateUpdate");
	}

	public static class AssetsLoader
	{
		public static readonly PerfTag DispatchRelease = new PerfTag("DispatchRelease");

		public static readonly PerfTag DispatchMat = new PerfTag("DispatchMat");

		public static readonly PerfTag DispatchMesh = new PerfTag("DispatchMesh");

		public static readonly PerfTag DispatchHlod = new PerfTag("DispatchHlod");
	}

	static PerfTags()
	{
	}

	public static void Initialize()
	{
	}
}
