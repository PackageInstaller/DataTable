using CSnap.Core;

namespace CustomGamePlay;

public class RoleDeathInfoS2CReliableMsg : BaseReliableMsg
{
	public uint killerEntityId;

	public VersionList<AliveCounter> DeathInfo = new VersionList<AliveCounter>();

	public override void OnReset()
	{
		DeathInfo.Clear();
	}
}
