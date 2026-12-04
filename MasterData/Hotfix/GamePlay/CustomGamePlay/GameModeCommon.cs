using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class GameModeCommon
{
	protected World _world;

	protected MatchPhaseBaseComponent _matchPhaseComp;

	public GameModeCommon(World world)
	{
		_world = world;
		_matchPhaseComp = world.GetSingletonComponent<MatchPhaseBaseComponent>();
	}

	public uint GetNextPhaseFrame(EGameMatchPhase phase)
	{
		int phaseInterval = GetPhaseInterval((EGameMatchPhaseExtend)phase);
		return math.max(_world.CommandFrame + _world.CalcFrameAfterSecs(phaseInterval), _world.CommandFrame + 1);
	}

	public int GetPhaseInterval(EGameMatchPhaseExtend phase)
	{
		int result = 0;
		switch (phase)
		{
		case EGameMatchPhaseExtend.kMatchPhaseInit:
			result = 120;
			break;
		case EGameMatchPhaseExtend.kMatchPhasePrepare:
			if (GameModeUtils.IsPVEMode(_world))
			{
				result = ((!GameModeUtils.IsMatchGameMode(_world, EGameMode.GM_PVE_LITE)) ? 10 : 3);
			}
			else
			{
				result = GameConfigManager.GetCurModeConfigData(_world).MatchPrepareSecs;
			}
			break;
		case EGameMatchPhaseExtend.kMatchPhaseRoundPrepare:
			result = ((!GameModeUtils.IsPVEMode(_world) || GameModeUtils.IsMatchGameMode(_world, EGameMode.GM_PVE_LITE)) ? GameConfigManager.GetCurModeConfigData(_world).RoundPrepareSecs : ((int)GameConfigManager.GetCurSingleGameConfigData(_world).AppearingTime));
			break;
		case EGameMatchPhaseExtend.kMatchPhaseGamePrePlot:
			result = (int)GameConfigManager.GetCurSingleGameConfigData(_world).PrePlotTime;
			break;
		case EGameMatchPhaseExtend.kMatchRoundInProgress:
			result = GameConfigManager.GetCurModeConfigData(_world).RoundInProgressSecs;
			break;
		case EGameMatchPhaseExtend.kMatchPhaseRoundComplete:
			result = GameConfigManager.GetCurModeConfigData(_world).EndRoundSecs;
			break;
		case EGameMatchPhaseExtend.kMatchPhaseRoundMatchEnd:
			result = GameConfigManager.GetCurModeConfigData(_world).EndMatchSecs;
			break;
		case EGameMatchPhaseExtend.kMatchPhaseGameSettle:
			result = GameConfigManager.GetCurModeConfigData(_world).EndSettleSecs;
			break;
		case EGameMatchPhaseExtend.kMatchPhasePOIBossVote:
			result = GameConfigManager.GetCurModeConfigData(_world).PoiBossVoteSecs;
			break;
		case EGameMatchPhaseExtend.kMatchPhasePOIBossWaitSwitch:
			result = GameConfigManager.GetCurModeConfigData(_world).PoiBossWaitSecs;
			break;
		}
		return result;
	}

	public float GetNextPhaseLeftTime()
	{
		return (float)(_matchPhaseComp.LeaveMatchPhaseFrame - _world.CommandFrame) * _world.ConstantCommandFrameInterval;
	}

	public uint GetLeaveMatchPhaseFrame()
	{
		return _matchPhaseComp.LeaveMatchPhaseFrame;
	}

	public bool IsReachNextPhaseTimeLimit()
	{
		GameFaceDataComponent singletonComponent = _world.GetSingletonComponent<GameFaceDataComponent>(createNew: false);
		if (singletonComponent != null && singletonComponent.GMSetTimeOver)
		{
			singletonComponent.GMSetTimeOver = false;
			return true;
		}
		if (singletonComponent != null && singletonComponent.GMSetTimeStop)
		{
			return false;
		}
		if (_world.CommandFrame >= _matchPhaseComp.LeaveMatchPhaseFrame)
		{
			return true;
		}
		return false;
	}

	public bool AreAllHumanPlayersReady()
	{
		return false;
	}

	public bool IsOnlyAIPlayerLeft()
	{
		return false;
	}

	public bool AreMinPlayersLobbySynced()
	{
		return false;
	}
}
