using UnityEngine.Profiling;

namespace UnityEngine.Rendering.Azur.Quality;

public class PerformanceMetrics
{
	private int _frameCount;

	private float _lastTime;

	private FrameTiming[] _frameTiming = new FrameTiming[1];

	public int FPS { get; private set; }

	public float FrameTime { get; private set; }

	public int ResolutionWidth { get; private set; }

	public int ResolutionHeight { get; private set; }

	public int RenderWidth { get; private set; }

	public int RenderHeight { get; private set; }

	public float RenderScale { get; private set; }

	public float CPUUsage { get; private set; }

	public float MemUsage { get; private set; }

	public float TotalMem { get; private set; }

	public float UnityMemUsage { get; private set; }

	public float UnityTotalMemUsage { get; private set; }

	public float UnityGraphicsMemUsage { get; private set; }

	public float GpuFrameTime { get; private set; }

	public float CpuMainThreadTime { get; private set; }

	public float CpuRenderThreadTime { get; private set; }

	public float CpuPresentWaitTime { get; private set; }

	public long TextureMemoryMB { get; private set; }

	public string DeviceModel { get; private set; }

	public string OperatingSystem { get; private set; }

	public string GraphicsDeviceName { get; private set; }

	public int GraphicsMemorySize { get; private set; }

	public void OnUpdate(float deltaTime)
	{
		_frameCount++;
		FrameTime = deltaTime * 1000f;
		float time = Time.time;
		if (time - _lastTime >= 1f)
		{
			FPS = _frameCount;
			_lastTime = time;
			_frameCount = 0;
			ResolutionWidth = Screen.width;
			ResolutionHeight = Screen.height;
			RenderScale = UniversalRenderPipeline.renderScale;
			RenderWidth = (int)((float)ResolutionWidth * RenderScale);
			RenderHeight = (int)((float)ResolutionHeight * RenderScale);
			TotalMem = SystemInfo.systemMemorySize;
			UnityMemUsage = Profiler.GetTotalAllocatedMemoryLong() >> 20;
			UnityTotalMemUsage = Profiler.GetTotalReservedMemoryLong() >> 20;
			UnityGraphicsMemUsage = Profiler.GetAllocatedMemoryForGraphicsDriver() >> 20;
			TextureMemoryMB = (long)(Texture.currentTextureMemory >> 20);
			_frameTiming[0] = default;
			FrameTimingManager.CaptureFrameTimings();
			FrameTimingManager.GetLatestTimings(1u, _frameTiming);
			if (_frameTiming.Length != 0)
			{
				CpuMainThreadTime = (float)_frameTiming[0].cpuMainThreadFrameTime;
				CpuRenderThreadTime = (float)_frameTiming[0].cpuRenderThreadFrameTime;
				CpuPresentWaitTime = (float)_frameTiming[0].cpuMainThreadPresentWaitTime;
				GpuFrameTime = (float)_frameTiming[0].gpuFrameTime;
			}
			DeviceModel = SystemInfo.deviceModel;
			OperatingSystem = SystemInfo.operatingSystem;
			GraphicsDeviceName = SystemInfo.graphicsDeviceName;
			GraphicsMemorySize = SystemInfo.graphicsMemorySize;
		}
	}
}
