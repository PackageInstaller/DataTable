using CSnap.Core;
using CustomGamePlay;
using Entitas;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("Bot SetFocus", 0)]
[Category("行为树/Bot")]
public class BTAT_SetFocus : BT_ActionTask
{
	protected override void OnExecute()
	{
		if (Context.OwnerEntity != null)
		{
			BotPerceptionComponent component = Context.OwnerEntity.GetComponent<BotPerceptionComponent, Game>();
			if (component.EnemyQueueAttendIndex >= component.EnemyQueueCount)
			{
				EndAction(success: false);
				return;
			}
			uint entityId = component.EnemyQueue.get_Item(component.EnemyQueueAttendIndex).EntityId;
			Entity entity = Context.AttachedEntityWorld.GetEntity(entityId);
			if (entity != null && PawnUtil.IsAlive(entity))
			{
				Context.AICommand.SetFocus(entity.ID);
			}
		}
		EndAction(success: true);
	}
}
