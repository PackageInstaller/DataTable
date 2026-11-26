using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("SummonerTarget", 100)]
[Category("Variables")]
[Description("获取召唤者的攻击目标")]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class SummonerTargetVariable : FlowNode
{
	public override string name => "<size=20>召唤者目标</size>";

	protected override void RegisterPorts()
	{
		AddValueOutput("Value", () =>
		{
			if (graph.entity.entity is ItemEntity itemEntity)
			{
				EntityHandle entityHandle = itemEntity.data.owner.entity?.data.lockTarget;
				if (entityHandle != null && entityHandle.GetEntity<AliveEntity>().isAlive)
				{
					return entityHandle;
				}
			}
			return (EntityHandle)null;
		});
	}
}
