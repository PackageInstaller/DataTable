namespace Gameplay.Tools.AutoRenderProfiler;

public struct ProfilerData
{
	public int setPassCalls;

	public int totalBatches;

	public int drawCalls;

	public int triangles;

	public int vertices;

	public float playerLoopTime;

	public float renderPipelineTime;
}
