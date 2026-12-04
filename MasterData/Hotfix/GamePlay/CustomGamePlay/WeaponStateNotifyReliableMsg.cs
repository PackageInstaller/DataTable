using CSnap.Core;

namespace CustomGamePlay;

public class WeaponStateNotifyReliableMsg : BaseReliableMsg
{
	public EWeaponLayer WeaponLayer;

	public byte State;

	public uint WeaponEntityId;

	public uint OwnerRoleEntityId;

	public override void OnReset()
	{
		WeaponLayer = EWeaponLayer.BaseLayer;
		State = 2;
		WeaponEntityId = 0u;
		OwnerRoleEntityId = 0u;
	}
}
