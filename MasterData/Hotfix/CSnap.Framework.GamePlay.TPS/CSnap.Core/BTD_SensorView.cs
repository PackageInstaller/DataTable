using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("Sensor_View", 0)]
[Category("行为树/Bot")]
public class BTD_SensorView : BT_Decorator
{
	public BBParameter<int> queryEntityId = new BBParameter<int>();

	private const float hurtRecentlyFrame = 90f;

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (Context.OwnerEntity != null && Context.OwnerEntity.HasTag(35))
		{
			Entity entity = Context.AttachedEntityWorld.GetEntity((uint)queryEntityId.value);
			if (entity != null && PawnUtil.IsAlive(entity))
			{
				TransformPositionComponent component = entity.GetComponent<TransformPositionComponent, Game>();
				if (component == null)
				{
					return Status.Failure;
				}
				TransformPositionComponent component2 = Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>();
				if (!MathExtendUtils.IsPlayerLookingAtMe(lookRotation: quaternion.Euler(math.radians(Context.OwnerEntity.GetComponent<TransformRotationComponent, Game>().LogicRotation)), start: component2.LogicPosition, end: component.LogicPosition, angleTolerance: 0.7071f))
				{
					return decoratedConnection.Execute(agent, blackboard);
				}
			}
		}
		return Status.Failure;
	}
}
