using CSnap.Core;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("Bot IsGetPreEnemy", 0)]
[Category("行为树/Bot")]
public class BATA_IsGetPreEnemy : BT_ConditionTask
{
	public BBParameter<Vector3> LastKnowPosition;

	protected override bool OnCheck()
	{
		BotPerceptionComponent component = Context.OwnerEntity.GetComponent<BotPerceptionComponent, Game>();
		if (component != null && component.LastSene.EntityId != 0)
		{
			uint entityId = component.LastSene.EntityId;
			Entity entity = Context.AttachedEntityWorld.GetEntity(entityId);
			if (entity != null && PawnUtil.IsAlive(entity))
			{
				LastKnowPosition.value = component.LastSene.Position.ToVector3();
				return true;
			}
		}
		return false;
	}
}
