using CSnap.Core;
using CustomGamePlay;
using Entitas;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("Bot HaveThreat", 0)]
[Category("行为树/Bot")]
public class BTCT_HaveThreat : BT_ConditionTask
{
	protected override bool OnCheck()
	{
		if (Context.OwnerEntity != null)
		{
			BotPerceptionComponent component = Context.OwnerEntity.GetComponent<BotPerceptionComponent, Game>();
			uint entityId = component.EnemyQueue.get_Item(component.EnemyQueueAttendIndex).EntityId;
			Entity entity = Context.AttachedEntityWorld.GetEntity(entityId);
			if (entity != null && PawnUtil.IsAlive(entity))
			{
				return true;
			}
		}
		return false;
	}
}
