using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Description("获取entity的坐标")]
[Name("获取entity的坐标", 0)]
public class GetEntityPosition : EntityOneBaseAction
{
	public BBParameter<EntityWrap> triggerEntity;

	[BlackboardOnly]
	[RequiredField]
	public BBParameter<Vector3> pos;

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
		pos.value = aliveEntity.transform.worldPosition;
		return true;
	}
}
