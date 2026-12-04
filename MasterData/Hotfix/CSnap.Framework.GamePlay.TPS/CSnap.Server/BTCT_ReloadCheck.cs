using CSnap.Core;
using CustomGamePlay;
using Entitas;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("Bot ReloadCheck", 0)]
[Category("行为树/Bot")]
public class BTCT_ReloadCheck : BT_ConditionTask
{
	protected override bool OnCheck()
	{
		if (Context.OwnerEntity != null)
		{
			PlayerCurrentWeaponComponent component = Context.OwnerEntity.GetComponent<PlayerCurrentWeaponComponent, Game>();
			if (component != null)
			{
				Entity entity = Context.AttachedEntityWorld.GetEntity(component.CurrentWeaponEntityId);
				if (entity != null && entity.GetComponent<WeaponFSMComponent>().FSMInstance.GetLayerFsm(EWeaponLayer.BaseLayer).GetState(7) is WeaponFSMState_Base weaponFSMState_Base)
				{
					return weaponFSMState_Base.CanReload_AmmoNotReachMax();
				}
			}
		}
		return false;
	}
}
