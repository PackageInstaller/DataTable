using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("Sensor_Damage", 0)]
[Category("行为树/Bot")]
public class BTD_Sensor_Damage : BT_Decorator
{
	public BBParameter<int> DamgeEntityId = new BBParameter<int>();

	private const float hurtRecentlyFrame = 90f;

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (Context.OwnerEntity != null && Context.OwnerEntity.HasTag(35))
		{
			BotTagComponent component = Context.OwnerEntity.GetComponent<BotTagComponent, Game>();
			if ((float)(Context.AttachedEntityWorld.CommandFrame - component.attackedFrmae) < 90f && component.attackerId != 0)
			{
				Entity entity = Context.AttachedEntityWorld.GetEntity(component.attackerId);
				if (entity != null && PawnUtil.IsAlive(entity))
				{
					DamgeEntityId.value = (int)component.attackerId;
					return decoratedConnection.Execute(agent, blackboard);
				}
			}
		}
		return Status.Failure;
	}
}
