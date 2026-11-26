using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Entity/距离")]
[Name("绝对距离", 0)]
[Description("返回a和b的坐标的绝对距离")]
public class EntityDistance : PureFunctionNode<float, EntityHandle, EntityHandle>
{
	public override float Invoke(EntityHandle a, EntityHandle b)
	{
		if (a == null)
		{
			a = parentNode.graph.entity;
		}
		if (b == null)
		{
			b = parentNode.graph.entity;
		}
		if (a == null || !a.IsValid() || b == null || !b.IsValid() || a.entity.transform == null || b.entity.transform == null)
		{
			return float.MaxValue;
		}
		AliveEntity entity = a.GetEntity<AliveEntity>();
		AliveEntity entity2 = b.GetEntity<AliveEntity>();
		return entity.AbsDistanceWith(entity2);
	}
}
