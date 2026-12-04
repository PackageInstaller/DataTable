using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Category("行为树/Bot")]
public class BTAT_Retreat : BT_ActionTask
{
	public BBParameter<Vector3> Position;

	protected override void OnExecute()
	{
		World attachedEntityWorld = Context.AttachedEntityWorld;
		Entity ownerEntity = Context.OwnerEntity;
		bool flag = BotUtility.SearchForTurret(attachedEntityWorld, ownerEntity, isHostile: false, out var turretId, out var center, out var attackRadius);
		bool flag2 = BotUtility.SearchForSpringArea(attachedEntityWorld, ownerEntity, out var _, out var position);
		float3 logicPosition = ownerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		float3 hitPosition4;
		if (flag & flag2)
		{
			float num = math.length(center - logicPosition);
			float num2 = math.length(position - logicPosition);
			if (num < attackRadius || num >= num2)
			{
				if (GetRandomPositionInSpring(position, out var hitPosition))
				{
					Position.value = hitPosition.ToVector3();
					EndAction(success: true);
					return;
				}
			}
			else
			{
				Entity entity = Context.AttachedEntityWorld.GetEntity(turretId);
				if (GetRandomPositionInTurret(entity, center, attackRadius, out var _))
				{
					EndAction(success: true);
					return;
				}
			}
		}
		else if (flag)
		{
			Entity entity2 = attachedEntityWorld.GetEntity(turretId);
			if (GetRandomPositionInTurret(entity2, center, attackRadius, out var hitPosition3))
			{
				Position.value = hitPosition3.ToVector3();
				EndAction(success: true);
				return;
			}
		}
		else if (flag2 && GetRandomPositionInSpring(position, out hitPosition4))
		{
			Position.value = hitPosition4.ToVector3();
			EndAction(success: true);
			return;
		}
		EndAction(success: false);
	}

	private bool GetRandomPositionInTurret(Entity turretEntity, float3 center, float attackRadius, out float3 hitPosition)
	{
		float radius = (Context.AttachedEntityWorld.GetEntityActor<IEntityActor>(turretEntity) as IColliderDetail).GetRadius();
		float num = RandomUtil.worldRandomFloat(0f - attackRadius, attackRadius);
		float num2 = RandomUtil.worldRandomFloat(0f - attackRadius, attackRadius);
		num = ((num <= 0f) ? math.clamp(num, 0f - attackRadius, 0f - radius) : math.clamp(num, radius, attackRadius));
		num2 = ((num2 <= 0f) ? math.clamp(num2, 0f - attackRadius, 0f - radius) : math.clamp(num2, radius, attackRadius));
		INavMeshService service = Context.AttachedEntityWorld.GetService<INavMeshService>(EServiceType.ServiceExtend7);
		if (service != null)
		{
			float3 sourcePosition = center;
			sourcePosition.x += num;
			sourcePosition.z += num2;
			if (service.SamplePosition(sourcePosition, out hitPosition))
			{
				return true;
			}
		}
		hitPosition = AIUtility.InvalidLocation;
		return false;
	}

	private bool GetRandomPositionInSpring(float3 position, out float3 hitPosition)
	{
		position.x += RandomUtil.worldRandomFloat(-1f, 1f);
		position.z += RandomUtil.worldRandomFloat(-1f, 1f);
		INavMeshService service = Context.AttachedEntityWorld.GetService<INavMeshService>(EServiceType.ServiceExtend7);
		if (service != null && service.SamplePosition(position, out hitPosition))
		{
			return true;
		}
		hitPosition = AIUtility.InvalidLocation;
		return false;
	}
}
