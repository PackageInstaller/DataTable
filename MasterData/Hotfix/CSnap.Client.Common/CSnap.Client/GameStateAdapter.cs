#define LOG_PUBLISH
#define LOG_WARNING
using CSnap.Core;
using Main.Client;

namespace CSnap.Client;

public static class GameStateAdapter
{
	private static bool isInBattleGame;

	private static bool isLoadingBattleGame;

	private static bool _isLoadingBattleOrInBattleGame
	{
		get
		{
			if (!isInBattleGame)
			{
				return isLoadingBattleGame;
			}
			return true;
		}
	}

	public static bool IsLoadingBattleOrInBattleGame => _isLoadingBattleOrInBattleGame;

	public static bool IsInBattleGame => isInBattleGame;

	public static void Init()
	{
		Main.Client.MonoSingleton<GameStateMgr>.Instance.AddGameStateChangeEvent(OnGameStateChange);
	}

	public static void SetInBattleState(bool isInBattle)
	{
		isInBattleGame = isInBattle;
		CSnapLogInstance.Publish($"[GameStateType]:SetInBattleState isInBattleGame = {isInBattle} ");
	}

	private static void OnGameStateChange(int oldState, int curState)
	{
		isLoadingBattleGame = curState == 5;
		bool flag = curState >= 5 && curState != 7;
		if (flag != _isLoadingBattleOrInBattleGame)
		{
			CSnapLogInstance.Warning($"[GameStateType]:OnGameStateChange ,newState = {curState},oldState = {oldState},want willInBattle = {flag},_isLoadingBattleOrInBattleGame is {_isLoadingBattleOrInBattleGame}");
		}
	}
}
