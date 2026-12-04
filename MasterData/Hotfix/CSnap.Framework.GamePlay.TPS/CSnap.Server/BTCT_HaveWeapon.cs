using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("判定当前是否有武器", 0)]
[Category("行为树/Bot")]
public class BTCT_HaveWeapon : BT_ConditionTask
{
	private bool haveWeapon;

	protected override bool OnCheck()
	{
		haveWeapon = false;
		if (Context.OwnerEntity != null)
		{
			PlayerCurrentWeaponComponent component = Context.OwnerEntity.GetComponent<PlayerCurrentWeaponComponent, Game>();
			haveWeapon = component != null && Context.AttachedEntityWorld.GetEntity(component.CurrentWeaponEntityId) != null;
		}
		return haveWeapon;
	}
}
