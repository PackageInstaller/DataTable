using Framework.Helper;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Helper;

public static class EclipseRuntime
{
	private const int DEFAULT_DEPTH = 1;

	public const int DepthStepMeters = 10;

	private static int _pendingDungeonId;

	private static int _prepareDungeonId;

	private static int _prepareDungeonType = -1;

	public static int GetCurrentEclipseLevel()
	{
		if (!Singleton<DungeonDataManager>.Valid())
		{
			return 0;
		}
		return Singleton<DungeonDataManager>.Get().GetCurrentEclipseLevel();
	}

	public static int GetCurrentDepth()
	{
		return GetCurrentEclipseLevel() + 1;
	}

	public static int GetCurrentDungeonId()
	{
		if (!Singleton<DungeonDataManager>.Valid())
		{
			return 0;
		}
		return Singleton<DungeonDataManager>.Get().GetCurrentEclipseDungeonId();
	}

	public static void MarkPendingBattle(int dungeonId)
	{
		_pendingDungeonId = dungeonId;
	}

	public static void RequestPrepareBattle(int dungeonId, EnumDungeonType dungeonType)
	{
		_prepareDungeonId = dungeonId;
		_prepareDungeonType = (int)dungeonType;
	}

	public static void CommitPrepareBattle(int dungeonId, EnumDungeonType dungeonType)
	{
		if (_prepareDungeonId == dungeonId && _prepareDungeonType == (int)dungeonType)
		{
			_pendingDungeonId = dungeonId;
		}
		ClearPrepareBattleRequest();
	}

	public static void ClearPrepareBattleRequest()
	{
		_prepareDungeonId = 0;
		_prepareDungeonType = -1;
	}

	public static void ClearPendingBattle()
	{
		_pendingDungeonId = 0;
	}

	public static void HandleDungeonResult(int dungeonId, bool win)
	{
		if (_pendingDungeonId == dungeonId)
		{
			_pendingDungeonId = 0;
		}
	}
}
