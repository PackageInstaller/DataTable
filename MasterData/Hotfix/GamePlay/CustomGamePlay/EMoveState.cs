using System;

namespace CustomGamePlay;

[Serializable]
public enum EMoveState : byte
{
	Idle,
	Walk,
	Jump,
	Falling,
	SpeedCurve,
	PathMove,
	DashMove,
	MonsterProceduralMove,
	AbilityJump,
	DropMove,
	Fly,
	CommonProceduralMove,
	CustomVelocity,
	VaultMove,
	OffMeshLink,
	MaxCount
}
