using System;

namespace DynamicWorld;

[Serializable]
public class DZDynamicSceneOverviewProfilerData
{
	public int averageTriangles;

	public int maxTriangles = int.MinValue;

	public int averageDrawCalls;

	public int maxDrawCalls = int.MinValue;

	public int averageSetPassCalls;

	public int maxSetPassCalls = int.MinValue;

	public int averageUsedTextureCount;

	public int maxUsedTextureCount = int.MinValue;

	public float averageUsedTextureMemorySize;

	public int maxUsedTextureMemorySize = int.MinValue;
}
