namespace AzurEngine.Streaming.HLOD.Runtime;

public readonly struct HlodDebugTile
{
	public readonly int level;

	public readonly int x;

	public readonly int z;

	public readonly byte targetState;

	internal HlodDebugTile(int level, int x, int z, byte targetState)
	{
		this.level = level;
		this.x = x;
		this.z = z;
		this.targetState = targetState;
	}
}
