using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class ClientBindMoveSystem : MonoUpdateSystemBase<Game>
{
	public ClientBindMoveSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(19, 1004);
	}

	protected override void MonoUpdate(Entity _entity, float deltaTime)
	{
		World world = GetWorld();
		if (world == null)
		{
			return;
		}
		SummonedInstanceIdComponent component = _entity.GetComponent<SummonedInstanceIdComponent>();
		if (component == null)
		{
			return;
		}
		Entity entity = world.GetEntity(component.MoveBindOtherId);
		if (entity == null)
		{
			return;
		}
		CombatActor combatActor = PawnUtil.GetCombatActor(entity);
		float3 logicPos = combatActor.GetLogicPos();
		quaternion logicRotation = combatActor.GetLogicRotation();
		_entity.GetEntityActor<IEntityActor>();
		if (_entity.GetEntityActor<IEntityActor>() is SummonedEntityActor4Client summonedEntityActor4Client)
		{
			Transform logicTransform = summonedEntityActor4Client.GetLogicTransform();
			if (!(null == logicTransform))
			{
				logicTransform.position = logicPos.ToVector3();
				logicTransform.rotation = logicRotation.ToQuaternion();
			}
		}
	}
}
