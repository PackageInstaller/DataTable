using Unity.Profiling;

namespace AzurEngine.Streamix;

public static class StreamixProfiler
{
	public static readonly ProfilerMarker Update = new ProfilerMarker("Streamix::Update");

	public static readonly ProfilerMarker AssetsUpdate = new ProfilerMarker("Streamix::AssetsUpdate");

	public static readonly ProfilerMarker TransformUpdate = new ProfilerMarker("Streamix::TransformUpdate");

	public static readonly ProfilerMarker LodEvaluate = new ProfilerMarker("Streamix::LodEvaluate");

	public static readonly ProfilerMarker CullingSync = new ProfilerMarker("Streamix::CullingSync");

	public static readonly ProfilerMarker CullingUpdate = new ProfilerMarker("Streamix::CullingUpdate");

	public static readonly ProfilerMarker FlatCulling = new ProfilerMarker("Streamix::FlatCulling");

	public static readonly ProfilerMarker HizCulling = new ProfilerMarker("Streamix::HizCulling");

	public static readonly ProfilerMarker CullingResolve = new ProfilerMarker("Streamix::CullingResolve");

	public static readonly ProfilerMarker VisResolve = new ProfilerMarker("Streamix::VisResolve");

	public static readonly ProfilerMarker VisApply = new ProfilerMarker("Streamix::VisApply");

	public static readonly ProfilerMarker PropFlush = new ProfilerMarker("Streamix::PropFlush");

	public static readonly ProfilerMarker Draw = new ProfilerMarker("Streamix::Draw");
}
