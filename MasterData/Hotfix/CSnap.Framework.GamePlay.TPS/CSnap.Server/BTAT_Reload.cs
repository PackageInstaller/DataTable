using CSnap.Core;
using CustomGamePlay;
using Entitas;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("Bot Reload", 0)]
[Category("行为树/Bot")]
public class BTAT_Reload : BT_ActionTask
{
	protected override void OnExecute()
	{
		if (Context.OwnerEntity != null && PawnUtil.GetCurrentWeaponEntity(Context.OwnerEntity, Context.AttachedEntityWorld) != null)
		{
			Entity entity = Context.AttachedEntityWorld.GetEntity(Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId);
			if (entity != null)
			{
				entity.GetComponent<PlayerInputComponent, Game>().IsReAmmo = true;
				Context.Brain.SetBlackboardVariableValue("IsRealoadingCommand", true);
			}
		}
		EndAction(success: true);
	}
}
