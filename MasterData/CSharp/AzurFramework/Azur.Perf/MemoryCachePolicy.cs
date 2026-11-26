namespace Azur.Perf;

public static class MemoryCachePolicy
{
	public struct Config
	{
		public bool autoUnloadDynamic;

		public bool cleanupListCache;

		public int sceneCoverCleanLv;

		public int modelLfuCapacity;
	}

	public static Config current => Get(RuntimePerf.memoryLevel);

	public static bool autoUnloadDynamic => current.autoUnloadDynamic;

	public static bool cleanupListCache => current.cleanupListCache;

	public static int sceneCoverCleanLv => current.sceneCoverCleanLv;

	public static int modelLfuCapacity => current.modelLfuCapacity;

	public static Config Get(MemoryLevel level)
	{
		switch (level)
		{
		case MemoryLevel.High:
		case MemoryLevel.ExtremelyHigh:
			return new Config
			{
				autoUnloadDynamic = false,
				cleanupListCache = false,
				sceneCoverCleanLv = 5,
				modelLfuCapacity = 10
			};
		case MemoryLevel.Medium:
			return new Config
			{
				autoUnloadDynamic = true,
				cleanupListCache = true,
				sceneCoverCleanLv = 1,
				modelLfuCapacity = 3
			};
		default:
			return new Config
			{
				autoUnloadDynamic = true,
				cleanupListCache = true,
				sceneCoverCleanLv = 1,
				modelLfuCapacity = 0
			};
		}
	}
}
