using System;

namespace CustomGamePlay;

[Serializable]
public enum ETurretTauntPriority
{
	None = 0,
	MinNormalPlayer = 10000,
	NormalPlayer = 20000,
	MinSoldier = 30000,
	MaxSoldier = 40000,
	AttackingSoldier = 45000,
	MinAttackingPlayer = 50000,
	MaxAttackingPlayer = 60000
}
