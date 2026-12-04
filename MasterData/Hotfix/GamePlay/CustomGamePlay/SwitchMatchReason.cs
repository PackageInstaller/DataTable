namespace CustomGamePlay;

public enum SwitchMatchReason : byte
{
	Normal,
	ReachTimeLimit,
	ForceEndMatch,
	GM,
	PVERespawnOverTime,
	NoEnoughPlayers,
	TeamSurrender,
	TestAIMode
}
