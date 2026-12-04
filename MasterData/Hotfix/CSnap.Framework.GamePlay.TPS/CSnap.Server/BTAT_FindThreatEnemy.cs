using CSnap.Core;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("Bot FindThreatEnemy", 0)]
[Category("行为树/Bot")]
public class BTAT_FindThreatEnemy : BT_ActionTask
{
	public BBParameter<int> targetEnemy = new BBParameter<int>();

	protected override void OnExecute()
	{
		if (Context.OwnerEntity != null)
		{
			BotPerceptionComponent component = Context.OwnerEntity.GetComponent<BotPerceptionComponent, Game>();
			uint entityId = component.EnemyQueue.get_Item(component.EnemyQueueAttendIndex).EntityId;
			Entity entity = Context.AttachedEntityWorld.GetEntity(entityId);
			if (entity != null && PawnUtil.IsAlive(entity))
			{
				targetEnemy.value = (int)entity.ID;
				EndAction(success: true);
				return;
			}
			targetEnemy.value = 0;
		}
		EndAction(success: false);
	}
}
