using Luban.Serialization;

namespace cfg.common;

public sealed class PlayerSoundEffectConfig : BeanBase
{
	public readonly int ID;

	public readonly string Movesound1p;

	public readonly string WalkSound1p;

	public readonly string MovesoundTeammate;

	public readonly string MovesoundEnemy;

	public readonly string JumpSound;

	public readonly string JumpSound3p;

	public readonly string JumpLandSound;

	public readonly string JumpLandSound3p;

	public readonly string DeathSound;

	public readonly string KillSound;

	public readonly string RespawnSound;

	public readonly string FarAttackHit;

	public readonly string FarAttackHit3p;

	public readonly string NearAttackHit;

	public readonly string NearAttackHit3p;

	public readonly string ShieldFarAttackHit;

	public readonly string ShieldFarAttackHit3p;

	public readonly string BreakArmorAttacker;

	public readonly string BreakArmorVictim;

	public readonly string ShieldNearAttackHit;

	public readonly string ShieldNearAttackHit3p;

	public const int __ID__ = -198969634;

	public PlayerSoundEffectConfig(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		Movesound1p = _buf.ReadString();
		WalkSound1p = _buf.ReadString();
		MovesoundTeammate = _buf.ReadString();
		MovesoundEnemy = _buf.ReadString();
		JumpSound = _buf.ReadString();
		JumpSound3p = _buf.ReadString();
		JumpLandSound = _buf.ReadString();
		JumpLandSound3p = _buf.ReadString();
		DeathSound = _buf.ReadString();
		KillSound = _buf.ReadString();
		RespawnSound = _buf.ReadString();
		FarAttackHit = _buf.ReadString();
		FarAttackHit3p = _buf.ReadString();
		NearAttackHit = _buf.ReadString();
		NearAttackHit3p = _buf.ReadString();
		ShieldFarAttackHit = _buf.ReadString();
		ShieldFarAttackHit3p = _buf.ReadString();
		BreakArmorAttacker = _buf.ReadString();
		BreakArmorVictim = _buf.ReadString();
		ShieldNearAttackHit = _buf.ReadString();
		ShieldNearAttackHit3p = _buf.ReadString();
	}

	public static PlayerSoundEffectConfig DeserializePlayerSoundEffectConfig(ByteBuf _buf)
	{
		return new PlayerSoundEffectConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -198969634;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",Movesound1p:" + Movesound1p + ",WalkSound1p:" + WalkSound1p + ",MovesoundTeammate:" + MovesoundTeammate + ",MovesoundEnemy:" + MovesoundEnemy + ",JumpSound:" + JumpSound + ",JumpSound3p:" + JumpSound3p + ",JumpLandSound:" + JumpLandSound + ",JumpLandSound3p:" + JumpLandSound3p + ",DeathSound:" + DeathSound + ",KillSound:" + KillSound + ",RespawnSound:" + RespawnSound + ",FarAttackHit:" + FarAttackHit + ",FarAttackHit3p:" + FarAttackHit3p + ",NearAttackHit:" + NearAttackHit + ",NearAttackHit3p:" + NearAttackHit3p + ",ShieldFarAttackHit:" + ShieldFarAttackHit + ",ShieldFarAttackHit3p:" + ShieldFarAttackHit3p + ",BreakArmorAttacker:" + BreakArmorAttacker + ",BreakArmorVictim:" + BreakArmorVictim + ",ShieldNearAttackHit:" + ShieldNearAttackHit + ",ShieldNearAttackHit3p:" + ShieldNearAttackHit3p + ",}";
	}
}
