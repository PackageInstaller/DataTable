using CSnap.Core;
using CustomGamePlay;
using Entitas;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("Bot HaveAmmo", 0)]
[Category("行为树/Bot")]
public class BTCT_HaveAmmo : BT_ConditionTask
{
	private bool haveAmmo;

	protected override bool OnCheck()
	{
		haveAmmo = false;
		if (Context.OwnerEntity != null)
		{
			PlayerCurrentWeaponComponent component = Context.OwnerEntity.GetComponent<PlayerCurrentWeaponComponent, Game>();
			if (component != null)
			{
				Entity entity = Context.AttachedEntityWorld.GetEntity(component.CurrentWeaponEntityId);
				if (entity != null && entity.GetComponent<WeaponFSMComponent>().FSMInstance.GetLayerFsm(EWeaponLayer.BaseLayer).GetState(7) is WeaponFSMState_Base weaponFSMState_Base)
				{
					haveAmmo = weaponFSMState_Base.AmmoCanFire();
				}
			}
		}
		return haveAmmo;
	}
}
