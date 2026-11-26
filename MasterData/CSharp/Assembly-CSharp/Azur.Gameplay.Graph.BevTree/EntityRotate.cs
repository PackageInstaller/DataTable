using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Description("通过旋转向量的y轴旋转entity180度")]
[Name("旋转entity", 0)]
public class EntityRotate : EntityOneBaseAction
{
	public BBParameter<Quaternion> rotate;

	public BBParameter<EntityWrap> triggerEntity;

	protected override bool OnPlay()
	{
		if (triggerEntity == null)
		{
			return false;
		}
		if (rotate == null)
		{
			return false;
		}
		EntityHandle entityHandle = triggerEntity.value.entity;
		if (entityHandle == null)
		{
			return false;
		}
		if (!(entityHandle.entity is AliveEntity aliveEntity))
		{
			return false;
		}
		Quaternion rotation = Quaternion.Euler(0f, 180f, 0f) * rotate.value;
		aliveEntity.SetRotation(rotation);
		return true;
	}
}
