namespace Azur.Gameplay.DungeonDebug;

public static class DungeonDebugEntityLoadTracker
{
	public static void BeginMonster(int entityId, int objId, int index, int configId, int enemyPackId, int level, bool isWorldMonster, int worldAiId)
	{
	}

	public static void SetStage(int entityId, string stage)
	{
	}

	public static void MarkResourcePreloadCompleted(int entityId)
	{
	}

	public static void CompleteEntity(int entityId)
	{
	}

	public static void CancelEntity(int entityId, string reason)
	{
	}

	public static void FailEntity(int entityId, string reason)
	{
	}

	public static void RegisterResource(int entityId, string manager, string path, string source, bool available)
	{
	}

	public static int BeginWait(int entityId, string manager)
	{
		return 0;
	}

	public static void CompleteWait(int entityId, int waitId)
	{
	}

	public static void ReportResourceFailure(string address, string reason)
	{
	}

	public static void Reset()
	{
	}

	public static void ResetSession(int dungeonId, long dungeonStartTime)
	{
	}
}
