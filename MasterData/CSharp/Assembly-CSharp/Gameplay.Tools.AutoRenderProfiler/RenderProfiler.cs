using System.IO;
using Unity.Profiling;

namespace Gameplay.Tools.AutoRenderProfiler;

public class RenderProfiler
{
	private ProfilerRecorder setPassCallsRecorder;

	private ProfilerRecorder totalBatchesRecorder;

	private ProfilerRecorder drawCallsRecorder;

	private ProfilerRecorder trianglesRecorder;

	private ProfilerRecorder verticesRecorder;

	private ProfilerRecorder playerLoopRecorder;

	private ProfilerRecorder renderPipelineRecorder;

	private FileStream saveStream;

	public RenderProfiler(int capaticy = 30)
	{
		setPassCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count", capaticy);
		totalBatchesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count", capaticy);
		drawCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count", capaticy);
		trianglesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count", capaticy);
		verticesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Vertices Count", capaticy);
		playerLoopRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "PlayerLoop", capaticy);
		renderPipelineRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Inl_UniversalRenderTotal", capaticy);
	}

	public ProfilerData GetProfilerData()
	{
		return new ProfilerData
		{
			setPassCalls = (int)setPassCallsRecorder.LastValue,
			totalBatches = (int)totalBatchesRecorder.LastValue,
			drawCalls = (int)drawCallsRecorder.LastValue,
			triangles = (int)trianglesRecorder.LastValue,
			vertices = (int)verticesRecorder.LastValue,
			playerLoopTime = (float)((double)playerLoopRecorder.LastValue * 1E-06),
			renderPipelineTime = (float)((double)renderPipelineRecorder.LastValue * 1E-06)
		};
	}

	public ProfilerData GetProfilerDataAverage()
	{
		return new ProfilerData
		{
			setPassCalls = (int)GetRecorderFrameAverage(setPassCallsRecorder),
			totalBatches = (int)GetRecorderFrameAverage(totalBatchesRecorder),
			drawCalls = (int)GetRecorderFrameAverage(drawCallsRecorder),
			triangles = (int)GetRecorderFrameAverage(trianglesRecorder),
			vertices = (int)GetRecorderFrameAverage(verticesRecorder),
			playerLoopTime = (float)((double)GetRecorderFrameAverage(playerLoopRecorder) * 1E-06),
			renderPipelineTime = (float)((double)GetRecorderFrameAverage(renderPipelineRecorder) * 1E-06)
		};
	}

	public unsafe float GetRecorderFrameAverage(ProfilerRecorder recorder)
	{
		if (!recorder.Valid || recorder.Count == 0)
		{
			return 0f;
		}
		ProfilerRecorderSample* ptr = stackalloc ProfilerRecorderSample[recorder.Count];
		int num = recorder.CopyTo(ptr, recorder.Count);
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			num2 += (float)ptr[i].Value;
		}
		return num2 / (float)num;
	}

	public void StartProfiling()
	{
		setPassCallsRecorder.Start();
		totalBatchesRecorder.Start();
		drawCallsRecorder.Start();
		trianglesRecorder.Start();
		verticesRecorder.Start();
		playerLoopRecorder.Start();
		renderPipelineRecorder.Start();
	}

	public void StopProfiling()
	{
		setPassCallsRecorder.Stop();
		totalBatchesRecorder.Stop();
		drawCallsRecorder.Stop();
		trianglesRecorder.Stop();
		verticesRecorder.Stop();
		playerLoopRecorder.Stop();
		renderPipelineRecorder.Stop();
	}

	public void Reset()
	{
		setPassCallsRecorder.Reset();
		totalBatchesRecorder.Reset();
		drawCallsRecorder.Reset();
		trianglesRecorder.Reset();
		verticesRecorder.Reset();
		playerLoopRecorder.Reset();
		renderPipelineRecorder.Reset();
	}

	public void OnDestroy()
	{
		setPassCallsRecorder.Dispose();
		totalBatchesRecorder.Dispose();
		drawCallsRecorder.Dispose();
		trianglesRecorder.Dispose();
		verticesRecorder.Dispose();
		playerLoopRecorder.Dispose();
		renderPipelineRecorder.Dispose();
	}
}
