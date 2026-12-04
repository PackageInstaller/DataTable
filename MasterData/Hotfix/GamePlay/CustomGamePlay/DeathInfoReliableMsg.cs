using CSnap.Core;

namespace CustomGamePlay;

public class DeathInfoReliableMsg : BaseReliableMsg
{
	public uint KilledRoleEntity;

	public uint KilledPlayerEntity;

	public EHitGroup HitGroup;

	public uint KillerEntity;

	public uint KillCreditRoleEntity;

	public uint KillerStreak;

	public uint DeadStreak;

	public uint AliveKillNum;

	public uint BountyKillNum;

	public uint KillerPlayerEntity;

	public VersionList<uint> AssistEntityLst = new VersionList<uint>();

	public bool IsFirstKill;

	public override void OnReset()
	{
		KilledRoleEntity = (KilledPlayerEntity = (KillerEntity = (KillCreditRoleEntity = (KillerStreak = (DeadStreak = (AliveKillNum = (BountyKillNum = (KillerPlayerEntity = 0u))))))));
		AssistEntityLst?.Clear();
		IsFirstKill = false;
	}
}
