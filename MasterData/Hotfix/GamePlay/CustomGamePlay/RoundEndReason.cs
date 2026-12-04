namespace CustomGamePlay;

public enum RoundEndReason : byte
{
	None,
	ReachTimeLimit,
	EnemyQuit,
	KillAllEnemy,
	KillNumEnough,
	CollectNumEnough,
	GMInstruction,
	TeamSurrender,
	OccupySuccess,
	PayloadArrive
}
