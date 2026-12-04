namespace CustomGamePlay;

public struct EnemyKillInfo(uint entityId, uint aliveKill)
{
	public uint EnemyId = entityId;

	public uint AliveKill = aliveKill;
}
