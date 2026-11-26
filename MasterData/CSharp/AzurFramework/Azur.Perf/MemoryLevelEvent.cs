namespace Azur.Perf;

public struct MemoryLevelEvent
{
	public readonly MemoryLevel curLevel;

	public readonly MemoryLevel preLevel;

	internal MemoryLevelEvent(MemoryLevel curLevel, MemoryLevel preLevel)
	{
		this.curLevel = curLevel;
		this.preLevel = preLevel;
	}
}
