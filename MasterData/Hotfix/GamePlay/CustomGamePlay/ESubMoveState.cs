namespace CustomGamePlay;

public enum ESubMoveState : byte
{
	None = 0,
	Idle = 1,
	Idle_Casual = 2,
	Walk_Normal = 10,
	Walk_Sprint = 11,
	Walk_Aim = 12,
	Walk_HipFire = 13,
	Walk_Gallop = 14,
	FallingMove = 20,
	Procedural_Normal = 30,
	Procedural_Repel = 31,
	CustomVelocity_Normal = 40,
	CustomVelocity_Repel = 41,
	Vault_Starting = 50,
	Vault_ApproachObstacleEdge = 51,
	Vault_Ending = 52,
	Vault_Climb_Starting = 53,
	Vault_Climb_ApproachObstacleEdge = 54,
	Vault_Climb_Ending = 55
}
