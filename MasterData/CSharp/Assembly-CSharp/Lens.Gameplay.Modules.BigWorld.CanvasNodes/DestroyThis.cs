using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("销毁自己")]
[Name("销毁自己", 0)]
public class DestroyThis : ActionTask
{
	protected override string info => "销毁战场状态机";

	protected override void OnExecute()
	{
		base.OnExecute();
		if (entity?.entity is BattleFieldEntity)
		{
			BattleManager.RemoveBattleFieldEntity(entity.entity.data.entityId);
		}
		else
		{
			EntityManager.RemoveEntityWithEntityId(entity.entity.data.entityId);
		}
		EndAction();
	}
}
