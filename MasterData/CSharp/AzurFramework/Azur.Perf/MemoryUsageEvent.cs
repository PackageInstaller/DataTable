namespace Azur.Perf;

public struct MemoryUsageEvent
{
	public readonly float memoryUsageRate;

	public readonly MemoryUsage curUsage;

	public readonly MemoryUsage preUsage;

	internal MemoryUsageEvent(float memoryUsageRate, MemoryUsage curUsage, MemoryUsage preUsage)
	{
		this.memoryUsageRate = memoryUsageRate;
		this.curUsage = curUsage;
		this.preUsage = preUsage;
	}
}
