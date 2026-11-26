using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("销毁敌方Player")]
[Name("销毁敌方Player", 0)]
public class KiBoEnemyPlayerDestroy : ActionTask
{
	public BBParameter<object> enemyPlayer;

	protected override string info => "销毁敌方Player";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	public override void OnCreate(ITaskSystem ownerSystem)
	{
		base.OnCreate(ownerSystem);
	}

	protected override void OnExecute()
	{
		PlayerEntity playerEntity = (enemyPlayer.value as EntityHandle).GetEntity<PlayerEntity>();
		if (playerEntity != null)
		{
			EntityManager.RemoveEntityWithEntityId(playerEntity.data.entityId);
		}
		EndAction();
	}

	protected override void OnStop()
	{
	}
}
