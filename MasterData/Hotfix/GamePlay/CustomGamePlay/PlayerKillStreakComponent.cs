using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class PlayerKillStreakComponent : BaseComponent
{
	public uint CurDeadStreakWithOutKill;

	public uint CurKillStreak;

	public uint AliveKill;

	public uint BountyKillNum;

	public uint EndFrame;

	public override void OnReset()
	{
		CurKillStreak = 0u;
		EndFrame = 0u;
		CurDeadStreakWithOutKill = 0u;
		AliveKill = 0u;
		BountyKillNum = 0u;
	}
}
