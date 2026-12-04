using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("Bot 传送到目标点", 0)]
[Description("用于AI传送需求，立刻传送到指定位置，指定朝向")]
[Category("行为树/Bot")]
public class BTAT_TeleportToPosition : BT_ActionTask
{
	[ParadoxNotion.Design.Header("坐标")]
	public BBParameter<Vector3> Position;

	[ParadoxNotion.Design.Header("朝向")]
	public BBParameter<Vector3> Rotation;

	protected override void OnExecute()
	{
		base.OnExecute();
		if (PawnUtil.GetCombatActor(Context.OwnerEntity) is CombatActorRole combatActorRole)
		{
			combatActorRole.PawnTeleport(Position.value.ToFloat3(), Rotation.value.ToFloat3());
			EndAction(success: true);
		}
		else
		{
			EndAction(success: false);
		}
	}
}
