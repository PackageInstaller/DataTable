namespace CustomGamePlay;

public enum EGameMatchPhaseExtend : ushort
{
	kInvaidMathPhase,
	kMatchPhaseInit,
	kMatchPhaseDuringGame,
	kMatchPhaseGameOver,
	kMatchPhaseGameShutdown,
	kMatchPhasePrepare,
	kMatchPhaseRoundPrepare,
	kMatchRoundInProgress,
	kMatchPhaseInGameSwitching,
	kMatchPhaseRoundMatchEnd,
	kMatchPhaseGameSettle,
	kMatchPhaseGamePrePlot,
	kMatchPhaseGameSubGameSettleEnd,
	kMatchPhaseGameSubRoundMatchEnd,
	kMatchPhasePOIBossVote,
	kMatchPhasePOIBossWaitSwitch,
	kMatchPhaseRoundComplete
}
