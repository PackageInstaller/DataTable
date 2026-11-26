namespace AzurEngine.Streamix.Render;

public struct DrawGroupStats
{
	public int TotalGroups;

	public int TotalInstances;

	public int TotalDrawCalls;

	public int GBufferGroups;

	public int ShadowGroups;

	public int DefaultGroups;

	public int GBufferInstances;

	public int ShadowInstances;

	public int DefaultInstances;

	public float MemoryUsageBytes;

	public int DrawGroupPoolSize;

	public int FloatArrayPoolSize;

	public int VectorArrayPoolSize;
}
