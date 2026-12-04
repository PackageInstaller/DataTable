namespace CustomGamePlay.MessageService;

public enum BlipEvent
{
	SpawnPlayer = 7000,
	DeathPlayer = 7001,
	Spawn_Enemy = 7005,
	Despawn_Enemy = 7006,
	TakenDamag_Enemy = 7007,
	Spawn_Turret = 7100,
	Despawn_Turret = 7101,
	TakenDamag_Turret = 7102,
	Spawn_DropItem = 7200,
	Despawn_DropItem = 7201,
	SpawnStrongHold = 7900,
	DespawnStrongHold = 7901,
	StrongHoldRefresh = 7902,
	SpawnDragonArea = 7910,
	DespawnDragonArea = 7911,
	TakeDamage_BigDragon = 7912,
	TakeDamage_SmallDragon = 7913,
	BlipEvent_End = 7999
}
