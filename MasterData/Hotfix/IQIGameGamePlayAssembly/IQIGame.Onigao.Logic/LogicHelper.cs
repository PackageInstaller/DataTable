using System;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public static class LogicHelper
{
	public static Action<long, long> OnPlayerEnterBattle;

	public static Action<BattleEndData> OnBattleEnd;

	public static Action<long, long> OnPlayerLeaveBattle;

	public static IProtocolRouter Router = NullProtocolRouter.Inst;

	public static Func<int, LevelRegionPackConfig> GetLevelRegionPackConfig;

	public static Func<int, IntPtr> InitNavMesh;

	public static Action<IntPtr> CleanNavMeshScenePtr = (IntPtr intPtr) =>
	{
	};

	public static Action<long, long, LevelSavePOD> SaveLevel;

	public static Action<long, long> OnPlayerEnterLevel;

	public static Action<long, long> OnPlayerLeaveLevel;

	public static Func<long> AllocGUID;

	public static string LogicServerId;

	public static Func<long> TimeProvider;

	public static Func<string, StoryConfig> GetTbCfgStory;

	public static Func<string, ConfigBehavScript> GetBehavScript;

	public static long TimeNow => TimeProvider();

	public static int TimeNowSeconds => (int)(TimeProvider() / 1000);
}
