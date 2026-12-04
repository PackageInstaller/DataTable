using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("Bot ClearTask", 0)]
[Category("行为树/Bot")]
public class BTAT_ClearTask : BT_ActionTask
{
	protected override void OnExecute()
	{
		if (Context.OwnerEntity != null)
		{
			BotPerceptionComponent component = Context.OwnerEntity.GetComponent<BotPerceptionComponent, Game>();
			if (component.TaskEntityId != 0)
			{
				component.TaskEntityId = 0u;
				Context.AICommand.ClearNavMeshPath();
			}
		}
		EndAction(success: true);
	}
}
