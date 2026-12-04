using CSnap.Core;

namespace CustomGamePlay;

public class PlayerKillStreakReliableMsg : BaseReliableMsg
{
	public uint PlayerEntityId;

	public uint LastAliveKill;

	public uint AliveKill;

	public uint KillStreak;

	public VersionList<EnemyKillInfo> KillStreaks = new VersionList<EnemyKillInfo>();

	public override void OnReset()
	{
		PlayerEntityId = 0u;
		LastAliveKill = 0u;
		AliveKill = 0u;
		KillStreak = 0u;
		KillStreaks.Clear();
	}
}
