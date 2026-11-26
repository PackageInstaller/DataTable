namespace Azur.Gameplay.Task;

public static class TaskDerivedIdUtility
{
	public const int LocalIdBase = 1000;

	public const long MaxLegacyServerId = 999999999L;

	public static long MakeDerivedId(int taskId, int localId)
	{
		return (long)taskId * 1000L + localId;
	}

	public static bool ShouldUseServerLocalId(long derivedId)
	{
		return derivedId > 999999999;
	}

	public static int ToServerId(long derivedId)
	{
		return ToLegacyIntId(derivedId);
	}

	public static int ToLegacyIntId(long derivedId)
	{
		checked
		{
			return (int)(ShouldUseServerLocalId(derivedId) ? unchecked(derivedId % 1000) : derivedId);
		}
	}
}
