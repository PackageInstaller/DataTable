using CSnap.Core;
using CustomGamePlay;
using Entitas;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("Bot ClearInputCommand", 0)]
[Category("行为树/Bot")]
public class BTAT_ClearInputCommand : BT_ActionTask
{
	protected override void OnExecute()
	{
		if (Context.OwnerEntity != null)
		{
			Entity entity = Context.AttachedEntityWorld.GetEntity(Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId);
			if (entity != null)
			{
				entity.GetComponent<PlayerInputComponent, Game>().OnReset();
				Context.OwnerEntity.GetComponent<SpecialMoveComponent, Game>().IsJumpList.Clear();
			}
		}
		EndAction(success: true);
	}
}
