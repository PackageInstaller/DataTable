using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Description("设置entity到指定位置")]
[Name("设置entity到指定位置", 0)]
public class EntitySetPosition : EntityOneBaseAction
{
	public BBParameter<Vector3> pos;

	public BBParameter<EntityWrap> triggerEntity;

	protected override bool OnPlay()
	{
		if (triggerEntity == null)
		{
			return false;
		}
		if (pos == null)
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
		aliveEntity.SetPosition(pos.value);
		return true;
	}
}
