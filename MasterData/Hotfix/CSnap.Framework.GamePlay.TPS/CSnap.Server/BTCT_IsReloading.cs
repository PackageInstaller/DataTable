using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("IsReloading", 0)]
[Category("行为树/Bot")]
public class BTCT_IsReloading : BT_ConditionTask
{
	protected override bool OnCheck()
	{
		if (Context.OwnerEntity != null && PawnUtil.GetEntityWeaponState(Context.OwnerEntity, Context.AttachedEntityWorld) == EWeaponMainStateType.WS_Reload)
		{
			Context.Brain.SetBlackboardVariableValue("IsRealoadingCommand", true);
			return true;
		}
		Context.Brain.SetBlackboardVariableValue("IsRealoadingCommand", false);
		return false;
	}
}
