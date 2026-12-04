using CSnap.Core;

namespace CustomGamePlay;

public class MonsterLevelPVPBossEntityChangeNotifyReliable : BaseReliableMsg
{
	public uint LittleBossEntityId;

	public uint BigBossEntityId;

	public override void OnReset()
	{
		LittleBossEntityId = 0u;
		BigBossEntityId = 0u;
	}
}
