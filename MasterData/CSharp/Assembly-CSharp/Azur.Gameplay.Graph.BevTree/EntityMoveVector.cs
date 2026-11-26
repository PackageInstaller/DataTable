using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Description("移动entity到指定位置")]
[Name("通过向量移动entity", 0)]
public class EntityMoveVector : EntityOneBaseAction
{
	public BBParameter<float> distance;

	public BBParameter<Vector3> pos;

	public BBParameter<EntityWrap> triggerEntity;

	protected override bool OnPlay()
	{
		if (triggerEntity == null)
		{
			return false;
		}
		if (distance == null)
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
		Vector3 velocity = aliveEntity.characterMovement.velocity;
		aliveEntity.Translate((Quaternion.Euler(0f, 180f, 0f) * velocity).normalized * distance.value);
		return true;
	}
}
