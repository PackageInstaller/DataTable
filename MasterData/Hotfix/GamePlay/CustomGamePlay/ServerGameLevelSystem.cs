#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

public class ServerGameLevelSystem : SystemBase, IExecuteSystem, ISystem, IInitializeSystem, ICleanupSystem
{
	private GameFaceDataComponent _gameFaceComp;

	public void Initialize()
	{
		_gameFaceComp = GetWorld().GetSingletonComponent<GameFaceDataComponent>();
	}

	public void Cleanup()
	{
	}

	public void Execute()
	{
		World world = GetWorld();
		if (world != null && _gameFaceComp != null && CheckWillSwitchToNewState())
		{
			RealChangeLevelState(world, _gameFaceComp.CurLevelState, _gameFaceComp.willSetNextLevelState);
		}
	}

	private bool CheckWillSwitchToNewState()
	{
		if (_gameFaceComp.willSetNextLevelState != LevelState.None)
		{
			return _gameFaceComp.willSetNextLevelState != _gameFaceComp.CurLevelState;
		}
		return false;
	}

	private void RealChangeLevelState(World _world, LevelState _oldState, LevelState _newState)
	{
		Log.Publish($"[LevelProcess][LevelState][POI]ServerGameLevelSystem RealChangeLevelState From 【{_oldState}】 To 【{_newState}】");
		_gameFaceComp.PreLevelState = _oldState;
		_gameFaceComp.CurLevelState = _newState;
		_gameFaceComp.willSetNextLevelState = LevelState.None;
		_gameFaceComp.LevelStateChangeFrame = _world.CommandFrame;
		OnEnterState(_world, _newState);
	}

	private void OnEnterState(World _world, LevelState _newState)
	{
		switch (_newState)
		{
		case LevelState.Inited:
			OnEnterState_Init(_world);
			break;
		case LevelState.Reset:
			OnEnterState_Reset(_world);
			break;
		case LevelState.Finishing:
			OnEnterState_Finishing(_world);
			break;
		}
		_world.GetService<IMessageSystem>("MessageService").DoBroadCast(3001u, _newState);
	}

	private void OnEnterState_Init(World _world)
	{
		if (_gameFaceComp.mGameFace == null)
		{
			Log.Error("[LevelProcess][LevelState]:LevelStateChange:_gameLevelFace.mGameFace  == null ");
		}
		else
		{
			EntityUtil.TryAddSingletonTagEnumExtendFlag(_world, SingletonTagEnumExtend.MatchRoundRestartFlag);
		}
	}

	private void OnEnterState_Reset(World _world)
	{
		LevelUtils.ChangeLevelState(_world, LevelState.Loading);
	}

	private void OnEnterState_Finishing(World _world)
	{
		LevelUtils.ChangeLevelState(_world, LevelState.Finished);
	}
}
