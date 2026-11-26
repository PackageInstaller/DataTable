using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Name("信号接收者获取目标entity", 0)]
[Description("信号接收者获取目标entity")]
public class GetTargetEntityForSignalReceiver : GetTargetEntityByEnemyIndex
{
	protected override EntityHandle GetDefaultTarget()
	{
		EntityHandle source = GetSource();
		if (source != null)
		{
			return source;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null)
		{
			return controllingEntity;
		}
		return null;
	}

	private EntityHandle GetSource()
	{
		MonsterEntity monsterEntity = entity.GetEntity<MonsterEntity>();
		if (monsterEntity == null)
		{
			return null;
		}
		int alertSourceId = monsterEntity.worldData.alertData.alertSourceId;
		if (alertSourceId == 0)
		{
			return null;
		}
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(alertSourceId);
		if (aliveEntity == null || !aliveEntity.IsValid())
		{
			return null;
		}
		AliveEntity aliveEntity2 = aliveEntity?.GetEntity<AliveEntity>();
		if (aliveEntity2 == null || !aliveEntity2.isAlive)
		{
			return null;
		}
		return aliveEntity;
	}
}
