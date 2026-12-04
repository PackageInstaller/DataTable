using CSnap.Math;

namespace CustomGamePlay.Telemetry;

public struct BotDeathRecord
{
	public uint BattleId;

	public uint MapId;

	public uint ExtendModeId;

	public uint DeadEntityId;

	public uint KillerEntityId;

	public uint DeadPlayerRoleId;

	public uint KillerPlayerRoleId;

	public float3 DeathPosition;

	public float3 KillerPosition;

	public float Timestamp;
}
