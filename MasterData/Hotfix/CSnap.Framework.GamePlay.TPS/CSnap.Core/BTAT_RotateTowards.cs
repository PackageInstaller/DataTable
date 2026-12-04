using CSnap.Math;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("Bot 转向目标点", 0)]
[Category("行为树/Bot")]
public class BTAT_RotateTowards : BT_ActionTask
{
	public BBParameter<Vector3> Position;

	protected override void OnUpdate()
	{
		CombatActor combatActor = PawnUtil.GetCombatActor(Context.OwnerEntity);
		if (combatActor == null)
		{
			EndAction(success: false);
			return;
		}
		TransformRotationComponent component = Context.OwnerEntity.GetComponent<TransformRotationComponent, Game>();
		PlayerAimViewComponent component2 = Context.OwnerEntity.GetComponent<PlayerAimViewComponent, Game>();
		if (component == null || component2 == null)
		{
			EndAction(success: false);
			return;
		}
		float3 logicPos = combatActor.GetLogicPos();
		float3 float5 = math.degrees(quaternion.LookRotation(math.normalize(Position.value.ToFloat3() - logicPos), float3.up).ToEular());
		float3 logicRotation = component.LogicRotation;
		float maxDelta = BotUtility.GetRotateSpeed(Context.AttachedEntityWorld, Context.OwnerEntity, logicRotation.y, float5.y) * Context.AttachedEntityWorld.ConstantCommandFrameInterval;
		logicRotation.y = Mathf.MoveTowardsAngle(logicRotation.y, float5.y, maxDelta);
		component.LogicRotation = logicRotation;
		component2.LogicAimRotation = logicRotation;
		if (math.abs(component.LogicRotation.y - float5.y) <= 1f)
		{
			EndAction(success: true);
		}
	}
}
