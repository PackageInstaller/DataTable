using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class WeaponCurrentStateComponent : BaseComponent
{
	public uint OwnerEntityID;

	public uint OwnerPlayerID;

	public uint OriginalOwnerPlayerID;

	public int CurrentMainBulletId;

	public int ShotBulletId;

	public int CurrentMainLaserId;

	public override void OnReset()
	{
		OwnerEntityID = 0u;
		OwnerPlayerID = 0u;
		OriginalOwnerPlayerID = 0u;
		CurrentMainBulletId = 0;
		CurrentMainLaserId = 0;
	}

	public override void ResetInConnected()
	{
		OwnerEntityID = 0u;
		OwnerPlayerID = 0u;
		OriginalOwnerPlayerID = 0u;
		CurrentMainBulletId = 0;
		CurrentMainLaserId = 0;
	}
}
