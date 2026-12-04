namespace CustomGamePlay;

public enum ExplosionType
{
	NoExplosion = 1,
	OnFloorExplosion = 2,
	TimeoutExplosion = 4,
	InstantExplosion = 8,
	TouchGroundExplosion = 16,
	ExplosionWithDamage = 32,
	TouchGroundStop = 64,
	C4BombExplosion = 128,
	GasExplosion = 256,
	ActiveProtection = 512,
	GrenadeScan = 1024,
	SmokeMissile = 2048,
	SlowArea = 4096,
	ExplosionGrenadeDetect = 1025,
	ExplosionGrenadeScan = 1089,
	ExplosionActiveProtection = 577,
	ExplosionGas = 258,
	ExplosionC4BombWithDamage = 160,
	ExplosionFloorWithDamage = 34,
	ExplosionTimeoutWithDamage = 36,
	ExplosionTouchGroundWithTimeout = 20,
	ExplosionTimeoutFloorWithDamage = 38,
	ExplosionTimeoutInstantWithDamage = 44,
	ExplosionInstantWithDamage = 40,
	ExplosionSmokeMissile = 2068,
	ExplosionGrenadeSlowArea = 4098,
	ExplosionTouchGroundTimeoutWithDamage = 52
}
