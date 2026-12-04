using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("Bot InputMove", 0)]
[Category("行为树/Bot")]
public class BATA_InputMove : BT_ActionTask
{
	public BBParameter<Vector3> moveGoal;

	protected override void OnExecute()
	{
		if (Context.OwnerEntity != null)
		{
			float2 inputAxisMove = Context.AICommand.CalculateJoystickPosition(moveGoal.value.ToFloat3());
			Context.AttachedEntityWorld.GetEntity(Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent>().PlayerEntityId).GetComponent<PlayerInputComponent, Game>().InputAxisMove = inputAxisMove;
		}
		EndAction(success: true);
	}
}
