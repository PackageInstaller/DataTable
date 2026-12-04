#define LOG_PUBLISH
#define LOG_WARNING
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class MatchPhaseSystemBase : SystemBase
{
	protected BaseGameFace _gameFace;

	protected Context _context;

	protected GameStateComponent _gameStateComp;

	protected MatchPhaseBaseComponent _matchPhaseComp;

	protected GameModeCommon _gameModeCommon;

	public override void SetWorld(World world)
	{
		base.SetWorld(world);
		_context = world.GetContexts().GetContext<Game>();
		_gameStateComp = world.GetSingletonComponent<GameStateComponent>();
		_matchPhaseComp = world.GetSingletonComponent<MatchPhaseBaseComponent>();
	}

	public void SetGameModeSystem(BaseGameFace gameFace, GameModeCommon gameModeCommon)
	{
		_gameFace = gameFace;
		_gameModeCommon = gameModeCommon;
	}

	protected void SetMatchPhaseSystemEnable<T>(bool value, EGameMatchPhase phase = EGameMatchPhase.kInvaidMathPhase) where T : SystemBase
	{
		if (_gameFace != null)
		{
			_gameFace.SetMatchPhaseSystemEnable<T>(value, phase);
		}
		else
		{
			Log.Error($"SetMatchPhaseSystemEnable gameModeSystem is null. SetEnable SystemBase:{typeof(T)} failed.");
		}
	}

	protected void SwitchMatchPhase(EGameMatchPhase newPhase, SwitchMatchReason reason = SwitchMatchReason.Normal)
	{
		if (newPhase == _matchPhaseComp.CurrentMatchPhase)
		{
			Log.Warning($"SwitchMatchPhase SameState {newPhase}.");
		}
		else if (_gameFace != null)
		{
			Log.Warning($"SwitchMatchPhase newState {newPhase} by {reason}.oldState is  {_matchPhaseComp.CurrentMatchPhase}");
			_gameFace.SetMatchPhase(_matchPhaseComp.CurrentMatchPhase, newPhase);
		}
	}
}
