using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Description("获取到碰撞的entity保存到黑板变量里")]
[Name("碰撞entity", 0)]
public class GetEntityTriggerEntity : EntityOneBaseAction
{
	public BBParameter<EntityWrap> triggerEntity;

	protected override bool OnPlay()
	{
		if (entity == null)
		{
			return false;
		}
		if (!(entity.entity is WorldItemEntity worldItemEntity))
		{
			return false;
		}
		int triggerEntityId = worldItemEntity.data.TriggerEntityId;
		if (triggerEntityId == 0)
		{
			return false;
		}
		EntityHandle entityHandle = EntityManager.GetEntity(triggerEntityId);
		if (entityHandle == null)
		{
			return false;
		}
		EntityWrap value = new EntityWrap
		{
			entity = entityHandle
		};
		triggerEntity.value = value;
		return true;
	}
}
