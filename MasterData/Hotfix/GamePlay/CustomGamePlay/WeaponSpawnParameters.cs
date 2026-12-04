using CSnap.Core;

namespace CustomGamePlay;

public class WeaponSpawnParameters : EntitySpawnParameters
{
	public uint OwnerEntityId;

	public uint OwnerPlayerId;

	public uint WeaponId;

	protected override void OnReset()
	{
		base.OnReset();
		WeaponId = 0u;
		OwnerPlayerId = 0u;
		OwnerEntityId = 0u;
	}
}
