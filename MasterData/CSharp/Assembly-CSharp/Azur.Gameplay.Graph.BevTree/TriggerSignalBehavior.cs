using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("触发目标Entity的信号触发行为", 0)]
[Description("尝试触发目标怪物的信号触发行为（此节点不能得知是否成功）")]
public class TriggerSignalBehavior : EntityOneBaseAction
{
	[RequiredField]
	public BBParameter<EntityWrap> targetEntity;

	protected override bool OnPlay()
	{
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return false;
		}
		EntityHandle entityHandle = targetEntity.value.entity;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		AliveEntity aliveEntity2 = entityHandle.GetEntity<AliveEntity>();
		if (aliveEntity2 == null)
		{
			return false;
		}
		TriggerSignalBehaviorArgs triggerSignalBehaviorArgs = ClassManager.Get<TriggerSignalBehaviorArgs>();
		triggerSignalBehaviorArgs.sourceId = aliveEntity.data.entityId;
		aliveEntity2.Transmit(ETransmitType.TriggerSignalBehavior, triggerSignalBehaviorArgs);
		triggerSignalBehaviorArgs.Free();
		return true;
	}
}
