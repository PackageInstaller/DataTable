namespace BlackJack.ProjectU.Common;

public enum TaiWuXiShuaiBattleEndReason
{
	None,
	WithoutFight,
	SelfHpZero,
	SelfSpZero,
	SelfDurabilityZero,
	EnemyHpZero,
	EnemySpZero,
	EnemyDurabilityZero,
	MaxRound,
	MaxStepCount
}
