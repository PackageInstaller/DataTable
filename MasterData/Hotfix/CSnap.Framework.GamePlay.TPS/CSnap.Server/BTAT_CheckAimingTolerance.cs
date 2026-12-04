using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("Bot CheckAimingTolerance", 0)]
[Category("行为树/Bot")]
public class BTAT_CheckAimingTolerance : BT_ConditionTask
{
	protected override bool OnCheck()
	{
		if (Context.OwnerEntity != null)
		{
			BotPerceptionComponent component = Context.OwnerEntity.GetComponent<BotPerceptionComponent, Game>();
			if (component.EnemyQueueAttendIndex >= component.EnemyQueueCount)
			{
				return false;
			}
			uint entityId = component.EnemyQueue.get_Item(component.EnemyQueueAttendIndex).EntityId;
			Entity entity = Context.AttachedEntityWorld.GetEntity(entityId);
			if (entity == null)
			{
				return false;
			}
			TransformPositionComponent component2 = Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>();
			TransformRotationComponent component3 = Context.OwnerEntity.GetComponent<TransformRotationComponent, Game>();
			float3 x = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition - component2.LogicPosition;
			float num = math.length(x);
			float3 x2 = math.normalizesafe(x);
			float3 y = math.mul(quaternion.Euler(math.radians(component3.LogicRotation)), float3.forward);
			float num2 = math.dot(x2, y);
			float num3 = math.cos(math.atan(32f / num));
			if (num2 > num3)
			{
				return true;
			}
		}
		return false;
	}
}
