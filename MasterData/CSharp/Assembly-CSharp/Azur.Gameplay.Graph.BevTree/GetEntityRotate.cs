using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Description("获取entity的旋转")]
[Name("获取entity的旋转", 0)]
public class GetEntityRotate : EntityOneBaseAction
{
	public BBParameter<EntityWrap> triggerEntity;

	public BBParameter<Quaternion> rotate;

	protected override bool OnPlay()
	{
		if (triggerEntity == null)
		{
			return false;
		}
		EntityHandle entityHandle = triggerEntity.value.entity;
		if (entityHandle == null || entityHandle.entity == null)
		{
			return false;
		}
		if (!(entityHandle.entity is AliveEntity aliveEntity))
		{
			return false;
		}
		rotate.value = aliveEntity.data.transform.rotation;
		return true;
	}
}
