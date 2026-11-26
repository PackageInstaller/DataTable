using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("找entity", 0)]
[Description("通过id找到entity")]
public class GetEntityByID : EntityOneBaseAction
{
	[Name("需要获取的id", 0)]
	public BBParameter<int> entityId;

	[Name("获取到的entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	protected override bool OnPlay()
	{
		if (entityId == null || entityId.value == 0)
		{
			return false;
		}
		EntityHandle entityHandle = EntityManager.GetEntity(entityId.value);
		if (targetEntity == null)
		{
			return false;
		}
		targetEntity.value = new EntityWrap
		{
			entity = entityHandle
		};
		return true;
	}
}
