using Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("目标层检测", 0)]
[Category("Entity/目标层检测")]
public class CheckLayer : ConditionTask
{
	[Name("目标层", 0)]
	public EAILayer layer;

	[Name("检测方向", 0)]
	public BBParameter<Vector3> dir = Vector3.zero;

	[Name("检测距离", 0)]
	public BBParameter<float> dis = 0f;

	[Name("高度偏移", 0)]
	public BBParameter<float> hOffset = 0f;

	[Name("半区范围", 0)]
	public BBParameter<Vector2> halfExtents2 = Vector2.zero;

	private readonly RaycastHit[] _hits = new RaycastHit[32];

	private Vector3 halfExtents3 = Vector3.zero;

	protected override string info => "向指定方向，距离打射线检测指定层";

	protected override bool OnCheck()
	{
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			Vector3 position = aliveEntity.transform.position;
			position.y += hOffset.value;
			Vector3 direction = aliveEntity.transform.rotation * dir.value;
			halfExtents3.x = halfExtents2.value.x;
			halfExtents3.y = halfExtents2.value.y;
			halfExtents3.z = 0.1f;
			if (Physics.BoxCastNonAlloc(position, halfExtents3, direction, _hits, Quaternion.identity, dis.value, (int)layer, QueryTriggerInteraction.Ignore) > 0)
			{
				return true;
			}
		}
		return false;
	}
}
