using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Description("获取entity的朝向")]
[Name("获取entity的朝向", 0)]
public class GetEntityForward : EntityOneBaseAction
{
	public BBParameter<EntityWrap> triggerEntity;

	public BBParameter<Vector3> vector;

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
		vector.value = aliveEntity.transform.forward;
		return true;
	}
}
